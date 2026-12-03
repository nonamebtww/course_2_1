using Application;
using Application.Abstractions.Interfaces;
using Domain.Models;
using Moq;

namespace Tests;

[TestFixture]
public class GraphManagerTests {

  [SetUp]
  public void SetUp() {
    _finder = new Mock<IShortestPathFinder<PathResult>>();
    _storage = new Mock<IStorage>();
  }

  private const string FileName = "graph.json";
  private const ushort DefaultCapacity = 20;
  private const short MaxAbsWeight = short.MaxValue; // значение по умолчанию max_abs_wight

  private Mock<IShortestPathFinder<PathResult>> _finder = null!;
  private Mock<IStorage> _storage = null!;

  // ---------- helpers ----------

  private GraphManager CreateSut(ushort capacity = DefaultCapacity) =>
    new(_finder.Object, _storage.Object, capacity);

  private GraphManager CreateSut(ushort capacity, ushort vertexCount) {
    var sut = CreateSut(capacity);
    sut.VertexCount = vertexCount;
    return sut;
  }

  // В деревьях выражений (Moq) нельзя опускать необязательные аргументы,
  // поэтому max_abs_wight, который GraphManager не передаёт (берётся значение
  // по умолчанию), указываем явно.
  private void SetupLoad(string filename, short?[,] data, ushort capacity = DefaultCapacity) {
    _storage
      .Setup(s => s.LoadAsync(filename, 2, capacity, MaxAbsWeight, It.IsAny<CancellationToken>()))
      .ReturnsAsync(data);
  }

  private async Task<GraphManager> CreateLoadedAsync(
    short?[,] data,
    ushort capacity = DefaultCapacity
  ) {
    var sut = CreateSut(capacity);
    SetupLoad(FileName, data, capacity);
    await sut.LoadAsync(FileName);
    return sut;
  }

  /// <summary>Квадратная матрица n×n с уникальными ненулевыми значениями.</summary>
  private static short?[,] CreateMatrix(int n) {
    var m = new short?[n, n];
    for (var i = 0; i < n; i++) {
      for (var j = 0; j < n; j++) {
        m[i, j] = (short)(i * 10 + j + 1);
      }
    }
    return m;
  }

  private static bool SameMatrix(short?[,] a, short?[,] b) {
    if (a.GetLength(0) != b.GetLength(0) || a.GetLength(1) != b.GetLength(1)) {
      return false;
    }

    for (var i = 0; i < a.GetLength(0); i++) {
      for (var j = 0; j < a.GetLength(1); j++) {
        if (a[i, j] != b[i, j]) {
          return false;
        }
      }
    }

    return true;
  }

  private static PathResult CreatePathResult() => new(default, 5, [0, 1, 3]);

  // ---------- Capacity / значения по умолчанию ----------

  [Test]
  public void Capacity_ByDefault_Is20() {
    var sut = new GraphManager(_finder.Object, _storage.Object);

    Assert.That(sut.Capacity, Is.EqualTo(20));
  }

  [TestCase((ushort)5)]
  [TestCase((ushort)10)]
  [TestCase((ushort)50)]
  public void Capacity_ReturnsConstructorValue(ushort capacity) {
    var sut = CreateSut(capacity);

    Assert.That(sut.Capacity, Is.EqualTo(capacity));
  }

  [TestCase((ushort)1)]
  [TestCase((ushort)5)]
  [TestCase((ushort)20)]
  public void VertexCount_ByDefault_EqualsCapacity(ushort capacity) {
    var sut = CreateSut(capacity);

    Assert.That(sut.VertexCount, Is.EqualTo(capacity));
  }

  [TestCase((ushort)3)]
  [TestCase((ushort)20)]
  public void Matrix_ByDefault_IsEmptySquareMatrixOfCapacitySize(ushort capacity) {
    var sut = CreateSut(capacity);

    var matrix = sut.Matrix;

    Assert.Multiple(() => {
      Assert.That(matrix.GetLength(0), Is.EqualTo(capacity));
      Assert.That(matrix.GetLength(1), Is.EqualTo(capacity));
      Assert.That(matrix.Cast<short?>(), Has.All.Null);
    });
  }

