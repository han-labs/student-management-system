namespace Day02
{
    partial class FormForgetPassword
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormForgetPassword));
            this.labelNotice = new System.Windows.Forms.Label();
            this.btn_SendCode = new System.Windows.Forms.Button();
            this.txt_Code = new System.Windows.Forms.TextBox();
            this.txt_Email = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox_Logo = new System.Windows.Forms.PictureBox();
            this.btn_SignUp = new System.Windows.Forms.Label();
            this.btn_Verify = new System.Windows.Forms.Button();
            this.linkLabel_Back = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Logo)).BeginInit();
            this.SuspendLayout();
            // 
            // labelNotice
            // 
            this.labelNotice.AutoSize = true;
            this.labelNotice.Location = new System.Drawing.Point(965, 236);
            this.labelNotice.Name = "labelNotice";
            this.labelNotice.Size = new System.Drawing.Size(0, 25);
            this.labelNotice.TabIndex = 48;
            // 
            // btn_SendCode
            // 
            this.btn_SendCode.BackColor = System.Drawing.Color.Gold;
            this.btn_SendCode.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SendCode.Location = new System.Drawing.Point(921, 290);
            this.btn_SendCode.Name = "btn_SendCode";
            this.btn_SendCode.Size = new System.Drawing.Size(170, 47);
            this.btn_SendCode.TabIndex = 45;
            this.btn_SendCode.Text = "Send Code";
            this.btn_SendCode.UseVisualStyleBackColor = false;
            this.btn_SendCode.Click += new System.EventHandler(this.btn_SendCode_Click);
            // 
            // txt_Code
            // 
            this.txt_Code.Location = new System.Drawing.Point(391, 405);
            this.txt_Code.Name = "txt_Code";
            this.txt_Code.Size = new System.Drawing.Size(486, 31);
            this.txt_Code.TabIndex = 44;
            // 
            // txt_Email
            // 
            this.txt_Email.Location = new System.Drawing.Point(390, 300);
            this.txt_Email.Name = "txt_Email";
            this.txt_Email.Size = new System.Drawing.Size(487, 31);
            this.txt_Email.TabIndex = 43;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(249, 405);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 35);
            this.label4.TabIndex = 42;
            this.label4.Text = "Code:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(249, 300);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 35);
            this.label1.TabIndex = 41;
            this.label1.Text = "Email:";
            // 
            // pictureBox_Logo
            // 
            this.pictureBox_Logo.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_Logo.Image")));
            this.pictureBox_Logo.Location = new System.Drawing.Point(217, 76);
            this.pictureBox_Logo.Name = "pictureBox_Logo";
            this.pictureBox_Logo.Size = new System.Drawing.Size(122, 141);
            this.pictureBox_Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_Logo.TabIndex = 39;
            this.pictureBox_Logo.TabStop = false;
            // 
            // btn_SignUp
            // 
            this.btn_SignUp.AutoSize = true;
            this.btn_SignUp.Font = new System.Drawing.Font("Berlin Sans FB Demi", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SignUp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_SignUp.Location = new System.Drawing.Point(440, 111);
            this.btn_SignUp.Name = "btn_SignUp";
            this.btn_SignUp.Size = new System.Drawing.Size(504, 67);
            this.btn_SignUp.TabIndex = 31;
            this.btn_SignUp.Text = "Forget Password ?";
            // 
            // btn_Verify
            // 
            this.btn_Verify.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.btn_Verify.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Verify.Location = new System.Drawing.Point(549, 559);
            this.btn_Verify.Name = "btn_Verify";
            this.btn_Verify.Size = new System.Drawing.Size(226, 47);
            this.btn_Verify.TabIndex = 49;
            this.btn_Verify.Text = "Verify Code";
            this.btn_Verify.UseVisualStyleBackColor = false;
            this.btn_Verify.Click += new System.EventHandler(this.btn_Verify_Click);
            // 
            // linkLabel_Back
            // 
            this.linkLabel_Back.AutoSize = true;
            this.linkLabel_Back.Font = new System.Drawing.Font("Arial Black", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel_Back.LinkColor = System.Drawing.Color.Navy;
            this.linkLabel_Back.Location = new System.Drawing.Point(23, 30);
            this.linkLabel_Back.Name = "linkLabel_Back";
            this.linkLabel_Back.Size = new System.Drawing.Size(107, 45);
            this.linkLabel_Back.TabIndex = 50;
            this.linkLabel_Back.TabStop = true;
            this.linkLabel_Back.Text = "Back";
            this.linkLabel_Back.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel_Back_LinkClicked_1);
            // 
            // FormForgetPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(1306, 729);
            this.Controls.Add(this.linkLabel_Back);
            this.Controls.Add(this.btn_Verify);
            this.Controls.Add(this.labelNotice);
            this.Controls.Add(this.btn_SendCode);
            this.Controls.Add(this.txt_Code);
            this.Controls.Add(this.txt_Email);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox_Logo);
            this.Controls.Add(this.btn_SignUp);
            this.Name = "FormForgetPassword";
            this.Text = "Form Forget Password (23110019_HuynhGiaHan)";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelNotice;
        private System.Windows.Forms.Button btn_SendCode;
        private System.Windows.Forms.TextBox txt_Code;
        private System.Windows.Forms.TextBox txt_Email;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox_Logo;
        private System.Windows.Forms.Label btn_SignUp;
        private System.Windows.Forms.Button btn_Verify;
        private System.Windows.Forms.LinkLabel linkLabel_Back;
    }
}