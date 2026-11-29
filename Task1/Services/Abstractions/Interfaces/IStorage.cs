namespace Task1.Services.Abstractions.Interfaces {
public interface IStorage {
  int?[,] Load(string filename, int min_vertex_count = 2, int max_vertex_count = 20, int max_abs_wight = 1_000_000);
  void Save(string filename, int?[,] data);
}
}