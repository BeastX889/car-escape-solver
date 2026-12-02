# Car Escape Solver (free sample)

A small, dependency-free C# solver for car-escape / parking-jam puzzles, by LumioLab.
MIT licensed: use it in any project, commercial or not.

## What it does

Give it a grid, the blocked cells and a list of vehicles (head cell, facing, length). It tells you:

- whether the level can be cleared at all,
- a winning tap order,
- how many "rounds" of exits it takes, which works well as a difficulty number.

Rules modelled: a tapped vehicle drives forward in the direction it faces and leaves the board
if nothing is in its way; otherwise it stays put. The level is cleared when every vehicle has left.

Because a vehicle leaving can never block anyone else, the solver doesn't need to search. It
removes every vehicle that can leave, repeats, and stops when the board is empty (solvable) or
when nothing can move (a loop of vehicles blocking each other, so unsolvable). That is
O(rounds x vehicles x board size), fast enough to check thousands of generated levels in the editor.

## Files

| File | What it is |
| --- | --- |
| `CarEscapeSolver.cs` | The solver. Plain C# with no `UnityEngine` dependency, so it also runs in tests or on a server. |
| `CarEscapeSolverExample.cs` | A MonoBehaviour that parses a text level and logs the result. |
| `LICENSE` | MIT. |

## Use it in Unity

1. Copy both `.cs` files anywhere under `Assets/`.
2. Add `CarEscapeSolverExample` to a GameObject and press Play. The Console shows:
   `6x6, 6 vehicles: solvable in 5 rounds. Tap order: ...`
3. Edit the level text in the Inspector to try your own boards.

From code:

```csharp
using LumioLab.CarEscape;

var cars = new List<Vehicle> {
    new Vehicle(1, 0, Facing.Right, 2),   // head at (1,0), facing right, body trails back to (0,0)
    new Vehicle(3, 0, Facing.Left, 2),    // nose to nose with the first one
};
bool ok = CarEscapeSolver.IsSolvable(5, 3, cars);   // false: they block each other
```

Text levels (top row first): `.` empty, `#` blocked, `^ > v <` a vehicle's head and direction,
and a letter (any except `v`) for its body cells, directly behind the head.

## Want the whole game?

This sample is the core idea from **Unjam! Car Escape Puzzle**, a complete Unity 6 template with
150 solver-checked levels, a Level Editor window, hint and crane boosters, a shop, daily rewards and
AdMob + IAP hooks:

**https://www.codester.com/items/74870/unjam-car-escape-puzzle-for-unity-6**

Play the web demo first: https://beastx889.github.io/unjam-demo/
