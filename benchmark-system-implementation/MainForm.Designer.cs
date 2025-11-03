namespace benchmark_system_implementation
{
    partial class MainForm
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
            btSave = new Button();
            lblRamBenchmarkResult = new Label();
            lblInfoCPUResult = new Label();
            lblGpuBenchmarkResult = new Label();
            label17 = new Label();
            label16 = new Label();
            label11 = new Label();
            btBenchmark = new Button();
            lbInformation = new Label();
            SuspendLayout();
            // 
            // btSave
            // 
            btSave.Location = new Point(563, 334);
            btSave.Margin = new Padding(3, 2, 3, 2);
            btSave.Name = "btSave";
            btSave.Size = new Size(149, 22);
            btSave.TabIndex = 57;
            btSave.Text = "Save Results";
            btSave.UseVisualStyleBackColor = true;
            btSave.Click += btSave_Click;
            // 
            // lblRamBenchmarkResult
            // 
            lblRamBenchmarkResult.AutoSize = true;
            lblRamBenchmarkResult.Location = new Point(1044, 163);
            lblRamBenchmarkResult.Name = "lblRamBenchmarkResult";
            lblRamBenchmarkResult.Size = new Size(0, 15);
            lblRamBenchmarkResult.TabIndex = 56;
            // 
            // lblInfoCPUResult
            // 
            lblInfoCPUResult.AutoSize = true;
            lblInfoCPUResult.Location = new Point(575, 163);
            lblInfoCPUResult.Name = "lblInfoCPUResult";
            lblInfoCPUResult.Size = new Size(0, 15);
            lblInfoCPUResult.TabIndex = 55;
            // 
            // lblGpuBenchmarkResult
            // 
            lblGpuBenchmarkResult.AutoSize = true;
            lblGpuBenchmarkResult.Location = new Point(82, 163);
            lblGpuBenchmarkResult.Name = "lblGpuBenchmarkResult";
            lblGpuBenchmarkResult.Size = new Size(0, 15);
            lblGpuBenchmarkResult.TabIndex = 54;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(107, 111);
            label17.Name = "label17";
            label17.Size = new Size(73, 15);
            label17.TabIndex = 53;
            label17.Text = "GPU Results:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(601, 111);
            label16.Name = "label16";
            label16.Size = new Size(73, 15);
            label16.TabIndex = 52;
            label16.Text = "CPU Results:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(1071, 111);
            label11.Name = "label11";
            label11.Size = new Size(76, 15);
            label11.TabIndex = 51;
            label11.Text = "RAM Results:";
            // 
            // btBenchmark
            // 
            btBenchmark.Location = new Point(563, 278);
            btBenchmark.Margin = new Padding(3, 2, 3, 2);
            btBenchmark.Name = "btBenchmark";
            btBenchmark.Size = new Size(149, 22);
            btBenchmark.TabIndex = 50;
            btBenchmark.Text = "Start Benchmarking";
            btBenchmark.UseVisualStyleBackColor = true;
            btBenchmark.Click += btBenchmark_Click;
            // 
            // lbInformation
            // 
            lbInformation.AutoSize = true;
            lbInformation.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbInformation.Location = new Point(534, 55);
            lbInformation.Name = "lbInformation";
            lbInformation.Size = new Size(195, 25);
            lbInformation.TabIndex = 49;
            lbInformation.Text = "Benchmarking system";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1288, 448);
            Controls.Add(btSave);
            Controls.Add(lblRamBenchmarkResult);
            Controls.Add(lblInfoCPUResult);
            Controls.Add(lblGpuBenchmarkResult);
            Controls.Add(label17);
            Controls.Add(label16);
            Controls.Add(label11);
            Controls.Add(btBenchmark);
            Controls.Add(lbInformation);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "MainForm";
            RightToLeft = RightToLeft.No;
            Text = "Benchmakring system";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btSave;
        private Label lblRamBenchmarkResult;
        private Label lblInfoCPUResult;
        private Label lblGpuBenchmarkResult;
        private Label label17;
        private Label label16;
        private Label label11;
        private Button btBenchmark;
        private Label lbInformation;
    }
}