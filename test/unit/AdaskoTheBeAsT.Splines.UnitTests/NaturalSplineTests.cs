using System;
using AwesomeAssertions;
using Xunit;

namespace AdaskoTheBeAsT.Splines.UnitTests;

public class NaturalSplineTests
{
    private const string ExpectedOutOfRangeMessage = "x is out of range*";

    [Fact]
    public void Interpolate_SinglePoint_ShouldReturnSingleYValue()
    {
        var spline = new NaturalSpline(
            new[]
            {
                new NumberPair(1, 5),
            });

        spline.Interpolate(0).Should().Be(5);
        spline.Interpolate(1).Should().Be(5);
        spline.Interpolate(10).Should().Be(5);
    }

    [Fact]
    public void Interpolate_TwoPoints_ShouldInterpolateLinearly()
    {
        var spline = new NaturalSpline(
            new[]
            {
                new NumberPair(0, 0),
                new NumberPair(2, 4),
            });

        spline.Interpolate(0).Should().BeApproximately(0, 1e-10);
        spline.Interpolate(1).Should().BeApproximately(2, 1e-10);
        spline.Interpolate(2).Should().BeApproximately(4, 1e-10);
    }

    [Fact]
    public void Interpolate_AccuracyAndFiniteValuesInWorkingRange()
    {
        var values = new[]
        {
            new NumberPair(0, 0),
            new NumberPair(1, 1),
            new NumberPair(2, 4),
            new NumberPair(3, 9),
        };
        var spline = new NaturalSpline(values);

        spline.Interpolate(2).Should().BeApproximately(4, 1e-5);
        spline.Interpolate(3).Should().BeApproximately(9, 1e-5);
        spline.Interpolate(2.5).Should().BeApproximately(6.25, 0.5);

        for (var x = 1.0; x <= 2.0; x += 0.1)
        {
            double.IsFinite(spline.Interpolate(x)).Should().BeTrue();
        }
    }

    [Fact]
    public void Interpolate_BoundaryBehaviorAndOutOfRangeOptions()
    {
        var values = new[]
        {
            new NumberPair(0, 0),
            new NumberPair(1, 1),
            new NumberPair(2, 2),
        };

        var clampSpline = new NaturalSpline(
            values,
            new SplineOptions
            {
                OutOfRange = OutOfRangeStrategy.Clamp,
            });
        clampSpline.Interpolate(-1).Should().Be(0);
        clampSpline.Interpolate(3).Should().Be(2);

        var extrapolateSpline = new NaturalSpline(
            values,
            new SplineOptions
            {
                OutOfRange = OutOfRangeStrategy.Extrapolate,
            });
        extrapolateSpline.Interpolate(-1).Should().BeApproximately(-1, 1e-10);
        extrapolateSpline.Interpolate(3).Should().BeApproximately(3, 1e-10);

        var throwSpline = new NaturalSpline(
            values,
            new SplineOptions
            {
                OutOfRange = OutOfRangeStrategy.Throw,
            });
        Action below = () => throwSpline.Interpolate(-1);
        Action above = () => throwSpline.Interpolate(3);
        below.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("x")
            .WithMessage(ExpectedOutOfRangeMessage);
        above.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("x")
            .WithMessage(ExpectedOutOfRangeMessage);
    }

    [Fact]
    public void Interpolate_TwoPoints_ShouldSupportOutOfRangeOptions()
    {
        var values = new[]
        {
            new NumberPair(0, 0),
            new NumberPair(2, 4),
        };

        var clampSpline = new NaturalSpline(
            values,
            new SplineOptions
            {
                OutOfRange = OutOfRangeStrategy.Clamp,
            });
        clampSpline.Interpolate(-1).Should().Be(0);
        clampSpline.Interpolate(3).Should().Be(4);

        var extrapolateSpline = new NaturalSpline(
            values,
            new SplineOptions
            {
                OutOfRange = OutOfRangeStrategy.Extrapolate,
            });
        extrapolateSpline.Interpolate(-1).Should().BeApproximately(-2, 1e-10);
        extrapolateSpline.Interpolate(3).Should().BeApproximately(6, 1e-10);

        var throwSpline = new NaturalSpline(
            values,
            new SplineOptions
            {
                OutOfRange = OutOfRangeStrategy.Throw,
            });
        Action below = () => throwSpline.Interpolate(-1);
        Action above = () => throwSpline.Interpolate(3);
        below.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("x")
            .WithMessage(ExpectedOutOfRangeMessage);
        above.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("x")
            .WithMessage(ExpectedOutOfRangeMessage);
    }

    [Fact]
    public void Interpolate_ParabolaSevenPoints_ShouldProduceAccurateFiniteValues()
    {
        var values = new[]
        {
            new NumberPair(-3, 9),
            new NumberPair(-2, 4),
            new NumberPair(-1, 1),
            new NumberPair(0, 0),
            new NumberPair(1, 1),
            new NumberPair(2, 4),
            new NumberPair(3, 9),
        };
        var spline = new NaturalSpline(values);

        var testPoints = new[]
        {
            -2.5,
            -2.0,
            -1.5,
            -1.0,
            -0.5,
            0.0,
            0.5,
            1.0,
            1.5,
            2.0,
            2.5,
        };
        foreach (var x in testPoints)
        {
            var interpolated = spline.Interpolate(x);
            double.IsFinite(interpolated).Should().BeTrue();
        }

        spline.Interpolate(1.5).Should().BeApproximately(2.25, 0.5);
        spline.Interpolate(2.0).Should().BeApproximately(4.0, 1e-5);
    }
}