  // ---------- VertexCount ----------

  [TestCase((ushort)0)]
  [TestCase((ushort)1)]
  [TestCase((ushort)19)]
  [TestCase(DefaultCapacity)]
  public void VertexCount_SetWithinCapacity_UpdatesValue(ushort value) {
    var sut = CreateSut();

    sut.VertexCount = value;

    Assert.That(sut.VertexCount, Is.EqualTo(value));
  }

  [Test]
  public void VertexCount_SetAboveCapacity_ThrowsAndKeepsOldValue() {
    var sut = CreateSut();
    sut.VertexCount = 5;

    Assert.That(
      () => sut.VertexCount = DefaultCapacity + 1,
      Throws.TypeOf<ArgumentOutOfRangeException>()
    );
    Assert.That(sut.VertexCount, Is.EqualTo(5));
  }

  [TestCase((ushort)0)]
  [TestCase((ushort)3)]
  [TestCase((ushort)20)]
  public void Matrix_SizeFollowsVertexCount(ushort vertexCount) {
    var sut = CreateSut();
    sut.VertexCount = vertexCount;

    var matrix = sut.Matrix;

    Assert.Multiple(() => {
      Assert.That(matrix.GetLength(0), Is.EqualTo(vertexCount));
      Assert.That(matrix.GetLength(1), Is.EqualTo(vertexCount));
    });
  }

  // ---------- Matrix (геттер) ----------

  [Test]
  public async Task Matrix_ReturnsDefensiveCopy() {
    var sut = await CreateLoadedAsync(CreateMatrix(3));

    var first = sut.Matrix;
    first[0, 0] = short.MaxValue;

    Assert.That(sut.Matrix[0, 0], Is.EqualTo(1));
  }

  [Test]
  public async Task Matrix_AfterLoad_ReturnsLoadedMatrix() {
    var sut = await CreateLoadedAsync(CreateMatrix(4));

    Assert.That(sut.Matrix, Is.EqualTo(CreateMatrix(4)));
  }

  [Test]
  public async Task Matrix_CapacityGreaterThanVertexCount_ReturnsCorrectRows() {
    // Проверка шага по внутреннему массиву: строки берутся с шагом Capacity.
    var sut = await CreateLoadedAsync(CreateMatrix(3), 10);

    Assert.That(sut.Matrix, Is.EqualTo(CreateMatrix(3)));
  }

  [Test]
  public async Task Matrix_AfterDecreasingVertexCount_ReturnsTopLeftSubmatrix() {
    var sut = await CreateLoadedAsync(CreateMatrix(5), 10);

    sut.VertexCount = 3;

    Assert.That(sut.Matrix, Is.EqualTo(CreateMatrix(3)));
  }

  // ---------- SetArc (вершины нумеруются с 1, в Matrix вершина k лежит в индексе k - 1) ----------

  [Test]
  public void SetArc_ValidVertices_StoresWeightAtZeroBasedIndex() {
    var sut = CreateSut();

    sut.SetArc(2, 3, 5);

    Assert.That(sut.Matrix[1, 2], Is.EqualTo(5));
  }

  [Test]
  public void SetArc_FirstVertex_Works() {
    var sut = CreateSut();

    sut.SetArc(1, 2, 5);

    Assert.That(sut.Matrix[0, 1], Is.EqualTo(5));
  }

  [TestCase((ushort)7, (ushort)1)] // from == VertexCount
  [TestCase((ushort)1, (ushort)7)] // target == VertexCount
  public void SetArc_LastVertex_Works(ushort from, ushort target) {
    var sut = CreateSut(20, 7);

    sut.SetArc(from, target, 3);

    Assert.That(sut.Matrix[from - 1, target - 1], Is.EqualTo(3));
  }

  [Test]
  public void SetArc_DoesNotCreateReverseArc() {
    var sut = CreateSut();

    sut.SetArc(2, 3, 5);

    Assert.That(sut.Matrix[2, 1], Is.Null);
  }

