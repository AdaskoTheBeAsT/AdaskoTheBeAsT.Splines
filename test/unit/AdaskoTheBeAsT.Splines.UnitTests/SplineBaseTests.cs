using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using AwesomeAssertions;
using Xunit;

namespace AdaskoTheBeAsT.Splines.UnitTests;

public class SplineBaseTests(ITestOutputHelper output)
{
    [Fact]
    public void DataSortingOnConstruction_ShouldSortNumberPairAndNumberTupleInputs()
    {
        var pairValues = new[]
        {
            new NumberPair(3, 9),
            new NumberPair(1, 1),
            new NumberPair(2, 4),
        };
        var tupleValues = new (double X, double Y)[]
        {
            (3, 9),
            (1, 1),
            (2, 4),
        };

        var naturalFromPairs = new NaturalSpline(pairValues);
        var naturalFromTuples = new NaturalSpline(tupleValues);
        var hermiteFromPairs = new MonotoneCubicHermiteInterpolation(pairValues);
        var hermiteFromTuples = new MonotoneCubicHermiteInterpolation(tupleValues);

        naturalFromPairs.Interpolate(1).Should().BeApproximately(1, 1e-5);
        naturalFromPairs.Interpolate(2).Should().BeApproximately(4, 1e-5);
        naturalFromPairs.Interpolate(3).Should().BeApproximately(9, 1e-5);
        naturalFromPairs.Interpolate(1.5).Should().BeApproximately(2.25, 0.5);

        naturalFromTuples.Interpolate(1).Should().BeApproximately(1, 1e-5);
        naturalFromTuples.Interpolate(2).Should().BeApproximately(4, 1e-5);
        naturalFromTuples.Interpolate(3).Should().BeApproximately(9, 1e-5);

        hermiteFromPairs.Interpolate(1).Should().BeApproximately(1, 1e-5);
        hermiteFromPairs.Interpolate(2).Should().BeApproximately(4, 1e-5);
        hermiteFromPairs.Interpolate(3).Should().BeApproximately(9, 1e-5);

        hermiteFromTuples.Interpolate(1).Should().BeApproximately(1, 1e-5);
        hermiteFromTuples.Interpolate(2).Should().BeApproximately(4, 1e-5);
        hermiteFromTuples.Interpolate(3).Should().BeApproximately(9, 1e-5);
    }

    [Fact]
    public void InputFormatFlexibility_ShouldProduceSameResultsFromNumberPairAndNumberTuple()
    {
        var pairValues = new[]
        {
            new NumberPair(0, 0),
            new NumberPair(1, 2),
            new NumberPair(2, 4),
            new NumberPair(3, 6),
        };
        var tupleValues = new (double X, double Y)[]
        {
            (0, 0),
            (1, 2),
            (2, 4),
            (3, 6),
        };

        var splineFromPairs = new MonotoneCubicHermiteInterpolation(pairValues);
        var splineFromTuples = new MonotoneCubicHermiteInterpolation(tupleValues);

        for (var x = 0.0; x <= 3.0; x += 0.5)
        {
            splineFromPairs.Interpolate(x).Should().BeApproximately(splineFromTuples.Interpolate(x), 1e-10);
        }
    }

    [Fact]
    public void InputValidation_ShouldThrowForNullAndEmptyInput()
    {
        Action createNullNatural = () => _ = new NaturalSpline((IReadOnlyList<NumberPair>)null);
        Action createEmptyNatural = () => _ = new NaturalSpline(Array.Empty<NumberPair>());
        Action createEmptyHermite = () => _ = new MonotoneCubicHermiteInterpolation(Array.Empty<NumberPair>());

        createNullNatural.Should()
            .Throw<SplineInputException>()
            .Where(e => e.Code == SplineErrorCode.InvalidFormat);
        createEmptyNatural.Should()
            .Throw<SplineInputException>()
            .Where(e => e.Code == SplineErrorCode.EmptyInput);
        createEmptyHermite.Should()
            .Throw<SplineInputException>()
            .Where(e => e.Code == SplineErrorCode.EmptyInput);
    }

