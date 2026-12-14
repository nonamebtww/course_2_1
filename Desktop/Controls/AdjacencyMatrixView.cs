using System.Windows.Input;
using Desktop.Models;
using Microsoft.Maui.Controls.Shapes;
using MatrixCellViewModel = Desktop.ViewModels.Controls.MatrixCellViewModel;

namespace Desktop.Controls;

/// <summary>
/// Таблица смежности: один ScrollView (оба направления) + один Grid.
/// Заголовки строк/столбцов «липнут» к краям за счёт смещения при прокрутке,
/// поэтому второго и третьего ScrollView не нужно.
/// </summary>
public sealed class AdjacencyMatrixView : ContentView {
  #region Constants

  private const double HeaderWidth = 72;
  private const double CellWidth = 64;
  private const double RowHeight = 44;
  private const double CellInset = 2;
  private const double CellRadius = 6;

  #endregion

  #region Bindable properties

  public static readonly BindableProperty RowsProperty = BindableProperty.Create(
    nameof(Rows),
    typeof(IReadOnlyList<MatrixRowViewModel>),
    typeof(AdjacencyMatrixView),
    propertyChanged: static (bindable, _, _) => ((AdjacencyMatrixView)bindable).Rebuild()
  );

  public IReadOnlyList<MatrixRowViewModel>? Rows {
    get => (IReadOnlyList<MatrixRowViewModel>?)GetValue(RowsProperty);
    set => SetValue(RowsProperty, value);
  }

  #endregion

  #region Events
  
  /// <summary>Пользователь закончил редактирование ячейки (Enter или потеря фокуса).</summary>
  public event EventHandler<MatrixCellViewModel>? CellCommitted;
  
  public static readonly BindableProperty CellCommandProperty = BindableProperty.Create(
    nameof(CellCommand),
    typeof(ICommand),
    typeof(AdjacencyMatrixView)
  );

  public ICommand? CellCommand {
    get => (ICommand?)GetValue(CellCommandProperty);
    set => SetValue(CellCommandProperty, value);
  }

  #endregion

  #region Fields

  private readonly ScrollView _scroll;
  private readonly Grid _grid;
  private readonly List<View> _columnHeaders = [];
  private readonly List<View> _rowHeaders = [];
  private View? _corner;
  private Palette _palette = LoadPalette();

  #endregion

  public AdjacencyMatrixView() {
    _grid = new Grid {
      RowSpacing = 0,
      ColumnSpacing = 0,
      HorizontalOptions = LayoutOptions.Start,
      VerticalOptions = LayoutOptions.Start
    };

    _scroll = new ScrollView {
      Orientation = ScrollOrientation.Both,
      Content = _grid
    };
    _scroll.Scrolled += (_, e) => SyncHeaders(e.ScrollX, e.ScrollY);

    Content = _scroll;
  }

  #region Build