  [Test]
  public void SetArc_OverwritesPreviousWeight() {
    var sut = CreateSut();
    sut.SetArc(2, 3, 5);

    sut.SetArc(2, 3, 9);

    Assert.That(sut.Matrix[1, 2], Is.EqualTo(9));
  }

  [Test]
  public void SetArc_ChangesOnlyTheTargetCell() {
    var sut = CreateSut();

    sut.SetArc(2, 3, 5);

    var nonNull = sut.Matrix.Cast<short?>().Count(x => x.HasValue);
    Assert.That(nonNull, Is.EqualTo(1));
  }

  [Test]
  public async Task SetArc_AfterLoad_ModifiesOnlyThatCell() {
    var sut = await CreateLoadedAsync(CreateMatrix(4));
    var expected = CreateMatrix(4);
    expected[1, 2] = 99;

    sut.SetArc(2, 3, 99);

    Assert.That(sut.Matrix, Is.EqualTo(expected));
  }

  [TestCase((ushort)0, (ushort)1)] // вершины нумеруются с 1
  [TestCase((ushort)1, (ushort)0)]
  [TestCase((ushort)8, (ushort)1)] // > VertexCount
  [TestCase((ushort)1, (ushort)8)]
  [TestCase((ushort)20, (ushort)1)] // == Capacity
  [TestCase(ushort.MaxValue, (ushort)1)]
  [TestCase((ushort)1, ushort.MaxValue)]
  public void SetArc_VertexOutOfRange_ThrowsArgumentOutOfRange(ushort from, ushort target) {
    var sut = CreateSut(20, 7);

    Assert.That(
      () => sut.SetArc(from, target, 1),
      Throws.TypeOf<ArgumentOutOfRangeException>()
    );
  }

  [Test]
  public void SetArc_SameVertex_ThrowsArgumentException() {
    var sut = CreateSut();

    Assert.That(() => sut.SetArc(3, 3, 1), Throws.TypeOf<ArgumentException>());
  }

  [Test]
  public void SetArc_InvalidArguments_DoNotModifyMatrix() {
    var sut = CreateSut(20, 7);

    Assert.That(() => sut.SetArc(0, 1, 1), Throws.TypeOf<ArgumentOutOfRangeException>());
    Assert.That(() => sut.SetArc(1, 8, 1), Throws.TypeOf<ArgumentOutOfRangeException>());
    Assert.That(() => sut.SetArc(3, 3, 1), Throws.TypeOf<ArgumentException>());

    Assert.That(sut.Matrix.Cast<short?>(), Has.All.Null);
  }

  // ---------- SetEdge (вершины нумеруются с 1) ----------

  [Test]
  public void SetEdge_ValidVertices_StoresWeightInBothDirections() {
    var sut = CreateSut();

    sut.SetEdge(2, 3, 5);

    var matrix = sut.Matrix;
    Assert.Multiple(() => {
      Assert.That(matrix[1, 2], Is.EqualTo(5));
      Assert.That(matrix[2, 1], Is.EqualTo(5));
    });
  }

  [Test]
  public void SetEdge_FirstVertex_Works() {
    var sut = CreateSut();

    sut.SetEdge(1, 2, 5);

    var matrix = sut.Matrix;
    Assert.Multiple(() => {
      Assert.That(matrix[0, 1], Is.EqualTo(5));
      Assert.That(matrix[1, 0], Is.EqualTo(5));
    });
  }

  [TestCase((ushort)7, (ushort)1)]
  [TestCase((ushort)1, (ushort)7)]
  public void SetEdge_LastVertex_Works(ushort from, ushort target) {
    var sut = CreateSut(20, 7);

    sut.SetEdge(from, target, 4);

    var matrix = sut.Matrix;
    Assert.Multiple(() => {
      Assert.That(matrix[from - 1, target - 1], Is.EqualTo(4));
      Assert.That(matrix[target - 1, from - 1], Is.EqualTo(4));
    });
  }

  [Test]
  public void SetEdge_ChangesOnlyTwoCells() {
    var sut = CreateSut();

    sut.SetEdge(2, 3, 5);

    var nonNull = sut.Matrix.Cast<short?>().Count(x => x.HasValue);
    Assert.That(nonNull, Is.EqualTo(2));
  }

