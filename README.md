# 🚀 Mars Rover Challenge

A console application simulating a Mars Rover moving on a 2D grid.  
The rover can move forward/backward, turn left/right, wrap around grid edges, and detect obstacles — exactly as described in the original challenge specification.

---

## 🧩 Requirements Implemented

| #   | Requirement                                                     | Implemented |
| --- | --------------------------------------------------------------- | ----------- |
| 1   | Given initial position (x, y) and facing direction (N, S, E, W) | ✅          |
| 2   | Receives a character array of commands                          | ✅          |
| 3   | Move forward/backward (`f`, `b`)                                | ✅          |
| 4   | Turn left/right (`l`, `r`)                                      | ✅          |
| 5   | Wrapping from one grid edge to the opposite                     | ✅          |
| 6   | Obstacle detection before each move                             | ✅          |
| 7   | Stop and report when obstacle is encountered                    | ✅          |

---

## ⚙️ Features

- 🧭 Interactive console input (grid size, position, direction, obstacles, commands)
- 🔁 Continuous command mode until you type `q` to quit
- 🌍 Spherical grid wrapping (e.g., going beyond the top brings you to the bottom)
- 🚧 Obstacle detection with immediate stop and report
- ✅ Unit-tested with **xUnit** (8 tests total)

---

## 🏗️ Project Structure

```
MarsRover/
├── MarsRoverApp/          # Main application
│   ├── Rover.cs           # Core logic (movement, rotation, wrapping, obstacles)
│   ├── Program.cs         # Console interface & input validation
│   └── MarsRover.csproj
│
├── MarsRover.Tests/       # xUnit test project
│   ├── MarsRoverTests.cs  # Unit tests for all behaviors
│   └── MarsRover.Tests.csproj
│
└── MarsRover.sln          # Solution file
```

---

## 🧠 Example Run

```
🚀 Mars Rover Simulation
Enter grid size (e.g., 5x5): 5x5
Enter initial position (x y): 0 0
Enter initial direction (N/S/E/W): N
Enter obstacles (x,y;x,y) or leave blank: 2,2;3,4

Enter commands (f,b,l,r) or 'q' to quit:
ffrfflbb

🚧 Obstacle detected at (2,2). Stopping.
Final position: (1,2) facing N
Obstacle detected 🚧
```

---

## 🧪 Run Tests

Make sure all dependencies are restored, then run:

```bash
dotnet test
```

Output:

```
Test run for MarsRover.Tests.dll (.NETCoreApp,Version=v8.0)
Passed!  - Failed: 0, Passed: 8, Skipped: 0, Total: 8
```

---

## 🧰 Technologies Used

- **C# .NET 8.0**
- **xUnit** for unit testing
- **Visual Studio 2022 / VS Code**
- No external dependencies beyond .NET SDK

---

## 💬 Notes

- A grid declared as `5x5` represents **5 valid cells** per axis → coordinates 0–4.
- Wrapping ensures the rover moves continuously across edges (planet = sphere).
- Obstacle detection occurs _before_ each move; if detected, the rover halts immediately.
