using Domain.Models.Abstractions.Interfaces;

namespace Application.Abstractions.Interfaces;

public interface IGraphManager<out TResult> where TResult : class, IPathResult {
  public short? this[ushort i, ushort j] { get; }
  
  public ushort Capacity { get; }
  public ushort VertexCount { get; set; }
  public short?[,] Matrix { get; }
  
  public void SetArc(ushort from, ushort target, short weight);
  public void RemoveArc(ushort from, ushort target);
  public void SetEdge(ushort from, ushort target, short weight);
  public void RemoveEdge(ushort from, ushort target);
  
  public void GenerateRandomGraph(
    double arcProbability = 0.3,
    short minWeight = 1,
    short maxWeight = 100,
    int? seed = null
  );
  
  public TResult FindPath(ushort from, ushort target);
  
  public Task SaveAsync(string filename, CancellationToken cancellationToken = default);
  public Task LoadAsync(string filename, CancellationToken cancellationToken = default);
}
