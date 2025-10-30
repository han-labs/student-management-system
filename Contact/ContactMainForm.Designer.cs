namespace Day02
{
    partial class ContactMainForm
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
            this.btnRemove = new System.Windows.Forms.Button();
            this.btn_selectContact = new System.Windows.Forms.Button();
            this.btn_SignUp = new System.Windows.Forms.Label();
            this.txtContactId = new System.Windows.Forms.TextBox();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.helpProvider2 = new System.Windows.Forms.HelpProvider();
            this.label1 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.label7 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.btn_Add = new System.Windows.Forms.Button();
            this.btn_Edit = new System.Windows.Forms.Button();
            this.groupBoxContact = new System.Windows.Forms.GroupBox();
            this.btn_ShowFullList = new System.Windows.Forms.Button();
            this.picProfile = new System.Windows.Forms.PictureBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.dgvContact = new System.Windows.Forms.DataGridView();
            this.groupBoxContact.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContact)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRemove.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Location = new System.Drawing.Point(27, 93);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(709, 70);
            this.btnRemove.TabIndex = 115;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btn_selectContact
            // 
            this.btn_selectContact.BackColor = System.Drawing.Color.MistyRose;
            this.btn_selectContact.ForeColor = System.Drawing.Color.Black;
            this.btn_selectContact.Location = new System.Drawing.Point(556, 25);
            this.btn_selectContact.Name = "btn_selectContact";
            this.btn_selectContact.Size = new System.Drawing.Size(180, 43);
            this.btn_selectContact.TabIndex = 114;
            this.btn_selectContact.Text = "Select Contact";
            this.btn_selectContact.UseVisualStyleBackColor = false;
            this.btn_selectContact.Click += new System.EventHandler(this.btn_selectContact_Click);
            // 
            // btn_SignUp
            // 
            this.btn_SignUp.AutoSize = true;
            this.btn_SignUp.Font = new System.Drawing.Font("Berlin Sans FB Demi", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SignUp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btn_SignUp.Location = new System.Drawing.Point(26, 178);
            this.btn_SignUp.Name = "btn_SignUp";
            this.btn_SignUp.Size = new System.Drawing.Size(171, 50);
            this.btn_SignUp.TabIndex = 111;
            this.btn_SignUp.Text = "Contact";
            // 
            // txtContactId
            // 
            this.txtContactId.Location = new System.Drawing.Point(285, 31);
            this.txtContactId.Name = "txtContactId";
            this.txtContactId.Size = new System.Drawing.Size(242, 31);
            this.txtContactId.TabIndex = 109;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Berlin Sans FB", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(21, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(244, 35);
            this.label1.TabIndex = 107;
            this.label1.Text = "Enter Contact ID:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(137, 12);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(174, 29);
            this.label7.TabIndex = 126;
            this.label7.Text = "Welcome Back\r\n";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.Location = new System.Drawing.Point(12, 104);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(149, 29);
            this.linkLabel1.TabIndex = 127;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Edit my info";
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel2.Location = new System.Drawing.Point(186, 104);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(97, 29);
            this.linkLabel2.TabIndex = 128;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "Refresh";
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.Color.CadetBlue;
            this.btn_Add.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add.ForeColor = System.Drawing.Color.White;
            this.btn_Add.Location = new System.Drawing.Point(34, 241);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(173, 62);
            this.btn_Add.TabIndex = 129;
            this.btn_Add.Text = "Add";
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click_1);
            // 
            // btn_Edit
            // 
            this.btn_Edit.BackColor = System.Drawing.Color.CadetBlue;
            this.btn_Edit.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Edit.ForeColor = System.Drawing.Color.White;
            this.btn_Edit.Location = new System.Drawing.Point(35, 331);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new System.Drawing.Size(173, 64);
            this.btn_Edit.TabIndex = 130;
            this.btn_Edit.Text = "Edit";
            this.btn_Edit.UseVisualStyleBackColor = false;
            this.btn_Edit.Click += new System.EventHandler(this.btn_Edit_Click);
            // 
            // groupBoxContact
            // 
            this.groupBoxContact.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.groupBoxContact.Controls.Add(this.btn_selectContact);
            this.groupBoxContact.Controls.Add(this.label1);
            this.groupBoxContact.Controls.Add(this.txtContactId);
            this.groupBoxContact.Controls.Add(this.btnRemove);
            this.groupBoxContact.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.groupBoxContact.Location = new System.Drawing.Point(35, 453);
            this.groupBoxContact.Name = "groupBoxContact";
            this.groupBoxContact.Size = new System.Drawing.Size(757, 184);
            this.groupBoxContact.TabIndex = 131;
            this.groupBoxContact.TabStop = false;
            // 
            // btn_ShowFullList
            // 
            this.btn_ShowFullList.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btn_ShowFullList.Font = new System.Drawing.Font("Berlin Sans FB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ShowFullList.ForeColor = System.Drawing.Color.White;
            this.btn_ShowFullList.Location = new System.Drawing.Point(62, 667);
            this.btn_ShowFullList.Name = "btn_ShowFullList";
            this.btn_ShowFullList.Size = new System.Drawing.Size(709, 70);
            this.btn_ShowFullList.TabIndex = 116;
            this.btn_ShowFullList.Text = "Show Full List";
            this.btn_ShowFullList.UseVisualStyleBackColor = false;
            this.btn_ShowFullList.Click += new System.EventHandler(this.btn_ShowFullList_Click);
            // 
            // picProfile
            // 
            this.picProfile.BackColor = System.Drawing.Color.White;
            this.picProfile.Location = new System.Drawing.Point(12, 12);
            this.picProfile.Name = "picProfile";
            this.picProfile.Size = new System.Drawing.Size(100, 78);
            this.picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picProfile.TabIndex = 132;
            this.picProfile.TabStop = false;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullName.Location = new System.Drawing.Point(317, 12);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(119, 29);
            this.lblFullName.TabIndex = 133;
            this.lblFullName.Text = "Full name";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.Location = new System.Drawing.Point(137, 61);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(120, 29);
            this.lblUsername.TabIndex = 135;
            this.lblUsername.Text = "username";
            // 
            // dgvContact
            // 
            this.dgvContact.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContact.Location = new System.Drawing.Point(62, 797);
            this.dgvContact.Name = "dgvContact";
            this.dgvContact.RowHeadersWidth = 82;
            this.dgvContact.RowTemplate.Height = 33;
            this.dgvContact.Size = new System.Drawing.Size(709, 283);
            this.dgvContact.TabIndex = 136;
            this.dgvContact.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvContact_CellContentClick);
            // 
            // ContactMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(855, 1183);
            this.Controls.Add(this.dgvContact);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.picProfile);
            this.Controls.Add(this.btn_ShowFullList);
            this.Controls.Add(this.groupBoxContact);
            this.Controls.Add(this.btn_Edit);
            this.Controls.Add(this.btn_Add);
            this.Controls.Add(this.linkLabel2);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btn_SignUp);
            this.Name = "ContactMainForm";
            this.Text = "ContactMainForm";
            this.groupBoxContact.ResumeLayout(false);
            this.groupBoxContact.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContact)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btn_selectContact;
        private System.Windows.Forms.Label btn_SignUp;
        private System.Windows.Forms.TextBox txtContactId;
        private System.Windows.Forms.HelpProvider helpProvider1;
        private System.Windows.Forms.HelpProvider helpProvider2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.LinkLabel linkLabel2;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.Button btn_Edit;
        private System.Windows.Forms.GroupBox groupBoxContact;
        private System.Windows.Forms.Button btn_ShowFullList;
        private System.Windows.Forms.PictureBox picProfile;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.DataGridView dgvContact;
    }
}