  private void Rebuild() {
    _grid.Children.Clear();
    _grid.RowDefinitions.Clear();
    _grid.ColumnDefinitions.Clear();
    _columnHeaders.Clear();
    _rowHeaders.Clear();
    _corner = null;

    if (Rows is not { Count: > 0 } rows) {
      return;
    }

    _palette = LoadPalette();
    var size = rows.Count;

    // Первая строка и первый столбец — заголовки
    _grid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(HeaderWidth)));
    _grid.RowDefinitions.Add(new RowDefinition(new GridLength(RowHeight)));

    _corner = CornerCell();
    _grid.Add(_corner, 0, 0);

    for (var column = 0; column < size; column++) {
      _grid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(CellWidth)));

      var header = HeaderCell((column + 1).ToString(), zIndex: 1);
      _columnHeaders.Add(header);
      _grid.Add(header, column + 1, 0);
    }

    for (var rowIndex = 0; rowIndex < size; rowIndex++) {
      var row = rows[rowIndex];
      _grid.RowDefinitions.Add(new RowDefinition(new GridLength(RowHeight)));

      var header = HeaderCell(row.Vertex.ToString(), zIndex: 1);
      _rowHeaders.Add(header);
      _grid.Add(header, 0, rowIndex + 1);

      var columnIndex = 1;
      foreach (var cell in row.Cells) {
        _grid.Add(BodyCell(cell), columnIndex++, rowIndex + 1);
      }
    }

    SyncHeaders(_scroll.ScrollX, _scroll.ScrollY);
  }

  private Grid CornerCell() {
    var label = new Label {
      Text = "Из ↓  В →",
      FontSize = 11,
      TextColor = _palette.MutedForeground,
      HorizontalTextAlignment = TextAlignment.Center,
      VerticalTextAlignment = TextAlignment.Center
    };

    return new Grid {
      BackgroundColor = _palette.Background,
      ZIndex = 2,
      Children = { label }
    };
  }

  // Контейнер непрозрачный и занимает всю клетку (вместе с отступами),
  // поэтому ячейки, уезжающие под заголовок, не просвечивают между бейджами.
  private Grid HeaderCell(string text, int zIndex) {
    var badge = new Border {
      BackgroundColor = _palette.Secondary,
      StrokeThickness = 0,
      StrokeShape = new RoundRectangle { CornerRadius = CellRadius },
      Content = new Label {
        Text = text,
        FontSize = 14,
        FontAttributes = FontAttributes.Bold,
        TextColor = _palette.SecondaryForeground,
        HorizontalTextAlignment = TextAlignment.Center,
        VerticalTextAlignment = TextAlignment.Center
      }
    };

    return new Grid {
      BackgroundColor = _palette.Background,
      Padding = CellInset,
      ZIndex = zIndex,
      Children = { badge }
    };
  }

  private View BodyCell(MatrixCellViewModel cell) {
    var border = new Border {
      Margin = CellInset,
      Stroke = new SolidColorBrush(_palette.Input),
      StrokeThickness = 1,
      StrokeShape = new RoundRectangle { CornerRadius = CellRadius }
    };

    // Диагональ не редактируется
    if (cell.IsDiagonal) {
      border.BackgroundColor = _palette.Muted;
      border.Content = new Label {
        Text = "—",
        TextColor = _palette.MutedForeground,
        HorizontalTextAlignment = TextAlignment.Center,
        VerticalTextAlignment = TextAlignment.Center
      };
      return border;
    }

    var entry = new Entry {
      BindingContext = cell,
      Placeholder = "∞",
      PlaceholderColor = _palette.MutedForeground,
      TextColor = _palette.Foreground,
      FontSize = 14,
      BackgroundColor = Colors.Transparent,
      HorizontalTextAlignment = TextAlignment.Center,
      VerticalTextAlignment = TextAlignment.Center
    };
    entry.SetBinding(Entry.TextProperty, nameof(MatrixCellViewModel.Text), BindingMode.TwoWay);
    SemanticProperties.SetDescription(entry, $"Дуга из {cell.From} в {cell.To}");

    // Completed (Enter) и Unfocused приходят подряд — отсекаем повторную фиксацию
    var committed = cell.Text ?? string.Empty;

    void Commit() {
      if ((entry.Text ?? string.Empty) == committed) {
        return;
      }

      CellCommitted?.Invoke(this, cell);

      if (CellCommand is { } command && command.CanExecute(cell)) {
        command.Execute(cell);
      }

      committed = cell.Text ?? string.Empty;
    }

    entry.Completed += (_, _) => Commit();
    entry.Unfocused += (_, _) => Commit();

    border.BackgroundColor = _palette.Background;
    border.Content = entry;
    return border;
  }

  // Заголовки смещаем на величину прокрутки — они остаются на месте
  private void SyncHeaders(double scrollX, double scrollY) {
    foreach (var header in _columnHeaders) {
      header.TranslationY = scrollY;
    }

    foreach (var header in _rowHeaders) {
      header.TranslationX = scrollX;
    }

    if (_corner is not null) {
      _corner.TranslationX = scrollX;
      _corner.TranslationY = scrollY;
    }
  }

  #endregion

  #region Theme

  private readonly record struct Palette(
    Color Background,
    Color Foreground,
    Color Input,
    Color Secondary,
    Color SecondaryForeground,
    Color Muted,
    Color MutedForeground
  );

  // Цвета берём из Colors.xaml
  private static Palette LoadPalette() => new(
    Resource("Background", Colors.White),
    Resource("Foreground", Colors.Black),
    Resource("Input", Colors.LightGray),
    Resource("Secondary", Colors.WhiteSmoke),
    Resource("SecondaryForeground", Colors.Black),
    Resource("Muted", Colors.WhiteSmoke),
    Resource("MutedForeground", Colors.Gray)
  );

  private static Color Resource(string key, Color fallback) {
    if (Microsoft.Maui.Controls.Application.Current is { } app && app.Resources.TryGetValue(key, out var value) && value is Color color) {
      return color;
    }

    return fallback;
  }

  #endregion
}