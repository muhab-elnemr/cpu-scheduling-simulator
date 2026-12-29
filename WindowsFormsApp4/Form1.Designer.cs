namespace WindowsFormsApp4
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelProcesses = new System.Windows.Forms.Label();
            this.textBoxProcesses = new System.Windows.Forms.TextBox();
            this.buttonGenerate = new System.Windows.Forms.Button();
            this.dataGridViewInput = new System.Windows.Forms.DataGridView();
            this.comboBoxAlgorithm = new System.Windows.Forms.ComboBox();
            this.pictureBoxGanttChart = new System.Windows.Forms.PictureBox();
            this.labelTimeQuantum = new System.Windows.Forms.Label();
            this.textBoxQuantum = new System.Windows.Forms.TextBox();
            this.buttonCalculate = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.dataGridViewResults = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGanttChart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResults)).BeginInit();
            this.SuspendLayout();
            // 
            // labelProcesses
            // 
            this.labelProcesses.AutoSize = true;
            this.labelProcesses.Location = new System.Drawing.Point(523, 63);
            this.labelProcesses.Name = "labelProcesses";
            this.labelProcesses.Size = new System.Drawing.Size(35, 13);
            this.labelProcesses.TabIndex = 0;
            this.labelProcesses.Text = "label1";
            this.labelProcesses.Click += new System.EventHandler(this.label1_Click);
            // 
            // textBoxProcesses
            // 
            this.textBoxProcesses.Location = new System.Drawing.Point(333, 78);
            this.textBoxProcesses.Name = "textBoxProcesses";
            this.textBoxProcesses.Size = new System.Drawing.Size(100, 20);
            this.textBoxProcesses.TabIndex = 1;
            this.textBoxProcesses.Text = "enter no process";
            this.textBoxProcesses.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // buttonGenerate
            // 
            this.buttonGenerate.Location = new System.Drawing.Point(399, 13);
            this.buttonGenerate.Name = "buttonGenerate";
            this.buttonGenerate.Size = new System.Drawing.Size(75, 23);
            this.buttonGenerate.TabIndex = 2;
            this.buttonGenerate.Text = "generate";
            this.buttonGenerate.UseVisualStyleBackColor = true;
            this.buttonGenerate.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridViewInput
            // 
            this.dataGridViewInput.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewInput.Location = new System.Drawing.Point(380, 157);
            this.dataGridViewInput.Name = "dataGridViewInput";
            this.dataGridViewInput.Size = new System.Drawing.Size(240, 150);
            this.dataGridViewInput.TabIndex = 3;
            this.dataGridViewInput.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // comboBoxAlgorithm
            // 
            this.comboBoxAlgorithm.FormattingEnabled = true;
            this.comboBoxAlgorithm.Location = new System.Drawing.Point(649, 63);
            this.comboBoxAlgorithm.Name = "comboBoxAlgorithm";
            this.comboBoxAlgorithm.Size = new System.Drawing.Size(121, 21);
            this.comboBoxAlgorithm.TabIndex = 4;
            this.comboBoxAlgorithm.Text = "select schedueling ";
            this.comboBoxAlgorithm.SelectedIndexChanged += new System.EventHandler(this.comboBoxAlgorithm_SelectedIndexChanged);
            // 
            // pictureBoxGanttChart
            // 
            this.pictureBoxGanttChart.Location = new System.Drawing.Point(67, 13);
            this.pictureBoxGanttChart.Name = "pictureBoxGanttChart";
            this.pictureBoxGanttChart.Size = new System.Drawing.Size(260, 111);
            this.pictureBoxGanttChart.TabIndex = 5;
            this.pictureBoxGanttChart.TabStop = false;
            this.pictureBoxGanttChart.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // labelTimeQuantum
            // 
            this.labelTimeQuantum.AutoSize = true;
            this.labelTimeQuantum.Location = new System.Drawing.Point(339, 45);
            this.labelTimeQuantum.Name = "labelTimeQuantum";
            this.labelTimeQuantum.Size = new System.Drawing.Size(50, 13);
            this.labelTimeQuantum.TabIndex = 6;
            this.labelTimeQuantum.Text = "Quantum";
            this.labelTimeQuantum.Click += new System.EventHandler(this.labelTimeQuantum_Click);
            // 
            // textBoxQuantum
            // 
            this.textBoxQuantum.Location = new System.Drawing.Point(333, 104);
            this.textBoxQuantum.Name = "textBoxQuantum";
            this.textBoxQuantum.Size = new System.Drawing.Size(100, 20);
            this.textBoxQuantum.TabIndex = 7;
            this.textBoxQuantum.Text = "txt box quan";
            this.textBoxQuantum.TextChanged += new System.EventHandler(this.textBoxQuantum_TextChanged);
            // 
            // buttonCalculate
            // 
            this.buttonCalculate.Location = new System.Drawing.Point(526, 26);
            this.buttonCalculate.Name = "buttonCalculate";
            this.buttonCalculate.Size = new System.Drawing.Size(75, 23);
            this.buttonCalculate.TabIndex = 8;
            this.buttonCalculate.Text = "calculate";
            this.buttonCalculate.UseVisualStyleBackColor = true;
            this.buttonCalculate.Click += new System.EventHandler(this.buttonCalculate_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(679, 239);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(75, 23);
            this.buttonClear.TabIndex = 9;
            this.buttonClear.Text = "clear";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // dataGridViewResults
            // 
            this.dataGridViewResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResults.Location = new System.Drawing.Point(36, 157);
            this.dataGridViewResults.Name = "dataGridViewResults";
            this.dataGridViewResults.Size = new System.Drawing.Size(240, 150);
            this.dataGridViewResults.TabIndex = 10;
            this.dataGridViewResults.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewResults_CellContentClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridViewResults);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonCalculate);
            this.Controls.Add(this.textBoxQuantum);
            this.Controls.Add(this.labelTimeQuantum);
            this.Controls.Add(this.pictureBoxGanttChart);
            this.Controls.Add(this.comboBoxAlgorithm);
            this.Controls.Add(this.dataGridViewInput);
            this.Controls.Add(this.buttonGenerate);
            this.Controls.Add(this.textBoxProcesses);
            this.Controls.Add(this.labelProcesses);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGanttChart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelProcesses;
        private System.Windows.Forms.TextBox textBoxProcesses;
        private System.Windows.Forms.Button buttonGenerate;
        private System.Windows.Forms.DataGridView dataGridViewInput;
        private System.Windows.Forms.ComboBox comboBoxAlgorithm;
        private System.Windows.Forms.PictureBox pictureBoxGanttChart;
        private System.Windows.Forms.Label labelTimeQuantum;
        private System.Windows.Forms.TextBox textBoxQuantum;
        private System.Windows.Forms.Button buttonCalculate;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.DataGridView dataGridViewResults;
    }
}

