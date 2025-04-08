namespace Day02
{
    partial class FormAddStudent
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
            this.txt_firstName = new System.Windows.Forms.TextBox();
            this.txt_studentID = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_Phone = new System.Windows.Forms.TextBox();
            this.txt_lastName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_SignUp = new System.Windows.Forms.Label();
            this.dateTimePicker_BirthDate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.radioBtn_Male = new System.Windows.Forms.RadioButton();
            this.radioBtn_Female = new System.Windows.Forms.RadioButton();
            this.radioBtn_Other = new System.Windows.Forms.RadioButton();
            this.richTextBox_Address = new System.Windows.Forms.RichTextBox();
            this.pictureBox_uploadImage = new System.Windows.Forms.PictureBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_uploadImage = new System.Windows.Forms.Button();
            this.btn_Add = new System.Windows.Forms.Button();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.btn_ImportFileExcel = new System.Windows.Forms.Button();
            this.linkLabel_Back = new System.Windows.Forms.LinkLabel();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.helpProvider2 = new System.Windows.Forms.HelpProvider();
            this.btnHelpStudentID = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.listBoxStudentMatches = new System.Windows.Forms.ListBox();
            this.txt_Email = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_uploadImage)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_firstName
            // 
            this.txt_firstName.Location = new System.Drawing.Point(319, 303);
            this.txt_firstName.Name = "txt_firstName";
            this.txt_firstName.Size = new System.Drawing.Size(486, 31);
            this.txt_firstName.TabIndex = 48;
            this.txt_firstName.TextChanged += new System.EventHandler(this.txt_firstName_TextChanged);
            // 
            // txt_studentID
            // 
            this.txt_studentID.Location = new System.Drawing.Point(318, 172);
            this.txt_studentID.Name = "txt_studentID";
            this.txt_studentID.Size = new System.Drawing.Size(487, 31);
            this.txt_studentID.TabIndex = 47;
            this.txt_studentID.TextChanged += new System.EventHandler(this.txt_studentID_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(113, 303);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(169, 35);
            this.label4.TabIndex = 46;
            this.label4.Text = "First Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(113, 172);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 35);
            this.label1.TabIndex = 45;
            this.label1.Text = "Student ID:";
            // 
            // txt_Phone
            // 
            this.txt_Phone.Location = new System.Drawing.Point(319, 692);
            this.txt_Phone.Name = "txt_Phone";
            this.txt_Phone.Size = new System.Drawing.Size(486, 31);
            this.txt_Phone.TabIndex = 52;
            this.txt_Phone.TextChanged += new System.EventHandler(this.txt_Phone_TextChanged);
            // 
            // txt_lastName
            // 
            this.txt_lastName.Location = new System.Drawing.Point(318, 394);
            this.txt_lastName.Name = "txt_lastName";
            this.txt_lastName.Size = new System.Drawing.Size(487, 31);
            this.txt_lastName.TabIndex = 51;
            this.txt_lastName.TextChanged += new System.EventHandler(this.txt_lastName_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(113, 686);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 35);
            this.label2.TabIndex = 50;
            this.label2.Text = "Phone:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(113, 394);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 35);
            this.label3.TabIndex = 49;
            this.label3.Text = "Last Name:";
            // 
            // btn_SignUp
            // 
            this.btn_SignUp.AutoSize = true;
            this.btn_SignUp.Font = new System.Drawing.Font("Berlin Sans FB Demi", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SignUp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_SignUp.Location = new System.Drawing.Point(441, 33);
            this.btn_SignUp.Name = "btn_SignUp";
            this.btn_SignUp.Size = new System.Drawing.Size(488, 67);
            this.btn_SignUp.TabIndex = 53;
            this.btn_SignUp.Text = "Add New Student";
            // 
            // dateTimePicker_BirthDate
            // 
            this.dateTimePicker_BirthDate.Location = new System.Drawing.Point(319, 483);
            this.dateTimePicker_BirthDate.Name = "dateTimePicker_BirthDate";
            this.dateTimePicker_BirthDate.Size = new System.Drawing.Size(486, 31);
            this.dateTimePicker_BirthDate.TabIndex = 54;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(113, 483);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(193, 35);
            this.label5.TabIndex = 55;
            this.label5.Text = "Date of birth:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(113, 583);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 35);
            this.label6.TabIndex = 56;
            this.label6.Text = "Gender:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(113, 796);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(125, 35);
            this.label7.TabIndex = 57;
            this.label7.Text = "Address:";
            // 
            // radioBtn_Male
            // 
            this.radioBtn_Male.AutoSize = true;
            this.radioBtn_Male.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Male.Location = new System.Drawing.Point(318, 584);
            this.radioBtn_Male.Name = "radioBtn_Male";
            this.radioBtn_Male.Size = new System.Drawing.Size(104, 36);
            this.radioBtn_Male.TabIndex = 58;
            this.radioBtn_Male.TabStop = true;
            this.radioBtn_Male.Text = "Male";
            this.radioBtn_Male.UseVisualStyleBackColor = true;
            // 
            // radioBtn_Female
            // 
            this.radioBtn_Female.AutoSize = true;
            this.radioBtn_Female.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Female.Location = new System.Drawing.Point(487, 584);
            this.radioBtn_Female.Name = "radioBtn_Female";
            this.radioBtn_Female.Size = new System.Drawing.Size(134, 36);
            this.radioBtn_Female.TabIndex = 59;
            this.radioBtn_Female.TabStop = true;
            this.radioBtn_Female.Text = "Female";
            this.radioBtn_Female.UseVisualStyleBackColor = true;
            // 
            // radioBtn_Other
            // 
            this.radioBtn_Other.AutoSize = true;
            this.radioBtn_Other.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Other.Location = new System.Drawing.Point(690, 584);
            this.radioBtn_Other.Name = "radioBtn_Other";
            this.radioBtn_Other.Size = new System.Drawing.Size(115, 36);
            this.radioBtn_Other.TabIndex = 60;
            this.radioBtn_Other.TabStop = true;
            this.radioBtn_Other.Text = "Other";
            this.radioBtn_Other.UseVisualStyleBackColor = true;
            // 
            // richTextBox_Address
            // 
            this.richTextBox_Address.Location = new System.Drawing.Point(318, 780);
            this.richTextBox_Address.Name = "richTextBox_Address";
            this.richTextBox_Address.Size = new System.Drawing.Size(487, 108);
            this.richTextBox_Address.TabIndex = 61;
            this.richTextBox_Address.Text = "";
            // 
            // pictureBox_uploadImage
            // 
            this.pictureBox_uploadImage.BackColor = System.Drawing.Color.Beige;
            this.pictureBox_uploadImage.Location = new System.Drawing.Point(988, 233);
            this.pictureBox_uploadImage.Name = "pictureBox_uploadImage";
            this.pictureBox_uploadImage.Size = new System.Drawing.Size(295, 241);
            this.pictureBox_uploadImage.TabIndex = 62;
            this.pictureBox_uploadImage.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(1056, 172);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(165, 35);
            this.label8.TabIndex = 63;
            this.label8.Text = "Your photo";
            // 
            // btn_uploadImage
            // 
            this.btn_uploadImage.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_uploadImage.ForeColor = System.Drawing.Color.Black;
            this.btn_uploadImage.Location = new System.Drawing.Point(1042, 522);
            this.btn_uploadImage.Name = "btn_uploadImage";
            this.btn_uploadImage.Size = new System.Drawing.Size(199, 43);
            this.btn_uploadImage.TabIndex = 64;
            this.btn_uploadImage.Text = "Upload Image";
            this.btn_uploadImage.UseVisualStyleBackColor = false;
            this.btn_uploadImage.Click += new System.EventHandler(this.btn_uploadImage_Click);
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.Color.Green;
            this.btn_Add.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add.ForeColor = System.Drawing.Color.White;
            this.btn_Add.Location = new System.Drawing.Point(633, 944);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(191, 70);
            this.btn_Add.TabIndex = 66;
            this.btn_Add.Text = "Add";
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Cancel.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Cancel.ForeColor = System.Drawing.Color.White;
            this.btn_Cancel.Location = new System.Drawing.Point(199, 944);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(191, 70);
            this.btn_Cancel.TabIndex = 65;
            this.btn_Cancel.Text = "Cancel";
            this.btn_Cancel.UseVisualStyleBackColor = false;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // btn_ImportFileExcel
            // 
            this.btn_ImportFileExcel.BackColor = System.Drawing.Color.Goldenrod;
            this.btn_ImportFileExcel.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ImportFileExcel.ForeColor = System.Drawing.Color.White;
            this.btn_ImportFileExcel.Location = new System.Drawing.Point(1062, 944);
            this.btn_ImportFileExcel.Name = "btn_ImportFileExcel";
            this.btn_ImportFileExcel.Size = new System.Drawing.Size(221, 70);
            this.btn_ImportFileExcel.TabIndex = 67;
            this.btn_ImportFileExcel.Text = "Import Excel File";
            this.btn_ImportFileExcel.UseVisualStyleBackColor = false;
            this.btn_ImportFileExcel.Click += new System.EventHandler(this.btn_ImportFileExcel_Click_1);
            // 
            // linkLabel_Back
            // 
            this.linkLabel_Back.AutoSize = true;
            this.linkLabel_Back.Font = new System.Drawing.Font("Arial Black", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_Back.LinkColor = System.Drawing.Color.Navy;
            this.linkLabel_Back.Location = new System.Drawing.Point(53, 53);
            this.linkLabel_Back.Name = "linkLabel_Back";
            this.linkLabel_Back.Size = new System.Drawing.Size(107, 45);
            this.linkLabel_Back.TabIndex = 68;
            this.linkLabel_Back.TabStop = true;
            this.linkLabel_Back.Text = "Back";
            this.linkLabel_Back.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_Back_LinkClicked);
            // 
            // btnHelpStudentID
            // 
            this.btnHelpStudentID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnHelpStudentID.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHelpStudentID.Location = new System.Drawing.Point(831, 160);
            this.btnHelpStudentID.Name = "btnHelpStudentID";
            this.btnHelpStudentID.Size = new System.Drawing.Size(56, 43);
            this.btnHelpStudentID.TabIndex = 69;
            this.btnHelpStudentID.Text = "?";
            this.btnHelpStudentID.UseVisualStyleBackColor = false;
            this.btnHelpStudentID.Click += new System.EventHandler(this.btnHelpStudentID_Click);
            // 
            // listBoxStudentMatches
            // 
            this.listBoxStudentMatches.FormattingEnabled = true;
            this.listBoxStudentMatches.ItemHeight = 25;
            this.listBoxStudentMatches.Location = new System.Drawing.Point(319, 209);
            this.listBoxStudentMatches.Name = "listBoxStudentMatches";
            this.listBoxStudentMatches.Size = new System.Drawing.Size(486, 79);
            this.listBoxStudentMatches.TabIndex = 70;
            // 
            // txt_Email
            // 
            this.txt_Email.Location = new System.Drawing.Point(1008, 644);
            this.txt_Email.Name = "txt_Email";
            this.txt_Email.Size = new System.Drawing.Size(479, 31);
            this.txt_Email.TabIndex = 72;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(882, 644);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(98, 35);
            this.label9.TabIndex = 71;
            this.label9.Text = "Email:";
            // 
            // FormAddStudent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PowderBlue;
            this.ClientSize = new System.Drawing.Size(1611, 1083);
            this.Controls.Add(this.txt_Email);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.listBoxStudentMatches);
            this.Controls.Add(this.btnHelpStudentID);
            this.Controls.Add(this.linkLabel_Back);
            this.Controls.Add(this.btn_ImportFileExcel);
            this.Controls.Add(this.btn_Add);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.btn_uploadImage);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.pictureBox_uploadImage);
            this.Controls.Add(this.richTextBox_Address);
            this.Controls.Add(this.radioBtn_Other);
            this.Controls.Add(this.radioBtn_Female);
            this.Controls.Add(this.radioBtn_Male);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dateTimePicker_BirthDate);
            this.Controls.Add(this.btn_SignUp);
            this.Controls.Add(this.txt_Phone);
            this.Controls.Add(this.txt_lastName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_firstName);
            this.Controls.Add(this.txt_studentID);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Name = "FormAddStudent";
            this.Text = "FormAddStudent (23110019_HuynhGiaHan)";
            this.Load += new System.EventHandler(this.FormAddStudent_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_uploadImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_firstName;
        private System.Windows.Forms.TextBox txt_studentID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_Phone;
        private System.Windows.Forms.TextBox txt_lastName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label btn_SignUp;
        private System.Windows.Forms.DateTimePicker dateTimePicker_BirthDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RadioButton radioBtn_Male;
        private System.Windows.Forms.RadioButton radioBtn_Female;
        private System.Windows.Forms.RadioButton radioBtn_Other;
        private System.Windows.Forms.RichTextBox richTextBox_Address;
        private System.Windows.Forms.PictureBox pictureBox_uploadImage;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btn_uploadImage;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Button btn_ImportFileExcel;
        private System.Windows.Forms.LinkLabel linkLabel_Back;
        private System.Windows.Forms.HelpProvider helpProvider1;
        private System.Windows.Forms.HelpProvider helpProvider2;
        private System.Windows.Forms.Button btnHelpStudentID;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ListBox listBoxStudentMatches;
        private System.Windows.Forms.TextBox txt_Email;
        private System.Windows.Forms.Label label9;
    }
}