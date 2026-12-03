using Application.Algorithms;
using Domain.Enums;
using Domain.Models;

namespace Tests;

[TestFixture]
public class DijkstraAlgorithmTests {

  private readonly DijkstraAlgorithm _sut = new();

  // ---------- helpers ----------

  /// <summary>Матрица n×n; вершины в списке дуг нумеруются с 1.</summary>
  private static short?[,] BuildMatrix(int n, params (int From, int To, short Weight)[] arcs) {
    var matrix = new short?[n, n];
    foreach (var (from, to, weight) in arcs) {
      matrix[from - 1, to - 1] = weight;
    }
    return matrix;
  }

  private static void AssertFound(PathResult result, long length, params int[] path) {
    Assert.Multiple(() => {
      Assert.That(result.Status, Is.EqualTo(PathStatus.Found));
      Assert.That(result.Length, Is.EqualTo(length));
      Assert.That(result.Path, Is.EqualTo(path));
    });
  }

  private static void AssertNoPath(PathResult result) {
    Assert.Multiple(() => {
      Assert.That(result.Status, Is.EqualTo(PathStatus.NoPath));
      Assert.That(result.Length, Is.Zero);
      Assert.That(result.Path, Is.Empty);
    });
  }

  // ---------- простые случаи ----------

  [Test]
  public void SingleVertex_FromEqualsTarget_ReturnsZeroLengthPath() {
    var matrix = new short?[1, 1];

    var result = _sut.FindShortestPath(matrix, 1, 1);

    AssertFound(result, 0, 1);
  }

  [Test]
  public void SameVertex_ReturnsSingleVertexPath() {
    var matrix = BuildMatrix(4, (1, 2, 5), (2, 3, 5), (3, 4, 5));

    var result = _sut.FindShortestPath(matrix, 3, 3);

    AssertFound(result, 0, 3);
  }

  [Test]
  public void DirectArc_ReturnsItAsPath() {
    var matrix = BuildMatrix(2, (1, 2, 5));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertFound(result, 5, 1, 2);
  }

  [Test]
  public void ZeroWeightArc_IsTreatedAsExistingArc() {
    var matrix = BuildMatrix(2, (1, 2, 0));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertFound(result, 0, 1, 2);
  }

  [Test]
  public void ArcDirectionMatters() {
    var matrix = BuildMatrix(2, (1, 2, 5));

    var result = _sut.FindShortestPath(matrix, 2, 1);

    AssertNoPath(result);
  }

  [Test]
  public void PrefersCheaperMultiHopPathOverExpensiveDirectArc() {
    var matrix = BuildMatrix(3, (1, 3, 10), (1, 2, 3), (2, 3, 4));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertFound(result, 7, 1, 2, 3);
  }

  [Test]
  public void PrefersDirectArcWhenItIsCheaper() {
    var matrix = BuildMatrix(3, (1, 3, 4), (1, 2, 1), (2, 3, 5));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertFound(result, 4, 1, 3);
  }

  [Test]
  public void ImprovesTentativeDistanceAfterCheaperRouteIsFound() {
    // Сначала 2 получает оценку 10 (напрямую), затем через 3 оценка улучшается до 3.
    var matrix = BuildMatrix(3, (1, 2, 10), (1, 3, 1), (3, 2, 2));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertFound(result, 3, 1, 3, 2);
  }

  [Test]
  public void GreedyFirstStep_IsNotAlwaysOnShortestPath() {
    // Ближайший сосед старта (2) уводит в дорогую ветку, выгоднее идти через 3.
    var matrix = BuildMatrix(4, (1, 2, 1), (2, 4, 100), (1, 3, 5), (3, 4, 5));

    var result = _sut.FindShortestPath(matrix, 1, 4);

    AssertFound(result, 10, 1, 3, 4);
  }

  [Test]
  public void EqualLengthAlternatives_ReturnsOneOfThem() {
    var matrix = BuildMatrix(4, (1, 2, 1), (2, 4, 1), (1, 3, 1), (3, 4, 1));

    var result = _sut.FindShortestPath(matrix, 1, 4);

    Assert.Multiple(() => {
      Assert.That(result.Status, Is.EqualTo(PathStatus.Found));
      Assert.That(result.Length, Is.EqualTo(2));
      Assert.That(result.Path, Is.EqualTo(new[] {
        1, 2, 4
      }).Or.EqualTo(new[] {
        1, 3, 4
      }));
    });
  }

