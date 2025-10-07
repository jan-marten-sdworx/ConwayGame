using System.Text;

namespace ConwayGame;

public class PlayField
{
    public int Height = 128;
    public int Width = 128;

    // Field matrix 128x128
    public ConwayBactery[,] Field { get; private set; } = new ConwayBactery[128, 128];

    public PlayField()
    {
        // Initialize field with random live/dead cells for demonstration
        var rand = new Random();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                Field[x, y] = new ConwayBactery(rand.NextDouble() < 0.2); // ~20% alive
            }
        }
    }

    public void RenderFields()
    {
        var sb = new StringBuilder(Width * (Height + 1));
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                sb.Append(Field[x, y] != null && Field[x, y].IsAlive ? 'O' : '.');
            }
            sb.AppendLine();
        }
        Console.SetCursorPosition(0, 0);
        Console.Write(sb.ToString());
    }

    public void NextGeneration()
    {
        var nextField = new ConwayBactery[Width, Height];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int liveNeighbours = CountLiveNeighbours(x, y);
                bool isAlive = Field[x, y]?.IsAlive ?? false;
                bool nextState = Field[x, y] != null
                    ? Field[x, y].GetNextState(liveNeighbours)
                    : new ConwayBactery(false).GetNextState(liveNeighbours);
                nextField[x, y] = new ConwayBactery(nextState);
            }
        }

        Field = nextField;
    }

    private int CountLiveNeighbours(int x, int y)
    {
        int count = 0;
        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0) continue;
                int nx = x + dx;
                int ny = y + dy;
                if (nx >= 0 && nx < Width && ny >= 0 && ny < Height)
                {
                    if (Field[nx, ny]?.IsAlive == true)
                        count++;
                }
            }
        }
        return count;
    }
}
