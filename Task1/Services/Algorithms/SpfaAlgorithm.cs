using System;
using System.Collections.Generic;
using Task1.Enums;
using Task1.Models;
using Task1.Services.Abstractions.Interfaces;

namespace Task1.Services.Algorithms {
/// <summary>
/// Путь минимального веса во взвешенном орграфе (алгоритм SPFA, Беллман-Форд с очередью).
/// matrix[i, j] == null - дуги i + 1 -> j + 1 нет, иначе это её вес (может быть отрицательным).
/// Вершины нумеруются с 1.
/// </summary>
public class SpfaAlgorithm : IShortestPathFinder<PathResult> {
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
    var edgesCount = new int[n];
    var inQueue = new bool[n];

    for (int i = 0; i < n; i++) {
      dist[i] = long.MaxValue;
      previous[i] = -1;
    }

    dist[start] = 0;

    var queue = new Queue<int>();
    queue.Enqueue(start);
    inQueue[start] = true;

    while (queue.Count > 0) {
      int u = queue.Dequeue();
      inQueue[u] = false;

      for (int v = 0; v < n; v++) {
        int? weight = matrix[u, v];

        if (!weight.HasValue) {
          continue;
        }

        long candidate = dist[u] + weight.Value;

        if (candidate >= dist[v]) {
          continue;
        }

        dist[v] = candidate;
        previous[v] = u;
        edgesCount[v] = edgesCount[u] + 1;

        if (edgesCount[v] >= n) {
          // Кратчайший путь не может содержать n дуг и более: вершина v достижима через отрицательный цикл.
          if (CanReach(matrix, v, finish)) {
            return new PathResult(PathStatus.NegativeCycle, 0, Array.Empty<int>());
          }

          continue;
        }

        if (!inQueue[v]) {
          queue.Enqueue(v);
          inQueue[v] = true;
        }
      }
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

  private static bool CanReach(int?[,] matrix, int source, int target) {
    int n = matrix.GetLength(0);
    var visited = new bool[n];
    var queue = new Queue<int>();

    visited[source] = true;
    queue.Enqueue(source);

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