  [Test]
  public void PathAgainstIndexOrder_IsFound() {
    var matrix = BuildMatrix(5, (1, 5, 1), (5, 4, 1), (4, 3, 1), (3, 2, 1));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertFound(result, 4, 1, 5, 4, 3, 2);
  }

  [Test]
  public void LongChainOfTwentyVertices_ReturnsFullPath() {
    var arcs = Enumerable.Range(1, 19).Select(i => (i, i + 1, (short)1)).ToArray();
    var matrix = BuildMatrix(20, arcs);

    var result = _sut.FindShortestPath(matrix, 1, 20);

    AssertFound(result, 19, Enumerable.Range(1, 20).ToArray());
  }

  [Test]
  public void ExtremeWeights_DoNotOverflowLength() {
    const short max = short.MaxValue;
    var matrix = BuildMatrix(4, (1, 2, max), (2, 3, max), (3, 4, max));

    var result = _sut.FindShortestPath(matrix, 1, 4);

    AssertFound(result, 3L * max, 1, 2, 3, 4);
  }

  [Test]
  public void TargetFoundEarly_IgnoresTheRestOfTheGraph() {
    // Цель найдена раньше, чем обработаны остальные вершины; результат от них не зависит.
    var matrix = BuildMatrix(5, (1, 2, 1), (1, 3, 50), (3, 4, 1), (4, 5, 1));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertFound(result, 1, 1, 2);
  }

  // ---------- нет пути ----------

  [Test]
  public void TargetWithoutIncomingArcs_ReturnsNoPath() {
    var matrix = BuildMatrix(3, (1, 2, 1));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertNoPath(result);
  }

  [Test]
  public void StartWithoutOutgoingArcs_ReturnsNoPath() {
    var matrix = BuildMatrix(3, (2, 3, 1));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertNoPath(result);
  }

  [Test]
  public void DisconnectedComponents_ReturnNoPath() {
    var matrix = BuildMatrix(4, (1, 2, 1), (3, 4, 1));

    var result = _sut.FindShortestPath(matrix, 1, 4);

    AssertNoPath(result);
  }

  // ---------- циклы ----------

  [Test]
  public void PositiveCycle_DoesNotAffectResult() {
    var matrix = BuildMatrix(3, (1, 2, 1), (2, 3, 1), (3, 1, 1));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertFound(result, 2, 1, 2, 3);
  }

  [Test]
  public void ZeroWeightCycle_DoesNotAffectResult() {
    var matrix = BuildMatrix(3, (1, 2, 0), (2, 1, 0), (2, 3, 4));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertFound(result, 4, 1, 2, 3);
  }

  [Test]
  public void SelfLoops_AreIgnored() {
    var matrix = BuildMatrix(2, (1, 1, 5), (2, 2, 0), (1, 2, 1));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertFound(result, 1, 1, 2);
  }

  [Test]
  public void SelfLoop_OnSameVertexQuery_ReturnsZeroLengthPath() {
    var matrix = BuildMatrix(2, (1, 1, 5), (1, 2, 1));

    var result = _sut.FindShortestPath(matrix, 1, 1);

    AssertFound(result, 0, 1);
  }

  // ---------- отрицательные веса не поддерживаются ----------

  [Test]
  public void NegativeWeight_ThrowsArgumentExceptionWithParamName() {
    var matrix = BuildMatrix(3, (1, 2, 1), (2, 3, -1));

    Assert.That(
      () => _sut.FindShortestPath(matrix, 1, 3),
      Throws.TypeOf<ArgumentException>().With.Property("ParamName").EqualTo("matrix")
    );
  }

  [Test]
  public void NegativeWeight_UnreachableFromStart_StillThrows() {
    // Проверка выполняется по всей матрице, а не только по достижимой части.
    var matrix = BuildMatrix(4, (1, 2, 1), (3, 4, -1));

    Assert.That(
      () => _sut.FindShortestPath(matrix, 1, 2),
      Throws.TypeOf<ArgumentException>()
    );
  }

  [Test]
  public void NegativeSelfLoop_Throws() {
    var matrix = BuildMatrix(2, (1, 1, -1), (1, 2, 1));

    Assert.That(
      () => _sut.FindShortestPath(matrix, 1, 2),
      Throws.TypeOf<ArgumentException>()
    );
  }

  [Test]
  public void MinimumShortWeight_Throws() {
    var matrix = BuildMatrix(2, (1, 2, short.MinValue));

    Assert.That(
      () => _sut.FindShortestPath(matrix, 1, 2),
      Throws.TypeOf<ArgumentException>()
    );
  }

