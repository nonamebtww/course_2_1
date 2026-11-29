using System;
using System.IO;
using System.Linq;
using System.Text;
using Task1.Services.Abstractions.Interfaces;

namespace Task1.Services {
// Формат файла: первая строка - число вершин n, далее n строк по n значений
// через пробел; "-" означает отсутствие дуги, иначе целый вес дуги.
public class DefaultStorage : IStorage {
  private static readonly char[] _separators_load = { ' ' };
  
  public int?[,] Load(string filename, int min_vertex_count = 2, int max_vertex_count = 20, int max_abs_wight = 1_000_000) {
    var lines = File.ReadAllLines(filename)
                    .Select(x => x.Trim())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToArray();

    if (lines.Length < 2) {
      throw new FormatException("Некорректный формат файла. Кол-во строк в файле должно быть >= 2!");
    }

    if (!int.TryParse(lines[0], out var count) || count < min_vertex_count || count > max_vertex_count) {
      throw new FormatException(
        $"В первой строке должно быть число вершин от {min_vertex_count} до {max_vertex_count}."
      );
    }

    var loaded = new int?[count, count];

    for (var i = 0; i < count; i++) {
      var parts = lines[i + 1].Split(_separators_load);

      if (parts.Length != count) {
        throw new FormatException($"В строке {i + 1} должно быть {count} значений.");
      }

      for (var j = 0; j < count; j++) {
        if (parts[j] == "-" || i == j) {
          continue; // нет дуги; петли не допускаются
        }

        if (!int.TryParse(parts[j], out var weight) || Math.Abs(weight) > max_abs_wight) {
          throw new FormatException($"Неверный вес «{parts[j]}» в строке {i + 1}.");
        }

        loaded[i, j] = weight;
      }
    }

    return loaded;
  }
  
  public void Save(string filename, int?[,] data) {
    var vertex_count = data.GetLength(0);
    var text = new StringBuilder(vertex_count.ToString());

    for (var i = 0; i < vertex_count; i++) {
      var cells = new string[vertex_count];

      for (var j = 0; j < vertex_count; j++) {
        cells[j] = data[i, j].HasValue ? data[i, j].Value.ToString() : "-";
      }

      text.AppendLine(string.Join(" ", cells));
    }

    File.WriteAllText(filename, text.ToString());
  }
}
}