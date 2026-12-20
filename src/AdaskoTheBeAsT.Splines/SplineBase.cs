using System;
using System.Collections.Generic;

namespace AdaskoTheBeAsT.Splines;

public abstract class SplineBase
{
    private protected const string OutOfRangeMessage = "x is out of range";

    private readonly double[] _xs;
    private readonly double[] _ys;

    protected SplineBase(IReadOnlyList<NumberPair> values)
        : this(InputValidation.NormalizeAndValidate(values))
    {
    }

    protected SplineBase(ReadOnlySpan<NumberPair> values)
        : this(InputValidation.NormalizeAndValidate(values))
    {
    }

    protected SplineBase(IReadOnlyList<(double X, double Y)> values)
        : this(InputValidation.NormalizeAndValidate(values))
    {
    }

    protected SplineBase(ReadOnlySpan<(double X, double Y)> values)
        : this(InputValidation.NormalizeAndValidate(values))
    {
    }

    private SplineBase((double[] Xs, double[] Ys) normalized)
    {
        _xs = normalized.Xs;
        _ys = normalized.Ys;
    }

    protected ReadOnlySpan<double> Xs => _xs;

    protected ReadOnlySpan<double> Ys => _ys;
}
