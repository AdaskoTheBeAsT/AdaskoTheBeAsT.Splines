using System;
using System.Collections.Generic;

namespace AdaskoTheBeAsT.Splines;

public static class SortIndexes
{
    public static int[] SortNumberPairIndexes(IReadOnlyList<NumberPair> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        var count = values.Count;
        if (count == 0)
        {
            return Array.Empty<int>();
        }

        var indexes = new int[count];
        for (var i = 0; i < count; i++)
        {
            indexes[i] = i;
        }

        Array.Sort(
            indexes,
            (
                a,
                b) =>
            {
                var cmp = values[a].X.CompareTo(values[b].X);
                return cmp != 0 ? cmp : a.CompareTo(b);
            });

        return indexes;
    }

    public static int[] SortNumberPairIndexes(ReadOnlySpan<NumberPair> values)
    {
        var count = values.Length;
        if (count == 0)
        {
            return Array.Empty<int>();
        }

        var copy = values.ToArray();
        var indexes = new int[count];
        for (var i = 0; i < count; i++)
        {
            indexes[i] = i;
        }

        Array.Sort(
            indexes,
            (
                a,
                b) =>
            {
                var cmp = copy[a].X.CompareTo(copy[b].X);
                return cmp != 0 ? cmp : a.CompareTo(b);
            });

        return indexes;
    }

    public static int[] SortNumberTupleIndexes(IReadOnlyList<(double X, double Y)> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        var count = values.Count;
        if (count == 0)
        {
            return Array.Empty<int>();
        }

        var indexes = new int[count];
        for (var i = 0; i < count; i++)
        {
            indexes[i] = i;
        }

        Array.Sort(
            indexes,
            (
                a,
                b) =>
            {
                var cmp = values[a].X.CompareTo(values[b].X);
                return cmp != 0 ? cmp : a.CompareTo(b);
            });

        return indexes;
    }

    public static int[] SortNumberTupleIndexes(ReadOnlySpan<(double X, double Y)> values)
    {
        var count = values.Length;
        if (count == 0)
        {
            return Array.Empty<int>();
        }

        var copy = values.ToArray();
        var indexes = new int[count];
        for (var i = 0; i < count; i++)
        {
            indexes[i] = i;
        }

        Array.Sort(
            indexes,
            (
                a,
                b) =>
            {
                var cmp = copy[a].X.CompareTo(copy[b].X);
                return cmp != 0 ? cmp : a.CompareTo(b);
            });

        return indexes;
    }
}
