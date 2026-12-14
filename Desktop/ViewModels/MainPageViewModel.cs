using System.Collections.ObjectModel;
using Application.Abstractions.Interfaces;
using CommunityToolkit.Maui.Storage;
using Desktop.Extensions;
using Desktop.Models;
using Desktop.Services;
using Desktop.ViewModels.Abstractions;
using Domain.Enums;
using Domain.Models;
using ReactiveUI;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Disposables;
using ReactiveUI.SourceGenerators;
using MatrixCellViewModel = Desktop.ViewModels.Controls.MatrixCellViewModel;

namespace Desktop.ViewModels;

public sealed record AlgorithmChoice(int Value, string Name);

public sealed partial class MainPageViewModel : BasePageViewModel {
  #region Constants

  private const int MinimumVertexCount = 2;
  private const int MaximumVertexCount = 20;

  #endregion

  #region Services

  private readonly IShortestPathFinderFactory<PathResult, int> _factory_alg;
  private readonly IGraphManager<PathResult> _graph;
  private readonly GraphLayoutService _service_layout;

  #endregion

  #region Properties

  public IReadOnlyList<AlgorithmChoice> Algorithms { get; } = [
    new(0, "Дейкстра"),
    new(1, "Беллман—Форд"),
    new(2, "SPFA")
  ];

  public ObservableCollection<int> VertexOptions { get; } = new();
  [Reactive] public partial IReadOnlyCollection<MatrixRowViewModel> MatrixRows { get; private set; } = [];
  
  [Reactive] public partial ushort VertexCount { get; set; } = 7;
  [Reactive] public partial ushort EdgeCount { get; set; }
  [Reactive] public partial ushort FromVertex { get; set; } = 1;
  [Reactive] public partial ushort ToVertex { get; set; } = 2;
  [Reactive] public partial bool IsBusy { get; private set; }

  // TODO
  [Reactive] public partial AlgorithmChoice SelectedAlgorithm { get; set; }
  [Reactive] public partial GraphCanvasState? GraphCanvasState { get; private set; }
  [Reactive] public partial PathResult? PathResult { get; private set; }
  [Reactive] public partial string ResultText { get; private set; } = "Выберите вершины и запустите поиск.";

  #endregion

  #region Command state

  private IObservable<bool> CanExecute { get; }

  #endregion

  #region Initialization

  public MainPageViewModel(
    IGraphManager<PathResult> graph,
    IShortestPathFinderFactory<PathResult, int> factory_alg,
    GraphLayoutService service_layout
  ) {
    // Services
    _graph = graph;
    _factory_alg = factory_alg;
    _service_layout = service_layout;

    // Properties
    SelectedAlgorithm = Algorithms[0];

    // Commands
    CanExecute = this.WhenAnyValue(
      x => x.IsBusy,
      busy => !busy
    );
  }

  protected override void OnActivated(MultipleDisposable disposables) {
    this.WhenAnyValue(x => x.VertexCount)
        .DistinctUntilChanged()
        .Throttle(TimeSpan.FromMilliseconds(150))
        .ObserveOn(RxSchedulers.MainThreadScheduler)
        .InvokeCommand(this, x => x.OnUpdateVertexCountCommand)
        .DisposeWith(disposables);
    
    this.WhenAnyValue(x => x.MatrixRows)
        .Skip(1)
        .DistinctUntilChanged()
        .ObserveOn(RxSchedulers.MainThreadScheduler)
        .InvokeCommand(this, x => x.OnUpdateMatrixRowsCommand)
        .DisposeWith(disposables);
  }

  #endregion

  #region Commands

  #region Properties

