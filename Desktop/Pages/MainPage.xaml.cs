using System.Windows.Input;
using Desktop.ViewModels;
using ReactiveUI;
using ReactiveUI.Maui;
using ReactiveUI.Primitives;
using MatrixCellViewModel = Desktop.ViewModels.Controls.MatrixCellViewModel;

namespace Desktop.Pages;

public partial class MainPage : ReactiveContentPage<MainPageViewModel> {
  public MainPage(MainPageViewModel view_model) {
    InitializeComponent();
    ViewModel = view_model;

    // XAML-привязки матрицы ({Binding MatrixRows}) работают через BindingContext
    BindingContext = view_model;

    // Events
    BtnFitGraph.Clicked += (_, _) => GraphView.FitToView();

    // Заголовки строк/столбцов повторяют прокрутку тела матрицы
    MatrixBody.Scrolled += (_, e) => {
      _ = MatrixColumnHeaders.ScrollToAsync(e.ScrollX, 0, false);
      _ = MatrixRowHeaders.ScrollToAsync(0, e.ScrollY, false);
    };

    // Picker -> ViewModel. null игнорируем: он приходит при пересборке списка вершин
    PickerFrom.SelectedIndexChanged += (_, _) => {
      if (PickerFrom.SelectedItem is int vertex) {
        ViewModel!.FromVertex = (ushort)vertex;
      }
    };
    PickerTo.SelectedIndexChanged += (_, _) => {
      if (PickerTo.SelectedItem is int vertex) {
        ViewModel!.ToVertex = (ushort)vertex;
      }
    };

    this.WhenActivated(dispose => {
      // Header
      this.OneWayBind(
        ViewModel,
        vm => vm.VertexCount,
        v => v.SpanVertexCount.Text,
        i => i.ToString()
      ).DisposeWith(dispose);

      this.OneWayBind(
        ViewModel,
        vm => vm.EdgeCount,
        v => v.SpanEdgeCount.Text,
        i => i.ToString()
      ).DisposeWith(dispose);
      
      this.BindCommand(
        ViewModel,
        vm => vm.GenerateRandomGraphCommand,
        v => v.BtnGenerateRandomGraph
      ).DisposeWith(dispose);
      
      this.BindCommand(
        ViewModel,
        vm => vm.ClearCommand,
        v => v.BtnClear
      ).DisposeWith(dispose);

      this.BindCommand(
        ViewModel,
        vm => vm.LoadCommand,
        v => v.BtnLoad
      ).DisposeWith(dispose);

      this.BindCommand(
        ViewModel,
        vm => vm.SaveCommand,
        v => v.BtnSave
      ).DisposeWith(dispose);

      // Body: matrix bar
      this.Bind(
        ViewModel,
        vm => vm.VertexCount,
        v => v.EntryVertexCount.Text,
        viewModelToViewConverter: x => x.ToString(),
        viewToViewModelConverter: x => {
          if (!ushort.TryParse(x, out var count)) {
            return 0;
          }

          return count;
        }
      ).DisposeWith(dispose);

      // Body: bar
      this.OneWayBind(
        ViewModel,
        vm => vm.Algorithms,
        v => v.PickerAlgorithm.ItemsSource,
        algorithms => algorithms.Select(algorithm => algorithm.Name).ToList()
      ).DisposeWith(dispose);

      this.Bind(
        ViewModel,
        vm => vm.SelectedAlgorithm,
        v => v.PickerAlgorithm.SelectedIndex,
        algorithm => ViewModel!.Algorithms.ToList().IndexOf(algorithm),
        index => index >= 0 ? ViewModel!.Algorithms[index] : ViewModel!.SelectedAlgorithm
      ).DisposeWith(dispose);

      this.OneWayBind(
        ViewModel,
        vm => vm.VertexOptions,
        v => v.PickerFrom.ItemsSource
      ).DisposeWith(dispose);

      this.OneWayBind(
        ViewModel,
        vm => vm.VertexOptions,
        v => v.PickerTo.ItemsSource
      ).DisposeWith(dispose);

      this.OneWayBind(
        ViewModel,
        vm => vm.FromVertex,
        v => v.PickerFrom.SelectedItem,
        vertex => (int)vertex
      ).DisposeWith(dispose);

      this.OneWayBind(
        ViewModel,
        vm => vm.ToVertex,
        v => v.PickerTo.SelectedItem,
        vertex => (int)vertex
      ).DisposeWith(dispose);

      this.BindCommand(
        ViewModel,
        vm => vm.SwapVerticesCommand,
        v => v.BtnSwap
      ).DisposeWith(dispose);

      this.BindCommand(
        ViewModel,
        vm => vm.FindPathCommand,
        v => v.BtnFindPath
      ).DisposeWith(dispose);

      // Body: graph
      this.OneWayBind(
        ViewModel,
        vm => vm.GraphCanvasState,
        v => v.GraphView.State
      ).DisposeWith(dispose);

      this.OneWayBind(
        ViewModel,
        vm => vm.ResultText,
        v => v.LabelResult.Text
      ).DisposeWith(dispose);
    });
  }

  private void OnMatrixCellCommit(object? sender, EventArgs e) {
    if (sender is not Entry { BindingContext: MatrixCellViewModel { IsDirty: true } cell }) {
      return;
    }

    cell.AcceptChanges();

    ICommand command = ViewModel!.CommitCellCommand;

    if (command.CanExecute(cell)) {
      command.Execute(cell);
    }
  }
}
