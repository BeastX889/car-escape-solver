// CarEscapeSolverExample.cs - drop on any GameObject and press Play to see the solver work.
// MIT License, see LICENSE.
using UnityEngine;

namespace LumioLab.CarEscape
{
    public class CarEscapeSolverExample : MonoBehaviour
    {
        [TextArea(4, 12)]
        public string level =
            "^.C...\n" +
            "A.v<DD\n" +
            ".#....\n" +
            "BB>..E\n" +
            "...^.v\n" +
            "...F..";

        void Start()
        {
            var (w, h, vehicles, blocked) = CarEscapeSolver.Parse(level.Replace("\r", "").Split('\n'));
            var order = CarEscapeSolver.Solve(w, h, vehicles, blocked, out int rounds);
            if (order == null)
                Debug.Log($"[CarEscape] {w}x{h}, {vehicles.Count} vehicles: NOT solvable (some vehicles block each other in a loop).");
            else
                Debug.Log($"[CarEscape] {w}x{h}, {vehicles.Count} vehicles: solvable in {rounds} rounds. Tap order: {string.Join(", ", order)}");
        }
    }
}
