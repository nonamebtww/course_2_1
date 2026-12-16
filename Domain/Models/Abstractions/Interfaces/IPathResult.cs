using Domain.Enums;

namespace Domain.Models.Abstractions.Interfaces;

public interface IPathResult {
  public PathStatus Status { get; }
  public long Length { get; }
  public int[] Path { get; }
}