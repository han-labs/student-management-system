namespace Day02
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_Username = new System.Windows.Forms.TextBox();
            this.txt_Password = new System.Windows.Forms.TextBox();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.radioBtn_Student = new System.Windows.Forms.RadioButton();
            this.radioBtn_HumanResource = new System.Windows.Forms.RadioButton();
            this.btn_Login = new System.Windows.Forms.Button();
            this.linkLabel_newUser = new System.Windows.Forms.LinkLabel();
            this.pictureBox_Logo = new System.Windows.Forms.PictureBox();
            this.linkLabel_forgetPassword = new System.Windows.Forms.LinkLabel();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Logo)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB Demi", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(362, 103);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(327, 55);
            this.label1.TabIndex = 0;
            this.label1.Text = "Account Login";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(117, 251);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 35);
            this.label2.TabIndex = 1;
            this.label2.Text = "Username:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(117, 339);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 35);
            this.label3.TabIndex = 2;
            this.label3.Text = "Password:";
            // 
            // txt_Username
            // 
            this.txt_Username.Location = new System.Drawing.Point(302, 251);
            this.txt_Username.Name = "txt_Username";
            this.txt_Username.Size = new System.Drawing.Size(430, 31);
            this.txt_Username.TabIndex = 3;
            // 
            // txt_Password
            // 
            this.txt_Password.Location = new System.Drawing.Point(302, 345);
            this.txt_Password.Name = "txt_Password";
            this.txt_Password.Size = new System.Drawing.Size(430, 31);
            this.txt_Password.TabIndex = 4;
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Cancel.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Cancel.ForeColor = System.Drawing.Color.White;
            this.btn_Cancel.Location = new System.Drawing.Point(168, 454);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(191, 70);
            this.btn_Cancel.TabIndex = 5;
            this.btn_Cancel.Text = "Cancel";
            this.btn_Cancel.UseVisualStyleBackColor = false;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // radioBtn_Student
            // 
            this.radioBtn_Student.AutoSize = true;
            this.radioBtn_Student.Font = new System.Drawing.Font("Berlin Sans FB", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Student.ForeColor = System.Drawing.Color.White;
            this.radioBtn_Student.Location = new System.Drawing.Point(201, 555);
            this.radioBtn_Student.Name = "radioBtn_Student";
            this.radioBtn_Student.Size = new System.Drawing.Size(121, 30);
            this.radioBtn_Student.TabIndex = 6;
            this.radioBtn_Student.TabStop = true;
            this.radioBtn_Student.Text = "Student";
            this.radioBtn_Student.UseVisualStyleBackColor = true;
            // 
            // radioBtn_HumanResource
            // 
            this.radioBtn_HumanResource.AutoSize = true;
            this.radioBtn_HumanResource.Font = new System.Drawing.Font("Berlin Sans FB", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_HumanResource.ForeColor = System.Drawing.Color.White;
            this.radioBtn_HumanResource.Location = new System.Drawing.Point(541, 555);
            this.radioBtn_HumanResource.Name = "radioBtn_HumanResource";
            this.radioBtn_HumanResource.Size = new System.Drawing.Size(214, 30);
            this.radioBtn_HumanResource.TabIndex = 7;
            this.radioBtn_HumanResource.TabStop = true;
            this.radioBtn_HumanResource.Text = "Human Resource";
            this.radioBtn_HumanResource.UseVisualStyleBackColor = true;
            // 
            // btn_Login
            // 
            this.btn_Login.BackColor = System.Drawing.Color.Green;
            this.btn_Login.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Login.ForeColor = System.Drawing.Color.White;
            this.btn_Login.Location = new System.Drawing.Point(541, 454);
            this.btn_Login.Name = "btn_Login";
            this.btn_Login.Size = new System.Drawing.Size(191, 70);
            this.btn_Login.TabIndex = 8;
            this.btn_Login.Text = "Login";
            this.btn_Login.UseVisualStyleBackColor = false;
            this.btn_Login.Click += new System.EventHandler(this.btn_Login_Click);
            // 
            // linkLabel_newUser
            // 
            this.linkLabel_newUser.ActiveLinkColor = System.Drawing.Color.DarkViolet;
            this.linkLabel_newUser.AutoSize = true;
            this.linkLabel_newUser.Font = new System.Drawing.Font("Berlin Sans FB", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_newUser.LinkColor = System.Drawing.Color.Lime;
            this.linkLabel_newUser.Location = new System.Drawing.Point(257, 631);
            this.linkLabel_newUser.Name = "linkLabel_newUser";
            this.linkLabel_newUser.Size = new System.Drawing.Size(119, 26);
            this.linkLabel_newUser.TabIndex = 9;
            this.linkLabel_newUser.TabStop = true;
            this.linkLabel_newUser.Text = "New User?";
            this.linkLabel_newUser.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_newUser_LinkClicked);
            // 
            // pictureBox_Logo
            // 
            this.pictureBox_Logo.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Logo.Image")));
            this.pictureBox_Logo.Location = new System.Drawing.Point(123, 57);
            this.pictureBox_Logo.Name = "pictureBox_Logo";
            this.pictureBox_Logo.Size = new System.Drawing.Size(122, 141);
            this.pictureBox_Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_Logo.TabIndex = 10;
            this.pictureBox_Logo.TabStop = false;
            // 
            // linkLabel_forgetPassword
            // 
            this.linkLabel_forgetPassword.ActiveLinkColor = System.Drawing.Color.DarkViolet;
            this.linkLabel_forgetPassword.AutoSize = true;
            this.linkLabel_forgetPassword.Font = new System.Drawing.Font("Berlin Sans FB", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_forgetPassword.LinkColor = System.Drawing.Color.Lime;
            this.linkLabel_forgetPassword.Location = new System.Drawing.Point(480, 631);
            this.linkLabel_forgetPassword.Name = "linkLabel_forgetPassword";
            this.linkLabel_forgetPassword.Size = new System.Drawing.Size(188, 26);
            this.linkLabel_forgetPassword.TabIndex = 11;
            this.linkLabel_forgetPassword.TabStop = true;
            this.linkLabel_forgetPassword.Text = "Forget Password?";
            this.linkLabel_forgetPassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_forgetPassword_LinkClicked);
            // 
            // toolTip1
            // 
            this.toolTip1.ToolTipTitle = "Nhập ký tự";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(939, 744);
            this.Controls.Add(this.linkLabel_forgetPassword);
            this.Controls.Add(this.pictureBox_Logo);
            this.Controls.Add(this.linkLabel_newUser);
            this.Controls.Add(this.btn_Login);
            this.Controls.Add(this.radioBtn_HumanResource);
            this.Controls.Add(this.radioBtn_Student);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.txt_Password);
            this.Controls.Add(this.txt_Username);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login Form (23110019_HuynhGiaHan)";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_Username;
        private System.Windows.Forms.TextBox txt_Password;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.RadioButton radioBtn_Student;
        private System.Windows.Forms.RadioButton radioBtn_HumanResource;
        private System.Windows.Forms.Button btn_Login;
        private System.Windows.Forms.LinkLabel linkLabel_newUser;
        private System.Windows.Forms.PictureBox pictureBox_Logo;
        private System.Windows.Forms.LinkLabel linkLabel_forgetPassword;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}

