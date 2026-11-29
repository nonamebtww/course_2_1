using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Task1.Enums;
using Task1.Models;
using Task1.Services;
using Task1.Services.Abstractions.Interfaces;
using Task1.Services.Algorithms;

namespace Task1WinForms {
  public partial class Task1Page : UserControl {
    private const int MinVertexCount = 3;
    private const int MaxVertexCount = 25;
    private const int DefaultVertexCount = 7;
    private const double RandomDensity = 0.3;
    private const int RandomMinWeight = 1;
    private const int RandomMaxWeight = 9;
    private const int MaxAbsWeight = 100000;

    private static readonly Color DiagonalColor = Color.Gainsboro;
    private static readonly Color ArcCellColor = Color.LightSteelBlue;

    private readonly Random random = new Random();
    private readonly IStorage storage = new DefaultStorage();
    private readonly IShortestPathFinderFactory<PathResult, int> factory = new ShortestPathFinderFactory();

    private int?[,] matrix;

    private bool updating;

    public Task1Page() {
      InitializeComponent(); 

      numCount.Minimum = MinVertexCount;
      numCount.Maximum = MaxVertexCount;

      cmbAlgorithm.Items.AddRange(new object[] {
        "Дейкстра",
        "Беллман-Форд",
        "SPFA"
      });
      
      cmbAlgorithm.SelectedIndex = 1;

      SetMatrix(CreateExample());
    }

    private int VertexCount => matrix.GetLength(0);

    #region Работа с файлами (вызывается и из меню главного окна)

    public void LoadGraph() {
      if (openDialog.ShowDialog(this) != DialogResult.OK) {
        return;
      }

      try {
        SetMatrix(storage.Load(
          openDialog.FileName,
          MinVertexCount,
          MaxVertexCount,
          MaxAbsWeight
        ));
        
        ShowResult("Граф загружен из файла.");
      } catch (Exception ex) when (ex is IOException || ex is FormatException || ex is UnauthorizedAccessException) {
        ShowError("Не удалось загрузить граф." + Environment.NewLine + ex.Message);
      }
    }

    public void SaveGraph() {
      if (saveDialog.ShowDialog(this) != DialogResult.OK) {
        return;
      }

      try {
        storage.Save(saveDialog.FileName, matrix);
        
        ShowResult("Граф сохранён.");
      } catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) {
        ShowError("Не удалось сохранить граф." + Environment.NewLine + ex.Message);
      }
    }

    #endregion

    #region Обработчики событий

    private void numCount_ValueChanged(object sender, EventArgs e) {
      if (!updating) {
        SetMatrix(CopyMatrix(matrix, (int)numCount.Value));
      }
    }

    private void graphView_SizeChanged(object sender, EventArgs e) {
      graphView.FitToView();
    }

