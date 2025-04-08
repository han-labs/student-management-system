namespace Day02
{
    partial class FormUpdateStudent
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
            this.btn_Remove = new System.Windows.Forms.Button();
            this.btn_Edit = new System.Windows.Forms.Button();
            this.btn_uploadImage = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.pictureBox_uploadImage = new System.Windows.Forms.PictureBox();
            this.richTextBox_Address = new System.Windows.Forms.RichTextBox();
            this.radioBtn_Other = new System.Windows.Forms.RadioButton();
            this.radioBtn_Female = new System.Windows.Forms.RadioButton();
            this.radioBtn_Male = new System.Windows.Forms.RadioButton();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dateTimePicker_BirthDate = new System.Windows.Forms.DateTimePicker();
            this.btn_SignUp = new System.Windows.Forms.Label();
            this.txt_Phone = new System.Windows.Forms.TextBox();
            this.txt_lastName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_firstName = new System.Windows.Forms.TextBox();
            this.txt_studentID = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.btn_Find = new System.Windows.Forms.Button();
            this.btnAddCourse = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_uploadImage)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_Remove
            // 
            this.btn_Remove.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Remove.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Remove.ForeColor = System.Drawing.Color.White;
            this.btn_Remove.Location = new System.Drawing.Point(546, 970);
            this.btn_Remove.Name = "btn_Remove";
            this.btn_Remove.Size = new System.Drawing.Size(191, 70);
            this.btn_Remove.TabIndex = 89;
            this.btn_Remove.Text = "Remove";
            this.btn_Remove.UseVisualStyleBackColor = false;
            this.btn_Remove.Click += new System.EventHandler(this.btn_Remove_Click);
            // 
            // btn_Edit
            // 
            this.btn_Edit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btn_Edit.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Edit.ForeColor = System.Drawing.Color.White;
            this.btn_Edit.Location = new System.Drawing.Point(216, 970);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new System.Drawing.Size(191, 70);
            this.btn_Edit.TabIndex = 88;
            this.btn_Edit.Text = "Edit";
            this.btn_Edit.UseVisualStyleBackColor = false;
            this.btn_Edit.Click += new System.EventHandler(this.btn_Edit_Click);
            // 
            // btn_uploadImage
            // 
            this.btn_uploadImage.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_uploadImage.ForeColor = System.Drawing.Color.Black;
            this.btn_uploadImage.Location = new System.Drawing.Point(1027, 548);
            this.btn_uploadImage.Name = "btn_uploadImage";
            this.btn_uploadImage.Size = new System.Drawing.Size(199, 43);
            this.btn_uploadImage.TabIndex = 87;
            this.btn_uploadImage.Text = "Upload Image";
            this.btn_uploadImage.UseVisualStyleBackColor = false;
            this.btn_uploadImage.Click += new System.EventHandler(this.btn_uploadImage_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(1041, 198);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(165, 35);
            this.label8.TabIndex = 86;
            this.label8.Text = "Your photo";
            // 
            // pictureBox_uploadImage
            // 
            this.pictureBox_uploadImage.BackColor = System.Drawing.Color.Beige;
            this.pictureBox_uploadImage.Location = new System.Drawing.Point(973, 259);
            this.pictureBox_uploadImage.Name = "pictureBox_uploadImage";
            this.pictureBox_uploadImage.Size = new System.Drawing.Size(295, 241);
            this.pictureBox_uploadImage.TabIndex = 85;
            this.pictureBox_uploadImage.TabStop = false;
            // 
            // richTextBox_Address
            // 
            this.richTextBox_Address.Location = new System.Drawing.Point(303, 806);
            this.richTextBox_Address.Name = "richTextBox_Address";
            this.richTextBox_Address.Size = new System.Drawing.Size(487, 108);
            this.richTextBox_Address.TabIndex = 84;
            this.richTextBox_Address.Text = "";
            // 
            // radioBtn_Other
            // 
            this.radioBtn_Other.AutoSize = true;
            this.radioBtn_Other.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Other.Location = new System.Drawing.Point(675, 610);
            this.radioBtn_Other.Name = "radioBtn_Other";
            this.radioBtn_Other.Size = new System.Drawing.Size(115, 36);
            this.radioBtn_Other.TabIndex = 83;
            this.radioBtn_Other.TabStop = true;
            this.radioBtn_Other.Text = "Other";
            this.radioBtn_Other.UseVisualStyleBackColor = true;
            // 
            // radioBtn_Female
            // 
            this.radioBtn_Female.AutoSize = true;
            this.radioBtn_Female.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Female.Location = new System.Drawing.Point(472, 610);
            this.radioBtn_Female.Name = "radioBtn_Female";
            this.radioBtn_Female.Size = new System.Drawing.Size(134, 36);
            this.radioBtn_Female.TabIndex = 82;
            this.radioBtn_Female.TabStop = true;
            this.radioBtn_Female.Text = "Female";
            this.radioBtn_Female.UseVisualStyleBackColor = true;
            // 
            // radioBtn_Male
            // 
            this.radioBtn_Male.AutoSize = true;
            this.radioBtn_Male.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Male.Location = new System.Drawing.Point(303, 610);
            this.radioBtn_Male.Name = "radioBtn_Male";
            this.radioBtn_Male.Size = new System.Drawing.Size(104, 36);
            this.radioBtn_Male.TabIndex = 81;
            this.radioBtn_Male.TabStop = true;
            this.radioBtn_Male.Text = "Male";
            this.radioBtn_Male.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(98, 822);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(125, 35);
            this.label7.TabIndex = 80;
            this.label7.Text = "Address:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(98, 609);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 35);
            this.label6.TabIndex = 79;
            this.label6.Text = "Gender:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(98, 509);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(193, 35);
            this.label5.TabIndex = 78;
            this.label5.Text = "Date of birth:";
            // 
            // dateTimePicker_BirthDate
            // 
            this.dateTimePicker_BirthDate.Location = new System.Drawing.Point(304, 509);
            this.dateTimePicker_BirthDate.Name = "dateTimePicker_BirthDate";
            this.dateTimePicker_BirthDate.Size = new System.Drawing.Size(486, 31);
            this.dateTimePicker_BirthDate.TabIndex = 77;
            // 
            // btn_SignUp
            // 
            this.btn_SignUp.AutoSize = true;
            this.btn_SignUp.Font = new System.Drawing.Font("Berlin Sans FB Demi", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SignUp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_SignUp.Location = new System.Drawing.Point(332, 46);
            this.btn_SignUp.Name = "btn_SignUp";
            this.btn_SignUp.Size = new System.Drawing.Size(611, 67);
            this.btn_SignUp.TabIndex = 76;
            this.btn_SignUp.Text = "Edit / Remove Student";
            // 
            // txt_Phone
            // 
            this.txt_Phone.Location = new System.Drawing.Point(304, 718);
            this.txt_Phone.Name = "txt_Phone";
            this.txt_Phone.Size = new System.Drawing.Size(486, 31);
            this.txt_Phone.TabIndex = 75;
            // 
            // txt_lastName
            // 
            this.txt_lastName.Location = new System.Drawing.Point(303, 403);
            this.txt_lastName.Name = "txt_lastName";
            this.txt_lastName.Size = new System.Drawing.Size(487, 31);
            this.txt_lastName.TabIndex = 74;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(89, 712);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 35);
            this.label2.TabIndex = 73;
            this.label2.Text = "Phone:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(98, 403);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 35);
            this.label3.TabIndex = 72;
            this.label3.Text = "Last Name:";
            // 
            // txt_firstName
            // 
            this.txt_firstName.Location = new System.Drawing.Point(304, 298);
            this.txt_firstName.Name = "txt_firstName";
            this.txt_firstName.Size = new System.Drawing.Size(486, 31);
            this.txt_firstName.TabIndex = 71;
            // 
            // txt_studentID
            // 
            this.txt_studentID.Location = new System.Drawing.Point(303, 198);
            this.txt_studentID.Name = "txt_studentID";
            this.txt_studentID.Size = new System.Drawing.Size(273, 31);
            this.txt_studentID.TabIndex = 70;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(98, 298);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(169, 35);
            this.label4.TabIndex = 69;
            this.label4.Text = "First Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(98, 198);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 35);
            this.label1.TabIndex = 68;
            this.label1.Text = "Student ID:";
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.Gold;
            this.btn_Cancel.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Cancel.ForeColor = System.Drawing.Color.Black;
            this.btn_Cancel.Location = new System.Drawing.Point(1154, 970);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(191, 70);
            this.btn_Cancel.TabIndex = 91;
            this.btn_Cancel.Text = "Cancel";
            this.btn_Cancel.UseVisualStyleBackColor = false;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // btn_Find
            // 
            this.btn_Find.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btn_Find.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Find.ForeColor = System.Drawing.Color.Black;
            this.btn_Find.Location = new System.Drawing.Point(618, 192);
            this.btn_Find.Name = "btn_Find";
            this.btn_Find.Size = new System.Drawing.Size(172, 41);
            this.btn_Find.TabIndex = 92;
            this.btn_Find.Text = "Find";
            this.btn_Find.UseVisualStyleBackColor = false;
            this.btn_Find.Click += new System.EventHandler(this.btn_Find_Click);
            // 
            // btnAddCourse
            // 
            this.btnAddCourse.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnAddCourse.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCourse.ForeColor = System.Drawing.Color.White;
            this.btnAddCourse.Location = new System.Drawing.Point(886, 970);
            this.btnAddCourse.Name = "btnAddCourse";
            this.btnAddCourse.Size = new System.Drawing.Size(191, 70);
            this.btnAddCourse.TabIndex = 93;
            this.btnAddCourse.Text = "Add Course";
            this.btnAddCourse.UseVisualStyleBackColor = false;
            this.btnAddCourse.Click += new System.EventHandler(this.btnAddCourse_Click);
            // 
            // FormUpdateStudent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PowderBlue;
            this.ClientSize = new System.Drawing.Size(1357, 1107);
            this.Controls.Add(this.btnAddCourse);
            this.Controls.Add(this.btn_Find);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.btn_Remove);
            this.Controls.Add(this.btn_Edit);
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
            this.Name = "FormUpdateStudent";
            this.Text = "FormUpdateStudent";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_uploadImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_Remove;
        private System.Windows.Forms.Button btn_Edit;
        private System.Windows.Forms.Button btn_uploadImage;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pictureBox_uploadImage;
        private System.Windows.Forms.RichTextBox richTextBox_Address;
        private System.Windows.Forms.RadioButton radioBtn_Other;
        private System.Windows.Forms.RadioButton radioBtn_Female;
        private System.Windows.Forms.RadioButton radioBtn_Male;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dateTimePicker_BirthDate;
        private System.Windows.Forms.Label btn_SignUp;
        private System.Windows.Forms.TextBox txt_Phone;
        private System.Windows.Forms.TextBox txt_lastName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_firstName;
        private System.Windows.Forms.TextBox txt_studentID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Button btn_Find;
        private System.Windows.Forms.Button btnAddCourse;
    }
}