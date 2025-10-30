namespace Day02
{
    partial class StatisticResultForm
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
            this.btn_SignUp = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvStatisticByCourse = new System.Windows.Forms.DataGridView();
            this.lblPass = new System.Windows.Forms.Label();
            this.lblFail = new System.Windows.Forms.Label();
            this.btnShowChart = new System.Windows.Forms.Button();
            this.lblGood = new System.Windows.Forms.Label();
            this.lblExcellent = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblFair = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatisticByCourse)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_SignUp
            // 
            this.btn_SignUp.AutoSize = true;
            this.btn_SignUp.BackColor = System.Drawing.Color.Cyan;
            this.btn_SignUp.Font = new System.Drawing.Font("Berlin Sans FB Demi", 16.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SignUp.ForeColor = System.Drawing.Color.Navy;
            this.btn_SignUp.Location = new System.Drawing.Point(94, 138);
            this.btn_SignUp.Name = "btn_SignUp";
            this.btn_SignUp.Size = new System.Drawing.Size(382, 51);
            this.btn_SignUp.TabIndex = 132;
            this.btn_SignUp.Text = "Statistic by Course";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Cyan;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB Demi", 16.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Navy;
            this.label1.Location = new System.Drawing.Point(785, 138);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(371, 51);
            this.label1.TabIndex = 133;
            this.label1.Text = "Statistic by Result";
            // 
            // dgvStatisticByCourse
            // 
            this.dgvStatisticByCourse.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvStatisticByCourse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStatisticByCourse.Location = new System.Drawing.Point(58, 242);
            this.dgvStatisticByCourse.Name = "dgvStatisticByCourse";
            this.dgvStatisticByCourse.RowHeadersWidth = 82;
            this.dgvStatisticByCourse.RowTemplate.Height = 33;
            this.dgvStatisticByCourse.Size = new System.Drawing.Size(472, 455);
            this.dgvStatisticByCourse.TabIndex = 134;
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Berlin Sans FB", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPass.ForeColor = System.Drawing.Color.White;
            this.lblPass.Location = new System.Drawing.Point(758, 316);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(98, 44);
            this.lblPass.TabIndex = 135;
            this.lblPass.Text = "Pass:";
            // 
            // lblFail
            // 
            this.lblFail.AutoSize = true;
            this.lblFail.Font = new System.Drawing.Font("Berlin Sans FB", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFail.ForeColor = System.Drawing.Color.White;
            this.lblFail.Location = new System.Drawing.Point(758, 231);
            this.lblFail.Name = "lblFail";
            this.lblFail.Size = new System.Drawing.Size(88, 44);
            this.lblFail.TabIndex = 136;
            this.lblFail.Text = "Fail:";
            // 
            // btnShowChart
            // 
            this.btnShowChart.BackColor = System.Drawing.Color.Cyan;
            this.btnShowChart.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowChart.ForeColor = System.Drawing.Color.Black;
            this.btnShowChart.Location = new System.Drawing.Point(920, 690);
            this.btnShowChart.Name = "btnShowChart";
            this.btnShowChart.Size = new System.Drawing.Size(263, 70);
            this.btnShowChart.TabIndex = 137;
            this.btnShowChart.Text = "Show Charts";
            this.btnShowChart.UseVisualStyleBackColor = false;
            this.btnShowChart.Click += new System.EventHandler(this.btnShowChart_Click);
            // 
            // lblGood
            // 
            this.lblGood.AutoSize = true;
            this.lblGood.Font = new System.Drawing.Font("Berlin Sans FB", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGood.ForeColor = System.Drawing.Color.White;
            this.lblGood.Location = new System.Drawing.Point(873, 470);
            this.lblGood.Name = "lblGood";
            this.lblGood.Size = new System.Drawing.Size(116, 44);
            this.lblGood.TabIndex = 139;
            this.lblGood.Text = "Good:";
            // 
            // lblExcellent
            // 
            this.lblExcellent.AutoSize = true;
            this.lblExcellent.Font = new System.Drawing.Font("Berlin Sans FB", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExcellent.ForeColor = System.Drawing.Color.White;
            this.lblExcellent.Location = new System.Drawing.Point(816, 400);
            this.lblExcellent.Name = "lblExcellent";
            this.lblExcellent.Size = new System.Drawing.Size(173, 44);
            this.lblExcellent.TabIndex = 138;
            this.lblExcellent.Text = "Excellent:";
            // 
            // lblAverage
            // 
            this.lblAverage.AutoSize = true;
            this.lblAverage.Font = new System.Drawing.Font("Berlin Sans FB", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAverage.ForeColor = System.Drawing.Color.White;
            this.lblAverage.Location = new System.Drawing.Point(822, 597);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(167, 44);
            this.lblAverage.TabIndex = 141;
            this.lblAverage.Text = "Average:";
            // 
            // lblFair
            // 
            this.lblFair.AutoSize = true;
            this.lblFair.Font = new System.Drawing.Font("Berlin Sans FB", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFair.ForeColor = System.Drawing.Color.White;
            this.lblFair.Location = new System.Drawing.Point(897, 533);
            this.lblFair.Name = "lblFair";
            this.lblFair.Size = new System.Drawing.Size(92, 44);
            this.lblFair.TabIndex = 140;
            this.lblFair.Text = "Fair:";
            // 
            // StatisticResultForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(1349, 825);
            this.Controls.Add(this.lblAverage);
            this.Controls.Add(this.lblFair);
            this.Controls.Add(this.lblGood);
            this.Controls.Add(this.lblExcellent);
            this.Controls.Add(this.btnShowChart);
            this.Controls.Add(this.lblFail);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.dgvStatisticByCourse);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_SignUp);
            this.Name = "StatisticResultForm";
            this.Text = "Statistic Result (23110019_HuynhGiaHan)";
            this.Load += new System.EventHandler(this.StatisticResultForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatisticByCourse)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label btn_SignUp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvStatisticByCourse;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblFail;
        private System.Windows.Forms.Button btnShowChart;
        private System.Windows.Forms.Label lblGood;
        private System.Windows.Forms.Label lblExcellent;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblFair;
    }
}