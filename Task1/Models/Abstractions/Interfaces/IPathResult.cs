using Task1.Enums;

namespace Task1.Models.Abstractions.Interfaces {
public class IPathResult {
  public PathStatus Status { get; protected set; }

  /// <summary>Вес пути (имеет смысл только при Status == Found).</summary>
  public long Length { get; protected set; }

  /// <summary>Вершины пути от начальной к конечной (нумерация с 1).</summary>
  public int[] Path { get; protected set; }
}
}