  [ReactiveCommand]
  public Task OnUpdateVertexCount(ushort count) {
    if (count < MinimumVertexCount || count > ushort.Min(MaximumVertexCount, _graph.Capacity)) {
      VertexCount = 7; // set default value
      
      return $"Введено неверное значение.\nКоличество вершин не может быть больше чем {MinimumVertexCount} или меньше чем {MaximumVertexCount}!".ShowError();
    }
    
    // Update graph service
    _graph.VertexCount = count;
    
    // Update graph settings
    FromVertex = ushort.Clamp(FromVertex, 1, count);
    ToVertex = ushort.Clamp(ToVertex, 1, count);

    while (VertexOptions.Count > VertexCount) {
      VertexOptions.RemoveAt(VertexOptions.Count - 1);
    }

    while (VertexOptions.Count < VertexCount) {
      VertexOptions.Add(VertexOptions.Count + 1);
    }
    
    //
    try {
      RebuildMatrixRows();
    }
    catch {
      "Не удалось изменить число вершин.".ShowError();
    }

    return Task.CompletedTask;
  }

  [ReactiveCommand]
  public Task OnUpdateMatrixRows(IReadOnlyCollection<MatrixRowViewModel> cells) {
    PathResult = null;
    ResultText = "Матрица изменена. Запустите поиск снова.";
    
    return RefreshGraphAsync();
  }

  #endregion

  #region Matrix

  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  public async Task CommitCell(MatrixCellViewModel cell) {
    if (cell.IsDiagonal) {
      return;
    }

    if (string.IsNullOrWhiteSpace(cell.Text)) {
      await RemoveArcAsync(cell);
      return;
    }

    if (!short.TryParse(cell.Text, out var weight)) {
      await "Вес дуги должен быть целым числом от −32768 до 32767.".ShowError();
      return;
    }

    try {
      _graph.SetArc((ushort)cell.From, (ushort)cell.To, weight);
      cell.Text = weight.ToString();
    }
    catch {
      await "Не удалось обновить дугу.".ShowError();
      return;
    }
    
    await RefreshGraphAsync();
  }

  #endregion

  #region Graph

  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  private Task GenerateRandomGraph() {
    try {
      _graph.GenerateRandomGraph();
      RebuildMatrixRows();
    }
    catch {
      return "Не удалось создать граф.".ShowError();
    }
    
    return Task.CompletedTask;
  }

  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  private void SwapVertices() => (FromVertex, ToVertex) = (ToVertex, FromVertex);

  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  private Task FindPath() {
    try {
      var finder = _factory_alg.Create(SelectedAlgorithm.Value);
      var result = finder.FindShortestPath(_graph.Matrix, FromVertex, ToVertex);
      PathResult = result;
      ResultText = result.Status switch {
        PathStatus.Found => $"{string.Join(" → ", result.Path)}   ·   вес {result.Length}",
        PathStatus.NoPath => "Между выбранными вершинами нет пути.",
        PathStatus.NegativeCycle => "На пути обнаружен отрицательный цикл.",
        _ => "Не удалось найти путь."
      };
      
      return result.Status == PathStatus.Found
        ? $"Кратчайший путь ({SelectedAlgorithm.Name}) подсвечен на графе.".ShowInfo()
        : "Поиск завершён.".ShowInfo();
      
      GraphCanvasState = WithHighlightedPath(result.Path);
    }
    catch (ArgumentException) {
      PathResult = null;
      ResultText = "Алгоритм не может обработать текущие параметры графа.";
      GraphCanvasState = WithHighlightedPath([]);
    }
    catch (Exception exception) {
      PathResult = null;
      
      return $"Ошибка поиска пути: {exception.Message}".ShowError();
    }
    
    return Task.CompletedTask;
  }

  #endregion

