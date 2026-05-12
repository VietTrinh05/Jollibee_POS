namespace _27_TrinhThiVietTrinh_C3
{
    partial class UC_Donhang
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
            this.components = new System.ComponentModel.Container();
            this.dgvDonHang = new System.Windows.Forms.DataGridView();
            this.maDHDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.maKHDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.maNVDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngayLapDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tongTienDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.diemCongDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.maKMDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ghiChuDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.donHangBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.jollibeeDatabaseDataSet = new _27_TrinhThiVietTrinh_C3.JollibeeDatabaseDataSet();
            this.donHangTableAdapter = new _27_TrinhThiVietTrinh_C3.JollibeeDatabaseDataSetTableAdapters.DonHangTableAdapter();
            this.panelList = new System.Windows.Forms.Panel();
            this.ctnChiTietDonHang = new System.Windows.Forms.Button();
            this.tbmdh = new System.Windows.Forms.TextBox();
            this.lblmnv = new System.Windows.Forms.Label();
            this.tbmnv = new System.Windows.Forms.TextBox();
            this.lblmadh = new System.Windows.Forms.Label();
            this.lblmkh = new System.Windows.Forms.Label();
            this.tbmkh = new System.Windows.Forms.TextBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.donHangBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jollibeeDatabaseDataSet)).BeginInit();
            this.panelList.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDonHang
            // 
            this.dgvDonHang.AutoGenerateColumns = false;
            this.dgvDonHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDonHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.maDHDataGridViewTextBoxColumn,
            this.maKHDataGridViewTextBoxColumn,
            this.maNVDataGridViewTextBoxColumn,
            this.ngayLapDataGridViewTextBoxColumn,
            this.tongTienDataGridViewTextBoxColumn,
            this.diemCongDataGridViewTextBoxColumn,
            this.maKMDataGridViewTextBoxColumn,
            this.ghiChuDataGridViewTextBoxColumn});
            this.dgvDonHang.DataSource = this.donHangBindingSource;
            this.dgvDonHang.Location = new System.Drawing.Point(3, 4);
            this.dgvDonHang.Name = "dgvDonHang";
            this.dgvDonHang.Size = new System.Drawing.Size(853, 300);
            this.dgvDonHang.TabIndex = 0;
            this.dgvDonHang.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // maDHDataGridViewTextBoxColumn
            // 
            this.maDHDataGridViewTextBoxColumn.DataPropertyName = "MaDH";
            this.maDHDataGridViewTextBoxColumn.HeaderText = "MaDH";
            this.maDHDataGridViewTextBoxColumn.Name = "maDHDataGridViewTextBoxColumn";
            this.maDHDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // maKHDataGridViewTextBoxColumn
            // 
            this.maKHDataGridViewTextBoxColumn.DataPropertyName = "MaKH";
            this.maKHDataGridViewTextBoxColumn.HeaderText = "MaKH";
            this.maKHDataGridViewTextBoxColumn.Name = "maKHDataGridViewTextBoxColumn";
            // 
            // maNVDataGridViewTextBoxColumn
            // 
            this.maNVDataGridViewTextBoxColumn.DataPropertyName = "MaNV";
            this.maNVDataGridViewTextBoxColumn.HeaderText = "MaNV";
            this.maNVDataGridViewTextBoxColumn.Name = "maNVDataGridViewTextBoxColumn";
            // 
            // ngayLapDataGridViewTextBoxColumn
            // 
            this.ngayLapDataGridViewTextBoxColumn.DataPropertyName = "NgayLap";
            this.ngayLapDataGridViewTextBoxColumn.HeaderText = "NgayLap";
            this.ngayLapDataGridViewTextBoxColumn.Name = "ngayLapDataGridViewTextBoxColumn";
            // 
            // tongTienDataGridViewTextBoxColumn
            // 
            this.tongTienDataGridViewTextBoxColumn.DataPropertyName = "TongTien";
            this.tongTienDataGridViewTextBoxColumn.HeaderText = "TongTien";
            this.tongTienDataGridViewTextBoxColumn.Name = "tongTienDataGridViewTextBoxColumn";
            // 
            // diemCongDataGridViewTextBoxColumn
            // 
            this.diemCongDataGridViewTextBoxColumn.DataPropertyName = "DiemCong";
            this.diemCongDataGridViewTextBoxColumn.HeaderText = "DiemCong";
            this.diemCongDataGridViewTextBoxColumn.Name = "diemCongDataGridViewTextBoxColumn";
            // 
            // maKMDataGridViewTextBoxColumn
            // 
            this.maKMDataGridViewTextBoxColumn.DataPropertyName = "MaKM";
            this.maKMDataGridViewTextBoxColumn.HeaderText = "MaKM";
            this.maKMDataGridViewTextBoxColumn.Name = "maKMDataGridViewTextBoxColumn";
            // 
            // ghiChuDataGridViewTextBoxColumn
            // 
            this.ghiChuDataGridViewTextBoxColumn.DataPropertyName = "GhiChu";
            this.ghiChuDataGridViewTextBoxColumn.HeaderText = "GhiChu";
            this.ghiChuDataGridViewTextBoxColumn.Name = "ghiChuDataGridViewTextBoxColumn";
            // 
            // donHangBindingSource
            // 
            this.donHangBindingSource.DataMember = "DonHang";
            this.donHangBindingSource.DataSource = this.jollibeeDatabaseDataSet;
            // 
            // jollibeeDatabaseDataSet
            // 
            this.jollibeeDatabaseDataSet.DataSetName = "JollibeeDatabaseDataSet";
            this.jollibeeDatabaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // donHangTableAdapter
            // 
            this.donHangTableAdapter.ClearBeforeFill = true;
            // 
            // panelList
            // 
            this.panelList.Controls.Add(this.ctnChiTietDonHang);
            this.panelList.Controls.Add(this.tbmdh);
            this.panelList.Controls.Add(this.lblmnv);
            this.panelList.Controls.Add(this.tbmnv);
            this.panelList.Controls.Add(this.lblmadh);
            this.panelList.Controls.Add(this.lblmkh);
            this.panelList.Controls.Add(this.tbmkh);
            this.panelList.Controls.Add(this.btnLamMoi);
            this.panelList.Controls.Add(this.btnXoa);
            this.panelList.Controls.Add(this.btnTimKiem);
            this.panelList.Controls.Add(this.dgvDonHang);
            this.panelList.Location = new System.Drawing.Point(4, 4);
            this.panelList.Name = "panelList";
            this.panelList.Size = new System.Drawing.Size(891, 509);
            this.panelList.TabIndex = 35;
            this.panelList.Paint += new System.Windows.Forms.PaintEventHandler(this.panelList_Paint);
            // 
            // ctnChiTietDonHang
            // 
            this.ctnChiTietDonHang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.ctnChiTietDonHang.FlatAppearance.BorderSize = 0;
            this.ctnChiTietDonHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ctnChiTietDonHang.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctnChiTietDonHang.ForeColor = System.Drawing.Color.White;
            this.ctnChiTietDonHang.Location = new System.Drawing.Point(263, 368);
            this.ctnChiTietDonHang.Name = "ctnChiTietDonHang";
            this.ctnChiTietDonHang.Size = new System.Drawing.Size(119, 35);
            this.ctnChiTietDonHang.TabIndex = 73;
            this.ctnChiTietDonHang.Text = "CTDH";
            this.ctnChiTietDonHang.UseVisualStyleBackColor = false;
            this.ctnChiTietDonHang.Click += new System.EventHandler(this.ctnChiTietDonHang_Click);
            // 
            // tbmdh
            // 
            this.tbmdh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmdh.Location = new System.Drawing.Point(68, 317);
            this.tbmdh.Name = "tbmdh";
            this.tbmdh.Size = new System.Drawing.Size(164, 23);
            this.tbmdh.TabIndex = 66;
            // 
            // lblmnv
            // 
            this.lblmnv.AutoSize = true;
            this.lblmnv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmnv.Location = new System.Drawing.Point(5, 404);
            this.lblmnv.Name = "lblmnv";
            this.lblmnv.Size = new System.Drawing.Size(46, 15);
            this.lblmnv.TabIndex = 63;
            this.lblmnv.Text = "Mã NV:";
            // 
            // tbmnv
            // 
            this.tbmnv.Location = new System.Drawing.Point(68, 402);
            this.tbmnv.Name = "tbmnv";
            this.tbmnv.Size = new System.Drawing.Size(164, 20);
            this.tbmnv.TabIndex = 65;
            // 
            // lblmadh
            // 
            this.lblmadh.AutoSize = true;
            this.lblmadh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmadh.Location = new System.Drawing.Point(5, 317);
            this.lblmadh.Name = "lblmadh";
            this.lblmadh.Size = new System.Drawing.Size(52, 15);
            this.lblmadh.TabIndex = 58;
            this.lblmadh.Text = "Mã Đơn:";
            // 
            // lblmkh
            // 
            this.lblmkh.AutoSize = true;
            this.lblmkh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmkh.Location = new System.Drawing.Point(5, 358);
            this.lblmkh.Name = "lblmkh";
            this.lblmkh.Size = new System.Drawing.Size(46, 15);
            this.lblmkh.TabIndex = 59;
            this.lblmkh.Text = "Mã KH:";
            // 
            // tbmkh
            // 
            this.tbmkh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmkh.Location = new System.Drawing.Point(68, 355);
            this.tbmkh.Name = "tbmkh";
            this.tbmkh.Size = new System.Drawing.Size(164, 23);
            this.tbmkh.TabIndex = 61;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(403, 368);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(119, 35);
            this.btnLamMoi.TabIndex = 64;
            this.btnLamMoi.Text = "LÀM MỚI";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click_1);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(263, 318);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(119, 35);
            this.btnXoa.TabIndex = 60;
            this.btnXoa.Text = "XÓA";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click_1);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(403, 319);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(119, 35);
            this.btnTimKiem.TabIndex = 62;
            this.btnTimKiem.Text = "TÌM KIẾM(MDH)";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click_1);
            // 
            // UC_Donhang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelList);
            this.Name = "UC_Donhang";
            this.Size = new System.Drawing.Size(898, 516);
            this.Load += new System.EventHandler(this.UC_Donhang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.donHangBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jollibeeDatabaseDataSet)).EndInit();
            this.panelList.ResumeLayout(false);
            this.panelList.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDonHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn maDHDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn maKHDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn maNVDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngayLapDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tongTienDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn diemCongDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn maKMDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ghiChuDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource donHangBindingSource;
        private JollibeeDatabaseDataSet jollibeeDatabaseDataSet;
        private JollibeeDatabaseDataSetTableAdapters.DonHangTableAdapter donHangTableAdapter;
        private System.Windows.Forms.Panel panelList;
        private System.Windows.Forms.TextBox tbmdh;
        private System.Windows.Forms.Label lblmnv;
        private System.Windows.Forms.TextBox tbmnv;
        private System.Windows.Forms.Label lblmadh;
        private System.Windows.Forms.Label lblmkh;
        private System.Windows.Forms.TextBox tbmkh;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button ctnChiTietDonHang;
    }
}
