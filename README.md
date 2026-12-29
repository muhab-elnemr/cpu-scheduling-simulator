# CPU scheduling simulator

A Windows Forms application in C# that simulates four CPU scheduling algorithms and shows the result in a results table and a Gantt chart.

The algorithms:

- First Come First Serve
- Shortest Job First
- Round Robin, with a time quantum field that appears when the algorithm is selected
- Priority scheduling, non-preemptive

For every process the program computes the start time, completion time, turnaround time and waiting time, and it draws the Gantt chart from the same schedule.

## Files

- `WindowsFormsApp4.sln` - the Visual Studio solution.
- `WindowsFormsApp4/Form1.cs` - the four algorithm implementations, the input and output grid handling, and the Gantt chart drawing.
- `WindowsFormsApp4/Form1.Designer.cs` - the form layout.
- `WindowsFormsApp4/Program.cs` - the entry point.
- `WindowsFormsApp4/WindowsFormsApp4.csproj`, `App.config`, `Properties/` - the project file and settings.

## Running

Open the solution in Visual Studio on Windows and run it. Enter the processes in the input grid, choose an algorithm, and press Calculate.
