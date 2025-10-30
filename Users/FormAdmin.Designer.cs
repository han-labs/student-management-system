namespace Day02
{
    partial class FormAdmin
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
            this.dgvRequestReview = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequestReview)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvRequestReview
            // 
            this.dgvRequestReview.BackgroundColor = System.Drawing.Color.White;
            this.dgvRequestReview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRequestReview.Location = new System.Drawing.Point(57, 205);
            this.dgvRequestReview.Name = "dgvRequestReview";
            this.dgvRequestReview.RowHeadersWidth = 82;
            this.dgvRequestReview.RowTemplate.Height = 33;
            this.dgvRequestReview.Size = new System.Drawing.Size(1494, 557);
            this.dgvRequestReview.TabIndex = 0;
            this.dgvRequestReview.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRequestReview_CellContentClick);
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(1623, 921);
            this.Controls.Add(this.dgvRequestReview);
            this.Name = "FormAdmin";
            this.Text = "Admin (23110019_HuynhGiaHan)";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequestReview)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvRequestReview;
    }
}