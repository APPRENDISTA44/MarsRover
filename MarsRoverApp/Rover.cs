using System;
using System.Collections.Generic;

namespace MarsRoverApp
{
    public class Rover
    {
        private int _x, _y;
        private char _direction;
        private readonly int _maxX, _maxY;
        private readonly HashSet<(int, int)> _obstacles;

        public Rover(int x, int y, char direction, int maxX, int maxY, HashSet<(int, int)> obstacles = null)
        {
            _x = x;
            _y = y;
            _direction = direction;
            _maxX = maxX;
            _maxY = maxY;
            _obstacles = obstacles ?? new HashSet<(int, int)>();
        }

        public (int X, int Y, char Direction, bool ObstacleDetected) Execute(string commands)
        {
            foreach (var cmd in commands)
            {
                int nextX = _x;
                int nextY = _y;

                switch (cmd)
                {
                    case 'f': (nextX, nextY) = Move(1); break;
                    case 'b': (nextX, nextY) = Move(-1); break;
                    case 'l': _direction = TurnLeft(_direction); continue;
                    case 'r': _direction = TurnRight(_direction); continue;
                    default:
                        Console.WriteLine($"Invalid command '{cmd}' ignored.");
                        continue;
                }

                // Wrapping logic (sphere effect) — 5x5 means 5 valid cells: 0–4
                nextX = (nextX + _maxX) % _maxX;
                nextY = (nextY + _maxY) % _maxY;


                // Check obstacles
                if (_obstacles.Contains((nextX, nextY)))
                {
                    Console.WriteLine($"Obstacle detected at ({nextX}, {nextY}). Stopping.");
                    return (_x, _y, _direction, true);
                }

                _x = nextX;
                _y = nextY;
            }

            return (_x, _y, _direction, false);
        }

        private (int, int) Move(int step)
        {
            return _direction switch
            {
                'N' => (_x, _y + step),
                'S' => (_x, _y - step),
                'E' => (_x + step, _y),
                'W' => (_x - step, _y),
                _ => (_x, _y)
            };
        }

        private static char TurnLeft(char dir) => dir switch
        {
            'N' => 'W',
            'W' => 'S',
            'S' => 'E',
            'E' => 'N',
            _ => dir
        };

        private static char TurnRight(char dir) => dir switch
        {
            'N' => 'E',
            'E' => 'S',
            'S' => 'W',
            'W' => 'N',
            _ => dir
        };
    }
}
