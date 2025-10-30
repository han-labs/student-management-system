namespace Day02
{
    partial class FormSignUp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSignUp));
            this.pictureBox_Logo = new System.Windows.Forms.PictureBox();
            this.radioBtn_HumanResource = new System.Windows.Forms.RadioButton();
            this.radioBtn_Student = new System.Windows.Forms.RadioButton();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.txt_Password = new System.Windows.Forms.TextBox();
            this.txt_Username = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_SignUp = new System.Windows.Forms.Label();
            this.button_SignUp = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_Email = new System.Windows.Forms.TextBox();
            this.txt_Code = new System.Windows.Forms.TextBox();
            this.btn_SendCode = new System.Windows.Forms.Button();
            this.txt_RePassword = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.labelNotice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Logo)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox_Logo
            // 
            this.pictureBox_Logo.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Logo.Image")));
            this.pictureBox_Logo.Location = new System.Drawing.Point(77, 47);
            this.pictureBox_Logo.Name = "pictureBox_Logo";
            this.pictureBox_Logo.Size = new System.Drawing.Size(122, 141);
            this.pictureBox_Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_Logo.TabIndex = 21;
            this.pictureBox_Logo.TabStop = false;
            // 
            // radioBtn_HumanResource
            // 
            this.radioBtn_HumanResource.AutoSize = true;
            this.radioBtn_HumanResource.Font = new System.Drawing.Font("Berlin Sans FB", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_HumanResource.ForeColor = System.Drawing.Color.White;
            this.radioBtn_HumanResource.Location = new System.Drawing.Point(471, 725);
            this.radioBtn_HumanResource.Name = "radioBtn_HumanResource";
            this.radioBtn_HumanResource.Size = new System.Drawing.Size(234, 34);
            this.radioBtn_HumanResource.TabIndex = 18;
            this.radioBtn_HumanResource.TabStop = true;
            this.radioBtn_HumanResource.Text = "Human Resource";
            this.radioBtn_HumanResource.UseVisualStyleBackColor = true;
            // 
            // radioBtn_Student
            // 
            this.radioBtn_Student.AutoSize = true;
            this.radioBtn_Student.Font = new System.Drawing.Font("Berlin Sans FB", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioBtn_Student.ForeColor = System.Drawing.Color.White;
            this.radioBtn_Student.Location = new System.Drawing.Point(203, 725);
            this.radioBtn_Student.Name = "radioBtn_Student";
            this.radioBtn_Student.Size = new System.Drawing.Size(132, 34);
            this.radioBtn_Student.TabIndex = 17;
            this.radioBtn_Student.TabStop = true;
            this.radioBtn_Student.Text = "Student";
            this.radioBtn_Student.UseVisualStyleBackColor = true;
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Cancel.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Cancel.ForeColor = System.Drawing.Color.White;
            this.btn_Cancel.Location = new System.Drawing.Point(203, 805);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(191, 70);
            this.btn_Cancel.TabIndex = 16;
            this.btn_Cancel.Text = "Cancel";
            this.btn_Cancel.UseVisualStyleBackColor = false;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // txt_Password
            // 
            this.txt_Password.Location = new System.Drawing.Point(360, 562);
            this.txt_Password.Name = "txt_Password";
            this.txt_Password.Size = new System.Drawing.Size(377, 31);
            this.txt_Password.TabIndex = 15;
            // 
            // txt_Username
            // 
            this.txt_Username.Location = new System.Drawing.Point(360, 483);
            this.txt_Username.Name = "txt_Username";
            this.txt_Username.Size = new System.Drawing.Size(377, 31);
            this.txt_Username.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(150, 558);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 35);
            this.label3.TabIndex = 13;
            this.label3.Text = "Password:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(150, 483);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 35);
            this.label2.TabIndex = 12;
            this.label2.Text = "Username:";
            // 
            // btn_SignUp
            // 
            this.btn_SignUp.AutoSize = true;
            this.btn_SignUp.Font = new System.Drawing.Font("Berlin Sans FB Demi", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SignUp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_SignUp.Location = new System.Drawing.Point(300, 82);
            this.btn_SignUp.Name = "btn_SignUp";
            this.btn_SignUp.Size = new System.Drawing.Size(452, 67);
            this.btn_SignUp.TabIndex = 11;
            this.btn_SignUp.Text = "Sign Up Account";
            // 
            // button_SignUp
            // 
            this.button_SignUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button_SignUp.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_SignUp.ForeColor = System.Drawing.Color.White;
            this.button_SignUp.Location = new System.Drawing.Point(546, 805);
            this.button_SignUp.Name = "button_SignUp";
            this.button_SignUp.Size = new System.Drawing.Size(191, 70);
            this.button_SignUp.TabIndex = 22;
            this.button_SignUp.Text = "SignUp";
            this.button_SignUp.UseVisualStyleBackColor = false;
            this.button_SignUp.Click += new System.EventHandler(this.button_SignUp_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(109, 271);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 35);
            this.label1.TabIndex = 23;
            this.label1.Text = "Email:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(109, 376);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 35);
            this.label4.TabIndex = 24;
            this.label4.Text = "Code:";
            // 
            // txt_Email
            // 
            this.txt_Email.Location = new System.Drawing.Point(250, 271);
            this.txt_Email.Name = "txt_Email";
            this.txt_Email.Size = new System.Drawing.Size(487, 31);
            this.txt_Email.TabIndex = 25;
            // 
            // txt_Code
            // 
            this.txt_Code.Location = new System.Drawing.Point(251, 376);
            this.txt_Code.Name = "txt_Code";
            this.txt_Code.Size = new System.Drawing.Size(486, 31);
            this.txt_Code.TabIndex = 26;
            // 
            // btn_SendCode
            // 
            this.btn_SendCode.BackColor = System.Drawing.Color.Gold;
            this.btn_SendCode.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SendCode.Location = new System.Drawing.Point(781, 261);
            this.btn_SendCode.Name = "btn_SendCode";
            this.btn_SendCode.Size = new System.Drawing.Size(170, 47);
            this.btn_SendCode.TabIndex = 27;
            this.btn_SendCode.Text = "Send Code";
            this.btn_SendCode.UseVisualStyleBackColor = false;
            this.btn_SendCode.Click += new System.EventHandler(this.btn_SendCode_Click);
            // 
            // txt_RePassword
            // 
            this.txt_RePassword.Location = new System.Drawing.Point(360, 637);
            this.txt_RePassword.Name = "txt_RePassword";
            this.txt_RePassword.Size = new System.Drawing.Size(377, 31);
            this.txt_RePassword.TabIndex = 29;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(150, 633);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(194, 35);
            this.label5.TabIndex = 28;
            this.label5.Text = "Re-Password:";
            // 
            // labelNotice
            // 
            this.labelNotice.AutoSize = true;
            this.labelNotice.Location = new System.Drawing.Point(825, 207);
            this.labelNotice.Name = "labelNotice";
            this.labelNotice.Size = new System.Drawing.Size(0, 25);
            this.labelNotice.TabIndex = 30;
            // 
            // FormSignUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(1037, 976);
            this.Controls.Add(this.labelNotice);
            this.Controls.Add(this.txt_RePassword);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btn_SendCode);
            this.Controls.Add(this.txt_Code);
            this.Controls.Add(this.txt_Email);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_SignUp);
            this.Controls.Add(this.pictureBox_Logo);
            this.Controls.Add(this.radioBtn_HumanResource);
            this.Controls.Add(this.radioBtn_Student);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.txt_Password);
            this.Controls.Add(this.txt_Username);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_SignUp);
            this.Name = "FormSignUp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormSignUp (23110019_HuynhGiaHan)";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_Logo;
        private System.Windows.Forms.RadioButton radioBtn_HumanResource;
        private System.Windows.Forms.RadioButton radioBtn_Student;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.TextBox txt_Password;
        private System.Windows.Forms.TextBox txt_Username;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label btn_SignUp;
        private System.Windows.Forms.Button button_SignUp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_Email;
        private System.Windows.Forms.TextBox txt_Code;
        private System.Windows.Forms.Button btn_SendCode;
        private System.Windows.Forms.TextBox txt_RePassword;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labelNotice;
    }
}