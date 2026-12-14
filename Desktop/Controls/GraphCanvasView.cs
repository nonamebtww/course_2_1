using Desktop.Models;

namespace Desktop.Controls;

public sealed class GraphCanvasView : GraphicsView, IDrawable {
  private const float NodeRadius = 20;
  private const float TapSlop = 4;
  private const float MinimumLabelZoom = 0.45f;
  private const float MinZoom = 0.1f;
  private const float MaxZoom = 5f;
  private const float FitMaxZoom = 2.5f;
  private const float ZoomStep = 1.25f;
  private const float WheelStep = 1.1f;

  // Цвета создаются один раз: Color.FromArgb разбирает строку, а Draw вызывается очень часто.
  private static readonly Color PaintBackground = Color.FromArgb("#FFFFFF");
  private static readonly Color PaintInk = Color.FromArgb("#18181B");
  private static readonly Color PaintNodeFill = Color.FromArgb("#FAFAFA");
  private static readonly Color PaintNodeBorder = Color.FromArgb("#D4D4D8");
  private static readonly Color PaintEdge = Color.FromArgb("#A1A1AA");
  private static readonly Color PaintArrow = Color.FromArgb("#71717A");
  private static readonly Color PaintLabel = Color.FromArgb("#52525B");

  public static readonly BindableProperty StateProperty = BindableProperty.Create(
    nameof(State), typeof(GraphCanvasState), typeof(GraphCanvasView), propertyChanged: OnStateChanged);

  private readonly HashSet<(int From, int To)> _edgeSet = [];
  private readonly HashSet<(int From, int To)> _pathEdges = [];
  private readonly HashSet<int> _pathVertices = [];
  private readonly Dictionary<int, PointF> _positions = [];

  private int? _draggedVertex;
  private PointF _lastPointer;
  private bool _moved;
  private PointF _pan;
  private PointF _pressPoint;
  private GraphCanvasState? _state;
  private float _zoom = 1;

  public GraphCanvasView() {
    Drawable = this;
    StartInteraction += OnStartInteraction;
    DragInteraction += OnDragInteraction;
    EndInteraction += OnEndInteraction;
    CancelInteraction += OnCancelInteraction;
    SizeChanged += (_, _) => FitToView();
    HandlerChanging += OnHandlerChanging;
    HandlerChanged += OnHandlerChanged;

    var pinch = new PinchGestureRecognizer();
    pinch.PinchUpdated += OnPinchUpdated;
    GestureRecognizers.Add(pinch);
  }

  public GraphCanvasState? State {
    get => (GraphCanvasState?)GetValue(StateProperty);
    set => SetValue(StateProperty, value);
  }

  public void Draw(ICanvas canvas, RectF dirtyRect) {
    canvas.FillColor = PaintBackground;
    canvas.FillRectangle(dirtyRect);
    canvas.SaveState();
    canvas.Translate(_pan.X, _pan.Y);
    canvas.Scale(_zoom, _zoom);

    if (_state is not null) {
      var drawLabels = _zoom >= MinimumLabelZoom;
      foreach (var edge in _state.Edges) {
        DrawEdge(canvas, edge, drawLabels);
      }

      foreach (var node in _state.Nodes) {
        if (!_positions.TryGetValue(node.Vertex, out var position)) {
          continue;
        }

        var selected = _pathVertices.Contains(node.Vertex);
        canvas.FillColor = selected ? PaintInk : PaintNodeFill;
        canvas.StrokeColor = selected ? PaintInk : PaintNodeBorder;
        canvas.StrokeSize = 1.5f;
        canvas.FillCircle(position, NodeRadius);
        canvas.DrawCircle(position, NodeRadius);
        canvas.FontColor = selected ? Colors.White : PaintInk;
        canvas.FontSize = 13;
        canvas.DrawString(node.Vertex.ToString(), position.X - NodeRadius, position.Y - NodeRadius,
          NodeRadius * 2, NodeRadius * 2, HorizontalAlignment.Center, VerticalAlignment.Center);
      }
    }

    canvas.RestoreState();
  }

  public event EventHandler<int>? VertexSelected;

  public void ZoomIn() => ZoomAt(new PointF((float)(Width / 2), (float)(Height / 2)), ZoomStep);

  public void ZoomOut() => ZoomAt(new PointF((float)(Width / 2), (float)(Height / 2)), 1 / ZoomStep);

  public void FitToView() {
    if (_positions.Count == 0 || Width <= 0 || Height <= 0) {
      _pan = new PointF((float)(Width / 2), (float)(Height / 2));
      _zoom = 1;
      Invalidate();
      return;
    }

    var minX = _positions.Values.Min(p => p.X) - NodeRadius - 24;
    var maxX = _positions.Values.Max(p => p.X) + NodeRadius + 24;
    var minY = _positions.Values.Min(p => p.Y) - NodeRadius - 24;
    var maxY = _positions.Values.Max(p => p.Y) + NodeRadius + 24;
    var graphWidth = Math.Max(maxX - minX, 1);
    var graphHeight = Math.Max(maxY - minY, 1);
    _zoom = Math.Clamp((float)Math.Min((Width - 32) / graphWidth, (Height - 32) / graphHeight), MinZoom, FitMaxZoom);
    _pan = new PointF((float)(Width - graphWidth * _zoom) / 2 - minX * _zoom,
      (float)(Height - graphHeight * _zoom) / 2 - minY * _zoom);
    Invalidate();
  }

