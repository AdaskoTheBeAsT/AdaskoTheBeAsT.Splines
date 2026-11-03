using System.Runtime.InteropServices;

namespace AdaskoTheBeAsT.Splines;

[StructLayout(LayoutKind.Auto)]
public readonly record struct NumberPair(
    double X,
    double Y)
{
    public static NumberPair FromValueTuple((double X, double Y) tuple) => new NumberPair(tuple.X, tuple.Y);

    public (double X, double Y) ToValueTuple() => (X, Y);
}
