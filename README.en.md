[Русский](README.md) | **English**

# CS Design — Computer System Design with Given Parameters

A C# Windows Forms application that automates the coursework's calculations: computing the workload of request streams, the minimum required processor speed, choosing a service discipline, sizing a computer system's configuration (memory, external storage, channels), plotting charts, and synthesizing a system for a given response time or cost.

## Features

- **Input of source data** for five request streams (arrival rate λ, workload θ, coefficient of variation ν, allowed waiting time ω) in an editable table.
- **Minimum processor speed (Bmin) calculation** based on the auxiliary sums A, C, D, rounded to convenient values.
- **Priority matrix generation** for four service disciplines:
  - non-priority;
  - relative priority;
  - absolute priority;
  - mixed priority (automatically searches for the best combination of priorities that minimizes the penalty function F).
- **System characteristics calculation**: waiting time W, utilization p, total system load R, sojourn time u, waiting-time margin, probability of exceeding the allowed wait P, queue length L, and penalty function F — per request and in total.
- **Minimum configuration sizing (chapter 4)**: computation-stage workload, distribution of file accesses across hard-disk (HD) and tape (ST) storage, number of devices required by load and by capacity, number of selector channels, total response time, and system cost.
- **Charting**: waiting time W as a function of the input stream's arrival rate λ, as a function of the speed parameter B, and a comparison of all four service disciplines against each other (one chart per request stream).
- **System synthesis for a given response time** and **system synthesis for a given cost** (chapters 6–7 of the coursework) — finding the minimally sufficient configuration.

## Theoretical background

The coursework's task is to design a computer system serving 5 request streams with different arrival rates, workloads, and waiting-time requirements, choose a CPU service discipline, and select the minimum hardware configuration (processor speed, memory size, external storage, I/O channels) that satisfies given response-time and/or cost constraints.

Four service disciplines are considered:

| Discipline | Priority matrix `q[i,j]` |
|---|---|
| Non-priority | all zeros |
| Relative priority | 1, if request *i* has priority over request *j* |
| Absolute priority | 2, if request *i* has priority over request *j* |
| Mixed | a 1/2 combination found by search, minimizing the penalty function F |

## Repository contents

| File / folder | Purpose |
|---|---|
| `Form1.cs` | All application logic: calculations, priority-matrix construction, charts (`Form1` class, `SVKS` namespace) |
| `Form1.Designer.cs` | Auto-generated UI layout |
| `Program.cs` | Application entry point |
| `App.config` | Application configuration |
| `WindowsFormsApp1.csproj` / `WindowsFormsApp1.sln` | Visual Studio project/solution files |
| `Properties/` | Assembly info and related metadata |

## Requirements

- Windows
- .NET Framework and Visual Studio (this is a Windows Forms Application project)
- `System.Windows.Forms.DataVisualization.Charting` (included with .NET Framework, used for charting)

## Running the project

1. Open `WindowsFormsApp1.sln` in Visual Studio.
2. Build and run the project.
3. On the initial-data tab, set (or keep the defaults for) the five request streams' parameters and the value of B.
4. Click "Build Matrix" after selecting the desired service discipline.
5. Click "Calculate" — the results (W, R, L, F, etc.) will appear on the results tab.
6. Plot charts showing W vs. λ, W vs. B, or a comparison across service disciplines.
7. On the "Chapter 4" tab, run the minimum-configuration calculation (memory, storage devices, channels, response time, cost).

## Technologies

- C#, Windows Forms
- `System.Windows.Forms.DataVisualization.Charting` — charting
- LINQ (`System.Linq`) — array computations over the source data
