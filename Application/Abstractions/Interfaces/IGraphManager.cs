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
  public void Clear();
  
  public void GenerateRandomGraph(
    double arc_probability = 0.3,
    short weight_min = 1,
    short weight_max = 100,
    int? seed = null
  );
  
  public TResult FindPath(ushort from, ushort target);
  
  public Task LoadAsync(string filename, CancellationToken cancellationToken = default);
  public Task SaveAsync(string filename, CancellationToken cancellationToken = default);
}
