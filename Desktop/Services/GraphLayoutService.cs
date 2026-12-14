using MauiPoint = Microsoft.Maui.Graphics.PointF;

namespace Desktop.Services;

/// <summary>
/// Раскладка графа алгоритмом Фрухтермана — Рейнгольда:
/// все вершины отталкиваются (k²/d), смежные притягиваются (d²/k),
/// максимальное смещение за итерацию ограничено «температурой», которая линейно остывает.
/// </summary>
public sealed class GraphLayoutService {
  private const double Width = 800;
  private const double Height = 600;
  private const int Iterations = 300;
  private const double Epsilon = 0.01;

  public Task<IReadOnlyDictionary<int, MauiPoint>> CalculateAsync(
    short?[,] matrix,
    CancellationToken cancellationToken = default
  ) {
    return Task.Run<IReadOnlyDictionary<int, MauiPoint>>(
      () => Compute(matrix, cancellationToken), cancellationToken);
  }

  private static IReadOnlyDictionary<int, MauiPoint> Compute(short?[,] matrix, CancellationToken token) {
    var count = matrix.GetLength(0);
    if (count == 0) {
      return new Dictionary<int, MauiPoint>();
    }
    if (count == 1) {
      return new Dictionary<int, MauiPoint> { [1] = new((float)(Width / 2), (float)(Height / 2)) };
    }

    // Для сил направление не важно: сводим дуги к неориентированным рёбрам без дублей и петель.
    var edges = new List<(int A, int B)>();
    for (var from = 0; from < count; from++) {
      for (var to = from + 1; to < count; to++) {
        if (matrix[from, to].HasValue || matrix[to, from].HasValue) {
          edges.Add((from, to));
        }
      }
    }

    // Идеальная длина ребра: k = C * sqrt(площадь / число вершин).
    var k = Math.Clamp(0.75 * Math.Sqrt(Width * Height / count), 60, 140);

    var x = new double[count];
    var y = new double[count];
    var dx = new double[count];
    var dy = new double[count];

    // Начальное положение — окружность. Фиксированное зерно даёт воспроизводимый результат.
    var random = new Random(12345);
    for (var i = 0; i < count; i++) {
      var angle = 2 * Math.PI * i / count;
      x[i] = Width / 2 + Math.Cos(angle) * Width / 3 + random.NextDouble() - 0.5;
      y[i] = Height / 2 + Math.Sin(angle) * Height / 3 + random.NextDouble() - 0.5;
    }

    var temperature = Width / 10;
    var cooling = temperature / (Iterations + 1);

    for (var iteration = 0; iteration < Iterations; iteration++) {
      token.ThrowIfCancellationRequested();
      Array.Clear(dx);
      Array.Clear(dy);

      // Отталкивание между всеми парами.
      for (var i = 0; i < count; i++) {
        for (var j = i + 1; j < count; j++) {
          var deltaX = x[i] - x[j];
          var deltaY = y[i] - y[j];
          var distance = Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
          if (distance < Epsilon) {
            // Совпавшие вершины разводим в случайную сторону.
            deltaX = random.NextDouble() - 0.5;
            deltaY = random.NextDouble() - 0.5;
            distance = Math.Max(Math.Sqrt(deltaX * deltaX + deltaY * deltaY), Epsilon);
          }

          var force = k * k / distance;
          var fx = deltaX / distance * force;
          var fy = deltaY / distance * force;
          dx[i] += fx;
          dy[i] += fy;
          dx[j] -= fx;
          dy[j] -= fy;
        }
      }

      // Притяжение вдоль рёбер.
      foreach (var (a, b) in edges) {
        var deltaX = x[a] - x[b];
        var deltaY = y[a] - y[b];
        var distance = Math.Max(Math.Sqrt(deltaX * deltaX + deltaY * deltaY), Epsilon);
        var force = distance * distance / k;
        var fx = deltaX / distance * force;
        var fy = deltaY / distance * force;
        dx[a] -= fx;
        dy[a] -= fy;
        dx[b] += fx;
        dy[b] += fy;
      }

      // Лёгкая гравитация к центру, чтобы несвязные компоненты не разлетались в бесконечность.
      for (var i = 0; i < count; i++) {
        dx[i] -= (x[i] - Width / 2) * 0.01;
        dy[i] -= (y[i] - Height / 2) * 0.01;
      }

      // Смещение вершин, ограниченное температурой.
      for (var i = 0; i < count; i++) {
        var length = Math.Sqrt(dx[i] * dx[i] + dy[i] * dy[i]);
        if (length < Epsilon) {
          continue;
        }
        var step = Math.Min(length, temperature);
        x[i] += dx[i] / length * step;
        y[i] += dy[i] / length * step;
      }

      temperature = Math.Max(temperature - cooling, 0);
    }

    var result = new Dictionary<int, MauiPoint>(count);
    for (var i = 0; i < count; i++) {
      if (double.IsNaN(x[i]) || double.IsNaN(y[i]) || double.IsInfinity(x[i]) || double.IsInfinity(y[i])) {
        throw new InvalidOperationException("Раскладка графа дала некорректные координаты.");
      }
      result[i + 1] = new MauiPoint((float)x[i], (float)y[i]);
    }
    return result;
  }
}