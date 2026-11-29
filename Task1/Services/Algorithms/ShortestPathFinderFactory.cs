using System;
using Task1.Models;
using Task1.Services.Abstractions.Interfaces;

namespace Task1.Services.Algorithms {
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
}