  #region File management

  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  private async Task LoadAsync() {
    var file = await MainThread.InvokeOnMainThreadAsync(() =>
      FilePicker.Default.PickAsync(new PickOptions {
        PickerTitle = "Открыть граф"
      })
    );
      
    if (file is null) {
      return;
    }
    
    IsBusy = true;
    
    try {
      await _graph.LoadAsync(file.FullPath);
      VertexCount = _graph.VertexCount;
      FromVertex = 1;
      ToVertex = ushort.Min(2, VertexCount);
      PathResult = null;
      RebuildMatrixRows();
      ResultText = "Граф загружен. Выберите вершины для поиска.";
      await RefreshGraphAsync();
    }
    catch (Exception) {
      await "Не удалось загрузить граф.".ShowError();
      return;
    }
    finally {
      IsBusy = false;
    }
    
    await $"Открыт файл {Path.GetFileName(file.FileName)}.".ShowInfo();
  }

  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  private async Task SaveAsync() {
    string? temp = null;

    FileSaverResult result;
    
    try {
      IsBusy = true;
      temp = Path.Combine(FileSystem.CacheDirectory, "graph.txt");
      await _graph.SaveAsync(temp);
      await using var stream = File.OpenRead(temp);
      result = await FileSaver.Default.SaveAsync("graph.txt", stream, CancellationToken.None);
    }
    catch (Exception exception) {
      await $"Не удалось сохранить граф: {exception.Message}".ShowError();
      return;
    }
    finally {
      IsBusy = false;
      
      if (temp is not null && File.Exists(temp)) {
        File.Delete(temp);
      }
    }

    if (result.IsSuccessful) {
      await $"Граф сохранён: {result.FilePath}".ShowInfo();
    }
  }

  #endregion

  #endregion

  #region Private

  private void RebuildMatrixRows() {
    var count = _graph.VertexCount;

    MatrixRows = Enumerable.Range(0, count)
                           .Select(row => new MatrixRowViewModel(
                             row + 1,
                             Enumerable.Range(0, count)
                                       .Select(col => new MatrixCellViewModel(
                                         row + 1,
                                         col + 1,
                                         _graph[(ushort)row, (ushort)col]?.ToString() ?? string.Empty
                                       ))
                                       .ToList()
                           ))
                           .ToList();
  }

  private async Task RefreshGraphAsync() {
    var matrix = _graph.Matrix;

    EdgeCount = (ushort)CountEdges(matrix);

    try {
      var positions = await _service_layout.CalculateAsync(matrix);

      GraphCanvasState = MakeCanvasState(matrix, PathResult?.Path ?? [], positions);
    }
    catch {
      await "Не удалось построить граф.".ShowError();
      GraphCanvasState = MakeCanvasState(matrix, []);
    }
  }

  private Task RemoveArcAsync(MatrixCellViewModel cell) {
    if (cell.IsDiagonal) {
      return Task.CompletedTask;
    }

    try {
      _graph.RemoveArc((ushort)cell.From, (ushort)cell.To);
      cell.Text = string.Empty;
    }
    catch {
      return "Не удалось удалить дугу.".ShowError();
    }
    
    return Task.CompletedTask;
  }

  private void ResetResult(string message) {
    PathResult = null;
    ResultText = message;
    GraphCanvasState = WithHighlightedPath([]);
  }

  private GraphCanvasState WithHighlightedPath(IReadOnlyList<int> path) {
    var current = GraphCanvasState ?? MakeCanvasState(_graph.Matrix, []);
    return new GraphCanvasState(current.Nodes, current.Edges, path);
  }

  private static int CountEdges(short?[,] matrix) {
    var count = 0;
    foreach (var cell in matrix) {
      if (cell is not null) {
        count++;
      }
    }

    return count;
  }

  private static GraphCanvasState MakeCanvasState(
    short?[,] matrix,
    IReadOnlyList<int> path,
    IReadOnlyDictionary<int, PointF>? positions = null
  ) {
    var nodes = Enumerable.Range(1, matrix.GetLength(0)).Select(vertex => new GraphCanvasNode(
      vertex,
      positions is not null && positions.TryGetValue(vertex, out var point)
        ? point
        : new PointF(400, 300)
    )).ToArray();

    var edges = new List<GraphCanvasEdge>();
    for (var from = 0; from < matrix.GetLength(0); from++) {
      for (var to = 0; to < matrix.GetLength(1); to++) {
        if (matrix[from, to] is { } weight) {
          edges.Add(new GraphCanvasEdge(from + 1, to + 1, weight));
        }
      }
    }

    return new GraphCanvasState(nodes, edges, path);
  }

  #endregion
}