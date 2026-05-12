namespace _27_TrinhThiVietTrinh_C3
{
    partial class UC_TKhoan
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
            this.dgvTKhoan = new System.Windows.Forms.DataGridView();
            this.lmnv = new System.Windows.Forms.Label();
            this.lq = new System.Windows.Forms.Label();
            this.ltdn = new System.Windows.Forms.Label();
            this.lmk = new System.Windows.Forms.Label();
            this.tbmk = new System.Windows.Forms.TextBox();
            this.cbq = new System.Windows.Forms.ComboBox();
            this.tbtdn = new System.Windows.Forms.TextBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.tbmnv = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTKhoan)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTKhoan
            // 
            this.dgvTKhoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTKhoan.Location = new System.Drawing.Point(16, 20);
            this.dgvTKhoan.Name = "dgvTKhoan";
            this.dgvTKhoan.Size = new System.Drawing.Size(444, 403);
            this.dgvTKhoan.TabIndex = 0;
            this.dgvTKhoan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTKhoan_CellContentClick);
            // 
            // lmnv
            // 
            this.lmnv.AutoSize = true;
            this.lmnv.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lmnv.Location = new System.Drawing.Point(483, 176);
            this.lmnv.Name = "lmnv";
            this.lmnv.Size = new System.Drawing.Size(47, 15);
            this.lmnv.TabIndex = 41;
            this.lmnv.Text = "Mã NV:";
            // 
            // lq
            // 
            this.lq.AutoSize = true;
            this.lq.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lq.Location = new System.Drawing.Point(483, 119);
            this.lq.Name = "lq";
            this.lq.Size = new System.Drawing.Size(45, 15);
            this.lq.TabIndex = 39;
            this.lq.Text = "Quyền:";
            // 
            // ltdn
            // 
            this.ltdn.AutoSize = true;
            this.ltdn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ltdn.Location = new System.Drawing.Point(478, 20);
            this.ltdn.Name = "ltdn";
            this.ltdn.Size = new System.Drawing.Size(91, 15);
            this.ltdn.TabIndex = 34;
            this.ltdn.Text = "Tên Đăng Nhập:";
            // 
            // lmk
            // 
            this.lmk.AutoSize = true;
            this.lmk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lmk.Location = new System.Drawing.Point(483, 64);
            this.lmk.Name = "lmk";
            this.lmk.Size = new System.Drawing.Size(60, 15);
            this.lmk.TabIndex = 36;
            this.lmk.Text = "Mật khẩu:";
            // 
            // tbmk
            // 
            this.tbmk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmk.Location = new System.Drawing.Point(584, 64);
            this.tbmk.Name = "tbmk";
            this.tbmk.Size = new System.Drawing.Size(164, 23);
            this.tbmk.TabIndex = 37;
            // 
            // cbq
            // 
            this.cbq.FormattingEnabled = true;
            this.cbq.Items.AddRange(new object[] {
            "Admin",
            "NhanVien"});
            this.cbq.Location = new System.Drawing.Point(584, 119);
            this.cbq.Name = "cbq";
            this.cbq.Size = new System.Drawing.Size(164, 21);
            this.cbq.TabIndex = 42;
            // 
            // tbtdn
            // 
            this.tbtdn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbtdn.Location = new System.Drawing.Point(584, 20);
            this.tbtdn.Name = "tbtdn";
            this.tbtdn.Size = new System.Drawing.Size(164, 23);
            this.tbtdn.TabIndex = 43;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(649, 324);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(99, 35);
            this.btnLamMoi.TabIndex = 48;
            this.btnLamMoi.Text = "LÀM MỚI";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(649, 259);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(99, 35);
            this.btnXoa.TabIndex = 46;
            this.btnXoa.Text = "XÓA";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(486, 324);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(99, 35);
            this.btnSua.TabIndex = 45;
            this.btnSua.Text = "SỬA";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(486, 259);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(99, 35);
            this.btnThem.TabIndex = 44;
            this.btnThem.Text = "THÊM";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // tbmnv
            // 
            this.tbmnv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmnv.Location = new System.Drawing.Point(584, 176);
            this.tbmnv.Name = "tbmnv";
            this.tbmnv.Size = new System.Drawing.Size(164, 23);
            this.tbmnv.TabIndex = 49;
            // 
            // UC_TKhoan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tbmnv);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.tbtdn);
            this.Controls.Add(this.cbq);
            this.Controls.Add(this.lmnv);
            this.Controls.Add(this.lq);
            this.Controls.Add(this.ltdn);
            this.Controls.Add(this.lmk);
            this.Controls.Add(this.tbmk);
            this.Controls.Add(this.dgvTKhoan);
            this.Name = "UC_TKhoan";
            this.Size = new System.Drawing.Size(784, 526);
            this.Load += new System.EventHandler(this.UC_TKhoan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTKhoan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTKhoan;
        private System.Windows.Forms.Label lmnv;
        private System.Windows.Forms.Label lq;
        private System.Windows.Forms.Label ltdn;
        private System.Windows.Forms.Label lmk;
        private System.Windows.Forms.TextBox tbmk;
        private System.Windows.Forms.ComboBox cbq;
        private System.Windows.Forms.TextBox tbtdn;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.TextBox tbmnv;
    }
}
