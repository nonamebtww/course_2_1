using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Desktop.ViewModels.Controls;

public sealed partial class MatrixCellViewModel : ReactiveObject {

  public MatrixCellViewModel(int from, int to, string text) {
    From = from;
    To = to;
    Text = text;
  }

  public int From { get; }
  public int To { get; }
  public bool IsDiagonal {
    get => From == To;
  }
  public bool CanEdit {
    get => !IsDiagonal;
  }

  [Reactive] public partial string Text { get; set; }
}