namespace _27_TrinhThiVietTrinh_C3
{
    partial class UC_NVien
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
            this.dgvNVien = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.nhanVienBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.jollibeeDatabaseDataSet = new _27_TrinhThiVietTrinh_C3.JollibeeDatabaseDataSet();
            this.lbldiemlnvl = new System.Windows.Forms.Label();
            this.lcv = new System.Windows.Forms.Label();
            this.lblsdt = new System.Windows.Forms.Label();
            this.txtsdt = new System.Windows.Forms.TextBox();
            this.lmnv = new System.Windows.Forms.Label();
            this.ltnv = new System.Windows.Forms.Label();
            this.tbcv = new System.Windows.Forms.TextBox();
            this.tbtnv = new System.Windows.Forms.TextBox();
            this.tbmnv = new System.Windows.Forms.TextBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.cbtt = new System.Windows.Forms.CheckBox();
            this.lbltt = new System.Windows.Forms.Label();
            this.dtpnvl = new System.Windows.Forms.DateTimePicker();
            this.nhanVienTableAdapter = new _27_TrinhThiVietTrinh_C3.JollibeeDatabaseDataSetTableAdapters.NhanVienTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nhanVienBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jollibeeDatabaseDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvNVien
            // 
            this.dgvNVien.AutoGenerateColumns = false;
            this.dgvNVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewCheckBoxColumn1});
            this.dgvNVien.DataSource = this.nhanVienBindingSource;
            this.dgvNVien.Location = new System.Drawing.Point(3, 3);
            this.dgvNVien.Name = "dgvNVien";
            this.dgvNVien.Size = new System.Drawing.Size(639, 356);
            this.dgvNVien.TabIndex = 0;
            this.dgvNVien.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNVien_CellContentClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "MaNV";
            this.dataGridViewTextBoxColumn1.HeaderText = "MaNV";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "HoTen";
            this.dataGridViewTextBoxColumn2.HeaderText = "HoTen";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "ChucVu";
            this.dataGridViewTextBoxColumn3.HeaderText = "ChucVu";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "NgayVaoLam";
            this.dataGridViewTextBoxColumn4.HeaderText = "NgayVaoLam";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "SoDT";
            this.dataGridViewTextBoxColumn5.HeaderText = "SoDT";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.DataPropertyName = "TrangThai";
            this.dataGridViewCheckBoxColumn1.HeaderText = "TrangThai";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // nhanVienBindingSource
            // 
            this.nhanVienBindingSource.DataMember = "NhanVien";
            this.nhanVienBindingSource.DataSource = this.jollibeeDatabaseDataSet;
            // 
            // jollibeeDatabaseDataSet
            // 
            this.jollibeeDatabaseDataSet.DataSetName = "JollibeeDatabaseDataSet";
            this.jollibeeDatabaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // lbldiemlnvl
            // 
            this.lbldiemlnvl.AutoSize = true;
            this.lbldiemlnvl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldiemlnvl.Location = new System.Drawing.Point(650, 157);
            this.lbldiemlnvl.Name = "lbldiemlnvl";
            this.lbldiemlnvl.Size = new System.Drawing.Size(84, 15);
            this.lbldiemlnvl.TabIndex = 33;
            this.lbldiemlnvl.Text = "Ngày vào làm:";
            // 
            // lcv
            // 
            this.lcv.AutoSize = true;
            this.lcv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lcv.Location = new System.Drawing.Point(650, 102);
            this.lcv.Name = "lcv";
            this.lcv.Size = new System.Drawing.Size(54, 15);
            this.lcv.TabIndex = 30;
            this.lcv.Text = "Chức vụ:";
            // 
            // lblsdt
            // 
            this.lblsdt.AutoSize = true;
            this.lblsdt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsdt.Location = new System.Drawing.Point(650, 203);
            this.lblsdt.Name = "lblsdt";
            this.lblsdt.Size = new System.Drawing.Size(80, 15);
            this.lblsdt.TabIndex = 27;
            this.lblsdt.Text = "Số Điện thoại:";
            // 
            // txtsdt
            // 
            this.txtsdt.Location = new System.Drawing.Point(747, 203);
            this.txtsdt.Name = "txtsdt";
            this.txtsdt.Size = new System.Drawing.Size(135, 20);
            this.txtsdt.TabIndex = 32;
            // 
            // lmnv
            // 
            this.lmnv.AutoSize = true;
            this.lmnv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lmnv.Location = new System.Drawing.Point(650, 3);
            this.lmnv.Name = "lmnv";
            this.lmnv.Size = new System.Drawing.Size(46, 15);
            this.lmnv.TabIndex = 19;
            this.lmnv.Text = "Mã NV:";
            // 
            // ltnv
            // 
            this.ltnv.AutoSize = true;
            this.ltnv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ltnv.Location = new System.Drawing.Point(649, 47);
            this.ltnv.Name = "ltnv";
            this.ltnv.Size = new System.Drawing.Size(47, 15);
            this.ltnv.TabIndex = 23;
            this.ltnv.Text = "Tên NV:";
            // 
            // tbcv
            // 
            this.tbcv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcv.Location = new System.Drawing.Point(718, 99);
            this.tbcv.Name = "tbcv";
            this.tbcv.Size = new System.Drawing.Size(164, 23);
            this.tbcv.TabIndex = 31;
            // 
            // tbtnv
            // 
            this.tbtnv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbtnv.Location = new System.Drawing.Point(718, 47);
            this.tbtnv.Name = "tbtnv";
            this.tbtnv.Size = new System.Drawing.Size(164, 23);
            this.tbtnv.TabIndex = 25;
            // 
            // tbmnv
            // 
            this.tbmnv.BackColor = System.Drawing.Color.LightGray;
            this.tbmnv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmnv.Location = new System.Drawing.Point(718, 3);
            this.tbmnv.Name = "tbmnv";
            this.tbmnv.Size = new System.Drawing.Size(164, 23);
            this.tbmnv.TabIndex = 21;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(767, 412);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(99, 35);
            this.btnLamMoi.TabIndex = 28;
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
            this.btnXoa.Location = new System.Drawing.Point(767, 358);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(99, 35);
            this.btnXoa.TabIndex = 24;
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
            this.btnSua.Location = new System.Drawing.Point(653, 358);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(91, 35);
            this.btnSua.TabIndex = 22;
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
            this.btnThem.Location = new System.Drawing.Point(767, 302);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(99, 35);
            this.btnThem.TabIndex = 20;
            this.btnThem.Text = "THÊM";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(655, 302);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(91, 35);
            this.btnTimKiem.TabIndex = 26;
            this.btnTimKiem.Text = "TÌM KIẾM(ten)";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // cbtt
            // 
            this.cbtt.AutoSize = true;
            this.cbtt.Location = new System.Drawing.Point(747, 246);
            this.cbtt.Name = "cbtt";
            this.cbtt.Size = new System.Drawing.Size(15, 14);
            this.cbtt.TabIndex = 51;
            this.cbtt.UseVisualStyleBackColor = true;
            // 
            // lbltt
            // 
            this.lbltt.AutoSize = true;
            this.lbltt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltt.Location = new System.Drawing.Point(652, 245);
            this.lbltt.Name = "lbltt";
            this.lbltt.Size = new System.Drawing.Size(64, 15);
            this.lbltt.TabIndex = 50;
            this.lbltt.Text = "Trạng Thái:";
            // 
            // dtpnvl
            // 
            this.dtpnvl.Location = new System.Drawing.Point(747, 157);
            this.dtpnvl.Name = "dtpnvl";
            this.dtpnvl.Size = new System.Drawing.Size(135, 20);
            this.dtpnvl.TabIndex = 52;
            // 
            // nhanVienTableAdapter
            // 
            this.nhanVienTableAdapter.ClearBeforeFill = true;
            // 
            // UC_NVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dtpnvl);
            this.Controls.Add(this.cbtt);
            this.Controls.Add(this.lbltt);
            this.Controls.Add(this.lbldiemlnvl);
            this.Controls.Add(this.lcv);
            this.Controls.Add(this.lblsdt);
            this.Controls.Add(this.txtsdt);
            this.Controls.Add(this.lmnv);
            this.Controls.Add(this.ltnv);
            this.Controls.Add(this.tbcv);
            this.Controls.Add(this.tbtnv);
            this.Controls.Add(this.tbmnv);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.dgvNVien);
            this.Name = "UC_NVien";
            this.Size = new System.Drawing.Size(1077, 678);
            this.Load += new System.EventHandler(this.UC_NVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNVien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nhanVienBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jollibeeDatabaseDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvNVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn maNVDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn hoTenDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn chucVuDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngayVaoLamDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn soDTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn trangThaiDataGridViewCheckBoxColumn;
        private System.Windows.Forms.Label lbldiemlnvl;
        private System.Windows.Forms.Label lcv;
        private System.Windows.Forms.Label lblsdt;
        private System.Windows.Forms.TextBox txtsdt;
        private System.Windows.Forms.Label lmnv;
        private System.Windows.Forms.Label ltnv;
        private System.Windows.Forms.TextBox tbcv;
        private System.Windows.Forms.TextBox tbtnv;
        private System.Windows.Forms.TextBox tbmnv;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.CheckBox cbtt;
        private System.Windows.Forms.Label lbltt;
        private System.Windows.Forms.DateTimePicker dtpnvl;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.BindingSource nhanVienBindingSource;
        private JollibeeDatabaseDataSet jollibeeDatabaseDataSet;
        private JollibeeDatabaseDataSetTableAdapters.NhanVienTableAdapter nhanVienTableAdapter;
    }
}
