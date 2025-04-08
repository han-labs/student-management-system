namespace Day02
{
    partial class ManageStudentsForm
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
            this.components = new System.ComponentModel.Container();
            this.btn_Reset = new System.Windows.Forms.Button();
            this.btn_Remove = new System.Windows.Forms.Button();
            this.btn_Edit = new System.Windows.Forms.Button();
            this.btn_uploadImage = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.pictureBox_StudentImage = new System.Windows.Forms.PictureBox();
            this.richTextBox_Address = new System.Windows.Forms.RichTextBox();
            this.radioBtn_Other = new System.Windows.Forms.RadioButton();
            this.radioBtn_Female = new System.Windows.Forms.RadioButton();
            this.radioBtn_Male = new System.Windows.Forms.RadioButton();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dateTimePicker_BirthDate = new System.Windows.Forms.DateTimePicker();
            this.txt_Phone = new System.Windows.Forms.TextBox();
            this.txt_LastName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_FirstName = new System.Windows.Forms.TextBox();
            this.txt_StudentID = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_Download = new System.Windows.Forms.Button();
            this.listBoxStudentMatches = new System.Windows.Forms.ListBox();
            this.btnHelpStudentID = new System.Windows.Forms.Button();
            this.btn_Add = new System.Windows.Forms.Button();
            this.progressBarLoading = new System.Windows.Forms.ProgressBar();
            this.dataGridView_Students = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_Search = new System.Windows.Forms.TextBox();
            this.btn_Search = new System.Windows.Forms.Button();
            this.lblTotalStudents = new System.Windows.Forms.Label();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_StudentImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Students)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_Reset
            // 
            this.btn_Reset.BackColor = System.Drawing.Color.Green;
            this.btn_Reset.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Reset.ForeColor = System.Drawing.Color.White;
            this.btn_Reset.Location = new System.Drawing.Point(801, 974);
            this.btn_Reset.Name = "btn_Reset";
            this.btn_Reset.Size = new System.Drawing.Size(191, 70);
            this.btn_Reset.TabIndex = 115;
            this.btn_Reset.Text = "Reset";
            this.btn_Reset.UseVisualStyleBackColor = false;
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            // 
            // btn_Remove
            // 
            this.btn_Remove.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Remove.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Remove.ForeColor = System.Drawing.Color.White;
            this.btn_Remove.Location = new System.Drawing.Point(553, 974);
            this.btn_Remove.Name = "btn_Remove";
            this.btn_Remove.Size = new System.Drawing.Size(191, 70);
            this.btn_Remove.TabIndex = 114;
            this.btn_Remove.Text = "Remove";
            this.btn_Remove.UseVisualStyleBackColor = false;
            this.btn_Remove.Click += new System.EventHandler(this.btn_Remove_Click);
            // 
            // btn_Edit
            // 
            this.btn_Edit.BackColor = System.Drawing.Color.Blue;
            this.btn_Edit.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Edit.ForeColor = System.Drawing.Color.White;
            this.btn_Edit.Location = new System.Drawing.Point(300, 974);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new System.Drawing.Size(191, 70);
            this.btn_Edit.TabIndex = 113;
            this.btn_Edit.Text = "Edit";
            this.btn_Edit.UseVisualStyleBackColor = false;
            this.btn_Edit.Click += new System.EventHandler(this.btn_Edit_Click);
            // 
            // btn_uploadImage
            // 
            this.btn_uploadImage.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_uploadImage.ForeColor = System.Drawing.Color.Black;
            this.btn_uploadImage.Location = new System.Drawing.Point(270, 885);
            this.btn_uploadImage.Name = "btn_uploadImage";
            this.btn_uploadImage.Size = new System.Drawing.Size(173, 45);
            this.btn_uploadImage.TabIndex = 112;
            this.btn_uploadImage.Text = "Upload Image";
            this.btn_uploadImage.UseVisualStyleBackColor = false;
            this.btn_uploadImage.Click += new System.EventHandler(this.btn_uploadImage_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(73, 644);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(117, 35);
            this.label8.TabIndex = 111;
            this.label8.Text = "Picture:";
            // 
            // pictureBox_StudentImage
            // 
            this.pictureBox_StudentImage.BackColor = System.Drawing.Color.Beige;
            this.pictureBox_StudentImage.Location = new System.Drawing.Point(260, 624);
            this.pictureBox_StudentImage.Name = "pictureBox_StudentImage";
            this.pictureBox_StudentImage.Size = new System.Drawing.Size(387, 233);
            this.pictureBox_StudentImage.TabIndex = 110;
            this.pictureBox_StudentImage.TabStop = false;
            // 
            // richTextBox_Address
            // 
            this.richTextBox_Address.Location = new System.Drawing.Point(260, 488);
            this.richTextBox_Address.Name = "richTextBox_Address";
            this.richTextBox_Address.Size = new System.Drawing.Size(387, 108);
            this.richTextBox_Address.TabIndex = 109;
            this.richTextBox_Address.Text = "";
            // 
            // radioBtn_Other
            // 
            this.radioBtn_Other.AutoSize = true;
            this.radioBtn_Other.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Other.ForeColor = System.Drawing.Color.White;
            this.radioBtn_Other.Location = new System.Drawing.Point(578, 356);
            this.radioBtn_Other.Name = "radioBtn_Other";
            this.radioBtn_Other.Size = new System.Drawing.Size(115, 36);
            this.radioBtn_Other.TabIndex = 108;
            this.radioBtn_Other.TabStop = true;
            this.radioBtn_Other.Text = "Other";
            this.radioBtn_Other.UseVisualStyleBackColor = true;
            // 
            // radioBtn_Female
            // 
            this.radioBtn_Female.AutoSize = true;
            this.radioBtn_Female.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Female.ForeColor = System.Drawing.Color.White;
            this.radioBtn_Female.Location = new System.Drawing.Point(370, 356);
            this.radioBtn_Female.Name = "radioBtn_Female";
            this.radioBtn_Female.Size = new System.Drawing.Size(134, 36);
            this.radioBtn_Female.TabIndex = 107;
            this.radioBtn_Female.TabStop = true;
            this.radioBtn_Female.Text = "Female";
            this.radioBtn_Female.UseVisualStyleBackColor = true;
            // 
            // radioBtn_Male
            // 
            this.radioBtn_Male.AutoSize = true;
            this.radioBtn_Male.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Male.ForeColor = System.Drawing.Color.White;
            this.radioBtn_Male.Location = new System.Drawing.Point(223, 356);
            this.radioBtn_Male.Name = "radioBtn_Male";
            this.radioBtn_Male.Size = new System.Drawing.Size(104, 36);
            this.radioBtn_Male.TabIndex = 106;
            this.radioBtn_Male.TabStop = true;
            this.radioBtn_Male.Text = "Male";
            this.radioBtn_Male.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(65, 488);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(125, 35);
            this.label7.TabIndex = 105;
            this.label7.Text = "Address:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(65, 355);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 35);
            this.label6.TabIndex = 104;
            this.label6.Text = "Gender:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(65, 284);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(193, 35);
            this.label5.TabIndex = 103;
            this.label5.Text = "Date of birth:";
            // 
            // dateTimePicker_BirthDate
            // 
            this.dateTimePicker_BirthDate.Location = new System.Drawing.Point(260, 284);
            this.dateTimePicker_BirthDate.Name = "dateTimePicker_BirthDate";
            this.dateTimePicker_BirthDate.Size = new System.Drawing.Size(387, 31);
            this.dateTimePicker_BirthDate.TabIndex = 102;
            // 
            // txt_Phone
            // 
            this.txt_Phone.Location = new System.Drawing.Point(260, 431);
            this.txt_Phone.Name = "txt_Phone";
            this.txt_Phone.Size = new System.Drawing.Size(387, 31);
            this.txt_Phone.TabIndex = 100;
            // 
            // txt_LastName
            // 
            this.txt_LastName.Location = new System.Drawing.Point(260, 226);
            this.txt_LastName.Name = "txt_LastName";
            this.txt_LastName.Size = new System.Drawing.Size(387, 31);
            this.txt_LastName.TabIndex = 99;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(65, 425);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 35);
            this.label2.TabIndex = 98;
            this.label2.Text = "Phone:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(65, 226);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 35);
            this.label3.TabIndex = 97;
            this.label3.Text = "Last Name:";
            // 
            // txt_FirstName
            // 
            this.txt_FirstName.Location = new System.Drawing.Point(261, 166);
            this.txt_FirstName.Name = "txt_FirstName";
            this.txt_FirstName.Size = new System.Drawing.Size(386, 31);
            this.txt_FirstName.TabIndex = 96;
            // 
            // txt_StudentID
            // 
            this.txt_StudentID.Location = new System.Drawing.Point(260, 25);
            this.txt_StudentID.Name = "txt_StudentID";
            this.txt_StudentID.Size = new System.Drawing.Size(273, 31);
            this.txt_StudentID.TabIndex = 95;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(65, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(169, 35);
            this.label4.TabIndex = 94;
            this.label4.Text = "First Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(65, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 35);
            this.label1.TabIndex = 93;
            this.label1.Text = "Student ID:";
            // 
            // btn_Download
            // 
            this.btn_Download.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_Download.ForeColor = System.Drawing.Color.Black;
            this.btn_Download.Location = new System.Drawing.Point(484, 885);
            this.btn_Download.Name = "btn_Download";
            this.btn_Download.Size = new System.Drawing.Size(173, 45);
            this.btn_Download.TabIndex = 117;
            this.btn_Download.Text = "Download";
            this.btn_Download.UseVisualStyleBackColor = false;
            this.btn_Download.Click += new System.EventHandler(this.btn_Download_Click);
            // 
            // listBoxStudentMatches
            // 
            this.listBoxStudentMatches.FormattingEnabled = true;
            this.listBoxStudentMatches.ItemHeight = 25;
            this.listBoxStudentMatches.Location = new System.Drawing.Point(261, 62);
            this.listBoxStudentMatches.Name = "listBoxStudentMatches";
            this.listBoxStudentMatches.Size = new System.Drawing.Size(363, 79);
            this.listBoxStudentMatches.TabIndex = 121;
            this.listBoxStudentMatches.SelectedIndexChanged += new System.EventHandler(this.listBoxStudentMatches_SelectedIndexChanged_1);
            // 
            // btnHelpStudentID
            // 
            this.btnHelpStudentID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnHelpStudentID.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHelpStudentID.Location = new System.Drawing.Point(553, 19);
            this.btnHelpStudentID.Name = "btnHelpStudentID";
            this.btnHelpStudentID.Size = new System.Drawing.Size(56, 37);
            this.btnHelpStudentID.TabIndex = 120;
            this.btnHelpStudentID.Text = "?";
            this.btnHelpStudentID.UseVisualStyleBackColor = false;
            this.btnHelpStudentID.Click += new System.EventHandler(this.btnHelpStudentID_Click);
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.Color.Goldenrod;
            this.btn_Add.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add.ForeColor = System.Drawing.Color.White;
            this.btn_Add.Location = new System.Drawing.Point(39, 974);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(191, 70);
            this.btn_Add.TabIndex = 122;
            this.btn_Add.Text = "Add";
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // progressBarLoading
            // 
            this.progressBarLoading.BackColor = System.Drawing.Color.White;
            this.progressBarLoading.ForeColor = System.Drawing.Color.LightGreen;
            this.progressBarLoading.Location = new System.Drawing.Point(1298, 488);
            this.progressBarLoading.Name = "progressBarLoading";
            this.progressBarLoading.Size = new System.Drawing.Size(302, 40);
            this.progressBarLoading.TabIndex = 126;
            // 
            // dataGridView_Students
            // 
            this.dataGridView_Students.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView_Students.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Students.Location = new System.Drawing.Point(763, 149);
            this.dataGridView_Students.Name = "dataGridView_Students";
            this.dataGridView_Students.RowHeadersWidth = 82;
            this.dataGridView_Students.RowTemplate.Height = 33;
            this.dataGridView_Students.Size = new System.Drawing.Size(1345, 770);
            this.dataGridView_Students.TabIndex = 125;
            this.dataGridView_Students.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Students_CellContentClick);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.DarkSlateGray;
            this.label9.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(997, 19);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(546, 35);
            this.label9.TabIndex = 124;
            this.label9.Text = "Search First Name, Last Name, Address:";
            // 
            // txt_Search
            // 
            this.txt_Search.BackColor = System.Drawing.SystemColors.Info;
            this.txt_Search.Location = new System.Drawing.Point(1003, 94);
            this.txt_Search.Name = "txt_Search";
            this.txt_Search.Size = new System.Drawing.Size(400, 31);
            this.txt_Search.TabIndex = 123;
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.Color.Gold;
            this.btn_Search.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.Location = new System.Drawing.Point(1463, 82);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(155, 47);
            this.btn_Search.TabIndex = 127;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // lblTotalStudents
            // 
            this.lblTotalStudents.AutoSize = true;
            this.lblTotalStudents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblTotalStudents.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalStudents.ForeColor = System.Drawing.Color.Black;
            this.lblTotalStudents.Location = new System.Drawing.Point(1839, 933);
            this.lblTotalStudents.Name = "lblTotalStudents";
            this.lblTotalStudents.Size = new System.Drawing.Size(269, 70);
            this.lblTotalStudents.TabIndex = 128;
            this.lblTotalStudents.Text = "Total Students:       \r\n\r\n";
            this.lblTotalStudents.Click += new System.EventHandler(this.lblTotalStudents_Click);
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.Color.PaleGreen;
            this.btn_Refresh.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.Location = new System.Drawing.Point(1685, 82);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(155, 47);
            this.btn_Refresh.TabIndex = 129;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // ManageStudentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(2188, 1093);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.lblTotalStudents);
            this.Controls.Add(this.btn_Search);
            this.Controls.Add(this.progressBarLoading);
            this.Controls.Add(this.dataGridView_Students);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txt_Search);
            this.Controls.Add(this.btn_Add);
            this.Controls.Add(this.listBoxStudentMatches);
            this.Controls.Add(this.btnHelpStudentID);
            this.Controls.Add(this.btn_Download);
            this.Controls.Add(this.btn_Reset);
            this.Controls.Add(this.btn_Remove);
            this.Controls.Add(this.btn_Edit);
            this.Controls.Add(this.btn_uploadImage);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.pictureBox_StudentImage);
            this.Controls.Add(this.richTextBox_Address);
            this.Controls.Add(this.radioBtn_Other);
            this.Controls.Add(this.radioBtn_Female);
            this.Controls.Add(this.radioBtn_Male);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dateTimePicker_BirthDate);
            this.Controls.Add(this.txt_Phone);
            this.Controls.Add(this.txt_LastName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_FirstName);
            this.Controls.Add(this.txt_StudentID);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Name = "ManageStudentsForm";
            this.Text = "Manage Students (23110019_HuynhGiaHan)";
            this.Load += new System.EventHandler(this.ManageStudentsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_StudentImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Students)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_Reset;
        private System.Windows.Forms.Button btn_Remove;
        private System.Windows.Forms.Button btn_Edit;
        private System.Windows.Forms.Button btn_uploadImage;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pictureBox_StudentImage;
        private System.Windows.Forms.RichTextBox richTextBox_Address;
        private System.Windows.Forms.RadioButton radioBtn_Other;
        private System.Windows.Forms.RadioButton radioBtn_Female;
        private System.Windows.Forms.RadioButton radioBtn_Male;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dateTimePicker_BirthDate;
        private System.Windows.Forms.TextBox txt_Phone;
        private System.Windows.Forms.TextBox txt_LastName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_FirstName;
        private System.Windows.Forms.TextBox txt_StudentID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Download;
        private System.Windows.Forms.ListBox listBoxStudentMatches;
        private System.Windows.Forms.Button btnHelpStudentID;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.ProgressBar progressBarLoading;
        private System.Windows.Forms.DataGridView dataGridView_Students;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_Search;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.Label lblTotalStudents;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}