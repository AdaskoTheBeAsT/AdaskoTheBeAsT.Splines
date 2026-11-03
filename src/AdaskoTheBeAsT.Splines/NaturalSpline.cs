using System;
using System.Collections.Generic;

namespace AdaskoTheBeAsT.Splines;

public sealed class NaturalSpline
    : SplineBase,
        ISpline
{
    private readonly double[] _a;
    private readonly double[] _h;
    private readonly OutOfRangeStrategy _outOfRange;

    public NaturalSpline(
        IReadOnlyList<NumberPair> values,
        SplineOptions options = null)
        : base(values)
    {
        _outOfRange = options?.OutOfRange ?? OutOfRangeStrategy.Clamp;
        InitializeCoefficients(out _a, out _h);
    }

    public NaturalSpline(
        ReadOnlySpan<NumberPair> values,
        SplineOptions options = null)
        : base(values)
    {
        _outOfRange = options?.OutOfRange ?? OutOfRangeStrategy.Clamp;
        InitializeCoefficients(out _a, out _h);
    }

    public NaturalSpline(
        IReadOnlyList<(double X, double Y)> values,
        SplineOptions options = null)
        : base(values)
    {
        _outOfRange = options?.OutOfRange ?? OutOfRangeStrategy.Clamp;
        InitializeCoefficients(out _a, out _h);
    }

    public NaturalSpline(
        ReadOnlySpan<(double X, double Y)> values,
        SplineOptions options = null)
        : base(values)
    {
        _outOfRange = options?.OutOfRange ?? OutOfRangeStrategy.Clamp;
        InitializeCoefficients(out _a, out _h);
    }

    public double Interpolate(double x)
    {
        var xs = Xs;
        var ys = Ys;
        var length = xs.Length;
        if (length == 0)
        {
            return 0.0;
        }

        if (length == 1)
        {
            return ys[0];
        }

        if (length == 2)
        {
            return InterpolateTwoPoints(x, xs[0], ys[0], xs[1], ys[1]);
        }

        var leftX = xs[0];
        var rightX = xs[length - 1];
        var leftY = ys[0];
        var rightY = ys[length - 1];

        if (x < leftX)
        {
            return HandleLeftOutOfRange(x, leftY);
        }

        if (x > rightX)
        {
            return HandleRightOutOfRange(x, rightY, length - 1);
        }

        if (x <= leftX)
        {
            return leftY;
        }

        if (x >= rightX)
        {
            return rightY;
        }

        var low = 0;
        var high = length - 1;
        while (high - low > 1)
        {
            var mid = (low + high) >>> 1;
            if (xs[mid] <= x)
            {
                low = mid;
            }
            else
            {
                high = mid;
            }
        }

        return EvaluateSegment(x, high);
    }

    private static void Solve(
        double[] a,
        double[] sub,
        double[] diag,
        double[] sup,
        int n)
    {
        for (var i = 2; i <= n; i++)
        {
            sub[i] /= diag[i - 1];
            diag[i] -= sub[i] * sup[i - 1];
            a[i] -= sub[i] * a[i - 1];
        }

        a[n] /= diag[n];
        for (var i = n - 1; i >= 1; i--)
        {
            a[i] = (a[i] - (sup[i] * a[i + 1])) / diag[i];
        }
    }

    private void InitializeCoefficients(
        out double[] a,
        out double[] h)
    {
        var xs = Xs;
        var ys = Ys;
        var length = xs.Length;

        a = new double[length];
        h = new double[length];

        for (var i = 1; i < length; i++)
        {
            h[i] = xs[i] - xs[i - 1];
        }

        if (length <= 2)
        {
            return;
        }

        var sub = new double[length];
        var diag = new double[length];
        var sup = new double[length];

        for (var i = 1; i < length - 1; i++)
        {
            diag[i] = (h[i] + h[i + 1]) / 3.0;
            sup[i] = h[i + 1] / 6.0;
            sub[i] = h[i] / 6.0;
            a[i] = ((ys[i + 1] - ys[i]) / h[i + 1]) - ((ys[i] - ys[i - 1]) / h[i]);
        }

        Solve(a, sub, diag, sup, length - 2);
        a[length - 1] = 0.0;
    }

    private double InterpolateTwoPoints(
        double x,
        double x0,
        double y0,
        double x1,
        double y1)
    {
        if (x <= x0)
        {
            if (_outOfRange == OutOfRangeStrategy.Throw
                && x < x0)
            {
                throw new ArgumentOutOfRangeException(nameof(x), "x is out of range");
            }

            return _outOfRange == OutOfRangeStrategy.Extrapolate
                ? y0 + ((y1 - y0) * ((x - x0) / (x1 - x0)))
                : y0;
        }

        if (x >= x1)
        {
            if (_outOfRange == OutOfRangeStrategy.Throw
                && x > x1)
            {
                throw new ArgumentOutOfRangeException(nameof(x), "x is out of range");
            }

            return _outOfRange == OutOfRangeStrategy.Extrapolate
                ? y0 + ((y1 - y0) * ((x - x0) / (x1 - x0)))
                : y1;
        }

        var t = (x - x0) / (x1 - x0);
        return y0 + ((y1 - y0) * t);
    }

    private double HandleLeftOutOfRange(
        double x,
        double leftY)
    {
        if (_outOfRange == OutOfRangeStrategy.Throw)
        {
            throw new ArgumentOutOfRangeException(nameof(x), "x is out of range");
        }

        if (_outOfRange == OutOfRangeStrategy.Clamp)
        {
            return leftY;
        }

        return EvaluateSegment(x, 1);
    }

    private double HandleRightOutOfRange(
        double x,
        double rightY,
        int lastSegmentIndex)
    {
        if (_outOfRange == OutOfRangeStrategy.Throw)
        {
            throw new ArgumentOutOfRangeException(nameof(x), "x is out of range");
        }

        if (_outOfRange == OutOfRangeStrategy.Clamp)
        {
            return rightY;
        }

        return EvaluateSegment(x, lastSegmentIndex);
    }

    private double EvaluateSegment(
        double x,
        int gap)
    {
        var xs = Xs;
        var ys = Ys;
        var hGap = _h[gap];
        var x1 = x - xs[gap - 1];
        var x2 = hGap - x1;

        return ((((-_a[gap - 1] / 6.0 * (x2 + hGap) * x1) + ys[gap - 1]) * x2)
                + (((-_a[gap] / 6.0 * (x1 + hGap) * x2) + ys[gap]) * x1))
               / hGap;
    }
}
