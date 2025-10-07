namespace ConwayGame;

public class ConwayBactery
{
    public bool IsAlive { get; private set; }

    public ConwayBactery(bool isAlive)
    {
        IsAlive = isAlive;
    }

    /// <summary>
    /// Determines the next state of the cell based on the number of live neighbours.
    /// </summary>
    /// <param name="liveNeighbours">Number of live neighbouring cells.</param>
    /// <returns>True if the cell will be alive in the next generation, otherwise false.</returns>
    public bool GetNextState(int liveNeighbours)
    {
        if (IsAlive)
        {
            if (liveNeighbours < 2) return false; // Underpopulation
            if (liveNeighbours == 2 || liveNeighbours == 3) return true; // Survival
            if (liveNeighbours > 3) return false; // Overpopulation
        }
        else
        {
            if (liveNeighbours == 3) return true; // Reproduction
        }
        return false;
    }

    /// <summary>
    /// Updates the cell's state for the next generation.
    /// </summary>
    /// <param name="liveNeighbours">Number of live neighbouring cells.</param>
    public void UpdateState(int liveNeighbours)
    {
        IsAlive = GetNextState(liveNeighbours);
    }
}
