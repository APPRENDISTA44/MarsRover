using System;
using System.Collections.Generic;
using MarsRoverApp;

namespace MarsRoverApp
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Mars Rover Simulation");

            // --- Grid size ---
            int maxX = 0, maxY = 0;
            while (true)
            {
                Console.Write("Enter grid size (e.g., 5x5): ");
                var gridInput = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(gridInput) && gridInput.Contains('x'))
                {
                    var parts = gridInput.Split('x');
                    if (parts.Length == 2 && int.TryParse(parts[0], out maxX) && int.TryParse(parts[1], out maxY))
                        break;
                }
                Console.WriteLine("Invalid grid format. Please use the format '5x5'.");
            }

            // --- Initial position ---
            int x = 0, y = 0;
            while (true)
            {
                Console.Write("Enter initial position (x y): ");
                var posInput = Console.ReadLine()?.Split(' ');

                if (posInput?.Length == 2 && int.TryParse(posInput[0], out x) && int.TryParse(posInput[1], out y))
                    break;

                Console.WriteLine("Invalid position. Please use the format '0 0'.");
            }

            // --- Initial direction ---
            char dir;
            while (true)
            {
                Console.Write("Enter initial direction (N/S/E/W): ");
                dir = char.ToUpper(Console.ReadKey().KeyChar);
                Console.WriteLine();

                if ("NSEW".Contains(dir))
                    break;

                Console.WriteLine("Invalid direction. Please enter N, S, E, or W.");
            }

            // --- Obstacles ---
            var obstacles = new HashSet<(int, int)>();
            while (true)
            {
                Console.Write("Enter obstacles (x,y;x,y) or leave blank: ");
                var obstacleInput = Console.ReadLine();

                try
                {
                    if (!string.IsNullOrWhiteSpace(obstacleInput))
                    {
                        foreach (var pair in obstacleInput.Split(';'))
                        {
                            var coords = pair.Split(',');
                            if (coords.Length == 2 &&
                                int.TryParse(coords[0], out int ox) &&
                                int.TryParse(coords[1], out int oy))
                            {
                                obstacles.Add((ox, oy));
                            }
                            else
                            {
                                throw new FormatException();
                            }
                        }
                    }
                    break;
                }
                catch
                {
                    Console.WriteLine("Invalid obstacle format. Example: 2,2;3,4");
                    obstacles.Clear();
                }
            }

            var rover = new Rover(x, y, dir, maxX, maxY, obstacles);

            // --- Command loop ---
            while (true)
            {
                Console.WriteLine("\nEnter commands (f,b,l,r) or 'q' to quit:");
                string commands = Console.ReadLine()?.ToLower() ?? "";

                if (commands == "q")
                {
                    Console.WriteLine("Exiting simulation. Goodbye!");
                    break;
                }

                if (string.IsNullOrWhiteSpace(commands))
                {
                    Console.WriteLine("No commands entered. Try again.");
                    continue;
                }

                bool valid = true;
                foreach (char c in commands)
                {
                    if (!"fblr".Contains(c))
                    {
                        Console.WriteLine($"Invalid command '{c}'. Allowed: f,b,l,r.");
                        valid = false;
                        break;
                    }
                }
                if (!valid) continue;

                var result = rover.Execute(commands);
                Console.WriteLine($"\nFinal position: ({result.X}, {result.Y}) facing {result.Direction}");
                Console.WriteLine(result.ObstacleDetected ? "Obstacle detected!" : "Path clear.");
            }
        }
    }
}
