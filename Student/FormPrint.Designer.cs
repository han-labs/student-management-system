namespace Day02
{
    partial class FormPrint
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrint));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_Check = new System.Windows.Forms.Button();
            this.btn_Back = new System.Windows.Forms.Button();
            this.progressBarLoading = new System.Windows.Forms.ProgressBar();
            this.dataGridView_Students = new System.Windows.Forms.DataGridView();
            this.radioBtn_Other = new System.Windows.Forms.RadioButton();
            this.radioBtn_Female = new System.Windows.Forms.RadioButton();
            this.radioBtn_Male = new System.Windows.Forms.RadioButton();
            this.radioBtnNo = new System.Windows.Forms.RadioButton();
            this.radioBtnYes = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker_Start = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_End = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.btnSaveToFile = new System.Windows.Forms.Button();
            this.btnToPrinter = new System.Windows.Forms.Button();
            this.groupBoxGender = new System.Windows.Forms.GroupBox();
            this.groupBoxDateRange = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Students)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.groupBoxGender.SuspendLayout();
            this.groupBoxDateRange.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(37, 53);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(117, 150);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 57;
            this.pictureBox1.TabStop = false;
            // 
            // btn_Check
            // 
            this.btn_Check.BackColor = System.Drawing.Color.Salmon;
            this.btn_Check.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Check.Location = new System.Drawing.Point(1503, 104);
            this.btn_Check.Name = "btn_Check";
            this.btn_Check.Size = new System.Drawing.Size(241, 96);
            this.btn_Check.TabIndex = 58;
            this.btn_Check.Text = "Check";
            this.btn_Check.UseVisualStyleBackColor = false;
            this.btn_Check.Click += new System.EventHandler(this.btn_Check_Click);
            // 
            // btn_Back
            // 
            this.btn_Back.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.btn_Back.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Back.Location = new System.Drawing.Point(1265, 958);
            this.btn_Back.Name = "btn_Back";
            this.btn_Back.Size = new System.Drawing.Size(259, 90);
            this.btn_Back.TabIndex = 59;
            this.btn_Back.Text = "Back";
            this.btn_Back.UseVisualStyleBackColor = false;
            this.btn_Back.Click += new System.EventHandler(this.btn_Back_Click);
            // 
            // progressBarLoading
            // 
            this.progressBarLoading.BackColor = System.Drawing.Color.White;
            this.progressBarLoading.ForeColor = System.Drawing.Color.ForestGreen;
            this.progressBarLoading.Location = new System.Drawing.Point(762, 624);
            this.progressBarLoading.Name = "progressBarLoading";
            this.progressBarLoading.Size = new System.Drawing.Size(302, 40);
            this.progressBarLoading.TabIndex = 64;
            this.progressBarLoading.Visible = false;
            // 
            // dataGridView_Students
            // 
            this.dataGridView_Students.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView_Students.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Students.Location = new System.Drawing.Point(89, 267);
            this.dataGridView_Students.Name = "dataGridView_Students";
            this.dataGridView_Students.RowHeadersWidth = 82;
            this.dataGridView_Students.RowTemplate.Height = 33;
            this.dataGridView_Students.Size = new System.Drawing.Size(1667, 646);
            this.dataGridView_Students.TabIndex = 63;
            // 
            // radioBtn_Other
            // 
            this.radioBtn_Other.AutoSize = true;
            this.radioBtn_Other.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Other.Location = new System.Drawing.Point(391, 57);
            this.radioBtn_Other.Name = "radioBtn_Other";
            this.radioBtn_Other.Size = new System.Drawing.Size(115, 36);
            this.radioBtn_Other.TabIndex = 68;
            this.radioBtn_Other.TabStop = true;
            this.radioBtn_Other.Text = "Other";
            this.radioBtn_Other.UseVisualStyleBackColor = true;
            // 
            // radioBtn_Female
            // 
            this.radioBtn_Female.AutoSize = true;
            this.radioBtn_Female.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Female.Location = new System.Drawing.Point(188, 57);
            this.radioBtn_Female.Name = "radioBtn_Female";
            this.radioBtn_Female.Size = new System.Drawing.Size(134, 36);
            this.radioBtn_Female.TabIndex = 67;
            this.radioBtn_Female.TabStop = true;
            this.radioBtn_Female.Text = "Female";
            this.radioBtn_Female.UseVisualStyleBackColor = true;
            // 
            // radioBtn_Male
            // 
            this.radioBtn_Male.AutoSize = true;
            this.radioBtn_Male.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Male.Location = new System.Drawing.Point(19, 57);
            this.radioBtn_Male.Name = "radioBtn_Male";
            this.radioBtn_Male.Size = new System.Drawing.Size(104, 36);
            this.radioBtn_Male.TabIndex = 66;
            this.radioBtn_Male.TabStop = true;
            this.radioBtn_Male.Text = "Male";
            this.radioBtn_Male.UseVisualStyleBackColor = true;
            // 
            // radioBtnNo
            // 
            this.radioBtnNo.AutoSize = true;
            this.radioBtnNo.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtnNo.Location = new System.Drawing.Point(221, 49);
            this.radioBtnNo.Name = "radioBtnNo";
            this.radioBtnNo.Size = new System.Drawing.Size(81, 36);
            this.radioBtnNo.TabIndex = 71;
            this.radioBtnNo.TabStop = true;
            this.radioBtnNo.Text = "No";
            this.radioBtnNo.UseVisualStyleBackColor = true;
            this.radioBtnNo.CheckedChanged += new System.EventHandler(this.radioBtnNo_CheckedChanged);
            // 
            // radioBtnYes
            // 
            this.radioBtnYes.AutoSize = true;
            this.radioBtnYes.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtnYes.Location = new System.Drawing.Point(80, 49);
            this.radioBtnYes.Name = "radioBtnYes";
            this.radioBtnYes.Size = new System.Drawing.Size(85, 36);
            this.radioBtnYes.TabIndex = 70;
            this.radioBtnYes.TabStop = true;
            this.radioBtnYes.Text = "Yes";
            this.radioBtnYes.UseVisualStyleBackColor = true;
            this.radioBtnYes.CheckedChanged += new System.EventHandler(this.radioBtnYes_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(789, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(278, 35);
            this.label2.TabIndex = 72;
            this.label2.Text = "BirthDate Between:";
            // 
            // dateTimePicker_Start
            // 
            this.dateTimePicker_Start.Location = new System.Drawing.Point(1073, 152);
            this.dateTimePicker_Start.Name = "dateTimePicker_Start";
            this.dateTimePicker_Start.Size = new System.Drawing.Size(361, 31);
            this.dateTimePicker_Start.TabIndex = 73;
            // 
            // dateTimePicker_End
            // 
            this.dateTimePicker_End.Location = new System.Drawing.Point(1073, 202);
            this.dateTimePicker_End.Name = "dateTimePicker_End";
            this.dateTimePicker_End.Size = new System.Drawing.Size(361, 31);
            this.dateTimePicker_End.TabIndex = 74;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(979, 198);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 35);
            this.label3.TabIndex = 75;
            this.label3.Text = "And:";
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // btnSaveToFile
            // 
            this.btnSaveToFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnSaveToFile.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveToFile.Location = new System.Drawing.Point(396, 954);
            this.btnSaveToFile.Name = "btnSaveToFile";
            this.btnSaveToFile.Size = new System.Drawing.Size(259, 94);
            this.btnSaveToFile.TabIndex = 76;
            this.btnSaveToFile.Text = "Save To File\r\n";
            this.btnSaveToFile.UseVisualStyleBackColor = false;
            this.btnSaveToFile.Click += new System.EventHandler(this.btnSaveToFile_Click);
            // 
            // btnToPrinter
            // 
            this.btnToPrinter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnToPrinter.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToPrinter.Location = new System.Drawing.Point(824, 954);
            this.btnToPrinter.Name = "btnToPrinter";
            this.btnToPrinter.Size = new System.Drawing.Size(259, 94);
            this.btnToPrinter.TabIndex = 77;
            this.btnToPrinter.Text = "To Printer\r\n";
            this.btnToPrinter.UseVisualStyleBackColor = false;
            this.btnToPrinter.Click += new System.EventHandler(this.btnToPrinter_Click);
            // 
            // groupBoxGender
            // 
            this.groupBoxGender.Controls.Add(this.radioBtn_Male);
            this.groupBoxGender.Controls.Add(this.radioBtn_Female);
            this.groupBoxGender.Controls.Add(this.radioBtn_Other);
            this.groupBoxGender.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxGender.Location = new System.Drawing.Point(202, 73);
            this.groupBoxGender.Name = "groupBoxGender";
            this.groupBoxGender.Size = new System.Drawing.Size(517, 127);
            this.groupBoxGender.TabIndex = 78;
            this.groupBoxGender.TabStop = false;
            this.groupBoxGender.Text = "Gender:";
            // 
            // groupBoxDateRange
            // 
            this.groupBoxDateRange.Controls.Add(this.radioBtnYes);
            this.groupBoxDateRange.Controls.Add(this.radioBtnNo);
            this.groupBoxDateRange.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxDateRange.Location = new System.Drawing.Point(792, 32);
            this.groupBoxDateRange.Name = "groupBoxDateRange";
            this.groupBoxDateRange.Size = new System.Drawing.Size(389, 100);
            this.groupBoxDateRange.TabIndex = 79;
            this.groupBoxDateRange.TabStop = false;
            this.groupBoxDateRange.Text = "Use Date Range:";
            // 
            // FormPrint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1842, 1121);
            this.Controls.Add(this.groupBoxDateRange);
            this.Controls.Add(this.groupBoxGender);
            this.Controls.Add(this.btnToPrinter);
            this.Controls.Add(this.btnSaveToFile);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dateTimePicker_End);
            this.Controls.Add(this.dateTimePicker_Start);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.progressBarLoading);
            this.Controls.Add(this.dataGridView_Students);
            this.Controls.Add(this.btn_Back);
            this.Controls.Add(this.btn_Check);
            this.Controls.Add(this.pictureBox1);
            this.Name = "FormPrint";
            this.Text = "FormPrint";
            this.Load += new System.EventHandler(this.FormPrint_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Students)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.groupBoxGender.ResumeLayout(false);
            this.groupBoxGender.PerformLayout();
            this.groupBoxDateRange.ResumeLayout(false);
            this.groupBoxDateRange.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btn_Check;
        private System.Windows.Forms.Button btn_Back;
        private System.Windows.Forms.ProgressBar progressBarLoading;
        private System.Windows.Forms.DataGridView dataGridView_Students;
        private System.Windows.Forms.RadioButton radioBtn_Other;
        private System.Windows.Forms.RadioButton radioBtn_Female;
        private System.Windows.Forms.RadioButton radioBtn_Male;
        private System.Windows.Forms.RadioButton radioBtnNo;
        private System.Windows.Forms.RadioButton radioBtnYes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker_Start;
        private System.Windows.Forms.DateTimePicker dateTimePicker_End;
        private System.Windows.Forms.Label label3;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.Button btnToPrinter;
        private System.Windows.Forms.Button btnSaveToFile;
        private System.Windows.Forms.GroupBox groupBoxDateRange;
        private System.Windows.Forms.GroupBox groupBoxGender;
    }
}