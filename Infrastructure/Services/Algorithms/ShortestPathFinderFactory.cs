using Application.Abstractions.Interfaces;
using Application.Algorithms;
using Domain.Models;

namespace Infrastructure.Services.Algorithms;

public class ShortestPathFinderFactory : IShortestPathFinderFactory<PathResult, int> {
  public IShortestPathFinder<PathResult> Create(int value) {
    switch (value) {
      case 0:
        return new DijkstraAlgorithm();
      case 1:
        return new BellmanFordAlgorithm();
      case 2:
        return new SpfaAlgorithm();
      default:
        throw new ArgumentOutOfRangeException();
    }
  }
}