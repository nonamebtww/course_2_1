using Application.Abstractions.Interfaces;
using Domain.Enums;
using Domain.Models;

namespace Application.Algorithms;

/// <summary>
/// Путь минимального веса во взвешенном орграфе (алгоритм Дейкстры).
/// matrix[i, j] == null - дуги i + 1 -> j + 1 нет, иначе это её вес (неотрицательный).
/// Вершины нумеруются с 1.
/// </summary>
public class DijkstraAlgorithm : IShortestPathFinder<PathResult> {
  public PathResult FindShortestPath(short?[,] matrix, ushort from, ushort target) {
    var n = matrix.GetLength(0);

    if (matrix.GetLength(1) != n) {
      throw new ArgumentException("Матрица должна быть квадратной.", nameof(matrix));
    }

    if (from < 1 || from > n || target < 1 || target > n) {
      throw new ArgumentOutOfRangeException();
    }

    for (var i = 0; i < n; i++) {
      for (var j = 0; j < n; j++) {
        if (matrix[i, j] < 0) {
          throw new ArgumentException("Алгоритм Дейкстры не допускает отрицательные веса дуг.", nameof(matrix));
        }
      }
    }

    var start = from - 1;
    var finish = target - 1;

    var dist = new long[n];
    var previous = new int[n];
    var done = new bool[n];

    for (var i = 0; i < n; i++) {
      dist[i] = long.MaxValue;
      previous[i] = -1;
    }

    dist[start] = 0;

    for (var step = 0; step < n; step++) {
      var u = -1;

      for (var i = 0; i < n; i++) {
        if (!done[i] && dist[i] != long.MaxValue && (u == -1 || dist[i] < dist[u])) {
          u = i;
        }
      }

      if (u == -1) {
        break;
      }

      done[u] = true;

      if (u == finish) {
        break;
      }

      for (var v = 0; v < n; v++) {
        var weight = matrix[u, v];

        if (!weight.HasValue || done[v]) {
          continue;
        }

        var candidate = dist[u] + weight.Value;

        if (candidate < dist[v]) {
          dist[v] = candidate;
          previous[v] = u;
        }
      }
    }

    if (dist[finish] == long.MaxValue) {
      return new PathResult(PathStatus.NoPath, 0, Array.Empty<int>());
    }

    var path = new List<int>();

    for (var v = finish; v != -1; v = previous[v]) {
      path.Add(v + 1);
    }

    path.Reverse();

    return new PathResult(PathStatus.Found, dist[finish], path.ToArray());
  }
}