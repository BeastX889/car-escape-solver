// CarEscapeSolver.cs - a small, dependency-free solver for car-escape ("parking jam") puzzles.
// MIT License, see LICENSE. Plain C#: works in Unity (any version with C# 7.3+) and outside it.
//
// Rules it models:
//   * The board is a W x H grid. Some cells may be blocked (cones, walls).
//   * Each vehicle is a straight 1 x N strip that faces one of four directions.
//   * Tapping a vehicle makes it drive forward in its facing direction. If the path to the
//     edge of the board is clear it leaves the board; otherwise it stays (a "bump").
//   * The level is cleared when every vehicle has left.
//
// Key fact: removing a vehicle can never block another one. So if any vehicle can leave,
// letting it leave never hurts, and the greedy loop "remove everything that can leave,
// repeat" decides solvability exactly. No search tree is needed.

using System;
using System.Collections.Generic;

namespace LumioLab.CarEscape
{
    public enum Facing { Up, Right, Down, Left }

    [Serializable]
    public struct Vehicle
    {
        public int X, Y;        // the HEAD cell (the front bumper)
        public Facing Dir;
        public int Length;      // cells, 1..4

        public Vehicle(int x, int y, Facing dir, int length) { X = x; Y = y; Dir = dir; Length = length; }

        public static void Step(Facing d, out int dx, out int dy)
        {
            dx = d == Facing.Right ? 1 : d == Facing.Left ? -1 : 0;
            dy = d == Facing.Up ? 1 : d == Facing.Down ? -1 : 0;   // y grows upwards
        }

        /// <summary>Every cell the vehicle covers, head first (the body trails behind the head).</summary>
        public IEnumerable<(int x, int y)> Cells()
        {
            Step(Dir, out int dx, out int dy);
            for (int i = 0; i < Length; i++) yield return (X - dx * i, Y - dy * i);
        }
    }

    public class CarEscapeBoard
    {
        const int Empty = -1, Blocked = -2;
        public readonly int Width, Height;
        readonly int[,] grid;
        readonly Dictionary<int, Vehicle> vehicles = new Dictionary<int, Vehicle>();

        public int Count => vehicles.Count;

        public CarEscapeBoard(int width, int height, IList<Vehicle> list, IEnumerable<(int x, int y)> blocked = null)
        {
            Width = width; Height = height;
            grid = new int[width, height];
            for (int x = 0; x < width; x++) for (int y = 0; y < height; y++) grid[x, y] = Empty;
            if (blocked != null) foreach (var c in blocked) grid[c.x, c.y] = Blocked;
            for (int i = 0; i < list.Count; i++)
            {
                foreach (var c in list[i].Cells())
                {
                    if (!Inside(c.x, c.y)) throw new ArgumentException($"vehicle {i} sticks out of the board at {c}");
                    if (grid[c.x, c.y] != Empty) throw new ArgumentException($"vehicle {i} overlaps something at {c}");
                    grid[c.x, c.y] = i;
                }
                vehicles[i] = list[i];
            }
        }

        public bool Inside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        /// <summary>True if nothing stands between the vehicle's head and the board edge.</summary>
        public bool CanLeave(int id)
        {
            var v = vehicles[id];
            Vehicle.Step(v.Dir, out int dx, out int dy);
            for (int x = v.X + dx, y = v.Y + dy; Inside(x, y); x += dx, y += dy)
                if (grid[x, y] != Empty) return false;
            return true;
        }

        public void Remove(int id)
        {
            foreach (var c in vehicles[id].Cells()) grid[c.x, c.y] = Empty;
            vehicles.Remove(id);
        }

        public List<int> Leavers()
        {
            var list = new List<int>();
            foreach (var id in vehicles.Keys) if (CanLeave(id)) list.Add(id);
            list.Sort();
            return list;
        }
    }

    public static class CarEscapeSolver
    {
        /// <summary>
        /// A winning tap order (vehicle indices), or null if the level can't be cleared.
        /// "rounds" is how many waves of simultaneous exits it takes: a handy difficulty number.
        /// </summary>
        public static List<int> Solve(int width, int height, IList<Vehicle> vehicles,
                                      IEnumerable<(int x, int y)> blocked, out int rounds)
        {
            var board = new CarEscapeBoard(width, height, vehicles, blocked);
            var order = new List<int>();
            rounds = 0;
            while (board.Count > 0)
            {
                var free = board.Leavers();
                if (free.Count == 0) { rounds = -1; return null; }   // a loop of vehicles blocking each other
                foreach (var id in free) { board.Remove(id); order.Add(id); }
                rounds++;
            }
            return order;
        }

        public static bool IsSolvable(int width, int height, IList<Vehicle> vehicles, IEnumerable<(int x, int y)> blocked = null)
            => Solve(width, height, vehicles, blocked, out _) != null;

        /// <summary>
        /// Builds a level from rows of text, top row first:
        ///   '.' empty, '#' blocked (a cone), '^' '>' 'v' '<' a vehicle's head and the way it faces,
        ///   a letter (any except 'v') for its body cells, directly behind the head.
        /// Example: a 2-cell car A facing up and a 3-cell bus B facing right.
        ///   "^..."
        ///   "A.#."
        ///   "BB>."
        /// Give vehicles that sit nose-to-tail in a line different body letters.
        /// </summary>
        public static (int width, int height, List<Vehicle> vehicles, List<(int x, int y)> blocked) Parse(params string[] rows)
        {
            int h = rows.Length, w = rows[0].Length;
            var vehicles = new List<Vehicle>();
            var blocked = new List<(int x, int y)>();
            char At(int x, int y) => Inside(x, y) ? rows[h - 1 - y][x] : '\0';
            bool Inside(int x, int y) => x >= 0 && y >= 0 && x < w && y < h;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    char ch = At(x, y);
                    if (ch == '#') { blocked.Add((x, y)); continue; }
                    int d = "^>v<".IndexOf(ch);
                    if (d < 0) continue;
                    var dir = (Facing)d;
                    Vehicle.Step(dir, out int dx, out int dy);
                    char body = At(x - dx, y - dy);
                    int len = 1;
                    if (char.IsLetter(body) && body != 'v')
                        while (At(x - dx * len, y - dy * len) == body) len++;
                    vehicles.Add(new Vehicle(x, y, dir, len));
                }
            return (w, h, vehicles, blocked);
        }
    }
}
