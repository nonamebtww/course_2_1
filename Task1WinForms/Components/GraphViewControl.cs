using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Task1WinForms.Components {
/// <summary>
/// Интерактивное отображение взвешенного орграфа: автоматическая раскладка, перемещение, масштабирование.
/// matrix[i, j] == null - дуги i + 1 -> j + 1 нет, иначе это её вес. Вершины нумеруются с 1.
/// </summary>
public class GraphViewControl : Control {
  private const float NodeRadius = 18f;
  private const float IdealLength = 160f;

  private readonly Random _rnd = new Random();

  private readonly Timer _timer = new Timer {
    Interval = 16
  };

  private int?[,] _matrix = new int?[0, 0];
  private int _n;
  private List<int[]> _edges = new List<int[]>();// неориентированные пары для раскладки
  private PointF[] _pos = new PointF[0];
  private float[] _fx = new float[0];
  private float[] _fy = new float[0];
  private float _temp;

  private float _zoom = 1f;
  private PointF _offset = PointF.Empty;

  private int _dragNode = -1;
  private bool _panning;
  private Point _lastMouse;

  private HashSet<int> _pathNodes = new HashSet<int>();
  private HashSet<long> _pathEdges = new HashSet<long>();

  public GraphViewControl() {
    SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
      ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
      ControlStyles.Selectable, true);
    BackColor = Color.White;
    _timer.Tick += (s, e) => OnLayoutTick();
  }

  /// <summary>Загружает граф и строит раскладку с минимальным числом пересечений.</summary>
  public void SetGraph(int?[,] matrix) {
    _matrix = matrix ?? new int?[0, 0];
    _n = _matrix.GetLength(0);
    _pathNodes.Clear();
    _pathEdges.Clear();

    _edges = new List<int[]>();
    for (int i = 0; i < _n; i++) {
      for (int j = i + 1; j < _n; j++) {
        if (_matrix[i, j].HasValue || _matrix[j, i].HasValue) {
          _edges.Add(new[] {
            i, j
          });
        }
      }
    }

    _fx = new float[_n];
    _fy = new float[_n];
    _pos = BuildBestLayout();
    _temp = IdealLength * 0.05f;
    FitToView();
    _timer.Start();
  }

  /// <summary>Подсвечивает путь (номера вершин с 1). Пустой массив снимает подсветку.</summary>
  public void SetHighlightedPath(int[] path) {
    _pathNodes.Clear();
    _pathEdges.Clear();

    if (path != null) {
      for (int i = 0; i < path.Length; i++) {
        _pathNodes.Add(path[i] - 1);
        if (i > 0) {
          _pathEdges.Add((long)(path[i - 1] - 1) * 100000 + (path[i] - 1));
        }
      }
    }

    Invalidate();
  }

  /// <summary>Вписывает граф в окно.</summary>
  public void FitToView() {
    if (_n == 0 || Width < 10 || Height < 10) {
      Invalidate();
      return;
    }

    float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
    foreach (PointF p in _pos) {
      minX = Math.Min(minX, p.X);
      maxX = Math.Max(maxX, p.X);
      minY = Math.Min(minY, p.Y);
      maxY = Math.Max(maxY, p.Y);
    }

    float margin = 50f;
    float w = Math.Max(maxX - minX, 1f);
    float h = Math.Max(maxY - minY, 1f);
    _zoom = Math.Min(2f, Math.Min((Width - 2 * margin) / w, (Height - 2 * margin) / h));
    _zoom = Math.Max(_zoom, 0.1f);
    _offset = new PointF(
      Width / 2f - (minX + maxX) / 2f * _zoom,
      Height / 2f - (minY + maxY) / 2f * _zoom);
    Invalidate();
  }

  // ---------- Раскладка ----------

  private PointF[] BuildBestLayout() {
    int restarts = _n <= 40 ? 12 : 3;
    int iterations = _n <= 100 ? 300 : 120;
    PointF[] best = null;
    int bestCrossings = int.MaxValue;
    float radius = IdealLength * (float)Math.Sqrt(Math.Max(_n, 1)) / 2f;

    for (int r = 0; r < restarts; r++) {
      var p = new PointF[_n];
      for (int i = 0; i < _n; i++) {
        p[i] = new PointF((float)(_rnd.NextDouble() * 2 - 1) * radius, (float)(_rnd.NextDouble() * 2 - 1) * radius);
      }

      for (int it = 0; it < iterations; it++) {
        float t = IdealLength * 0.5f * (1f - (float)it / iterations) + 0.5f;
        Step(p, t, -1);
      }

      int crossings = CountCrossings(p);
      if (crossings < bestCrossings) {
        bestCrossings = crossings;
        best = p;
        if (crossings == 0) {
          break;
        }
      }
    }

    return best ?? new PointF[0];
  }

  private float Step(PointF[] p, float temp, int pinned) {
    for (int i = 0; i < _n; i++) {
      _fx[i] = 0;
      _fy[i] = 0;
    }

    for (int i = 0; i < _n; i++) {
      for (int j = i + 1; j < _n; j++) {
        float dx = p[i].X - p[j].X, dy = p[i].Y - p[j].Y;
        float d = (float)Math.Sqrt(dx * dx + dy * dy);
        if (d < 0.01f) {
          dx = (float)_rnd.NextDouble() - 0.5f;
          dy = (float)_rnd.NextDouble() - 0.5f;
          d = 0.5f;
        }

        float f = IdealLength * IdealLength / d;
        _fx[i] += dx / d * f;
        _fy[i] += dy / d * f;
        _fx[j] -= dx / d * f;
        _fy[j] -= dy / d * f;
      }
    }

    foreach (int[] e in _edges) {
      int i = e[0], j = e[1];
      float dx = p[i].X - p[j].X, dy = p[i].Y - p[j].Y;
      float d = Math.Max((float)Math.Sqrt(dx * dx + dy * dy), 0.01f);
      float f = 0.25f * d * d / IdealLength;
      _fx[i] -= dx / d * f;
      _fy[i] -= dy / d * f;
      _fx[j] += dx / d * f;
      _fy[j] += dy / d * f;
    }

    float moved = 0;
    for (int i = 0; i < _n; i++) {
      _fx[i] -= p[i].X * 0.05f; // слабая гравитация к центру, чтобы компоненты не разлетались
      _fy[i] -= p[i].Y * 0.05f;

      if (i == pinned) {
        continue;
      }

      float len = (float)Math.Sqrt(_fx[i] * _fx[i] + _fy[i] * _fy[i]);
      if (len < 0.0001f) {
        continue;
      }

      float step = Math.Min(len, temp);
      p[i] = new PointF(p[i].X + _fx[i] / len * step, p[i].Y + _fy[i] / len * step);
      moved += step;
    }

    return moved;
  }

  private int CountCrossings(PointF[] p) {
    int count = 0;
    for (int a = 0; a < _edges.Count; a++) {
      for (int b = a + 1; b < _edges.Count; b++) {
        int[] e1 = _edges[a], e2 = _edges[b];
        if (e1[0] == e2[0] || e1[0] == e2[1] || e1[1] == e2[0] || e1[1] == e2[1]) {
          continue;
        }

        if (SegmentsIntersect(p[e1[0]], p[e1[1]], p[e2[0]], p[e2[1]])) {
          count++;
        }
      }
    }

    return count;
  }

  private static bool SegmentsIntersect(PointF a, PointF b, PointF c, PointF d) {
    float d1 = Cross(c, d, a), d2 = Cross(c, d, b), d3 = Cross(a, b, c), d4 = Cross(a, b, d);
    return ((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0));
  }

  private static float Cross(PointF a, PointF b, PointF c) {
    return (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
  }

  private void OnLayoutTick() {
    if (_n == 0) {
      _timer.Stop();
      return;
    }

    float moved = Step(_pos, _temp, _dragNode);
    _temp = Math.Max(_temp * 0.97f, 0.2f);

    if (_dragNode < 0 && moved < 0.05f * _n) {
      _timer.Stop();
    }

    Invalidate();
  }

  private void Reheat(float amount) {
    _temp = Math.Max(_temp, IdealLength * amount);
    if (!_timer.Enabled) {
      _timer.Start();
    }
  }

  // ---------- Преобразования ----------

  private PointF ToScreen(PointF p) {
    return new PointF(p.X * _zoom + _offset.X, p.Y * _zoom + _offset.Y);
  }

  private PointF ToWorld(Point p) {
    return new PointF((p.X - _offset.X) / _zoom, (p.Y - _offset.Y) / _zoom);
  }

  private int HitNode(Point mouse) {
    PointF w = ToWorld(mouse);
    for (int i = _n - 1; i >= 0; i--) {
      float dx = w.X - _pos[i].X, dy = w.Y - _pos[i].Y;
      if (dx * dx + dy * dy <= NodeRadius * NodeRadius) {
        return i;
      }
    }

    return -1;
  }

  // ---------- Мышь ----------

  protected override void OnMouseEnter(EventArgs e) {
    base.OnMouseEnter(e);
    Focus();
  }

  protected override void OnMouseDown(MouseEventArgs e) {
    base.OnMouseDown(e);
    if (e.Button != MouseButtons.Left) {
      return;
    }

    _lastMouse = e.Location;
    _dragNode = HitNode(e.Location);
    _panning = _dragNode < 0;
    if (_dragNode >= 0) {
      Reheat(0.2f);
    }
  }

  protected override void OnMouseMove(MouseEventArgs e) {
    base.OnMouseMove(e);

    if (_dragNode >= 0) {
      _pos[_dragNode] = ToWorld(e.Location);
      Reheat(0.2f);
    }
    else if (_panning) {
      _offset = new PointF(_offset.X + e.X - _lastMouse.X, _offset.Y + e.Y - _lastMouse.Y);
      _lastMouse = e.Location;
      Invalidate();
    }

    Cursor = _dragNode >= 0 || HitNode(e.Location) >= 0 ? Cursors.Hand : (_panning ? Cursors.SizeAll : Cursors.Default);
  }

  protected override void OnMouseUp(MouseEventArgs e) {
    base.OnMouseUp(e);
    _dragNode = -1;
    _panning = false;
  }

  protected override void OnMouseDoubleClick(MouseEventArgs e) {
    base.OnMouseDoubleClick(e);
    FitToView();
  }

  protected override void OnMouseWheel(MouseEventArgs e) {
    base.OnMouseWheel(e);
    float factor = e.Delta > 0 ? 1.15f : 1f / 1.15f;
    float newZoom = Math.Max(0.1f, Math.Min(5f, _zoom * factor));
    PointF world = ToWorld(e.Location);
    _zoom = newZoom;
    _offset = new PointF(e.X - world.X * _zoom, e.Y - world.Y * _zoom);
    Invalidate();
  }

  // ---------- Отрисовка ----------

  protected override void OnPaint(PaintEventArgs e) {
    base.OnPaint(e);
    Graphics g = e.Graphics;
    g.Clear(BackColor);
    g.SmoothingMode = SmoothingMode.AntiAlias;
    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

    float r = NodeRadius * _zoom;
    float fontSize = Math.Max(6f, 9f * _zoom);

    using (var font = new Font(Font.FontFamily, fontSize))
    using (var bold = new Font(Font.FontFamily, fontSize, FontStyle.Bold))
    using (var format = new StringFormat {
             Alignment = StringAlignment.Center,
             LineAlignment = StringAlignment.Center
           }) {
      for (int i = 0; i < _n; i++) {
        for (int j = 0; j < _n; j++) {
          if (_matrix[i, j].HasValue) {
            DrawEdge(g, i, j, r, font, format);
          }
        }
      }

      for (int i = 0; i < _n; i++) {
        PointF c = ToScreen(_pos[i]);
        bool onPath = _pathNodes.Contains(i);
        var rect = new RectangleF(c.X - r, c.Y - r, 2 * r, 2 * r);
        g.FillEllipse(onPath ? Brushes.MistyRose : Brushes.AliceBlue, rect);
        using (var pen = new Pen(onPath ? Color.Crimson : Color.SteelBlue, 2f)) {
          g.DrawEllipse(pen, rect);
        }

        g.DrawString((i + 1).ToString(), bold, Brushes.Black, c, format);
      }
    }
  }

  private void DrawEdge(Graphics g, int i, int j, float r, Font font, StringFormat format) {
    bool onPath = _pathEdges.Contains((long)i * 100000 + j);
    Color color = onPath ? Color.Crimson : Color.DimGray;
    float width = onPath ? 3f : 1.5f;
    string label = _matrix[i, j].Value.ToString();

    using (var pen = new Pen(color, width))
    using (var brush = new SolidBrush(color)) {
      PointF a = ToScreen(_pos[i]);

      if (i == j) {
        float lr = r * 0.8f;
        var loop = new RectangleF(a.X - lr, a.Y - r - 2 * lr + 3, 2 * lr, 2 * lr);
        g.DrawEllipse(pen, loop);
        DrawLabel(g, label, font, format, new PointF(a.X, loop.Top - 8 * _zoom));
        return;
      }

      PointF b = ToScreen(_pos[j]);
      float dx = b.X - a.X, dy = b.Y - a.Y;
      float len = Math.Max((float)Math.Sqrt(dx * dx + dy * dy), 0.01f);
      float bend = _matrix[j, i].HasValue ? 0.2f * len : 0f;// взаимные дуги изгибаем в разные стороны
      var ctrl = new PointF((a.X + b.X) / 2f - dy / len * bend, (a.Y + b.Y) / 2f + dx / len * bend);

      PointF s = Towards(a, ctrl, r);
      PointF t = Towards(b, ctrl, r);

      var c1 = new PointF(s.X + 2f / 3f * (ctrl.X - s.X), s.Y + 2f / 3f * (ctrl.Y - s.Y));
      var c2 = new PointF(t.X + 2f / 3f * (ctrl.X - t.X), t.Y + 2f / 3f * (ctrl.Y - t.Y));
      g.DrawBezier(pen, s, c1, c2, t);

      // стрелка в конце дуги
      float ax = t.X - ctrl.X, ay = t.Y - ctrl.Y;
      float al = Math.Max((float)Math.Sqrt(ax * ax + ay * ay), 0.01f);
      ax /= al;
      ay /= al;
      float size = Math.Max(8f, 11f * _zoom);
      var tip = t;
      var left = new PointF(t.X - ax * size + ay * size * 0.4f, t.Y - ay * size - ax * size * 0.4f);
      var right = new PointF(t.X - ax * size - ay * size * 0.4f, t.Y - ay * size + ax * size * 0.4f);
      g.FillPolygon(brush, new[] {
        tip, left, right
      });

      var mid = new PointF(0.25f * s.X + 0.5f * ctrl.X + 0.25f * t.X, 0.25f * s.Y + 0.5f * ctrl.Y + 0.25f * t.Y);
      DrawLabel(g, label, font, format, mid);
    }
  }

  private static PointF Towards(PointF from, PointF to, float distance) {
    float dx = to.X - from.X, dy = to.Y - from.Y;
    float len = Math.Max((float)Math.Sqrt(dx * dx + dy * dy), 0.01f);
    return new PointF(from.X + dx / len * distance, from.Y + dy / len * distance);
  }

  private static void DrawLabel(Graphics g, string text, Font font, StringFormat format, PointF center) {
    SizeF size = g.MeasureString(text, font);
    var box = new RectangleF(center.X - size.Width / 2f, center.Y - size.Height / 2f, size.Width, size.Height);
    g.FillRectangle(Brushes.White, box);
    g.DrawString(text, font, Brushes.Black, center, format);
  }

  protected override void Dispose(bool disposing) {
    if (disposing) {
      _timer.Dispose();
    }

    base.Dispose(disposing);
  }
}
}