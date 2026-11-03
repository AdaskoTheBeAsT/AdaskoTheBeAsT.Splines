using System;
using System.Collections.Generic;

namespace AdaskoTheBeAsT.Splines;

public static class InputValidation
{
    public static (double[] Xs, double[] Ys) NormalizeAndValidate(IReadOnlyList<NumberPair> values)
    {
        if (values == null)
        {
            throw new SplineInputException(SplineErrorCode.InvalidFormat);
        }

        if (values.Count == 0)
        {
            throw new SplineInputException(SplineErrorCode.EmptyInput);
        }

        var count = values.Count;
        var xs = new double[count];
        var ys = new double[count];
        var isSorted = true;

        for (var i = 0; i < count; i++)
        {
            var pair = values[i];
            if (!double.IsFinite(pair.X)
                || !double.IsFinite(pair.Y))
            {
                throw new SplineInputException(SplineErrorCode.NonFinite);
            }

            if (i > 0
                && pair.X <= xs[i - 1])
            {
                isSorted = false;
            }

            xs[i] = pair.X;
            ys[i] = pair.Y;
        }

        if (isSorted)
        {
            return (xs, ys);
        }

        var indexes = SortIndexes.SortNumberPairIndexes(values);
        for (var i = 0; i < count; i++)
        {
            var pair = values[indexes[i]];
            xs[i] = pair.X;
            ys[i] = pair.Y;
            if (i > 0
                && xs[i] <= xs[i - 1])
            {
                throw new SplineInputException(SplineErrorCode.NonIncreasingX);
            }
        }

        return (xs, ys);
    }

    public static (double[] Xs, double[] Ys) NormalizeAndValidate(ReadOnlySpan<NumberPair> values)
    {
        if (values.IsEmpty)
        {
            throw new SplineInputException(SplineErrorCode.EmptyInput);
        }

        var count = values.Length;
        var xs = new double[count];
        var ys = new double[count];
        var isSorted = true;

        for (var i = 0; i < count; i++)
        {
            var pair = values[i];
            if (!double.IsFinite(pair.X)
                || !double.IsFinite(pair.Y))
            {
                throw new SplineInputException(SplineErrorCode.NonFinite);
            }

            if (i > 0
                && pair.X <= xs[i - 1])
            {
                isSorted = false;
            }

            xs[i] = pair.X;
            ys[i] = pair.Y;
        }

        if (isSorted)
        {
            return (xs, ys);
        }

        var indexes = SortIndexes.SortNumberPairIndexes(values);
        for (var i = 0; i < count; i++)
        {
            var pair = values[indexes[i]];
            xs[i] = pair.X;
            ys[i] = pair.Y;
            if (i > 0
                && xs[i] <= xs[i - 1])
            {
                throw new SplineInputException(SplineErrorCode.NonIncreasingX);
            }
        }

        return (xs, ys);
    }

    public static (double[] Xs, double[] Ys) NormalizeAndValidate(IReadOnlyList<(double X, double Y)> values)
    {
        if (values == null)
        {
            throw new SplineInputException(SplineErrorCode.InvalidFormat);
        }

        if (values.Count == 0)
        {
            throw new SplineInputException(SplineErrorCode.EmptyInput);
        }

        var count = values.Count;
        var xs = new double[count];
        var ys = new double[count];
        var isSorted = true;

        for (var i = 0; i < count; i++)
        {
            var tuple = values[i];
            if (!double.IsFinite(tuple.X)
                || !double.IsFinite(tuple.Y))
            {
                throw new SplineInputException(SplineErrorCode.NonFinite);
            }

            if (i > 0
                && tuple.X <= xs[i - 1])
            {
                isSorted = false;
            }

            xs[i] = tuple.X;
            ys[i] = tuple.Y;
        }

        if (isSorted)
        {
            return (xs, ys);
        }

        var indexes = SortIndexes.SortNumberTupleIndexes(values);
        for (var i = 0; i < count; i++)
        {
            var tuple = values[indexes[i]];
            xs[i] = tuple.X;
            ys[i] = tuple.Y;
            if (i > 0
                && xs[i] <= xs[i - 1])
            {
                throw new SplineInputException(SplineErrorCode.NonIncreasingX);
            }
        }

        return (xs, ys);
    }

    public static (double[] Xs, double[] Ys) NormalizeAndValidate(ReadOnlySpan<(double X, double Y)> values)
    {
        if (values.IsEmpty)
        {
            throw new SplineInputException(SplineErrorCode.EmptyInput);
        }

        var count = values.Length;
        var xs = new double[count];
        var ys = new double[count];
        var isSorted = true;

        for (var i = 0; i < count; i++)
        {
            var tuple = values[i];
            if (!double.IsFinite(tuple.X)
                || !double.IsFinite(tuple.Y))
            {
                throw new SplineInputException(SplineErrorCode.NonFinite);
            }

            if (i > 0
                && tuple.X <= xs[i - 1])
            {
                isSorted = false;
            }

            xs[i] = tuple.X;
            ys[i] = tuple.Y;
        }

        if (isSorted)
        {
            return (xs, ys);
        }

        var indexes = SortIndexes.SortNumberTupleIndexes(values);
        for (var i = 0; i < count; i++)
        {
            var tuple = values[indexes[i]];
            xs[i] = tuple.X;
            ys[i] = tuple.Y;
            if (i > 0
                && xs[i] <= xs[i - 1])
            {
                throw new SplineInputException(SplineErrorCode.NonIncreasingX);
            }
        }

        return (xs, ys);
    }
}