  [Test]
  public void NegativeWeight_OnSameVertexQuery_StillThrows() {
    var matrix = BuildMatrix(2, (1, 2, -1));

    Assert.That(
      () => _sut.FindShortestPath(matrix, 1, 1),
      Throws.TypeOf<ArgumentException>()
    );
  }

  // ---------- валидация аргументов ----------

  [Test]
  public void NonSquareMatrix_ThrowsArgumentExceptionWithParamName() {
    var matrix = new short?[2, 3];

    Assert.That(
      () => _sut.FindShortestPath(matrix, 1, 2),
      Throws.TypeOf<ArgumentException>().With.Property("ParamName").EqualTo("matrix")
    );
  }

  [Test]
  public void NonSquareMatrix_IsCheckedBeforeVertices() {
    var matrix = new short?[2, 3];

    Assert.That(
      () => _sut.FindShortestPath(matrix, 0, 0),
      Throws.TypeOf<ArgumentException>()
    );
  }

  [TestCase((ushort)0, (ushort)1)]
  [TestCase((ushort)1, (ushort)0)]
  [TestCase((ushort)4, (ushort)1)]
  [TestCase((ushort)1, (ushort)4)]
  [TestCase(ushort.MaxValue, (ushort)1)]
  [TestCase((ushort)1, ushort.MaxValue)]
  public void VertexOutOfRange_ThrowsArgumentOutOfRange(ushort from, ushort target) {
    var matrix = BuildMatrix(3, (1, 2, 1));

    Assert.That(
      () => _sut.FindShortestPath(matrix, from, target),
      Throws.TypeOf<ArgumentOutOfRangeException>()
    );
  }

  [Test]
  public void VertexRange_IsCheckedBeforeNegativeWeights() {
    var matrix = BuildMatrix(3, (1, 2, -1));

    Assert.That(
      () => _sut.FindShortestPath(matrix, 0, 1),
      Throws.TypeOf<ArgumentOutOfRangeException>()
    );
  }

  [TestCase((ushort)1, (ushort)3)]
  [TestCase((ushort)3, (ushort)1)]
  [TestCase((ushort)3, (ushort)3)]
  public void BoundaryVertices_AreAccepted(ushort from, ushort target) {
    var matrix = BuildMatrix(3, (1, 2, 1), (2, 3, 1), (3, 1, 1));

    Assert.That(() => _sut.FindShortestPath(matrix, from, target), Throws.Nothing);
  }

  [Test]
  public void EmptyMatrix_ThrowsArgumentOutOfRange() {
    var matrix = new short?[0, 0];

    Assert.That(
      () => _sut.FindShortestPath(matrix, 1, 1),
      Throws.TypeOf<ArgumentOutOfRangeException>()
    );
  }

  // ---------- прочие свойства ----------

  [Test]
  public void DoesNotModifyInputMatrix() {
    var matrix = BuildMatrix(4, (1, 2, 4), (1, 3, 5), (3, 2, 3), (2, 4, 1), (4, 3, 1));
    var copy = (short?[,])matrix.Clone();

    _sut.FindShortestPath(matrix, 1, 4);

    Assert.That(matrix, Is.EqualTo(copy));
  }

  [Test]
  public void RepeatedCalls_GiveEqualResults() {
    var matrix = BuildMatrix(4, (1, 2, 4), (1, 3, 5), (3, 2, 3), (2, 4, 1));

    var first = _sut.FindShortestPath(matrix, 1, 4);
    var second = _sut.FindShortestPath(matrix, 1, 4);

    Assert.Multiple(() => {
      Assert.That(second.Status, Is.EqualTo(first.Status));
      Assert.That(second.Length, Is.EqualTo(first.Length));
      Assert.That(second.Path, Is.EqualTo(first.Path));
    });
  }

  [Test]
  public void ResultsOfDifferentCalls_DoNotShareThePathArray() {
    var matrix = BuildMatrix(3, (1, 2, 1), (2, 3, 1));

    var first = _sut.FindShortestPath(matrix, 1, 3);
    first.Path[0] = 99;
    var second = _sut.FindShortestPath(matrix, 1, 3);

    Assert.That(second.Path, Is.EqualTo(new[] {
      1, 2, 3
    }));
  }

  // ---------- сверка с эталоном (Флойд-Уоршелл) ----------

  private const long Infinity = long.MaxValue;

