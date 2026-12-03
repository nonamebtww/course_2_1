using Domain.Enums;
using Domain.Models.Abstractions.Interfaces;

namespace Domain.Models;

public class PathResult(PathStatus status, long length, int[] path) : IPathResult {
  public PathStatus Status { get; } = status;
  public long Length { get; } = length;
  public int[] Path { get; } = path;
}