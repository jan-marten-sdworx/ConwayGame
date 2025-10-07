using Xunit;
using ConwayGame;

namespace TestProject1;

public class UnitTest1
{
    // Helper to set up a PlayField with a single cell and its neighbors
    private PlayField SetupField(int x, int y, bool isAlive, params (int nx, int ny)[] liveNeighbours)
    {
        var field = new PlayField();
        // Clear field
        for (int iy = 0; iy < 128; iy++)
            for (int ix = 0; ix < 128; ix++)
                field.Field[ix, iy] = new ConwayBactery(false);

        field.Field[x, y] = new ConwayBactery(isAlive);
        foreach (var (nx, ny) in liveNeighbours)
            field.Field[nx, ny] = new ConwayBactery(true);
        return field;
    }

    [Theory]
    [InlineData(1, 1, true, new int[] { }, false)] // 0 neighbours
    [InlineData(1, 1, true, new[] { 0, 1 }, false)] // 1 neighbour
    public void LiveCell_Dies_WithFewerThanTwoNeighbours(int x, int y, bool isAlive, int[] neighbourXs, bool expected)
    {
        var neighbours = neighbourXs.Select(nx => (nx, y)).ToArray();
        var field = SetupField(x, y, isAlive, neighbours);
        field.NextGeneration();
        Assert.False(field.Field[x, y].IsAlive);
    }

    [Theory]
    [InlineData(1, 1, true, new[] { 0, 1, 2 }, true)] // 2 neighbours
    [InlineData(1, 1, true, new[] { 0, 1, 2, 1 }, true)] // 3 neighbours
    public void LiveCell_Lives_WithTwoOrThreeNeighbours(int x, int y, bool isAlive, int[] neighbourXs, bool expected)
    {
        var neighbours = neighbourXs.Select(nx => (nx, y)).ToArray();
        var field = SetupField(x, y, isAlive, neighbours);
        field.NextGeneration();
        Assert.True(field.Field[x, y].IsAlive);
    }

    [Theory]
    [InlineData(1, 1, false, new[] { 0, 1, 2 }, true)] // 3 neighbours
    public void DeadCell_BecomesLive_WithExactlyThreeNeighbours(int x, int y, bool isAlive, int[] neighbourXs, bool expected)
    {
        var neighbours = neighbourXs.Select(nx => (nx, y)).ToArray();
        var field = SetupField(x, y, isAlive, neighbours);
        field.NextGeneration();
        Assert.True(field.Field[x, y].IsAlive);
    }
}