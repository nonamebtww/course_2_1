namespace Desktop.Models;

public sealed record GraphCanvasNode(int Vertex, PointF Position);

public sealed record GraphCanvasEdge(int From, int To, short Weight);

public sealed record GraphCanvasState(
  IReadOnlyList<GraphCanvasNode> Nodes,
  IReadOnlyList<GraphCanvasEdge> Edges,
  IReadOnlyList<int> HighlightedPath
);

public sealed class MatrixRowViewModel(int vertex, IEnumerable<ViewModels.Controls.MatrixCellViewModel> cells) {
  public int Vertex { get; } = vertex;
  public IReadOnlyList<ViewModels.Controls.MatrixCellViewModel> Cells { get; } = cells.ToArray();
}