using Application.Abstractions.Interfaces;
using Domain.Models;

namespace Application;

public class GraphManager(
  IShortestPathFinder<PathResult> finder,
  IStorage storage,
  ushort capacity = 20
) : IGraphManager<PathResult> {

  private readonly short?[,] _matrix = new short?[capacity, capacity];
  
  //
  public ushort Capacity { get; } = capacity;

  public ushort VertexCount {
    get;
    set {
      if (value > Capacity) {
        throw new ArgumentOutOfRangeException();
      }

      field = value;
    }
  } = capacity;

  public short?[,] Matrix {
    get {
      var result = new short?[VertexCount, VertexCount];
      
      for (ushort i = 0; i < VertexCount; i++) {
        Array.Copy(
          _matrix,
          i * Capacity,
          result,
          i * VertexCount,
          VertexCount
        );
      }
      
      return result;
    }
    private set {
      var rows = value.GetLength(0);
      var cols = value.GetLength(1);

      if (rows != cols) {
        throw new ArgumentException();
      }

      VertexCount = (ushort)rows;
      
      for (var i = 0; i < Capacity; i++) {
        for (var j = 0; j < Capacity; j++) {
          if (i >= VertexCount || j >= VertexCount) {
            _matrix[i, j] = null;
          }
          else {
            _matrix[i, j] = value[i, j];
          }
        }
      }
    }
  }
  
  public void SetArc(ushort from, ushort target, short weight) {
    if (from < 1 || from > VertexCount || target < 1 || target > VertexCount) {
      throw new ArgumentOutOfRangeException();
    }

    if (from == target) {
      throw new ArgumentException();
    }
    
    _matrix[from - 1, target - 1] = weight;
  }

  public void SetEdge(ushort from, ushort target, short weight) {
    if (from < 1 || from > VertexCount || target < 1 || target > VertexCount) {
      throw new ArgumentOutOfRangeException();
    }

    if (from == target) {
      throw new ArgumentException();
    }
    
    _matrix[from - 1, target - 1] = weight;
    _matrix[target - 1, from - 1] = weight;
  }

  public PathResult FindPath(ushort from, ushort target) {
    return finder.FindShortestPath(Matrix, from, target);
  }

  public Task SaveAsync(string filename, CancellationToken cancellationToken = default) {
    return storage.SaveAsync(filename, Matrix, cancellationToken);
  }

  public async Task LoadAsync(string filename, CancellationToken cancellationToken = default) {
    Matrix = await storage.LoadAsync(
      filename,
      min_vertex_count: 2,
      max_vertex_count: Capacity,
      cancellationToken: cancellationToken
    );
  }

}