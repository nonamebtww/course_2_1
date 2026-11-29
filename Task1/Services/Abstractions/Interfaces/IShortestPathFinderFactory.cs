using Task1.Models.Abstractions.Interfaces;

namespace Task1.Services.Abstractions.Interfaces {
public interface IShortestPathFinderFactory<TResult, TSearchBy> where TResult : IPathResult {
  IShortestPathFinder<TResult> Create(TSearchBy value);
}
}