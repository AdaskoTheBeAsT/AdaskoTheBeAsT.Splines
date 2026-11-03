using System;
using System.Collections.Generic;

namespace AdaskoTheBeAsT.Splines;

public sealed class MonotoneCubicHermiteInterpolation
    : SplineBase,
        ISpline
{
    private readonly double[] _c1s;
    private readonly double[] _c2s;
    private readonly double[] _c3s;
    private readonly OutOfRangeStrategy _outOfRange;

    public MonotoneCubicHermiteInterpolation(
        IReadOnlyList<NumberPair> values,
        SplineOptions options = null)
        : base(values)
    {
        _outOfRange = options?.OutOfRange ?? OutOfRangeStrategy.Extrapolate;
        InitializeCoefficients(out _c1s, out _c2s, out _c3s);
    }

    public MonotoneCubicHermiteInterpolation(
        ReadOnlySpan<NumberPair> values,
        SplineOptions options = null)
        : base(values)
    {
        _outOfRange = options?.OutOfRange ?? OutOfRangeStrategy.Extrapolate;
        InitializeCoefficients(out _c1s, out _c2s, out _c3s);
    }

    public MonotoneCubicHermiteInterpolation(
        IReadOnlyList<(double X, double Y)> values,
        SplineOptions options = null)
        : base(values)
    {
        _outOfRange = options?.OutOfRange ?? OutOfRangeStrategy.Extrapolate;
        InitializeCoefficients(out _c1s, out _c2s, out _c3s);
    }

    public MonotoneCubicHermiteInterpolation(
        ReadOnlySpan<(double X, double Y)> values,
        SplineOptions options = null)
        : base(values)
    {
        _outOfRange = options?.OutOfRange ?? OutOfRangeStrategy.Extrapolate;
        InitializeCoefficients(out _c1s, out _c2s, out _c3s);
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

        if (TryGetClampedOutOfRangeValue(x, xs, ys, out var clampedValue))
        {
            return clampedValue;
        }

        var i = FindSegmentIndex(xs, x, out var exactMatch);
        if (exactMatch)
        {
            return ys[i];
        }

        var diff = x - xs[i];
        var diffSq = diff * diff;
        return ys[i] + (_c1s[i] * diff) + (_c2s[i] * diffSq) + (_c3s[i] * diff * diffSq);
    }

    private bool TryGetClampedOutOfRangeValue(
        double x,
        ReadOnlySpan<double> xs,
        ReadOnlySpan<double> ys,
        out double clampedValue)
    {
        var length = xs.Length;
        if (x < xs[0])
        {
            if (_outOfRange == OutOfRangeStrategy.Throw)
            {
                throw new ArgumentOutOfRangeException(nameof(x), "x is out of range");
            }

            if (_outOfRange == OutOfRangeStrategy.Clamp)
            {
                clampedValue = ys[0];
                return true;
            }
        }

        if (x > xs[length - 1])
        {
            if (_outOfRange == OutOfRangeStrategy.Throw)
            {
                throw new ArgumentOutOfRangeException(nameof(x), "x is out of range");
            }

            if (_outOfRange == OutOfRangeStrategy.Clamp)
            {
                clampedValue = ys[length - 1];
                return true;
            }
        }

        clampedValue = 0.0;
        return false;
    }

    private int FindSegmentIndex(
        ReadOnlySpan<double> xs,
        double x,
        out bool exactMatch)
    {
        var lastIndex = xs.Length - 1;
        if (Math.Abs(x - xs[lastIndex]) <= double.Epsilon)
        {
            exactMatch = true;
            return lastIndex;
        }

        var low = 0;
        var high = _c3s.Length - 1;
        while (low <= high)
        {
            var mid = (low + high) >>> 1;
            var xHere = xs[mid];
            if (xHere < x)
            {
                low = mid + 1;
            }
            else if (xHere > x)
            {
                high = mid - 1;
            }
            else
            {
                exactMatch = true;
                return mid;
            }
        }

        exactMatch = false;
        return Math.Max(0, high);
    }

    private void InitializeCoefficients(
        out double[] c1s,
        out double[] c2s,
        out double[] c3s)
    {
        var xs = Xs;
        var ys = Ys;
        var length = xs.Length;

        if (length <= 1)
        {
            c1s = Array.Empty<double>();
            c2s = Array.Empty<double>();
            c3s = Array.Empty<double>();
            return;
        }

        var segmentCount = length - 1;
        var dxs = new double[segmentCount];
        var ms = new double[segmentCount];
        for (var i = 0; i < segmentCount; i++)
        {
            var dx = xs[i + 1] - xs[i];
            var dy = ys[i + 1] - ys[i];
            dxs[i] = dx;
            ms[i] = dy / dx;
        }

        c1s = new double[length];
        c1s[0] = ms[0];
        for (var i = 0; i < segmentCount - 1; i++)
        {
            var m = ms[i];
            var mNext = ms[i + 1];
            if (m * mNext <= 0.0)
            {
                c1s[i + 1] = 0.0;
            }
            else
            {
                var dx1 = dxs[i];
                var dxNext = dxs[i + 1];
                var common = dx1 + dxNext;
                c1s[i + 1] = (3.0 * common) / (((common + dxNext) / m) + ((common + dx1) / mNext));
            }
        }

        c1s[length - 1] = ms[segmentCount - 1];

        c2s = new double[segmentCount];
        c3s = new double[segmentCount];
        for (var i = 0; i < segmentCount; i++)
        {
            var c1 = c1s[i];
            var m2 = ms[i];
            var invDx = 1.0 / dxs[i];
            var common2 = c1 + c1s[i + 1] - m2 - m2;
            c2s[i] = (m2 - c1 - common2) * invDx;
            c3s[i] = common2 * invDx * invDx;
        }
    }
}
