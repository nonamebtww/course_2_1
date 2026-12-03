using Application.Algorithms;
using Domain.Enums;
using Domain.Models;

namespace Tests;

[TestFixture]
public class SpfaAlgorithmTests {

  private readonly SpfaAlgorithm _sut = new();

  // ---------- helpers ----------

  /// <summary>Матрица n×n; вершины в списке дуг нумеруются с 1.</summary>
  private static short?[,] BuildMatrix(int n, params (int From, int To, short Weight)[] arcs) {
    var matrix = new short?[n, n];
    foreach (var (from, to, weight) in arcs) {
      matrix[from - 1, to - 1] = weight;
    }
    return matrix;
  }

  /// <summary>Кольцо 1 -> 2 -> ... -> n -> 1: все дуги весом stepWeight, замыкающая n -> 1 весом closingWeight.</summary>
  private static short?[,] BuildRing(int n, short stepWeight, short closingWeight) {
    var arcs = Enumerable.Range(1, n - 1)
                         .Select(i => (From: i, To: i + 1, Weight: stepWeight))
                         .Append((From: n, To: 1, Weight: closingWeight))
                         .ToArray();
    return BuildMatrix(n, arcs);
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

  private static void AssertNegativeCycle(PathResult result) {
    Assert.Multiple(() => {
      Assert.That(result.Status, Is.EqualTo(PathStatus.NegativeCycle));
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
    var matrix = BuildMatrix(3, (1, 3, 5), (1, 2, 3), (2, 3, 4));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertFound(result, 5, 1, 3);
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
  public void VertexImprovedSeveralTimes_UsesTheBestRoute() {
    // До 2 сначала доходим за 10, затем за 8 (через 3), и ещё раз пересчитываем дальше по пути.
    var matrix = BuildMatrix(4, (1, 2, 10), (1, 3, 5), (3, 2, 3), (2, 4, 1));

    var result = _sut.FindShortestPath(matrix, 1, 4);

    AssertFound(result, 9, 1, 3, 2, 4);
  }

  [Test]
  public void LongChainOfTwentyVertices_ReturnsFullPath() {
    var arcs = Enumerable.Range(1, 19).Select(i => (i, i + 1, (short)1)).ToArray();
    var matrix = BuildMatrix(20, arcs);

    var result = _sut.FindShortestPath(matrix, 1, 20);

    AssertFound(result, 19, Enumerable.Range(1, 20).ToArray());
  }

  // ---------- отрицательные веса ----------

  [Test]
  public void NegativeArc_OnDirectPath_IsCountedInLength() {
    var matrix = BuildMatrix(2, (1, 2, -5));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertFound(result, -5, 1, 2);
  }

  [Test]
  public void NegativeArc_MakesLongerPathCheaper() {
    // 1 -> 2 напрямую стоит 4, а 1 -> 3 -> 2 стоит 5 + (-3) = 2.
    var matrix = BuildMatrix(3, (1, 2, 4), (1, 3, 5), (3, 2, -3));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertFound(result, 2, 1, 3, 2);
  }

  [Test]
  public void ChainOfNegativeArcs_WithMaximumEdgeCount_IsNotMistakenForCycle() {
    // Путь из n - 1 = 19 дуг: счётчик дуг доходит до 19 и не должен срабатывать как цикл.
    var arcs = Enumerable.Range(1, 19).Select(i => (i, i + 1, (short)-1)).ToArray();
    var matrix = BuildMatrix(20, arcs);

    var result = _sut.FindShortestPath(matrix, 1, 20);

    AssertFound(result, -19, Enumerable.Range(1, 20).ToArray());
  }

  [Test]
  public void ExtremeWeights_DoNotOverflowLength() {
    const short max = short.MaxValue;
    var matrix = BuildMatrix(4, (1, 2, max), (2, 3, max), (3, 4, max));

    var result = _sut.FindShortestPath(matrix, 1, 4);

    AssertFound(result, 3L * max, 1, 2, 3, 4);
  }

  [Test]
  public void ExtremeNegativeWeights_DoNotOverflowLength() {
    const short min = short.MinValue;
    var matrix = BuildMatrix(4, (1, 2, min), (2, 3, min), (3, 4, min));

    var result = _sut.FindShortestPath(matrix, 1, 4);

    AssertFound(result, 3L * min, 1, 2, 3, 4);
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

  // ---------- нейтральные циклы ----------

  [Test]
  public void PositiveCycle_DoesNotAffectResult() {
    var matrix = BuildMatrix(3, (1, 2, 1), (2, 3, 1), (3, 1, 1));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertFound(result, 2, 1, 2, 3);
  }

  [Test]
  public void ZeroWeightCycle_IsNotNegative() {
    var matrix = BuildMatrix(3, (1, 2, 0), (2, 1, 0), (2, 3, 4));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertFound(result, 4, 1, 2, 3);
  }

  [Test]
  public void PositiveSelfLoop_IsIgnored() {
    var matrix = BuildMatrix(2, (1, 1, 5), (1, 2, 1));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertFound(result, 1, 1, 2);
  }

  [Test]
  public void PositiveSelfLoop_OnSameVertexQuery_ReturnsZeroLengthPath() {
    var matrix = BuildMatrix(2, (1, 1, 5), (1, 2, 1));

    var result = _sut.FindShortestPath(matrix, 1, 1);

    AssertFound(result, 0, 1);
  }

  [Test]
  public void RingWithZeroTotalWeight_ButNegativeArcs_IsNotNegativeCycle() {
    var matrix = BuildRing(20, -1, 19);

    var result = _sut.FindShortestPath(matrix, 1, 20);

    AssertFound(result, -19, Enumerable.Range(1, 20).ToArray());
  }

  [Test]
  public void RingWithZeroTotalWeight_PathCrossingClosingArc_IsFound() {
    var matrix = BuildRing(20, -1, 19);

    var result = _sut.FindShortestPath(matrix, 20, 19);

    AssertFound(result, 1, new[] {
      20
    }.Concat(Enumerable.Range(1, 19)).ToArray());
  }

  [Test]
  public void RingWithPositiveTotalWeight_ButNegativeArcs_IsNotNegativeCycle() {
    var matrix = BuildRing(20, -1, 20);

    var result = _sut.FindShortestPath(matrix, 20, 19);

    AssertFound(result, 2, new[] {
      20
    }.Concat(Enumerable.Range(1, 19)).ToArray());
  }

  // ---------- отрицательные циклы ----------

  [Test]
  public void NegativeCycle_BetweenStartAndTarget_ReturnsNegativeCycle() {
    var matrix = BuildMatrix(4, (1, 2, 1), (2, 3, -2), (3, 2, -2), (3, 4, 1));

    var result = _sut.FindShortestPath(matrix, 1, 4);

    AssertNegativeCycle(result);
  }

  [Test]
  public void NegativeCycle_ThroughStartVertex_ReturnsNegativeCycle() {
    var matrix = BuildMatrix(3, (1, 2, -1), (2, 1, -1), (2, 3, 1));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertNegativeCycle(result);
  }

  [Test]
  public void NegativeCycle_ContainingTarget_ReturnsNegativeCycle() {
    var matrix = BuildMatrix(3, (1, 2, 1), (2, 3, -5), (3, 2, 1));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertNegativeCycle(result);
  }

  [Test]
  public void NegativeCycle_CoveringAllVertices_ReturnsNegativeCycle() {
    // Цикл длиной ровно n: путь с n дугами должен считаться признаком цикла.
    var matrix = BuildMatrix(3, (1, 2, -1), (2, 3, -1), (3, 1, -1));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertNegativeCycle(result);
  }

  [TestCase((ushort)1, (ushort)20)]
  [TestCase((ushort)5, (ushort)7)]
  [TestCase((ushort)20, (ushort)19)]
  public void RingWithNegativeTotalWeight_ReturnsNegativeCycle(ushort from, ushort target) {
    var matrix = BuildRing(20, -1, 18);

    var result = _sut.FindShortestPath(matrix, from, target);

    AssertNegativeCycle(result);
  }

  [Test]
  public void NegativeSelfLoop_OnPathToTarget_ReturnsNegativeCycle() {
    var matrix = BuildMatrix(2, (1, 1, -1), (1, 2, 1));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertNegativeCycle(result);
  }

  [Test]
  public void NegativeSelfLoop_OnSameVertexQuery_ReturnsNegativeCycle() {
    var matrix = BuildMatrix(2, (1, 1, -1), (1, 2, 1));

    var result = _sut.FindShortestPath(matrix, 1, 1);

    AssertNegativeCycle(result);
  }

  [Test]
  public void NegativeSelfLoop_InSingleVertexGraph_ReturnsNegativeCycle() {
    var matrix = BuildMatrix(1, (1, 1, -1));

    var result = _sut.FindShortestPath(matrix, 1, 1);

    AssertNegativeCycle(result);
  }

  [TestCase((ushort)5)] // цель достижима из цикла по ветке 2 -> 5
  [TestCase((ushort)4)] // цель достижима из цикла по ветке 3 -> 4
  public void NegativeCycle_WithDeadEndBranch_StillDetectedForEveryReachableTarget(ushort target) {
    // Счётчик дуг первой достигает порога на «тупиковой» вершине 4 (из неё в цель 5 не попасть),
    // но цикл 2 <-> 3 достижим из цели, поэтому результат всё равно NegativeCycle.
    var matrix = BuildMatrix(5, (1, 2, 0), (2, 3, -1), (3, 2, -1), (3, 4, 1), (2, 5, 1));

    var result = _sut.FindShortestPath(matrix, 1, target);

    AssertNegativeCycle(result);
  }

  [Test]
  public void NegativeCycle_AfterLongTail_ReturnsNegativeCycle() {
    var matrix = BuildMatrix(
      6,
      (1, 2, 1), (2, 3, 1), (3, 4, 1), (4, 5, -2), (5, 4, -2), (5, 6, 1)
    );

    var result = _sut.FindShortestPath(matrix, 1, 6);

    AssertNegativeCycle(result);
  }

  [Test]
  public void NegativeCycle_UnreachableFromStart_IsIgnored() {
    var matrix = BuildMatrix(4, (1, 2, 5), (3, 4, -1), (4, 3, -1));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertFound(result, 5, 1, 2);
  }

  [Test]
  public void NegativeCycle_ReachableFromStartButCannotReachTarget_IsIgnored() {
    // Цикл 4 <-> 5 достижим из 1, но из него нельзя попасть в 3.
    var matrix = BuildMatrix(5, (1, 2, 1), (2, 3, 1), (1, 4, 1), (4, 5, -2), (5, 4, -2));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertFound(result, 2, 1, 2, 3);
  }

  [Test]
  public void NegativeCycle_ReachableFromTargetOnly_IsIgnored() {
    // Цикл 3 <-> 4 достижим из цели 2, но обратно в 2 попасть нельзя.
    var matrix = BuildMatrix(4, (1, 2, 3), (2, 3, 1), (3, 4, -5), (4, 3, 1));

    var result = _sut.FindShortestPath(matrix, 1, 2);

    AssertFound(result, 3, 1, 2);
  }

  [Test]
  public void NegativeCycle_ReachableFromStart_ButTargetUnreachable_ReturnsNoPath() {
    var matrix = BuildMatrix(3, (1, 2, -1), (2, 1, -1));

    var result = _sut.FindShortestPath(matrix, 1, 3);

    AssertNoPath(result);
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
    var matrix = BuildMatrix(4, (1, 2, 4), (1, 3, 5), (3, 2, -3), (2, 4, 1), (4, 3, -1));
    var copy = (short?[,])matrix.Clone();

    _sut.FindShortestPath(matrix, 1, 4);

    Assert.That(matrix, Is.EqualTo(copy));
  }

  [Test]
  public void RepeatedCalls_GiveEqualResults() {
    var matrix = BuildMatrix(4, (1, 2, 4), (1, 3, 5), (3, 2, -3), (2, 4, 1));

    var first = _sut.FindShortestPath(matrix, 1, 4);
    var second = _sut.FindShortestPath(matrix, 1, 4);

    Assert.Multiple(() => {
      Assert.That(second.Status, Is.EqualTo(first.Status));
      Assert.That(second.Length, Is.EqualTo(first.Length));
      Assert.That(second.Path, Is.EqualTo(first.Path));
    });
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

        var hasNegativeCycle = false;
        for (var k = 0; k < n; k++) {
          if (d[from, k] != Infinity && d[k, k] < 0 && d[k, target] != Infinity) {
            hasNegativeCycle = true;
            break;
          }
        }

        if (hasNegativeCycle) {
          Assert.That(result.Status, Is.EqualTo(PathStatus.NegativeCycle), label);
          continue;
        }

        if (d[from, target] == Infinity) {
          Assert.That(result.Status, Is.EqualTo(PathStatus.NoPath), label);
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

  private static short?[,] RandomMatrix(Random rng, int n, double density, int minWeight, int maxWeight) {
    var matrix = new short?[n, n];

    for (var i = 0; i < n; i++) {
      for (var j = 0; j < n; j++) {
        var probability = i == j ? 0.05 : density;
        if (rng.NextDouble() < probability) {
          matrix[i, j] = (short)rng.Next(minWeight, maxWeight + 1);
        }
      }
    }

    return matrix;
  }

  /// <summary>Вес = неотрицательное число + p[u] - p[v]: отрицательные дуги есть, отрицательных циклов нет.</summary>
  private static short?[,] RandomMatrixWithoutNegativeCycles(Random rng, int n, double density) {
    var potential = Enumerable.Range(0, n).Select(_ => rng.Next(-20, 21)).ToArray();
    var matrix = new short?[n, n];

    for (var i = 0; i < n; i++) {
      for (var j = 0; j < n; j++) {
        if (i != j && rng.NextDouble() < density) {
          matrix[i, j] = (short)(rng.Next(0, 31) + potential[i] - potential[j]);
        }
      }
    }

    return matrix;
  }

  [Test]
  public void RandomGraphs_WithArbitraryWeights_MatchFloydWarshall([Range(0, 99)] int seed) {
    var rng = new Random(seed);
    var n = rng.Next(2, 9);
    var matrix = RandomMatrix(rng, n, 0.35, -10, 20);

    VerifyAllPairsAgainstReference(matrix, $"seed={seed}, n={n}");
  }

  [Test]
  public void RandomGraphs_WithNegativeArcsButNoNegativeCycles_MatchFloydWarshall([Range(0, 59)] int seed) {
    var rng = new Random(1000 + seed);
    var n = rng.Next(2, 21);
    var matrix = RandomMatrixWithoutNegativeCycles(rng, n, 0.3);

    VerifyAllPairsAgainstReference(matrix, $"seed={seed}, n={n}");
  }

  [Test]
  public void DenseGraphs_WithNegativeArcsButNoNegativeCycles_AreNotMistakenForCycles([Range(0, 29)] int seed) {
    // Плотные графы заставляют вершины улучшаться много раз: счётчик дуг не должен давать ложных срабатываний.
    var rng = new Random(2000 + seed);
    var n = rng.Next(10, 21);
    var matrix = RandomMatrixWithoutNegativeCycles(rng, n, 0.9);

    VerifyAllPairsAgainstReference(matrix, $"seed={seed}, n={n}");
  }

  [Test]
  public void RandomGraphs_WithManyZeroAndSmallWeights_MatchFloydWarshall([Range(0, 59)] int seed) {
    var rng = new Random(3000 + seed);
    var n = rng.Next(2, 9);
    var matrix = RandomMatrix(rng, n, 0.4, -1, 2);

    VerifyAllPairsAgainstReference(matrix, $"seed={seed}, n={n}");
  }

  [Test]
  public void RandomGraphs_AgreeWithBellmanFord([Range(0, 59)] int seed) {
    var rng = new Random(4000 + seed);
    var n = rng.Next(2, 11);
    var matrix = RandomMatrix(rng, n, 0.3, -8, 25);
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