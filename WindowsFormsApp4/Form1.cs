using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            //InitializeComponent();
            InitializeComponent();
            labelTimeQuantum.Visible = false;
            textBoxQuantum.Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxAlgorithm.Items.Add("First Come First Serve (FCFS)");
            comboBoxAlgorithm.Items.Add("Shortest Job First (SJF)");
            comboBoxAlgorithm.Items.Add("Round Robin (RR)");
            comboBoxAlgorithm.Items.Add("Priority Scheduling (Non-Preemptive)");

            textBoxQuantum.Visible = false;
            labelTimeQuantum.Visible = false;

            // Add DataGridView columns
            dataGridViewInput.Columns.Add("ColumnProcessName", "Process Name");
            dataGridViewInput.Columns.Add("ColumnArrivalTime", "Arrival Time");
            dataGridViewInput.Columns.Add("ColumnBurstTime", "Burst Time");

            dataGridViewResults.Columns.Add("ColumnProcessName", "Process Name");
            dataGridViewResults.Columns.Add("ColumnArrivalTime", "Arrival Time");
            dataGridViewResults.Columns.Add("ColumnBurstTime", "Burst Time");
            dataGridViewResults.Columns.Add("ColumnStartTime", "Start Time");
            dataGridViewResults.Columns.Add("ColumnCompletionTime", "Completion Time");
            dataGridViewResults.Columns.Add("ColumnTurnaroundTime", "Turnaround Time");
            dataGridViewResults.Columns.Add("ColumnWaitingTime", "Waiting Time");
        }


        private void CalculateFCFS(List<Process> processes)
        {
            int currentTime = 0;
            foreach (var process in processes.OrderBy(p => p.ArrivalTime))
            {
                process.StartTime = Math.Max(currentTime, process.ArrivalTime);
                process.CompletionTime = process.StartTime + process.BurstTime;
                process.TurnaroundTime = process.CompletionTime - process.ArrivalTime;
                process.WaitingTime = process.TurnaroundTime - process.BurstTime;
                currentTime = process.CompletionTime;
            }
        }

        private void CalculateSJF(List<Process> processes)
        {
            // Sort processes by burst time (shortest first)
            processes = processes.OrderBy(p => p.BurstTime).ToList();

            int currentTime = 0;

            foreach (var process in processes)
            {
                // Set the start time for the process
                process.StartTime = currentTime;

                // Completion time is start time + burst time
                process.CompletionTime = process.StartTime + process.BurstTime;

                // Turnaround time = Completion time - Arrival time
                process.TurnaroundTime = process.CompletionTime - process.ArrivalTime;

                // Waiting time = Turnaround time - Burst time
                process.WaitingTime = process.TurnaroundTime - process.BurstTime;

                // Update current time
                currentTime = process.CompletionTime;
            }
        }


        private void CalculateRR(List<Process> processes, int quantum)
        {
            // Assuming processes are sorted by arrival time
            Queue<Process> queue = new Queue<Process>(processes);
            int currentTime = 0;

            // Keep track of processes left to execute
            List<Process> remainingProcesses = new List<Process>(processes);

            while (remainingProcesses.Count > 0)
            {
                Process currentProcess = queue.Dequeue();
                if (currentProcess.BurstTime > quantum)
                {
                    // Process did not finish within the quantum, re-enqueue it
                    currentProcess.BurstTime -= quantum;
                    queue.Enqueue(currentProcess);
                    currentTime += quantum;
                }
                else
                {
                    // Process finishes within the quantum
                    currentTime += currentProcess.BurstTime;
                    currentProcess.CompletionTime = currentTime;
                    currentProcess.TurnaroundTime = currentProcess.CompletionTime - currentProcess.ArrivalTime;
                    currentProcess.WaitingTime = currentProcess.TurnaroundTime - currentProcess.BurstTime;

                    remainingProcesses.Remove(currentProcess);
                }

                // Update the start time of processes
                currentProcess.StartTime = currentTime - currentProcess.BurstTime;
            }
        }

        private void CalculatePreemptivePriority(List<Process> processes)
        {
            // Sort by arrival time and priority (higher priority first)
            processes = processes.OrderBy(p => p.ArrivalTime).ThenBy(p => p.Priority).ToList();

            int currentTime = 0;
            List<Process> readyQueue = new List<Process>();

            while (processes.Count > 0 || readyQueue.Count > 0)
            {
                // Add all processes that have arrived to the ready queue
                foreach (var process in processes.Where(p => p.ArrivalTime <= currentTime))
                {
                    readyQueue.Add(process);
                }

                // Remove processes that have arrived by current time
                processes.RemoveAll(p => p.ArrivalTime <= currentTime);

                if (readyQueue.Count > 0)
                {
                    // Sort the queue by priority (higher priority first)
                    var currentProcess = readyQueue.OrderBy(p => p.Priority).First();
                    readyQueue.Remove(currentProcess);

                    // Set the start time, completion time and calculate turnaround/waiting time
                    currentProcess.StartTime = currentTime;
                    currentTime += currentProcess.BurstTime;
                    currentProcess.CompletionTime = currentTime;
                    currentProcess.TurnaroundTime = currentProcess.CompletionTime - currentProcess.ArrivalTime;
                    currentProcess.WaitingTime = currentProcess.TurnaroundTime - currentProcess.BurstTime;
                }
                else
                {
                    currentTime++;
                }
            }
        }





        public class Process
        {
            public string Name { get; set; }
            public int ArrivalTime { get; set; }
            public int BurstTime { get; set; }
            public int Priority { get; set; }
            public int StartTime { get; set; }
            public int CompletionTime { get; set; }
            public int TurnaroundTime { get; set; }
            public int WaitingTime { get; set; }
        }

        private List<Process> GetProcessesFromInput()
        {
            var processes = new List<Process>();
            foreach (DataGridViewRow row in dataGridViewInput.Rows) // Adjust for your DataGridView name
            {
                if (!row.IsNewRow) // Skip the new row placeholder in DataGridView
                {
                    var process = new Process
                    {
                        Name = row.Cells["ColumnProcessName"].Value.ToString(),
                        ArrivalTime = Convert.ToInt32(row.Cells["ColumnArrivalTime"].Value),
                        BurstTime = Convert.ToInt32(row.Cells["ColumnBurstTime"].Value)
                    };
                    processes.Add(process);
                }
            }
            return processes;
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Optional: Add logic for what happens when the PictureBox is clicked
        }

        private void dataGridViewResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional: Add logic for cell click, if needed
        }



        private void pictureBoxGanttChart_Click(List<Process> processes)
        {
            Graphics g = pictureBoxGanttChart.CreateGraphics();
            g.Clear(Color.White);

            int x = 10, y = 20;
            foreach (var process in processes)
            {
                int width = process.BurstTime * 20;
                g.DrawRectangle(Pens.Black, x, y, width, 50);
                g.FillRectangle(Brushes.LightBlue, x, y, width, 50);
                g.DrawString(process.Name, new Font("Arial", 12), Brushes.Black, x + width / 4, y + 15);
                x += width;
            }
        }

        private void CalculateScheduling(List<Process> processes)
        {
            processes = processes.OrderBy(p => p.ArrivalTime).ToList(); // Sort by arrival time

            int currentTime = 0;
            foreach (var process in processes)
            {
                process.StartTime = Math.Max(currentTime, process.ArrivalTime);
                process.CompletionTime = process.StartTime + process.BurstTime;
                process.TurnaroundTime = process.CompletionTime - process.ArrivalTime;
                process.WaitingTime = process.TurnaroundTime - process.BurstTime;

                currentTime = process.CompletionTime; // Update current time
            }
        }


        private void DrawGanttChart(List<Process> processes)
        {
            Graphics g = pictureBoxGanttChart.CreateGraphics(); // Update the PictureBox name if necessary
            g.Clear(Color.Black); // Set background color to black

            int x = 10, y = 20; // Starting position for the Gantt chart
            foreach (var process in processes)
            {
                int width = process.BurstTime * 20; // Width scaled by burst time
                g.DrawRectangle(Pens.White, x, y, width, 50); // Draw rectangle in white
                g.FillRectangle(Brushes.Black, x + 1, y + 1, width - 1, 49); // Fill rectangle with black

                // Draw process name in red
                g.DrawString(process.Name, new Font("Arial", 10, FontStyle.Bold), Brushes.Red, x + 5, y + 15);

                x += width; // Move the x-coordinate for the next rectangle
            }
        }




        private void button1_Click(object sender, EventArgs e)
        {
            int processCount;
            if (int.TryParse(textBoxProcesses.Text, out processCount) && processCount > 0)
            {
                dataGridViewInput.Rows.Clear();
                dataGridViewInput.Columns.Clear();

                dataGridViewInput.Columns.Add("Name", "Process Name");
                dataGridViewInput.Columns.Add("ArrivalTime", "Arrival Time");
                dataGridViewInput.Columns.Add("BurstTime", "Burst Time");

                if (comboBoxAlgorithm.SelectedItem?.ToString() == "Priority")
                {
                    dataGridViewInput.Columns.Add("Priority", "Priority");
                }

                for (int i = 0; i < processCount; i++)
                {
                    dataGridViewInput.Rows.Add();
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid number of processes.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedAlgorithm = comboBoxAlgorithm.SelectedItem?.ToString();

            // If "Round Robin" is selected, show the time quantum box
            textBoxQuantum.Visible = (selectedAlgorithm == "Round Robin");
            labelTimeQuantum.Visible = (selectedAlgorithm == "Round Robin");

            // You may want to set the Text of the textbox based on selection (for better user experience)
            if (selectedAlgorithm == "Round Robin")
            {
                textBoxQuantum.Text = ""; // Clear the quantum input when switching algorithm
            }
        }


        private void DisplayResults(List<Process> processes)
        {
            dataGridViewResults.Rows.Clear();
            foreach (var process in processes)
            {
                dataGridViewResults.Rows.Add(process.Name, process.ArrivalTime, process.BurstTime,process.StartTime, process.CompletionTime,process.TurnaroundTime, process.WaitingTime);
            }
        }

        private void textBoxQuantum_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelTimeQuantum_Click(object sender, EventArgs e)
        {

        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            string selectedAlgorithm = comboBoxAlgorithm.SelectedItem?.ToString();
            List<Process> processes = GetProcessesFromInput();

            if (processes.Count == 0)
            {
                MessageBox.Show("Please input some processes first.");
                return;
            }

            switch (selectedAlgorithm)
            {
                case "First Come First Serve (FCFS)":
                    CalculateFCFS(processes);
                    break;
                case "Shortest Job First (SJF)":
                    CalculateSJF(processes);
                    break;
                case "Round Robin (RR)":
                    int quantum = int.Parse(textBoxQuantum.Text); // Ensure quantum is valid before calling
                    CalculateRR(processes, quantum);
                    break;
                case "Priority Scheduling (Non-Preemptive)":
                    CalculatePreemptivePriority(processes);
                    break;
                case "Priority Scheduling (Preemptive)":
                    CalculatePreemptivePriority(processes);
                    break;
                default:
                    MessageBox.Show("Please select a valid scheduling algorithm.");
                    break;
            }

            // Optional: Display or update DataGridView with calculated values.
            DisplayResults(processes);
            DrawGanttChart(processes);
        }



        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxProcesses.Clear();
            textBoxQuantum.Clear();
            dataGridViewInput.Rows.Clear();
            dataGridViewResults.Rows.Clear();
            pictureBoxGanttChart.Refresh();
        }
    }
    public class Process
    {
        public string Name { get; set; }
        public int ArrivalTime { get; set; }
        public int BurstTime { get; set; }
        public int StartTime { get; set; }
        public int CompletionTime { get; set; }
        public int TurnaroundTime { get; set; }
        public int WaitingTime { get; set; }
        public int Priority { get; set; } // Optional for priority scheduling
    }
}

