using System;
using System.Collections.Generic;
using AwesomeAssertions;
using Xunit;

namespace AdaskoTheBeAsT.Splines.UnitTests;

public class MonotoneCubicHermiteInterpolationTests
{
    [Fact]
    public void Interpolate_SingleAndTwoPointEdgeCases()
    {
        var singleSpline = new MonotoneCubicHermiteInterpolation(
            new[]
            {
                new NumberPair(1, 5),
            });
        singleSpline.Interpolate(0).Should().Be(5);
        singleSpline.Interpolate(1).Should().Be(5);
        singleSpline.Interpolate(10).Should().Be(5);

        var twoPointSpline = new MonotoneCubicHermiteInterpolation(
            new[]
            {
                new NumberPair(0, 0),
                new NumberPair(2, 4),
            });
        twoPointSpline.Interpolate(0).Should().BeApproximately(0, 1e-5);
        twoPointSpline.Interpolate(1).Should().BeApproximately(2, 1e-5);
        twoPointSpline.Interpolate(2).Should().BeApproximately(4, 1e-5);
    }

    [Fact]
    public void Interpolate_ShouldPassThroughAllDataPointsAndLinearData()
    {
        var values = new[]
        {
            new NumberPair(0, 1),
            new NumberPair(1, 3),
            new NumberPair(2, 5),
            new NumberPair(3, 7),
        };
        var spline = new MonotoneCubicHermiteInterpolation(values);

        spline.Interpolate(0).Should().Be(1);
        spline.Interpolate(1).Should().Be(3);
        spline.Interpolate(2).Should().Be(5);
        spline.Interpolate(3).Should().Be(7);
        spline.Interpolate(0.5).Should().BeApproximately(2, 1e-5);
        spline.Interpolate(1.5).Should().BeApproximately(4, 1e-5);
        spline.Interpolate(2.5).Should().BeApproximately(6, 1e-5);
    }

    [Fact]
    public void Interpolate_ShouldPreserveMonotonicityForIncreasingDecreasingAndSteepData()
    {
        var increasing = new MonotoneCubicHermiteInterpolation(
            new[]
            {
                new NumberPair(0, 0),
                new NumberPair(1, 1),
                new NumberPair(2, 3),
                new NumberPair(3, 6),
                new NumberPair(4, 10),
            });

        var prev = increasing.Interpolate(0);
        for (var x = 0.1; x <= 4.0; x += 0.1)
        {
            var current = increasing.Interpolate(x);
            current.Should().BeGreaterThanOrEqualTo(prev - 1e-10);
            prev = current;
        }

        var decreasing = new MonotoneCubicHermiteInterpolation(
            new[]
            {
                new NumberPair(0, 10),
                new NumberPair(1, 6),
                new NumberPair(2, 3),
                new NumberPair(3, 1),
                new NumberPair(4, 0),
            });

        prev = decreasing.Interpolate(0);
        for (var x = 0.1; x <= 4.0; x += 0.1)
        {
            var current = decreasing.Interpolate(x);
            current.Should().BeLessThanOrEqualTo(prev + 1e-10);
            prev = current;
        }

        var steep = new MonotoneCubicHermiteInterpolation(
            new[]
            {
                new NumberPair(0, 0),
                new NumberPair(1, 0.1),
                new NumberPair(2, 0.9),
                new NumberPair(3, 1),
            });

        for (var x = 0.0; x <= 3.0; x += 0.05)
        {
            var y = steep.Interpolate(x);
            y.Should().BeInRange(-0.01, 1.01);
        }
    }

    [Fact]
    public void Interpolate_ShouldSupportOutOfRangeOptions()
    {
        var values = new[]
        {
            new NumberPair(0, 1),
            new NumberPair(1, 3),
            new NumberPair(2, 5),
        };

        var clampSpline = new MonotoneCubicHermiteInterpolation(
            values,
            new SplineOptions
            {
                OutOfRange = OutOfRangeStrategy.Clamp,
            });
        clampSpline.Interpolate(-1).Should().Be(1);
        clampSpline.Interpolate(3).Should().Be(5);

        var extrapolateSpline = new MonotoneCubicHermiteInterpolation(
            values,
            new SplineOptions
            {
                OutOfRange = OutOfRangeStrategy.Extrapolate,
            });
        extrapolateSpline.Interpolate(-1).Should().BeApproximately(-1, 1e-10);
        extrapolateSpline.Interpolate(3).Should().BeApproximately(7, 1e-10);

        var throwSpline = new MonotoneCubicHermiteInterpolation(
            values,
            new SplineOptions
            {
                OutOfRange = OutOfRangeStrategy.Throw,
            });
        const string expectedMessage = "x is out of range*";
        Action below = () => throwSpline.Interpolate(-1);
        Action above = () => throwSpline.Interpolate(3);
        below.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("x")
            .WithMessage(expectedMessage);
        above.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("x")
            .WithMessage(expectedMessage);
    }

    [Fact]
    public void Interpolate_ParabolaWithNinePointsAndSineWave()
    {
        var parabola = new MonotoneCubicHermiteInterpolation(
            new[]
            {
                new NumberPair(0, 0),
                new NumberPair(0.5, 0.25),
                new NumberPair(1, 1),
                new NumberPair(1.5, 2.25),
                new NumberPair(2, 4),
                new NumberPair(2.5, 6.25),
                new NumberPair(3, 9),
                new NumberPair(3.5, 12.25),
                new NumberPair(4, 16),
            });

        var testPoints = new[]
        {
            0.25,
            0.75,
            1.25,
            1.75,
            2.25,
            2.75,
            3.25,
            3.75,
        };
        foreach (var x in testPoints)
        {
            var actual = x * x;
            var interpolated = parabola.Interpolate(x);
            Math.Abs(actual - interpolated).Should().BeLessThan(0.05);
        }

        var sinePoints = new List<NumberPair>(13);
        for (var i = 0; i <= 12; i++)
        {
            var x = i * Math.PI * 2.0 / 12.0;
            sinePoints.Add(new NumberPair(x, Math.Sin(x)));
        }

        var sineSpline = new MonotoneCubicHermiteInterpolation(sinePoints);
        sineSpline.Interpolate(0).Should().BeApproximately(0, 1e-5);
        sineSpline.Interpolate(Math.PI / 2.0).Should().BeApproximately(1, 1e-5);
        sineSpline.Interpolate(Math.PI).Should().BeApproximately(0, 1e-5);
    }
}
