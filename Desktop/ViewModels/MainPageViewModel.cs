using System.Collections.ObjectModel;
using Application.Abstractions.Interfaces;
using Desktop.Extensions;
using Desktop.Models;
using Desktop.Services;
using Desktop.Services.Abstractions.Interfaces;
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
  private readonly IPathPicker _picker_path;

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
    GraphLayoutService service_layout,
    IPathPicker picker_path
  ) {
    // Services
    _graph = graph;
    _factory_alg = factory_alg;
    _service_layout = service_layout;
    _picker_path = picker_path;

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
    GraphCanvasState = WithHighlightedPath([]);
    
    return RefreshGraphAsync();
  }

  #endregion

  #region Matrix

  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  public Task CommitCell(MatrixCellViewModel cell) {
    if (cell.IsDiagonal) {
      return Task.CompletedTask;
    }

    if (string.IsNullOrEmpty(cell.Text)) {
      try {
        _graph.RemoveArc((ushort)cell.From, (ushort)cell.To);
      }
      catch (Exception ex) {
        return $"Не удалось удалить дугу.\n\n{ex.Message}".ShowError();
      }
      
      cell.Text = string.Empty;
      RebuildMatrixRows();
      
      return Task.CompletedTask;
    }

    if (!short.TryParse(cell.Text, out var weight)) {
      return "Вес дуги должен быть целым числом от −32768 до 32767.".ShowError();
    }

    _graph.SetArc((ushort)cell.From, (ushort)cell.To, weight);
    cell.Text = weight.ToString();
    
    return RefreshGraphAsync();
  }
  
  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  private Task GenerateRandomGraph() {
    try {
      _graph.GenerateRandomGraph();
    }
    catch {
      return "Не удалось создать граф.".ShowError();
    }
    
    RebuildMatrixRows();
    
    return Task.CompletedTask;
  }

  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  private void Clear() {
    _graph.Clear();
    RebuildMatrixRows();
  }

  #endregion

  #region Graph

  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  private Task FindPath() {
    PathResult = _factory_alg
                 .Create(SelectedAlgorithm.Value)
                 .FindShortestPath(
                   _graph.Matrix,
                   FromVertex,
                   ToVertex
                 );
      
    ResultText = PathResult.Status switch {
      PathStatus.Found => $"{string.Join(" → ", PathResult.Path)}   ·   вес {PathResult.Length}",
      PathStatus.NoPath => "Между выбранными вершинами нет пути.",
      PathStatus.NegativeCycle => "На пути обнаружен отрицательный цикл.",
      _ => "Не удалось найти путь."
    };
      
    GraphCanvasState = WithHighlightedPath(PathResult.Path);
      
    return PathResult.Status == PathStatus.Found
      ? $"Кратчайший путь ({SelectedAlgorithm.Name}) подсвечен на графе.".ShowInfo()
      : "Поиск завершён.".ShowInfo();
  }
  
  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  private void SwapVertices() => (FromVertex, ToVertex) = (ToVertex, FromVertex);

  #endregion

  #region File management

  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  private async Task LoadAsync() {
    // Pick file
    var file = await MainThread.InvokeOnMainThreadAsync(() =>
      FilePicker.Default.PickAsync(new PickOptions {
        PickerTitle = "Открыть граф",
        FileTypes = new(new Dictionary<DevicePlatform, IEnumerable<string>> {
          { DevicePlatform.MacCatalyst, [".txt"] },
          { DevicePlatform.macOS, [".txt"] },
          { DevicePlatform.WinUI, [".txt"] }
        })
      })
    );
      
    if (file is null) {
      return;
    }
    
    IsBusy = true;
    
    // Load
    try {
      await _graph.LoadAsync(file.FullPath);
    }
    catch (Exception) {
      await "Не удалось загрузить граф.".ShowError();
      return;
    }
    finally {
      IsBusy = false;
    }
    
    VertexCount = _graph.VertexCount;
      
    FromVertex = 1;
    ToVertex = ushort.Min(2, VertexCount);
      
    RebuildMatrixRows();
    
    await $"Открыт файл {Path.GetFileName(file.FileName)}.".ShowInfo();
  }

  [ReactiveCommand(CanExecute = nameof(CanExecute))]
  private async Task SaveAsync(CancellationToken cancellationToken) {
    // Pick file
    var temp_path = Path.Combine(
      FileSystem.AppDataDirectory,
      "graph.txt"
    );
    
    await File.CreateText(temp_path)
              .DisposeAsync();
    
    if (await _picker_path.PickTextFileAsync(temp_path) is not { } path) {
      File.Delete(temp_path);
      return;
    }
    
    File.Delete(temp_path);
    IsBusy = true;
    
    // Save
    try {
      await _graph.SaveAsync(path, cancellationToken);
    }
    catch (Exception) {
      await "Не удалось сохранить граф.".ShowError();
      return;
    }
    finally {
      IsBusy = false;
    }

    await "Граф сохранён.".ShowInfo();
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

    EdgeCount = (ushort)matrix.OfType<short?>().Count();

    try {
      GraphCanvasState = MakeCanvasState(
        matrix,
        PathResult?.Path ?? [],
        await _service_layout.CalculateAsync(matrix)
      );
    }
    catch {
      GraphCanvasState = MakeCanvasState(matrix, []);
      await "Не удалось построить граф.".ShowError();
    }
  }

  private GraphCanvasState WithHighlightedPath(IReadOnlyList<int> path) {
    var current = GraphCanvasState ?? MakeCanvasState(_graph.Matrix, []);
    
    return current with {
      HighlightedPath = path
    };
  }

  private static GraphCanvasState MakeCanvasState(
    short?[,] matrix,
    IReadOnlyList<int> path,
    IReadOnlyDictionary<int, PointF>? positions = null
  ) {
    var nodes = Enumerable.Range(1, matrix.GetLength(0))
                          .Select(vertex => new GraphCanvasNode(
                            vertex,
                            positions is not null && positions.TryGetValue(vertex, out var point)
                              ? point : new PointF(400, 300)
                          ))
                          .ToArray();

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