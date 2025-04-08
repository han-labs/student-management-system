namespace Day02
{
    partial class FormStatistics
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panelMale = new System.Windows.Forms.Panel();
            this.lblMale = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panelFemale = new System.Windows.Forms.Panel();
            this.lblFemale = new System.Windows.Forms.Label();
            this.panelOther = new System.Windows.Forms.Panel();
            this.lblOther = new System.Windows.Forms.Label();
            this.btnShowStats = new System.Windows.Forms.Button();
            this.btnShowChart = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTotalStudents = new System.Windows.Forms.Label();
            this.chartGender = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelMale.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelFemale.SuspendLayout();
            this.panelOther.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartGender)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMale
            // 
            this.panelMale.BackColor = System.Drawing.Color.LightSkyBlue;
            this.panelMale.Controls.Add(this.panel1);
            this.panelMale.Controls.Add(this.lblMale);
            this.panelMale.Location = new System.Drawing.Point(3, 288);
            this.panelMale.Name = "panelMale";
            this.panelMale.Size = new System.Drawing.Size(340, 273);
            this.panelMale.TabIndex = 55;
            // 
            // lblMale
            // 
            this.lblMale.AutoSize = true;
            this.lblMale.Font = new System.Drawing.Font("Berlin Sans FB Demi", 13.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lblMale.Location = new System.Drawing.Point(75, 121);
            this.lblMale.Name = "lblMale";
            this.lblMale.Size = new System.Drawing.Size(162, 40);
            this.lblMale.TabIndex = 55;
            this.lblMale.Text = "Male: 0%";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightSkyBlue;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(346, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(340, 273);
            this.panel1.TabIndex = 56;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB Demi", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(68, 111);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(199, 50);
            this.label1.TabIndex = 55;
            this.label1.Text = "Male: 0%";
            // 
            // panelFemale
            // 
            this.panelFemale.BackColor = System.Drawing.Color.HotPink;
            this.panelFemale.Controls.Add(this.lblFemale);
            this.panelFemale.Location = new System.Drawing.Point(349, 288);
            this.panelFemale.Name = "panelFemale";
            this.panelFemale.Size = new System.Drawing.Size(340, 273);
            this.panelFemale.TabIndex = 56;
            // 
            // lblFemale
            // 
            this.lblFemale.AutoSize = true;
            this.lblFemale.Font = new System.Drawing.Font("Berlin Sans FB Demi", 13.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFemale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lblFemale.Location = new System.Drawing.Point(65, 121);
            this.lblFemale.Name = "lblFemale";
            this.lblFemale.Size = new System.Drawing.Size(202, 40);
            this.lblFemale.TabIndex = 55;
            this.lblFemale.Text = "Female: 0%";
            // 
            // panelOther
            // 
            this.panelOther.BackColor = System.Drawing.Color.MediumOrchid;
            this.panelOther.Controls.Add(this.lblOther);
            this.panelOther.Location = new System.Drawing.Point(695, 288);
            this.panelOther.Name = "panelOther";
            this.panelOther.Size = new System.Drawing.Size(340, 273);
            this.panelOther.TabIndex = 57;
            // 
            // lblOther
            // 
            this.lblOther.AutoSize = true;
            this.lblOther.Font = new System.Drawing.Font("Berlin Sans FB Demi", 13.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOther.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lblOther.Location = new System.Drawing.Point(89, 121);
            this.lblOther.Name = "lblOther";
            this.lblOther.Size = new System.Drawing.Size(175, 40);
            this.lblOther.TabIndex = 55;
            this.lblOther.Text = "Other: 0%";
            // 
            // btnShowStats
            // 
            this.btnShowStats.BackColor = System.Drawing.Color.OrangeRed;
            this.btnShowStats.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowStats.ForeColor = System.Drawing.Color.Black;
            this.btnShowStats.Location = new System.Drawing.Point(267, 604);
            this.btnShowStats.Name = "btnShowStats";
            this.btnShowStats.Size = new System.Drawing.Size(203, 82);
            this.btnShowStats.TabIndex = 67;
            this.btnShowStats.Text = "Show Statistics";
            this.btnShowStats.UseVisualStyleBackColor = false;
            this.btnShowStats.Click += new System.EventHandler(this.btnShowStats_Click);
            // 
            // btnShowChart
            // 
            this.btnShowChart.BackColor = System.Drawing.Color.Gold;
            this.btnShowChart.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowChart.ForeColor = System.Drawing.Color.Black;
            this.btnShowChart.Location = new System.Drawing.Point(600, 604);
            this.btnShowChart.Name = "btnShowChart";
            this.btnShowChart.Size = new System.Drawing.Size(203, 82);
            this.btnShowChart.TabIndex = 68;
            this.btnShowChart.Text = "Show Chart";
            this.btnShowChart.UseVisualStyleBackColor = false;
            this.btnShowChart.Click += new System.EventHandler(this.btnShowChart_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel2.Controls.Add(this.lblTotalStudents);
            this.panel2.Location = new System.Drawing.Point(3, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1032, 282);
            this.panel2.TabIndex = 69;
            // 
            // lblTotalStudents
            // 
            this.lblTotalStudents.AutoSize = true;
            this.lblTotalStudents.Font = new System.Drawing.Font("Berlin Sans FB Demi", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalStudents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lblTotalStudents.Location = new System.Drawing.Point(346, 109);
            this.lblTotalStudents.Name = "lblTotalStudents";
            this.lblTotalStudents.Size = new System.Drawing.Size(340, 50);
            this.lblTotalStudents.TabIndex = 55;
            this.lblTotalStudents.Text = "Total Students: 0";
            // 
            // chartGender
            // 
            chartArea1.Name = "ChartArea1";
            this.chartGender.ChartAreas.Add(chartArea1);
            this.chartGender.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartGender.Legends.Add(legend1);
            this.chartGender.Location = new System.Drawing.Point(0, 0);
            this.chartGender.Name = "chartGender";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartGender.Series.Add(series1);
            this.chartGender.Size = new System.Drawing.Size(1040, 735);
            this.chartGender.TabIndex = 74;
            this.chartGender.Text = "chartGender";
            this.chartGender.Visible = false;
            // 
            // FormStatistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Navy;
            this.ClientSize = new System.Drawing.Size(1040, 735);
            this.Controls.Add(this.chartGender);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnShowChart);
            this.Controls.Add(this.btnShowStats);
            this.Controls.Add(this.panelOther);
            this.Controls.Add(this.panelFemale);
            this.Controls.Add(this.panelMale);
            this.Name = "FormStatistics";
            this.Text = "Statistics (23110019_HuynhGiaHan)";
            this.panelMale.ResumeLayout(false);
            this.panelMale.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelFemale.ResumeLayout(false);
            this.panelFemale.PerformLayout();
            this.panelOther.ResumeLayout(false);
            this.panelOther.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartGender)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelMale;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblMale;
        private System.Windows.Forms.Panel panelFemale;
        private System.Windows.Forms.Label lblFemale;
        private System.Windows.Forms.Panel panelOther;
        private System.Windows.Forms.Label lblOther;
        private System.Windows.Forms.Button btnShowStats;
        private System.Windows.Forms.Button btnShowChart;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTotalStudents;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGender;
    }
}