  // Масштабирование относительно точки на экране: точка под курсором остаётся на месте.
  private void ZoomAt(PointF origin, float factor) {
    var previousZoom = _zoom;
    _zoom = Math.Clamp(_zoom * factor, MinZoom, MaxZoom);
    var ratio = _zoom / previousZoom;
    _pan = new PointF(origin.X - (origin.X - _pan.X) * ratio, origin.Y - (origin.Y - _pan.Y) * ratio);
    Invalidate();
  }

  private static void OnStateChanged(BindableObject bindable, object? oldValue, object? newValue) {
    var view = (GraphCanvasView)bindable;
    var previous = view._state;
    view._state = (GraphCanvasState?)newValue;
    view.RebuildLookups();

    var incoming = view._state?.Nodes.ToDictionary(node => node.Vertex, node => node.Position) ?? [];
    var previousPositions = previous?.Nodes.ToDictionary(node => node.Vertex, node => node.Position) ?? [];
    var layoutChanged = previous is null || previousPositions.Count != incoming.Count;

    foreach (var vertex in view._positions.Keys.Where(vertex => !incoming.ContainsKey(vertex)).ToArray()) {
      view._positions.Remove(vertex);
    }
    foreach (var pair in incoming) {
      if (!view._positions.ContainsKey(pair.Key) ||
          !previousPositions.TryGetValue(pair.Key, out var previousPosition) ||
          previousPosition != pair.Value) {
        view._positions[pair.Key] = pair.Value;
        layoutChanged = true;
      }
    }

    if (layoutChanged) {
      view.FitToView();
    }
    else {
      view.Invalidate();
    }
  }

  // Множества нужны, чтобы Draw не искал обратную дугу и ребро пути перебором на каждый кадр.
  private void RebuildLookups() {
    _edgeSet.Clear();
    _pathEdges.Clear();
    _pathVertices.Clear();
    if (_state is null) {
      return;
    }

    foreach (var edge in _state.Edges) {
      _edgeSet.Add((edge.From, edge.To));
    }

    var path = _state.HighlightedPath ?? [];
    for (var index = 0; index < path.Count; index++) {
      _pathVertices.Add(path[index]);
      if (index + 1 < path.Count) {
        _pathEdges.Add((path[index], path[index + 1]));
      }
    }
  }

  private void DrawEdge(ICanvas canvas, GraphCanvasEdge edge, bool drawLabel) {
    if (!_positions.TryGetValue(edge.From, out var from) || !_positions.TryGetValue(edge.To, out var to)) {
      return;
    }

    var dx = to.X - from.X;
    var dy = to.Y - from.Y;
    var length = Math.Max(MathF.Sqrt(dx * dx + dy * dy), 1);
    var reverseExists = _edgeSet.Contains((edge.To, edge.From));
    var offset = reverseExists ? edge.From < edge.To ? -18f : 18f : 0;
    var canonicalDirection = edge.From < edge.To ? 1f : -1f;
    var normalX = -dy / length * canonicalDirection;
    var normalY = dx / length * canonicalDirection;
    var control = new PointF((from.X + to.X) / 2 + normalX * offset,
      (from.Y + to.Y) / 2 + normalY * offset);
    var tangentLength = Math.Max(MathF.Sqrt((to.X - control.X) * (to.X - control.X) +
                                            (to.Y - control.Y) * (to.Y - control.Y)), 1);
    var tip = new PointF(to.X - (to.X - control.X) / tangentLength * NodeRadius,
      to.Y - (to.Y - control.Y) / tangentLength * NodeRadius);
    var startLength = Math.Max(MathF.Sqrt((control.X - from.X) * (control.X - from.X) +
                                          (control.Y - from.Y) * (control.Y - from.Y)), 1);
    var start = new PointF(from.X + (control.X - from.X) / startLength * NodeRadius,
      from.Y + (control.Y - from.Y) / startLength * NodeRadius);
    var highlighted = _pathEdges.Contains((edge.From, edge.To));

    canvas.StrokeColor = highlighted ? PaintInk : PaintEdge;
    canvas.StrokeSize = highlighted ? 2.5f : 1.5f;
    var path = new PathF();
    path.MoveTo(start);
    path.QuadTo(control, tip);
    canvas.DrawPath(path);
    DrawArrow(canvas, tip, control, highlighted ? PaintInk : PaintArrow);

    if (!drawLabel) {
      return;
    }

    var labelX = (start.X + 2 * control.X + tip.X) / 4;
    var labelY = (start.Y + 2 * control.Y + tip.Y) / 4;
    canvas.FillColor = PaintBackground;
    canvas.FillRoundedRectangle(labelX - 14, labelY - 9, 28, 18, 5);
    canvas.FontColor = PaintLabel;
    canvas.FontSize = 11;
    canvas.DrawString(edge.Weight.ToString(), labelX - 14, labelY - 9, 28, 18,
      HorizontalAlignment.Center, VerticalAlignment.Center);
  }

