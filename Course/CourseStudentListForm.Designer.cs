namespace Day02
{
    partial class CourseStudentListForm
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
            this.lblSemster = new System.Windows.Forms.Label();
            this.txtCourseName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvCourseStudentList = new System.Windows.Forms.DataGridView();
            this.btnPrint = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourseStudentList)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSemster
            // 
            this.lblSemster.AutoSize = true;
            this.lblSemster.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSemster.ForeColor = System.Drawing.Color.White;
            this.lblSemster.Location = new System.Drawing.Point(705, 122);
            this.lblSemster.Name = "lblSemster";
            this.lblSemster.Size = new System.Drawing.Size(141, 35);
            this.lblSemster.TabIndex = 74;
            this.lblSemster.Text = "Semester:";
            // 
            // txtCourseName
            // 
            this.txtCourseName.Location = new System.Drawing.Point(288, 128);
            this.txtCourseName.Name = "txtCourseName";
            this.txtCourseName.Size = new System.Drawing.Size(261, 31);
            this.txtCourseName.TabIndex = 72;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(87, 122);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 35);
            this.label1.TabIndex = 71;
            this.label1.Text = "Course Name";
            // 
            // dgvCourseStudentList
            // 
            this.dgvCourseStudentList.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvCourseStudentList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCourseStudentList.Location = new System.Drawing.Point(93, 262);
            this.dgvCourseStudentList.Name = "dgvCourseStudentList";
            this.dgvCourseStudentList.RowHeadersWidth = 82;
            this.dgvCourseStudentList.RowTemplate.Height = 33;
            this.dgvCourseStudentList.Size = new System.Drawing.Size(998, 379);
            this.dgvCourseStudentList.TabIndex = 75;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.SeaGreen;
            this.btnPrint.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(511, 683);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(187, 69);
            this.btnPrint.TabIndex = 76;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // CourseStudentListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(1172, 800);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.dgvCourseStudentList);
            this.Controls.Add(this.lblSemster);
            this.Controls.Add(this.txtCourseName);
            this.Controls.Add(this.label1);
            this.Name = "CourseStudentListForm";
            this.Text = "Course Student List (23110019_HuynhGiaHan)";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourseStudentList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSemster;
        private System.Windows.Forms.TextBox txtCourseName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvCourseStudentList;
        private System.Windows.Forms.Button btnPrint;
    }
}