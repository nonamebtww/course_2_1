namespace Application.Models.Abstractions.Interfaces;

public interface ILoadGraphResult {
  public short?[,] Matrix { get; }
  public ushort VertexCount { get; }
}