  private static void DrawArrow(ICanvas canvas, PointF tip, PointF from, Color color) {
    var dx = tip.X - from.X;
    var dy = tip.Y - from.Y;
    var length = Math.Max(MathF.Sqrt(dx * dx + dy * dy), 1);
    var ux = dx / length;
    var uy = dy / length;
    var baseX = tip.X - ux * 10;
    var baseY = tip.Y - uy * 10;
    var perpX = -uy * 4;
    var perpY = ux * 4;
    canvas.StrokeColor = color;
    canvas.StrokeSize = 1.7f;
    canvas.DrawLine(tip.X, tip.Y, baseX + perpX, baseY + perpY);
    canvas.DrawLine(tip.X, tip.Y, baseX - perpX, baseY - perpY);
  }

  private void OnStartInteraction(object? sender, TouchEventArgs args) {
    if (!args.Touches.Any()) {
      return;
    }
    _lastPointer = args.Touches.First();
    _pressPoint = _lastPointer;
    _moved = false;
    _draggedVertex = FindVertex(ToWorld(_lastPointer));
  }

  private void OnDragInteraction(object? sender, TouchEventArgs args) {
    if (!args.Touches.Any()) {
      return;
    }
    var pointer = args.Touches.First();

    // Небольшое дрожание курсора при клике не считается перетаскиванием.
    if (!_moved) {
      var moveX = pointer.X - _pressPoint.X;
      var moveY = pointer.Y - _pressPoint.Y;
      if (MathF.Sqrt(moveX * moveX + moveY * moveY) <= TapSlop) {
        return;
      }
      _moved = true;
    }

    if (_draggedVertex is int vertex) {
      _positions[vertex] = ToWorld(pointer);
    }
    else {
      _pan = new PointF(_pan.X + pointer.X - _lastPointer.X, _pan.Y + pointer.Y - _lastPointer.Y);
    }
    _lastPointer = pointer;
    Invalidate();
  }

  private void OnEndInteraction(object? sender, TouchEventArgs args) {
    // Выбор вершины — это клик без перетаскивания; иначе простое касание сбрасывало подсветку пути.
    if (_draggedVertex is int vertex && !_moved) {
      VertexSelected?.Invoke(this, vertex);
    }
    _draggedVertex = null;
  }

  private void OnCancelInteraction(object? sender, EventArgs args) => _draggedVertex = null;

  private void OnPinchUpdated(object? sender, PinchGestureUpdatedEventArgs args) {
    if (args.Status != GestureStatus.Running) {
      return;
    }
    var origin = new PointF((float)(args.ScaleOrigin.X * Width), (float)(args.ScaleOrigin.Y * Height));
    ZoomAt(origin, (float)args.Scale);
  }

  private PointF ToWorld(PointF pointer) => new((pointer.X - _pan.X) / _zoom, (pointer.Y - _pan.Y) / _zoom);

  private int? FindVertex(PointF point) {
    foreach (var (vertex, position) in _positions) {
      var dx = point.X - position.X;
      var dy = point.Y - position.Y;
      if (dx * dx + dy * dy <= NodeRadius * NodeRadius) {
        return vertex;
      }
    }
    return null;
  }

  // Колесо мыши: в MAUI нет кроссплатформенного жеста, поэтому подписываемся на нативное событие.
#if WINDOWS
  private Microsoft.UI.Xaml.UIElement? _nativeView;

  private void OnHandlerChanging(object? sender, HandlerChangingEventArgs args) {
    if (_nativeView is not null) {
      _nativeView.PointerWheelChanged -= OnPointerWheelChanged;
      _nativeView = null;
    }
  }

  private void OnHandlerChanged(object? sender, EventArgs args) {
    if (Handler?.PlatformView is Microsoft.UI.Xaml.UIElement element) {
      _nativeView = element;
      element.PointerWheelChanged += OnPointerWheelChanged;
    }
  }

  private void OnPointerWheelChanged(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e) {
    var point = e.GetCurrentPoint(_nativeView);
    var position = point.Position;
    var factor = point.Properties.MouseWheelDelta > 0 ? WheelStep : 1 / WheelStep;
    ZoomAt(new PointF((float)position.X, (float)position.Y), factor);
    e.Handled = true;
  }
#else
  private void OnHandlerChanging(object? sender, HandlerChangingEventArgs args) { }
  private void OnHandlerChanged(object? sender, EventArgs args) { }
#endif
}