  private static long[,] FloydWarshall(short?[,] matrix) {
    var n = matrix.GetLength(0);
    var d = new long[n, n];

    for (var i = 0; i < n; i++) {
      for (var j = 0; j < n; j++) {
        d[i, j] = i == j ? 0 : Infinity;
      }
    }

    for (var i = 0; i < n; i++) {
      for (var j = 0; j < n; j++) {
        if (matrix[i, j] is {} w && w < d[i, j]) {
          d[i, j] = w;
        }
      }
    }

    for (var k = 0; k < n; k++) {
      for (var i = 0; i < n; i++) {
        if (d[i, k] == Infinity) {
          continue;
        }

        for (var j = 0; j < n; j++) {
          if (d[k, j] == Infinity) {
            continue;
          }

          var candidate = d[i, k] + d[k, j];
          if (candidate < d[i, j]) {
            d[i, j] = candidate;
          }
        }
      }
    }

    return d;
  }

  private void VerifyAllPairsAgainstReference(short?[,] matrix, string context) {
    var n = matrix.GetLength(0);
    var d = FloydWarshall(matrix);

    for (var from = 0; from < n; from++) {
      for (var target = 0; target < n; target++) {
        var label = $"{context}, {from + 1} -> {target + 1}";
        var result = _sut.FindShortestPath(matrix, (ushort)(from + 1), (ushort)(target + 1));

        if (d[from, target] == Infinity) {
          Assert.That(result.Status, Is.EqualTo(PathStatus.NoPath), label);
          Assert.That(result.Length, Is.Zero, label);
          Assert.That(result.Path, Is.Empty, label);
          continue;
        }

        Assert.That(result.Status, Is.EqualTo(PathStatus.Found), label);
        Assert.That(result.Length, Is.EqualTo(d[from, target]), label);

        var path = result.Path;
        Assert.That(path.First(), Is.EqualTo(from + 1), label);
        Assert.That(path.Last(), Is.EqualTo(target + 1), label);
        Assert.That(path, Is.Unique, label);

        long sum = 0;
        for (var i = 0; i < path.Length - 1; i++) {
          var weight = matrix[path[i] - 1, path[i + 1] - 1];
          Assert.That(weight.HasValue, Is.True, $"{label}: нет дуги {path[i]} -> {path[i + 1]}");
          sum += weight!.Value;
        }
        Assert.That(sum, Is.EqualTo(result.Length), $"{label}: сумма весов пути не равна Length");
      }
    }
  }

  [Test]
  public void RandomGraphs_MatchFloydWarshall([Range(0, 59)] int seed) {
    var rng = new Random(seed);
    var n = rng.Next(2, 21);
    var matrix = new short?[n, n];

    for (var i = 0; i < n; i++) {
      for (var j = 0; j < n; j++) {
        var probability = i == j ? 0.05 : 0.25;
        if (rng.NextDouble() < probability) {
          matrix[i, j] = (short)rng.Next(0, 31);
        }
      }
    }

    VerifyAllPairsAgainstReference(matrix, $"seed={seed}, n={n}");
  }

  [Test]
  public void RandomGraphs_WithManyZeroWeightsAndTies_MatchFloydWarshall([Range(0, 59)] int seed) {
    // Малые веса (0..2) и высокая плотность дают много нулевых циклов и равных по длине путей.
    var rng = new Random(1000 + seed);
    var n = rng.Next(2, 13);
    var matrix = new short?[n, n];

    for (var i = 0; i < n; i++) {
      for (var j = 0; j < n; j++) {
        if (rng.NextDouble() < 0.4) {
          matrix[i, j] = (short)rng.Next(0, 3);
        }
      }
    }

    VerifyAllPairsAgainstReference(matrix, $"seed={seed}, n={n}");
  }

  [Test]
  public void RandomGraphs_AgreeWithBellmanFord([Range(0, 29)] int seed) {
    var rng = new Random(2000 + seed);
    var n = rng.Next(2, 13);
    var matrix = new short?[n, n];

    for (var i = 0; i < n; i++) {
      for (var j = 0; j < n; j++) {
        if (rng.NextDouble() < 0.3) {
          matrix[i, j] = (short)rng.Next(0, 100);
        }
      }
    }

    var bellmanFord = new BellmanFordAlgorithm();

    for (ushort from = 1; from <= n; from++) {
      for (ushort target = 1; target <= n; target++) {
        var expected = bellmanFord.FindShortestPath(matrix, from, target);
        var actual = _sut.FindShortestPath(matrix, from, target);

        Assert.That(actual.Status, Is.EqualTo(expected.Status), $"seed={seed}, {from} -> {target}");
        Assert.That(actual.Length, Is.EqualTo(expected.Length), $"seed={seed}, {from} -> {target}");
      }
    }
  }
}