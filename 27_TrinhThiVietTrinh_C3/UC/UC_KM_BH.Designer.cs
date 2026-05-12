namespace _27_TrinhThiVietTrinh_C3
{
    partial class UC_KM_BH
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTenKM = new System.Windows.Forms.Label();
            this.lblMaKM = new System.Windows.Forms.Label();
            this.lblGiaTri = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTenKM
            // 
            this.lblTenKM.AutoSize = true;
            this.lblTenKM.Location = new System.Drawing.Point(0, 48);
            this.lblTenKM.Name = "lblTenKM";
            this.lblTenKM.Size = new System.Drawing.Size(51, 13);
            this.lblTenKM.TabIndex = 3;
            this.lblTenKM.Text = " Tên KM:";
            // 
            // lblMaKM
            // 
            this.lblMaKM.AutoSize = true;
            this.lblMaKM.Location = new System.Drawing.Point(7, 10);
            this.lblMaKM.Name = "lblMaKM";
            this.lblMaKM.Size = new System.Drawing.Size(22, 13);
            this.lblMaKM.TabIndex = 4;
            this.lblMaKM.Text = "Mã";
            // 
            // lblGiaTri
            // 
            this.lblGiaTri.AutoSize = true;
            this.lblGiaTri.Location = new System.Drawing.Point(7, 111);
            this.lblGiaTri.Name = "lblGiaTri";
            this.lblGiaTri.Size = new System.Drawing.Size(26, 13);
            this.lblGiaTri.TabIndex = 5;
            this.lblGiaTri.Text = "Gtri:";
            // 
            // UC_KM_BH
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblGiaTri);
            this.Controls.Add(this.lblMaKM);
            this.Controls.Add(this.lblTenKM);
            this.Name = "UC_KM_BH";
            this.Size = new System.Drawing.Size(163, 180);
            this.Load += new System.EventHandler(this.UC_KM_BH_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTenKM;
        private System.Windows.Forms.Label lblMaKM;
        private System.Windows.Forms.Label lblGiaTri;
    }
}
