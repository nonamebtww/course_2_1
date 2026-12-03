using Domain.Models.Abstractions.Interfaces;

namespace Application.Abstractions.Interfaces;

public interface IGraphManager<out TResult> where TResult : class, IPathResult {
  public ushort Capacity { get; }
  public ushort VertexCount { get; set; }
  public short?[,] Matrix { get; }
  
  public void SetArc(ushort from, ushort target, short weight);
  public void SetEdge(ushort from, ushort target, short weight);
  
  public TResult FindPath(ushort from, ushort target);
  
  public Task SaveAsync(string filename, CancellationToken cancellationToken = default);
  public Task LoadAsync(string filename, CancellationToken cancellationToken = default);
}