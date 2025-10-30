namespace Day02
{
    partial class AVGScoreByCourse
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
            this.dgv_AVGScore = new System.Windows.Forms.DataGridView();
            this.btnLoad = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_AVGScore)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_AVGScore
            // 
            this.dgv_AVGScore.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgv_AVGScore.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_AVGScore.Location = new System.Drawing.Point(49, 117);
            this.dgv_AVGScore.Name = "dgv_AVGScore";
            this.dgv_AVGScore.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgv_AVGScore.RowHeadersWidth = 82;
            this.dgv_AVGScore.RowTemplate.Height = 33;
            this.dgv_AVGScore.Size = new System.Drawing.Size(1191, 522);
            this.dgv_AVGScore.TabIndex = 0;
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(613, 701);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(170, 54);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // AVGScoreByCourse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1308, 798);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.dgv_AVGScore);
            this.Name = "AVGScoreByCourse";
            this.Text = "AVGScoreByCourse";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_AVGScore)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_AVGScore;
        private System.Windows.Forms.Button btnLoad;
    }
}