  [TestCase((ushort)0, (ushort)1)]
  [TestCase((ushort)1, (ushort)0)]
  [TestCase((ushort)8, (ushort)1)]
  [TestCase((ushort)1, (ushort)8)]
  [TestCase((ushort)20, (ushort)1)]
  [TestCase(ushort.MaxValue, (ushort)1)]
  public void SetEdge_VertexOutOfRange_ThrowsArgumentOutOfRange(ushort from, ushort target) {
    var sut = CreateSut(20, 7);

    Assert.That(
      () => sut.SetEdge(from, target, 1),
      Throws.TypeOf<ArgumentOutOfRangeException>()
    );
  }

  [Test]
  public void SetEdge_SameVertex_ThrowsArgumentException() {
    var sut = CreateSut();

    Assert.That(() => sut.SetEdge(3, 3, 1), Throws.TypeOf<ArgumentException>());
  }

  [Test]
  public void SetEdge_InvalidArguments_DoNotModifyMatrix() {
    var sut = CreateSut(20, 7);

    Assert.That(() => sut.SetEdge(0, 1, 1), Throws.TypeOf<ArgumentOutOfRangeException>());
    Assert.That(() => sut.SetEdge(1, 8, 1), Throws.TypeOf<ArgumentOutOfRangeException>());
    Assert.That(() => sut.SetEdge(3, 3, 1), Throws.TypeOf<ArgumentException>());

    Assert.That(sut.Matrix.Cast<short?>(), Has.All.Null);
  }

  // ---------- FindPath ----------

  [Test]
  public async Task FindPath_PassesMatrixAndVerticesToFinder_AndReturnsItsResult() {
    var data = CreateMatrix(4);
    var sut = await CreateLoadedAsync(data);
    var expected = CreatePathResult();
    _finder
      .Setup(f => f.FindShortestPath(It.Is<short?[,]>(g => SameMatrix(g, data)), 1, 3))
      .Returns(expected);

    var actual = sut.FindPath(1, 3);

    Assert.That(actual, Is.SameAs(expected));
    _finder.Verify(
      f => f.FindShortestPath(It.IsAny<short?[,]>(), It.IsAny<ushort>(), It.IsAny<ushort>()),
      Times.Once
    );
  }

  [Test]
  public void FindPath_FinderThrows_ExceptionPropagates() {
    var sut = CreateSut();
    _finder
      .Setup(f => f.FindShortestPath(It.IsAny<short?[,]>(), It.IsAny<ushort>(), It.IsAny<ushort>()))
      .Throws<InvalidOperationException>();

    Assert.That(() => sut.FindPath(0, 1), Throws.TypeOf<InvalidOperationException>());
  }

  // ---------- SaveAsync ----------

  [Test]
  public async Task SaveAsync_PassesFilenameMatrixAndTokenToStorage() {
    var data = CreateMatrix(3);
    var sut = await CreateLoadedAsync(data);
    using var cts = new CancellationTokenSource();
    var token = cts.Token;
    _storage
      .Setup(s => s.SaveAsync(FileName, It.Is<short?[,]>(g => SameMatrix(g, data)), token))
      .Returns(Task.CompletedTask);

    await sut.SaveAsync(FileName, token);

    _storage.Verify(
      s => s.SaveAsync(FileName, It.Is<short?[,]>(g => SameMatrix(g, data)), token),
      Times.Once
    );
  }

