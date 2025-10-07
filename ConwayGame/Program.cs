// See https://aka.ms/new-console-template for more information 
using ConwayGame;
class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Cellular Automata Playground";
        Console.CursorVisible = false;
        Console.BufferHeight = 200;
        Console.BufferWidth = 200;

        var playField = new PlayField();
        // Initialize the field with some live cells for demonstration
        playField.Field[1, 0] = new ConwayBactery(true);
        playField.Field[2, 1] = new ConwayBactery(true);
        playField.Field[0, 2] = new ConwayBactery(true);
        playField.Field[1, 2] = new ConwayBactery(true);
        playField.Field[2, 2] = new ConwayBactery(true);
        while (true)
        {

            playField.RenderFields();
            playField.NextGeneration();
            Thread.Sleep(100); // Slow down the simulation for visibility
        }
    }
}
