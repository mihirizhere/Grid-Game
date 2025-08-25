using System;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

namespace PathFinder
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your grid (press Enter twice when done):");
            Console.WriteLine("Example format:");
            Console.WriteLine("x 0 1 0");
            Console.WriteLine("0 0 1");
            Console.WriteLine("1 1 0 y 0");
            Console.WriteLine();

            // Read grid input
            var gridLines = new List<string>();
            string line;
            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                gridLines.Add(line.Trim());
            }

            if (gridLines.Count == 0)
            {
                Console.WriteLine("No grid provided!");
                return; 
            }

            try
            {
                var grid = new Grid(gridLines);

                Console.WriteLine("\nParsed Grid:");
                grid.Display();

                var startPos = grid.FindStart();
                var goalPos = grid.FindGoal();

                Console.WriteLine($"\nStart position (x): Row {startPos.Row}, Col {startPos.Col}");
                Console.WriteLine($"Goal position (y): Row {goalPos.Row}, Col {goalPos.Col}");

                // TODO: Add pathfinding logic here later
                Console.WriteLine("\nPathfinding logic will go here...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
    
    