  [Test]
  public void SaveAsync_StorageFails_ExceptionPropagates() {
    var sut = CreateSut();
    _storage
      .Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<short?[,]>(), It.IsAny<CancellationToken>()))
      .Returns(Task.FromException(new IOException()));

    Assert.ThrowsAsync<IOException>(() => sut.SaveAsync(FileName));
  }

  // ---------- LoadAsync ----------

  [Test]
  public async Task LoadAsync_ValidMatrix_UpdatesMatrixAndVertexCount() {
    var sut = await CreateLoadedAsync(CreateMatrix(3));

    Assert.Multiple(() => {
      Assert.That(sut.VertexCount, Is.EqualTo(3));
      Assert.That(sut.Matrix, Is.EqualTo(CreateMatrix(3)));
    });
  }

  [Test]
  public async Task LoadAsync_MatrixEqualToCapacity_IsAccepted() {
    var sut = await CreateLoadedAsync(CreateMatrix(10), 10);

    Assert.That(sut.VertexCount, Is.EqualTo(10));
  }

  [Test]
  public async Task LoadAsync_RequestsStorageWithMinTwoCapacityAsMaxAndDefaultMaxWeight() {
    var sut = CreateSut(capacity: 12);
    SetupLoad(FileName, CreateMatrix(3), 12);

    await sut.LoadAsync(FileName);

    _storage.Verify(
      s => s.LoadAsync(FileName, 2, 12, MaxAbsWeight, It.IsAny<CancellationToken>()),
      Times.Once
    );
  }

  [Test]
  public async Task LoadAsync_ForwardsCancellationToken() {
    var sut = CreateSut();
    using var cts = new CancellationTokenSource();
    var token = cts.Token;
    _storage
      .Setup(s => s.LoadAsync(FileName, 2, DefaultCapacity, MaxAbsWeight, token))
      .ReturnsAsync(CreateMatrix(3));

    await sut.LoadAsync(FileName, token);

    _storage.Verify(
      s => s.LoadAsync(FileName, 2, DefaultCapacity, MaxAbsWeight, token),
      Times.Once
    );
  }

  [Test]
  public async Task LoadAsync_NonSquareMatrix_ThrowsArgumentExceptionAndKeepsState() {
    var sut = await CreateLoadedAsync(CreateMatrix(4));
    SetupLoad("bad.json", new short?[3, 4]);

    Assert.ThrowsAsync<ArgumentException>(() => sut.LoadAsync("bad.json"));

    Assert.Multiple(() => {
      Assert.That(sut.VertexCount, Is.EqualTo(4));
      Assert.That(sut.Matrix, Is.EqualTo(CreateMatrix(4)));
    });
  }

  [Test]
  public async Task LoadAsync_MatrixLargerThanCapacity_ThrowsAndKeepsState() {
    var sut = await CreateLoadedAsync(CreateMatrix(4), 10);
    SetupLoad("big.json", CreateMatrix(11), 10);

    Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => sut.LoadAsync("big.json"));

    Assert.Multiple(() => {
      Assert.That(sut.VertexCount, Is.EqualTo(4));
      Assert.That(sut.Matrix, Is.EqualTo(CreateMatrix(4)));
    });
  }

  [Test]
  public async Task LoadAsync_StorageFails_ExceptionPropagatesAndKeepsState() {
    var sut = await CreateLoadedAsync(CreateMatrix(4));
    _storage
      .Setup(s => s.LoadAsync("broken.json", 2, DefaultCapacity, MaxAbsWeight, It.IsAny<CancellationToken>()))
      .ThrowsAsync(new IOException());

    Assert.ThrowsAsync<IOException>(() => sut.LoadAsync("broken.json"));

    Assert.Multiple(() => {
      Assert.That(sut.VertexCount, Is.EqualTo(4));
      Assert.That(sut.Matrix, Is.EqualTo(CreateMatrix(4)));
    });
  }

  [Test]
  public async Task LoadAsync_SmallerMatrixAfterLarger_DoesNotLeakOldValues() {
    var sut = await CreateLoadedAsync(CreateMatrix(5));
    var smaller = new short?[3, 3];
    for (var i = 0; i < 3; i++) {
      for (var j = 0; j < 3; j++) {
        smaller[i, j] = 100;
      }
    }
    SetupLoad("small.json", smaller);

    await sut.LoadAsync("small.json");
    sut.VertexCount = 5;

    // Всё, что выходит за пределы загруженной 3×3, должно быть пустым.
    var matrix = sut.Matrix;
    for (var i = 0; i < 5; i++) {
      for (var j = 0; j < 5; j++) {
        if (i >= 3 || j >= 3) {
          Assert.That(matrix[i, j], Is.Null, $"matrix[{i},{j}] содержит устаревшее значение");
        }
      }
    }
  }
}