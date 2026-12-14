using Application.Abstractions.Interfaces;
using Domain.Models;

namespace Application;

public class GraphManager(
  IShortestPathFinder<PathResult> finder,
  IStorage storage,
  ushort capacity = 20
) : IGraphManager<PathResult> {

  public short? this[ushort i, ushort j] {
    get {
      if (i >= VertexCount || j >= VertexCount) {
        throw new ArgumentOutOfRangeException();
      }
      
      return _matrix[i, j];
    }
  }

  private readonly short?[,] _matrix = new short?[capacity, capacity];
  
  //
  public ushort Capacity {
    get;
    private set {
      if (field >= value) {
        return;
      } 
      
      // Update matrix capacity
      var result = new short?[value, value];

      var old = _matrix.GetLength(1);
      var rows = Math.Min(_matrix.GetLength(0), value);
      var cols = Math.Min(old, value);

      for (int i = 0; i < rows; i++) {
        Array.Copy(
          _matrix,
          i * old,
          result,
          i * value,
          cols
        );
      }

      // Update fields
      field = value;
      VertexCount = value;
    }
  } = capacity;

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
    ValidateFromAndTarget(from, target, VertexCount);
    
    _matrix[from - 1, target - 1] = weight;
  }

  public void RemoveArc(ushort from, ushort target) {
    ValidateFromAndTarget(from, target, VertexCount);
    
    _matrix[from - 1, target - 1] = null;
  }

  public void SetEdge(ushort from, ushort target, short weight) {
    ValidateFromAndTarget(from, target, VertexCount);
    
    _matrix[from - 1, target - 1] = weight;
    _matrix[target - 1, from - 1] = weight;
  }

  public void RemoveEdge(ushort from, ushort target) {
    ValidateFromAndTarget(from, target, VertexCount);
    
    _matrix[from - 1, target - 1] = null;
    _matrix[target - 1, from - 1] = null;
  }

  public void GenerateRandomGraph(
    double arcProbability = 0.3,
    short minWeight = 1,
    short maxWeight = 100,
    int? seed = null
  ) {
    if (double.IsNaN(arcProbability) || arcProbability < 0 || arcProbability > 1) {
      throw new ArgumentOutOfRangeException(nameof(arcProbability), "Вероятность дуги должна быть от 0 до 1.");
    }

    if (minWeight > maxWeight) {
      throw new ArgumentException("Минимальный вес не может превышать максимальный.", nameof(minWeight));
    }

    var random = seed is int value ? new Random(value) : Random.Shared;
    var matrix = new short?[VertexCount, VertexCount];
    for (var from = 0; from < VertexCount; from++) {
      for (var target = 0; target < VertexCount; target++) {
        if (from != target && random.NextDouble() < arcProbability) {
          matrix[from, target] = (short)random.Next(minWeight, maxWeight + 1);
        }
      }
    }

    Matrix = matrix;
  }

  public PathResult FindPath(ushort from, ushort target) {
    return finder.FindShortestPath(Matrix, from, target);
  }

  public Task SaveAsync(string filename, CancellationToken cancellationToken = default) {
    return storage.SaveAsync(filename, Matrix, cancellationToken);
  }

  public async Task LoadAsync(string filename, CancellationToken cancellationToken = default) {
    var result = await storage.LoadAsync(
      filename,
      min_vertex_count: 2,
      max_vertex_count: Capacity,
      cancellationToken: cancellationToken
    );

    Capacity = result.VertexCount;
    Matrix = result.Matrix;
    
    VertexCount = result.VertexCount;
  }

  //
  private static void ValidateFromAndTarget(ushort from, ushort target, ushort vertex_count) {
    if (from < 1 || from > vertex_count || target < 1 || target > vertex_count) {
      throw new ArgumentOutOfRangeException();
    }

    if (from == target) {
      throw new ArgumentException();
    }
  }
}
