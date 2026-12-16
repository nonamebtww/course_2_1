using System.Text;
using Application.Abstractions.Interfaces;
using Application.Models.Abstractions.Interfaces;
using Infrastructure.Models;

namespace Infrastructure.Services.Storage;

public class DefaultStorage : IStorage {
  private static readonly char[] _separators_load = { ' ' };
  
  public async Task<ILoadGraphResult> LoadAsync(
    string filename,
    ushort min_vertex_count = 2,
    ushort max_vertex_count = 20,
    short max_abs_wight = short.MaxValue,
    CancellationToken cancellationToken = default
  ) {
    var lines = (await File.ReadAllLinesAsync(filename, cancellationToken))
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToArray();

    if (lines.Length < 2) {
      throw new FormatException("Некорректный формат файла. Кол-во строк в файле должно быть >= 2!");
    }

    if (!ushort.TryParse(lines[0], out var count) || count < min_vertex_count || count > max_vertex_count) {
      throw new FormatException(
        $"В первой строке должно быть число вершин от {min_vertex_count} до {max_vertex_count}."
      );
    }

    var loaded = new short?[count, count];

    for (var i = 0; i < count; i++) {
      var parts = lines[i + 1].Split(_separators_load);

      if (parts.Length != count) {
        throw new FormatException($"В строке {i + 1} должно быть {count} значений.");
      }

      for (var j = 0; j < count; j++) {
        if (parts[j] == "-" || i == j) {
          continue;
        }

        if (!short.TryParse(parts[j], out var weight) || Math.Abs(weight) > max_abs_wight) {
          throw new FormatException($"Неверный вес «{parts[j]}» в строке {i + 1}.");
        }

        loaded[i, j] = weight;
      }
    }

    return new DefaultLoadGraphResult(loaded, count);
  }
  
  public async Task SaveAsync(string filename, short?[,] data, CancellationToken cancellationToken = default) {
    var temp_path = Path.GetTempFileName();
    var vertex_count = data.GetLength(0);
    
    // Build content
    var text = new StringBuilder();

    text.AppendLine(vertex_count.ToString());
    
    for (var i = 0; i < vertex_count; i++) {
      var cells = new string[vertex_count];

      for (var j = 0; j < vertex_count; j++) {
        cells[j] = data[i, j].HasValue ? data[i, j]!.Value.ToString() : "-";
      }

      text.AppendLine(string.Join(" ", cells));
    }
    
    // Save
    try {
      await File.WriteAllTextAsync(
        temp_path,
        text.ToString(),
        cancellationToken
      );

      File.Move(temp_path, filename, true);
    }
    finally {
      if (File.Exists(temp_path)) {
        File.Delete(temp_path);
      }
    }
  }
}