    private void gridMatrix_CellClick(object sender, DataGridViewCellEventArgs e) {
      if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.RowIndex != e.ColumnIndex) {
        gridMatrix.CurrentCell = gridMatrix[e.ColumnIndex, e.RowIndex];
        gridMatrix.BeginEdit(true);
      }
    }

    private void gridMatrix_KeyDown(object sender, KeyEventArgs e) {
      if (e.KeyCode == Keys.Delete && gridMatrix.CurrentCell != null && !gridMatrix.IsCurrentCellInEditMode) {
        int row = gridMatrix.CurrentCell.RowIndex;
        int column = gridMatrix.CurrentCell.ColumnIndex;

        if (row != column) {
          matrix[row, column] = null;
          ShowCell(row + 1, column + 1);
          RefreshGraph();
        }

        e.Handled = true;
      }
    }

    private void gridMatrix_CellEndEdit(object sender, DataGridViewCellEventArgs e) {
      int row = e.RowIndex;
      int column = e.ColumnIndex;

      if (row < 0 || column < 0 || row == column) {
        return;
      }

      string text = Convert.ToString(gridMatrix[column, row].Value);
      text = text == null ? "" : text.Trim();
      int weight;

      if (text.Length == 0 || text == "-") {
        matrix[row, column] = null;
      } else if (int.TryParse(text, out weight) && Math.Abs(weight) <= MaxAbsWeight) {
        matrix[row, column] = weight;
      } else {
        ShowCell(row + 1, column + 1); // вернуть прежнее значение
        ShowError("Вес дуги должен быть целым числом по модулю не больше " + MaxAbsWeight + ".");
        return;
      }

      ShowCell(row + 1, column + 1);
      RefreshGraph();
    }

    private void btnRandom_Click(object sender, EventArgs e) {
      SetMatrix(CreateRandom((int)numCount.Value));
      ShowResult("Сгенерирован случайный граф.");
    }

    private void btnClear_Click(object sender, EventArgs e) {
      int count = (int)numCount.Value;
      SetMatrix(new int?[count, count]);
      ShowResult("Все дуги удалены.");
    }

    private void btnFind_Click(object sender, EventArgs e) {
      int from = (int)numStart.Value;
      int target = (int)numFinish.Value;

      if (from == target) {
        ShowError("Начальная и конечная вершины должны быть разными.");
        return;
      }

      PathResult result;

      try {
        result = factory.Create(cmbAlgorithm.SelectedIndex).FindShortestPath(matrix, from, target);
      } catch (Exception ex) when (ex is ArgumentException || ex is ArgumentOutOfRangeException) {
        graphView.SetHighlightedPath(null);
        ShowError("Ошибка при поиске пути." + Environment.NewLine + ex.Message);
        return;
      }

      string algorithm = (string)cmbAlgorithm.SelectedItem;

      switch (result.Status) {
        case PathStatus.NoPath:
          graphView.SetHighlightedPath(null);
          ShowResult("Путь из вершины " + from + " в вершину " + target + " не существует.");
          break;

        case PathStatus.NegativeCycle:
          graphView.SetHighlightedPath(null);
          ShowResult(
            "Путь минимального веса не определён: из вершины " + from + " достижим цикл " +
            "отрицательного веса, через который можно попасть в вершину " + target + "."
          );
          break;

        default:
          graphView.SetHighlightedPath(result.Path);
          ShowResult(
            "Алгоритм: " + algorithm + "." + Environment.NewLine +
            "Минимальный вес пути из вершины " + from + " в вершину " + target + ": " + result.Length + "." + Environment.NewLine +
            "Путь: " + string.Join(" -> ", result.Path) + " (дуг: " + (result.Path.Length - 1) + ")"
          );
          break;
      }
    }

    #endregion

    #region Граф и матрица весов

    /// <summary>
    /// Делает матрицу текущей, обновляет таблицу и граф и сбрасывает прошлый результат.
    /// </summary>
    private void SetMatrix(int?[,] newMatrix) {
      matrix = newMatrix;

      updating = true;
      numCount.Value = VertexCount;
      numStart.Maximum = VertexCount;
      numFinish.Maximum = VertexCount;
      numStart.Value = Math.Min(numStart.Value, VertexCount);
      numFinish.Value = Math.Min(Math.Max(numFinish.Value, 1), VertexCount);
      updating = false;

      BuildGrid();
      RefreshGraph();
    }

    /// <summary>
    /// Перерисовывает граф по текущей матрице (подсветка найденного пути сбрасывается).
    /// </summary>
    private void RefreshGraph() {
      graphView.SetGraph(matrix);
    }

    private void BuildGrid() {
      int count = VertexCount;
      gridMatrix.Rows.Clear();
      gridMatrix.Columns.Clear();

      for (int to = 1; to <= count; to++) {
        DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
        column.HeaderText = to.ToString();
        column.Width = 40;
        column.SortMode = DataGridViewColumnSortMode.NotSortable;
        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        gridMatrix.Columns.Add(column);
      }

      gridMatrix.Rows.Add(count);

      for (int from = 1; from <= count; from++) {
        gridMatrix.Rows[from - 1].HeaderCell.Value = from.ToString();

        for (int to = 1; to <= count; to++) {
          ShowCell(from, to);
        }
      }

      gridMatrix.ClearSelection();
    }

    private void ShowCell(int from, int to) {
      DataGridViewCell cell = gridMatrix.Rows[from - 1].Cells[to - 1];
      int? weight = matrix[from - 1, to - 1];
      cell.Value = weight.HasValue ? weight.Value.ToString() : "";
      cell.ReadOnly = from == to;
      cell.Style.BackColor = from == to ? DiagonalColor : weight.HasValue ? ArcCellColor : Color.White;
    }

    /// <summary>
    /// Копия матрицы с другим числом вершин. Дуги между оставшимися вершинами сохраняются.
    /// </summary>
    private static int?[,] CopyMatrix(int?[,] source, int vertexCount) {
      int?[,] copy = new int?[vertexCount, vertexCount];
      int count = Math.Min(vertexCount, source.GetLength(0));

      for (int i = 0; i < count; i++) {
        for (int j = 0; j < count; j++) {
          if (i != j) {
            copy[i, j] = source[i, j];
          }
        }
      }

      return copy;
    }

    /// <summary>
    /// Случайный орграф без петель: дуга появляется с вероятностью RandomDensity,
    /// вес - случайный от RandomMinWeight до RandomMaxWeight.
    /// </summary>
    private int?[,] CreateRandom(int vertexCount) {
      int?[,] result = new int?[vertexCount, vertexCount];

      for (int i = 0; i < vertexCount; i++) {
        for (int j = 0; j < vertexCount; j++) {
          if (i != j && random.NextDouble() < RandomDensity) {
            result[i, j] = random.Next(RandomMinWeight, RandomMaxWeight + 1);
          }
        }
      }

      return result;
    }

    /// <summary>
    /// Граф, который открывается при запуске программы (контрольный пример).
    /// </summary>
    private static int?[,] CreateExample() {
      int?[,] example = new int?[DefaultVertexCount, DefaultVertexCount];
      int[,] arcs = {
        { 1, 2, 4 }, { 1, 3, 1 }, { 2, 4, 1 }, { 3, 4, 5 }, { 3, 5, 2 },
        { 4, 6, 3 }, { 5, 6, 8 }, { 5, 7, 10 }, { 6, 7, 2 }, { 7, 1, 6 }
      };

      for (int i = 0; i < arcs.GetLength(0); i++) {
        example[arcs[i, 0] - 1, arcs[i, 1] - 1] = arcs[i, 2];
      }

      return example;
    }

    #endregion

    #region Вывод результата

    private void ShowResult(string text) {
      boxResult.ForeColor = SystemColors.WindowText;
      boxResult.Text = text.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
    }

    private void ShowError(string text) {
      ShowResult(text);
      boxResult.ForeColor = Color.Firebrick;
      MessageBox.Show(this, text, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    #endregion
  }
}