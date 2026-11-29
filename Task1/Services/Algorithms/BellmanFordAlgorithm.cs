using System;
using System.Collections.Generic;
using Task1.Enums;
using Task1.Models;
using Task1.Services.Abstractions.Interfaces;

namespace Task1.Services.Algorithms {
/// <summary>
/// Путь минимального веса во взвешенном орграфе (алгоритм Беллмана-Форда).
/// matrix[i, j] == null - дуги i + 1 -> j + 1 нет, иначе это её вес (может быть отрицательным).
/// Вершины нумеруются с 1.
/// </summary>
public class BellmanFordAlgorithm : IShortestPathFinder<PathResult> {
    public PathResult FindShortestPath(int?[,] matrix, int from, int target) {
      int n = matrix.GetLength(0);

      if (matrix.GetLength(1) != n) {
        throw new ArgumentException("Матрица должна быть квадратной.", nameof(matrix));
      }

      if (from < 1 || from > n || target < 1 || target > n) {
        throw new ArgumentOutOfRangeException();
      }

      int start = from - 1;
      int finish = target - 1;

      var dist = new long[n];
      var previous = new int[n];

      for (int i = 0; i < n; i++) {
        dist[i] = long.MaxValue;
        previous[i] = -1;
      }

      dist[start] = 0;

      var relaxed = new List<int>();

      for (int pass = 1; pass <= n; pass++) {
        relaxed.Clear();

        for (int u = 0; u < n; u++) {
          if (dist[u] == long.MaxValue) {
            continue;
          }

          for (int v = 0; v < n; v++) {
            int? weight = matrix[u, v];

            if (!weight.HasValue) {
              continue;
            }

            long candidate = dist[u] + weight.Value;

            if (candidate < dist[v]) {
              dist[v] = candidate;
              previous[v] = u;
              relaxed.Add(v);
            }
          }
        }

        if (relaxed.Count == 0) {
          break;
        }
      }

      if (relaxed.Count > 0 && CanReach(matrix, relaxed, finish)) {
        return new PathResult(PathStatus.NegativeCycle, 0, Array.Empty<int>());
      }

      if (dist[finish] == long.MaxValue) {
        return new PathResult(PathStatus.NoPath, 0, Array.Empty<int>());
      }

      var path = new List<int>();

      for (int v = finish; v != -1; v = previous[v]) {
        path.Add(v + 1);
      }

      path.Reverse();

      return new PathResult(PathStatus.Found, dist[finish], path.ToArray());
    }

    private static bool CanReach(int?[,] matrix, List<int> sources, int target) {
      int n = matrix.GetLength(0);
      var visited = new bool[n];
      var queue = new Queue<int>();

      foreach (int source in sources) {
        if (!visited[source]) {
          visited[source] = true;
          queue.Enqueue(source);
        }
      }

      while (queue.Count > 0) {
        int u = queue.Dequeue();

        if (u == target) {
          return true;
        }

        for (int v = 0; v < n; v++) {
          if (matrix[u, v].HasValue && !visited[v]) {
            visited[v] = true;
            queue.Enqueue(v);
          }
        }
      }

      return false;
    }
}
}