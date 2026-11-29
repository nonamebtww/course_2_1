using Task1.Enums;
using Task1.Models.Abstractions.Interfaces;

namespace Task1.Models {
public sealed class PathResult : IPathResult {
  public PathResult(PathStatus status, long length, int[] path) {
    Status = status;
    Length = length;
    Path = path;
  }
}
}