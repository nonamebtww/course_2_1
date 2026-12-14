using Application.Models.Abstractions.Interfaces;

namespace Application.Abstractions.Interfaces;

public interface IStorage {
  public Task<ILoadGraphResult> LoadAsync(
    string filename,
    ushort min_vertex_count = 2,
    ushort max_vertex_count = 20,
    short max_abs_wight = short.MaxValue,
    CancellationToken cancellationToken = default
  );
  
  public Task SaveAsync(
    string filename,
    short?[,] data,
    CancellationToken cancellationToken = default
  );
}