    [Fact]
    public void InputValidation_ShouldThrowForDuplicateXValues()
    {
        var duplicatePairs = new[]
        {
            new NumberPair(0, 0),
            new NumberPair(0, 1),
            new NumberPair(1, 2),
        };
        var duplicateTuples = new (double X, double Y)[]
        {
            (0, 0),
            (0, 1),
            (1, 2),
        };

        Action createNaturalPairs = () => _ = new NaturalSpline(duplicatePairs);
        Action createNaturalTuples = () => _ = new NaturalSpline(duplicateTuples);
        Action createHermitePairs = () => _ = new MonotoneCubicHermiteInterpolation(duplicatePairs);
        Action createHermiteTuples = () => _ = new MonotoneCubicHermiteInterpolation(duplicateTuples);

        createNaturalPairs.Should()
            .Throw<SplineInputException>()
            .Where(e => e.Code == SplineErrorCode.NonIncreasingX);
        createNaturalTuples.Should()
            .Throw<SplineInputException>()
            .Where(e => e.Code == SplineErrorCode.NonIncreasingX);
        createHermitePairs.Should()
            .Throw<SplineInputException>()
            .Where(e => e.Code == SplineErrorCode.NonIncreasingX);
        createHermiteTuples.Should()
            .Throw<SplineInputException>()
            .Where(e => e.Code == SplineErrorCode.NonIncreasingX);
    }

    [Fact]
    public void InputValidation_ShouldThrowForNonFiniteNumbers()
    {
        var nanX = new[]
        {
            new NumberPair(double.NaN, 0),
            new NumberPair(1, 1),
        };
        var infY = new[]
        {
            new NumberPair(0, double.PositiveInfinity),
            new NumberPair(1, 1),
        };
        var nanY = new[]
        {
            new NumberPair(0, 0),
            new NumberPair(1, double.NaN),
        };

        Action createNanX = () => _ = new NaturalSpline(nanX);
        Action createInfY = () => _ = new NaturalSpline(infY);
        Action createNanY = () => _ = new MonotoneCubicHermiteInterpolation(nanY);

        createNanX.Should()
            .Throw<SplineInputException>()
            .Where(e => e.Code == SplineErrorCode.NonFinite);
        createInfY.Should()
            .Throw<SplineInputException>()
            .Where(e => e.Code == SplineErrorCode.NonFinite);
        createNanY.Should()
            .Throw<SplineInputException>()
            .Where(e => e.Code == SplineErrorCode.NonFinite);
    }

    [Fact]
    public void SplineInterpolation_MeasuresThroughputFor20001Nodes()
    {
        const int nodeCount = 20_001;
        const int queryCount = 200_000;
        var pairs = new NumberPair[nodeCount];
        for (var i = 0; i < nodeCount; i++)
        {
            var x = i * 5.0;
            pairs[i] = new NumberPair(x, Math.Log(x + 1.0));
        }

        var sw = Stopwatch.StartNew();
        var naturalSpline = new NaturalSpline(pairs);
        sw.Stop();
        var naturalInitMs = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var pchipSpline = new MonotoneCubicHermiteInterpolation(pairs);
        sw.Stop();
        var pchipInitMs = sw.Elapsed.TotalMilliseconds;

        // Warm-up
        for (var i = 0; i < 1_000; i++)
        {
            _ = naturalSpline.Interpolate(50_000.0);
            _ = pchipSpline.Interpolate(50_000.0);
        }

        var sum = 0.0;
        sw.Restart();
        for (var i = 0; i < queryCount; i++)
        {
            var q = pairs[(i * 97) % nodeCount].X;
            sum += naturalSpline.Interpolate(q);
        }

        sw.Stop();
        var naturalMs = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        for (var i = 0; i < queryCount; i++)
        {
            var q = pairs[(i * 97) % nodeCount].X;
            sum += pchipSpline.Interpolate(q);
        }

        sw.Stop();
        var pchipMs = sw.Elapsed.TotalMilliseconds;

        sum.Should().BeGreaterThan(0.0);
        var message = string.Create(
                          CultureInfo.InvariantCulture,
                          $"Splines ({nodeCount:N0} nodes, {queryCount:N0} queries): ")
                      + string.Create(
                          CultureInfo.InvariantCulture,
                          $"NaturalInit={naturalInitMs:F2} ms, PchipInit={pchipInitMs:F2} ms | ")
                      + string.Create(
                          CultureInfo.InvariantCulture,
                          $"Natural={naturalMs:F2} ms ({queryCount / (naturalMs / 1000.0):N0} ops/s), ")
                      + string.Create(
                          CultureInfo.InvariantCulture,
                          $"PCHIP={pchipMs:F2} ms ({queryCount / (pchipMs / 1000.0):N0} ops/s)");
        output.WriteLine(message);
    }
}
