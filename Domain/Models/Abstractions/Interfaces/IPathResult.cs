using Domain.Enums;

namespace Domain.Models.Abstractions.Interfaces;

public interface IPathResult {
  public PathStatus Status { get; }

  /// <summary>Вес пути (имеет смысл только при Status == Found).</summary>
  public long Length { get; }

  /// <summary>Вершины пути от начальной к конечной (нумерация с 1).</summary>
  public int[] Path { get; }
}