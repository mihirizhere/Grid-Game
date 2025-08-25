using System;
using System.Collections.Generic;
using System.Linq;

namespace PathFinder
{
    public class Grid
    {
        private char[,] _grid;
        public int Rows { get; private set; }
        public int Cols { get; private set; }
        
        public Grid(List<string> gridLines)
        {
            if (gridLines == null || gridLines.Count == 0)
                throw new ArgumentException("Grid cannot be empty");
                
            ParseGrid(gridLines);
            ValidateGrid();
        }
        
        private void ParseGrid(List<string> gridLines)
        {
            Rows = gridLines.Count;
            
            // Parse each line and find the maximum number of columns
            var parsedRows = new List<char[]>();
            
            foreach (var line in gridLines)
            {
                var elements = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var row = new char[elements.Length];
                
                for (int i = 0; i < elements.Length; i++)
                {
                    var element = elements[i].ToLower();
                    if (element.Length == 1 && (element[0] == 'x' || element[0] == 'y' || element[0] == '0' || element[0] == '1'))
                    {
                        row[i] = element[0];
                    }
                    else
                    {
                        throw new ArgumentException($"Invalid grid element: '{elements[i]}'. Only 'x', 'y', '0', '1' are allowed.");
                    }
                }
                
                parsedRows.Add(row);
            }
            
            // Find maximum column count
            Cols = parsedRows.Max(row => row.Length);
            
            // Create the 2D array and fill it
            _grid = new char[Rows, Cols];
            
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Cols; col++)
                {
                    if (col < parsedRows[row].Length)
                        _grid[row, col] = parsedRows[row][col];
                    else
                        _grid[row, col] = '1'; // Fill missing cells as walls
                }
            }
        }
        
        private void ValidateGrid()
        {
            bool hasStart = false, hasGoal = false;
            
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Cols; col++)
                {
                    if (_grid[row, col] == 'x') hasStart = true;
                    if (_grid[row, col] == 'y') hasGoal = true;
                }
            }
            
            if (!hasStart) throw new ArgumentException("Grid must contain a start position 'x'");
            if (!hasGoal) throw new ArgumentException("Grid must contain a goal position 'y'");
        }
        
        public Position FindStart()
        {
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Cols; col++)
                {
                    if (_grid[row, col] == 'x')
                        return new Position(row, col);
                }
            }
            throw new InvalidOperationException("Start position not found");
        }
        
        public Position FindGoal()
        {
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Cols; col++)
                {
                    if (_grid[row, col] == 'y')
                        return new Position(row, col);
                }
            }
            throw new InvalidOperationException("Goal position not found");
        }
        
        public bool IsValidPosition(Position pos)
        {
            return pos.Row >= 0 && pos.Row < Rows && pos.Col >= 0 && pos.Col < Cols;
        }
        
        public bool IsWalkable(Position pos)
        {
            if (!IsValidPosition(pos)) return false;
            char cell = _grid[pos.Row, pos.Col];
            return cell == '0' || cell == 'x' || cell == 'y';
        }
        
        public char GetCell(Position pos)
        {
            if (!IsValidPosition(pos))
                throw new ArgumentOutOfRangeException("Position out of bounds");
            return _grid[pos.Row, pos.Col];
        }
        
        public void Display()
        {
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Cols; col++)
                {
                    Console.Write(_grid[row, col] + " ");
                }
                Console.WriteLine();
            }
        }
        
        public List<Position> GetNeighbors(Position pos)
        {
            var neighbors = new List<Position>();
            
            // Check 4 directions: up, right, down, left
            var directions = new[]
            {
                new Position(-1, 0), // up
                new Position(0, 1),  // right
                new Position(1, 0),  // down
                new Position(0, -1)  // left
            };
            
            foreach (var dir in directions)
            {
                var newPos = new Position(pos.Row + dir.Row, pos.Col + dir.Col);
                if (IsWalkable(newPos))
                {
                    neighbors.Add(newPos);
                }
            }
            
            return neighbors;
        }
    }
}