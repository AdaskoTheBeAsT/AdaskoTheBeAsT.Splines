using AwesomeAssertions;
using Xunit;

namespace AdaskoTheBeAsT.Splines.UnitTests;

public class NumberPairTests
{
    [Fact]
    public void ShouldCreateProperNumberPair()
    {
        const double x = 1.5;
        const double y = 2.7;

        var pair = new NumberPair(x, y);

        pair.X.Should().Be(x);
        pair.Y.Should().Be(y);
    }

    [Fact]
    public void ShouldConvertToAndFromValueTuple()
    {
        const double x = 3.14;
        const double y = 2.71;

        var tuple = (x, y);
        var pair = NumberPair.FromValueTuple(tuple);
        var (d, d1) = pair.ToValueTuple();

        pair.X.Should().Be(x);
        pair.Y.Should().Be(y);
        d.Should().Be(x);
        d1.Should().Be(y);
    }
}
