using Domain.Models.Abstractions.Interfaces;

namespace Application.Abstractions.Interfaces;

public interface IShortestPathFinder<out TResult> where TResult : IPathResult {
  public TResult FindShortestPath(short?[,] matrix, ushort from, ushort target);
}

public interface IShortestPathFinderFactory<out TResult, in TSearchBy> where TResult : IPathResult {
  public IShortestPathFinder<TResult> Create(TSearchBy value);
}