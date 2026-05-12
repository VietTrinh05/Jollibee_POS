namespace _27_TrinhThiVietTrinh_C3
{
    partial class UC_KMai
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
            this.dgvkm = new System.Windows.Forms.DataGridView();
            this.cbtt = new System.Windows.Forms.CheckBox();
            this.lkm = new System.Windows.Forms.Label();
            this.lgt = new System.Windows.Forms.Label();
            this.lbltt = new System.Windows.Forms.Label();
            this.lmkm = new System.Windows.Forms.Label();
            this.ltkm = new System.Windows.Forms.Label();
            this.tblkm = new System.Windows.Forms.TextBox();
            this.tbgt = new System.Windows.Forms.TextBox();
            this.tbtkm = new System.Windows.Forms.TextBox();
            this.tbmkm = new System.Windows.Forms.TextBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.lmmf = new System.Windows.Forms.Label();
            this.ldd = new System.Windows.Forms.Label();
            this.tbdd = new System.Windows.Forms.TextBox();
            this.lnbd = new System.Windows.Forms.Label();
            this.lnkt = new System.Windows.Forms.Label();
            this.tbmmf = new System.Windows.Forms.TextBox();
            this.dtpnbd = new System.Windows.Forms.DateTimePicker();
            this.dtpnkt = new System.Windows.Forms.DateTimePicker();
            this.jollibeeDatabaseDataSet = new _27_TrinhThiVietTrinh_C3.JollibeeDatabaseDataSet();
            this.khuyenMaiBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.khuyenMaiTableAdapter = new _27_TrinhThiVietTrinh_C3.JollibeeDatabaseDataSetTableAdapters.KhuyenMaiTableAdapter();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvkm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jollibeeDatabaseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.khuyenMaiBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvkm
            // 
            this.dgvkm.AutoGenerateColumns = false;
            this.dgvkm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvkm.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewCheckBoxColumn1});
            this.dgvkm.DataSource = this.khuyenMaiBindingSource;
            this.dgvkm.Location = new System.Drawing.Point(3, 9);
            this.dgvkm.Name = "dgvkm";
            this.dgvkm.Size = new System.Drawing.Size(914, 282);
            this.dgvkm.TabIndex = 0;
            // 
            // cbtt
            // 
            this.cbtt.AutoSize = true;
            this.cbtt.Location = new System.Drawing.Point(614, 322);
            this.cbtt.Name = "cbtt";
            this.cbtt.Size = new System.Drawing.Size(15, 14);
            this.cbtt.TabIndex = 49;
            this.cbtt.UseVisualStyleBackColor = true;
            // 
            // lkm
            // 
            this.lkm.AutoSize = true;
            this.lkm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lkm.Location = new System.Drawing.Point(8, 424);
            this.lkm.Name = "lkm";
            this.lkm.Size = new System.Drawing.Size(100, 15);
            this.lkm.TabIndex = 48;
            this.lkm.Text = "Loại khuyến mãi:";
            // 
            // lgt
            // 
            this.lgt.AutoSize = true;
            this.lgt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lgt.Location = new System.Drawing.Point(66, 473);
            this.lgt.Name = "lgt";
            this.lgt.Size = new System.Drawing.Size(41, 15);
            this.lgt.TabIndex = 46;
            this.lgt.Text = "Giá trị:";
            // 
            // lbltt
            // 
            this.lbltt.AutoSize = true;
            this.lbltt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltt.Location = new System.Drawing.Point(524, 321);
            this.lbltt.Name = "lbltt";
            this.lbltt.Size = new System.Drawing.Size(64, 15);
            this.lbltt.TabIndex = 43;
            this.lbltt.Text = "Trạng Thái:";
            // 
            // lmkm
            // 
            this.lmkm.AutoSize = true;
            this.lmkm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lmkm.Location = new System.Drawing.Point(15, 322);
            this.lmkm.Name = "lmkm";
            this.lmkm.Size = new System.Drawing.Size(92, 15);
            this.lmkm.TabIndex = 35;
            this.lmkm.Text = "Mã khuyến mãi:";
            // 
            // ltkm
            // 
            this.ltkm.AutoSize = true;
            this.ltkm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ltkm.Location = new System.Drawing.Point(15, 375);
            this.ltkm.Name = "ltkm";
            this.ltkm.Size = new System.Drawing.Size(93, 15);
            this.ltkm.TabIndex = 39;
            this.ltkm.Text = "Tên khuyến mãi:";
            // 
            // tblkm
            // 
            this.tblkm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tblkm.Location = new System.Drawing.Point(114, 424);
            this.tblkm.Name = "tblkm";
            this.tblkm.Size = new System.Drawing.Size(125, 23);
            this.tblkm.TabIndex = 47;
            // 
            // tbgt
            // 
            this.tbgt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbgt.Location = new System.Drawing.Point(114, 468);
            this.tbgt.Name = "tbgt";
            this.tbgt.Size = new System.Drawing.Size(125, 23);
            this.tbgt.TabIndex = 45;
            // 
            // tbtkm
            // 
            this.tbtkm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbtkm.Location = new System.Drawing.Point(114, 372);
            this.tbtkm.Name = "tbtkm";
            this.tbtkm.Size = new System.Drawing.Size(125, 23);
            this.tbtkm.TabIndex = 41;
            // 
            // tbmkm
            // 
            this.tbmkm.BackColor = System.Drawing.Color.LightGray;
            this.tbmkm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmkm.Location = new System.Drawing.Point(114, 321);
            this.tbmkm.Name = "tbmkm";
            this.tbmkm.Size = new System.Drawing.Size(125, 23);
            this.tbmkm.TabIndex = 37;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(772, 440);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(113, 37);
            this.btnLamMoi.TabIndex = 44;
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
            this.btnXoa.Location = new System.Drawing.Point(772, 383);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(113, 37);
            this.btnXoa.TabIndex = 40;
            this.btnXoa.Text = "XÓA";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click_1);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(660, 383);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(105, 37);
            this.btnSua.TabIndex = 38;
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
            this.btnThem.Location = new System.Drawing.Point(775, 321);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(110, 37);
            this.btnThem.TabIndex = 36;
            this.btnThem.Text = "THÊM";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click_1);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(660, 321);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(111, 37);
            this.btnTimKiem.TabIndex = 42;
            this.btnTimKiem.Text = "TÌM KIẾM(TenKM)";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click_1);
            // 
            // lmmf
            // 
            this.lmmf.AutoSize = true;
            this.lmmf.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lmmf.Location = new System.Drawing.Point(273, 322);
            this.lmmf.Name = "lmmf";
            this.lmmf.Size = new System.Drawing.Size(78, 15);
            this.lmmf.TabIndex = 50;
            this.lmmf.Text = "Mã món free:";
            // 
            // ldd
            // 
            this.ldd.AutoSize = true;
            this.ldd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ldd.Location = new System.Drawing.Point(293, 380);
            this.ldd.Name = "ldd";
            this.ldd.Size = new System.Drawing.Size(58, 15);
            this.ldd.TabIndex = 53;
            this.ldd.Text = "Điểm đổi:";
            // 
            // tbdd
            // 
            this.tbdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbdd.Location = new System.Drawing.Point(357, 372);
            this.tbdd.Name = "tbdd";
            this.tbdd.Size = new System.Drawing.Size(140, 23);
            this.tbdd.TabIndex = 52;
            // 
            // lnbd
            // 
            this.lnbd.AutoSize = true;
            this.lnbd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnbd.Location = new System.Drawing.Point(270, 424);
            this.lnbd.Name = "lnbd";
            this.lnbd.Size = new System.Drawing.Size(81, 15);
            this.lnbd.TabIndex = 55;
            this.lnbd.Text = "Ngày bắt đâu:";
            // 
            // lnkt
            // 
            this.lnkt.AutoSize = true;
            this.lnkt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkt.Location = new System.Drawing.Point(267, 476);
            this.lnkt.Name = "lnkt";
            this.lnkt.Size = new System.Drawing.Size(84, 15);
            this.lnkt.TabIndex = 57;
            this.lnkt.Text = "Ngày kết thúc:";
            // 
            // tbmmf
            // 
            this.tbmmf.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmmf.Location = new System.Drawing.Point(357, 321);
            this.tbmmf.Name = "tbmmf";
            this.tbmmf.Size = new System.Drawing.Size(140, 23);
            this.tbmmf.TabIndex = 58;
            // 
            // dtpnbd
            // 
            this.dtpnbd.Location = new System.Drawing.Point(357, 427);
            this.dtpnbd.Name = "dtpnbd";
            this.dtpnbd.Size = new System.Drawing.Size(176, 20);
            this.dtpnbd.TabIndex = 59;
            // 
            // dtpnkt
            // 
            this.dtpnkt.Location = new System.Drawing.Point(357, 473);
            this.dtpnkt.Name = "dtpnkt";
            this.dtpnkt.Size = new System.Drawing.Size(176, 20);
            this.dtpnkt.TabIndex = 60;
            // 
            // jollibeeDatabaseDataSet
            // 
            this.jollibeeDatabaseDataSet.DataSetName = "JollibeeDatabaseDataSet";
            this.jollibeeDatabaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // khuyenMaiBindingSource
            // 
            this.khuyenMaiBindingSource.DataMember = "KhuyenMai";
            this.khuyenMaiBindingSource.DataSource = this.jollibeeDatabaseDataSet;
            // 
            // khuyenMaiTableAdapter
            // 
            this.khuyenMaiTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "MaKM";
            this.dataGridViewTextBoxColumn1.HeaderText = "MaKM";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "TenKM";
            this.dataGridViewTextBoxColumn2.HeaderText = "TenKM";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "LoaiKM";
            this.dataGridViewTextBoxColumn3.HeaderText = "LoaiKM";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "GiaTri";
            this.dataGridViewTextBoxColumn4.HeaderText = "GiaTri";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "MaMonFree";
            this.dataGridViewTextBoxColumn5.HeaderText = "MaMonFree";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "DiemDoi";
            this.dataGridViewTextBoxColumn6.HeaderText = "DiemDoi";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "NgayBD";
            this.dataGridViewTextBoxColumn7.HeaderText = "NgayBD";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "NgayKT";
            this.dataGridViewTextBoxColumn8.HeaderText = "NgayKT";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.DataPropertyName = "TrangThai";
            this.dataGridViewCheckBoxColumn1.HeaderText = "TrangThai";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // UC_KMai
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dtpnkt);
            this.Controls.Add(this.dtpnbd);
            this.Controls.Add(this.tbmmf);
            this.Controls.Add(this.lnkt);
            this.Controls.Add(this.lnbd);
            this.Controls.Add(this.ldd);
            this.Controls.Add(this.tbdd);
            this.Controls.Add(this.lmmf);
            this.Controls.Add(this.cbtt);
            this.Controls.Add(this.lkm);
            this.Controls.Add(this.lgt);
            this.Controls.Add(this.lbltt);
            this.Controls.Add(this.lmkm);
            this.Controls.Add(this.ltkm);
            this.Controls.Add(this.tblkm);
            this.Controls.Add(this.tbgt);
            this.Controls.Add(this.tbtkm);
            this.Controls.Add(this.tbmkm);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.dgvkm);
            this.Name = "UC_KMai";
            this.Size = new System.Drawing.Size(1077, 678);
            this.Load += new System.EventHandler(this.UC_KMai_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvkm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jollibeeDatabaseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.khuyenMaiBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvkm;
        private System.Windows.Forms.DataGridViewTextBoxColumn maKMDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenKMDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loaiKMDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn giaTriDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn maMonFreeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn diemDoiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngayBDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngayKTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn trangThaiDataGridViewCheckBoxColumn;
        private System.Windows.Forms.CheckBox cbtt;
        private System.Windows.Forms.Label lkm;
        private System.Windows.Forms.Label lgt;
        private System.Windows.Forms.Label lbltt;
        private System.Windows.Forms.Label lmkm;
        private System.Windows.Forms.Label ltkm;
        private System.Windows.Forms.TextBox tblkm;
        private System.Windows.Forms.TextBox tbgt;
        private System.Windows.Forms.TextBox tbtkm;
        private System.Windows.Forms.TextBox tbmkm;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Label lmmf;
        private System.Windows.Forms.Label ldd;
        private System.Windows.Forms.TextBox tbdd;
        private System.Windows.Forms.Label lnbd;
        private System.Windows.Forms.Label lnkt;
        private System.Windows.Forms.TextBox tbmmf;
        private System.Windows.Forms.DateTimePicker dtpnbd;
        private System.Windows.Forms.DateTimePicker dtpnkt;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.BindingSource khuyenMaiBindingSource;
        private JollibeeDatabaseDataSet jollibeeDatabaseDataSet;
        private JollibeeDatabaseDataSetTableAdapters.KhuyenMaiTableAdapter khuyenMaiTableAdapter;
    }
}
