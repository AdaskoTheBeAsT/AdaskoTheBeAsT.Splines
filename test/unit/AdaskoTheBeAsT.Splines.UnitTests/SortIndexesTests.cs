using System;
using AwesomeAssertions;
using Xunit;

namespace AdaskoTheBeAsT.Splines.UnitTests;

public class SortIndexesTests
{
    [Fact]
    public void SortNumberPairIndexes_ShouldReturnIndexesThatSortPairsByXAscending()
    {
        var values = new[]
        {
            new NumberPair(3, 30),
            new NumberPair(1, 10),
            new NumberPair(2, 20),
        };

        var indexes = SortIndexes.SortNumberPairIndexes(values);

        indexes.Should().Equal(1, 2, 0);
        values[indexes[0]].X.Should().Be(1);
        values[indexes[1]].X.Should().Be(2);
        values[indexes[2]].X.Should().Be(3);
    }

    [Fact]
    public void SortNumberPairIndexes_ShouldReturnSequentialIndexesForAlreadySortedData()
    {
        var values = new[]
        {
            new NumberPair(1, 10),
            new NumberPair(2, 20),
            new NumberPair(3, 30),
        };

        var indexes = SortIndexes.SortNumberPairIndexes(values);

        indexes.Should().Equal(0, 1, 2);
    }

    [Fact]
    public void SortNumberPairIndexes_ShouldHandleReverseSortedData()
    {
        var values = new[]
        {
            new NumberPair(5, 50),
            new NumberPair(4, 40),
            new NumberPair(3, 30),
            new NumberPair(2, 20),
            new NumberPair(1, 10),
        };

        var indexes = SortIndexes.SortNumberPairIndexes(values);

        indexes.Should().Equal(4, 3, 2, 1, 0);
    }

    [Fact]
    public void SortNumberPairIndexes_ShouldHandleSingleElementAndEmptyArray()
    {
        SortIndexes.SortNumberPairIndexes(
                new[]
                {
                    new NumberPair(5, 50),
                })
            .Should()
            .Equal(0);
        SortIndexes.SortNumberPairIndexes([]).Should().BeEmpty();
    }

    [Fact]
    public void SortNumberPairIndexes_ShouldHandleNegativeAndFloatingPointValues()
    {
        var values = new[]
        {
            new NumberPair(0, 0),
            new NumberPair(-2.5, -20),
            new NumberPair(1.1, 10),
            new NumberPair(-1.2, -10),
        };

        var indexes = SortIndexes.SortNumberPairIndexes(values);

        values[indexes[0]].X.Should().Be(-2.5);
        values[indexes[1]].X.Should().Be(-1.2);
        values[indexes[2]].X.Should().Be(0);
        values[indexes[3]].X.Should().Be(1.1);
    }

    [Fact]
    public void SortNumberPairIndexes_ShouldMaintainStableSortForEqualXValues()
    {
        var values = new[]
        {
            new NumberPair(1, 10),
            new NumberPair(1, 20),
            new NumberPair(2, 30),
        };

        var indexes = SortIndexes.SortNumberPairIndexes(values);

        indexes.Should().Equal(0, 1, 2);
    }

    [Fact]
    public void SortNumberTupleIndexes_ShouldReturnIndexesThatSortTuplesByFirstElementAscending()
    {
        var values = new (double X, double Y)[]
        {
            (3, 30),
            (1, 10),
            (2, 20),
        };

        var indexes = SortIndexes.SortNumberTupleIndexes(values);

        indexes.Should().Equal(1, 2, 0);
        values[indexes[0]].X.Should().Be(1);
        values[indexes[1]].X.Should().Be(2);
        values[indexes[2]].X.Should().Be(3);
    }

    [Fact]
    public void SortNumberTupleIndexes_ShouldHandleReverseSortedSingleEmptyAndStableSort()
    {
        var reverse = new (double X, double Y)[]
        {
            (5, 50),
            (4, 40),
            (3, 30),
            (2, 20),
            (1, 10),
        };
        SortIndexes.SortNumberTupleIndexes(reverse).Should().Equal(4, 3, 2, 1, 0);

        SortIndexes.SortNumberTupleIndexes(
                new (double X, double Y)[]
                {
                    (5, 50),
                })
            .Should()
            .Equal(0);
        SortIndexes.SortNumberTupleIndexes([]).Should().BeEmpty();

        var equalX = new (double X, double Y)[]
        {
            (1, 10),
            (1, 20),
            (2, 30),
        };
        SortIndexes.SortNumberTupleIndexes(equalX).Should().Equal(0, 1, 2);
    }
}
