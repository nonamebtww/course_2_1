using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Desktop.ViewModels.Controls;

public sealed partial class MatrixCellViewModel : ReactiveObject {
  private string _text_commited;

  public MatrixCellViewModel(int from, int to, string textCommited) {
    From = from;
    To = to;
    Text = textCommited;
    _text_commited = textCommited;
  }

  public int From { get; }
  public int To { get; }

  public bool IsDiagonal {
    get => From == To;
  }

  public bool CanEdit {
    get => !IsDiagonal;
  }

  public bool IsDirty {
    get => Text != _text_commited;
  }

  public void AcceptChanges() => _text_commited = Text ?? string.Empty;

  [Reactive] public partial string Text { get; set; }
}