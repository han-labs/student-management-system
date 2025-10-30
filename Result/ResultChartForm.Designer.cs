namespace Day02
{
    partial class ResultChartForm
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
            this.picPassVsFail = new System.Windows.Forms.PictureBox();
            this.picPassClassification = new System.Windows.Forms.PictureBox();
            this.lblPassVsFail = new System.Windows.Forms.Label();
            this.lblPassClassification = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picPassVsFail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPassClassification)).BeginInit();
            this.SuspendLayout();
            // 
            // picPassVsFail
            // 
            this.picPassVsFail.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.picPassVsFail.Location = new System.Drawing.Point(65, 170);
            this.picPassVsFail.Name = "picPassVsFail";
            this.picPassVsFail.Size = new System.Drawing.Size(571, 506);
            this.picPassVsFail.TabIndex = 0;
            this.picPassVsFail.TabStop = false;
            // 
            // picPassClassification
            // 
            this.picPassClassification.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.picPassClassification.Location = new System.Drawing.Point(729, 170);
            this.picPassClassification.Name = "picPassClassification";
            this.picPassClassification.Size = new System.Drawing.Size(743, 506);
            this.picPassClassification.TabIndex = 1;
            this.picPassClassification.TabStop = false;
            // 
            // lblPassVsFail
            // 
            this.lblPassVsFail.AutoSize = true;
            this.lblPassVsFail.BackColor = System.Drawing.Color.Navy;
            this.lblPassVsFail.Font = new System.Drawing.Font("Berlin Sans FB", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassVsFail.ForeColor = System.Drawing.Color.White;
            this.lblPassVsFail.Location = new System.Drawing.Point(156, 77);
            this.lblPassVsFail.Name = "lblPassVsFail";
            this.lblPassVsFail.Size = new System.Drawing.Size(402, 44);
            this.lblPassVsFail.TabIndex = 140;
            this.lblPassVsFail.Text = "Pass vs Fail Percentage";
            // 
            // lblPassClassification
            // 
            this.lblPassClassification.AutoSize = true;
            this.lblPassClassification.BackColor = System.Drawing.Color.Navy;
            this.lblPassClassification.Font = new System.Drawing.Font("Berlin Sans FB", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassClassification.ForeColor = System.Drawing.Color.White;
            this.lblPassClassification.Location = new System.Drawing.Point(827, 77);
            this.lblPassClassification.Name = "lblPassClassification";
            this.lblPassClassification.Size = new System.Drawing.Size(510, 44);
            this.lblPassClassification.TabIndex = 141;
            this.lblPassClassification.Text = "Pass Classification Percentage";
            // 
            // ResultChartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(1549, 802);
            this.Controls.Add(this.lblPassClassification);
            this.Controls.Add(this.lblPassVsFail);
            this.Controls.Add(this.picPassClassification);
            this.Controls.Add(this.picPassVsFail);
            this.Name = "ResultChartForm";
            this.Text = "Result Charts (23110019_HuynhGiaHan)";
            ((System.ComponentModel.ISupportInitialize)(this.picPassVsFail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPassClassification)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picPassVsFail;
        private System.Windows.Forms.PictureBox picPassClassification;
        private System.Windows.Forms.Label lblPassVsFail;
        private System.Windows.Forms.Label lblPassClassification;
    }
}