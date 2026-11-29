using Task1.Models.Abstractions.Interfaces;

namespace Task1.Services.Abstractions.Interfaces {
public interface IShortestPathFinder<TResult> where TResult : IPathResult {
  TResult FindShortestPath(int?[,] matrix, int from, int target);
}
}