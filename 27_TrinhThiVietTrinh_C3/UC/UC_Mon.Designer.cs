namespace _27_TrinhThiVietTrinh_C3
{
    partial class UC_Mon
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
            this.dgvmon = new System.Windows.Forms.DataGridView();
            this.llm = new System.Windows.Forms.Label();
            this.ldg = new System.Windows.Forms.Label();
            this.lbltt = new System.Windows.Forms.Label();
            this.lmm = new System.Windows.Forms.Label();
            this.ltm = new System.Windows.Forms.Label();
            this.tbdg = new System.Windows.Forms.TextBox();
            this.tblm = new System.Windows.Forms.TextBox();
            this.tbtm = new System.Windows.Forms.TextBox();
            this.tbmm = new System.Windows.Forms.TextBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.cbtt = new System.Windows.Forms.CheckBox();
            this.jollibeeDatabaseDataSet = new _27_TrinhThiVietTrinh_C3.JollibeeDatabaseDataSet();
            this.monAnBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.monAnTableAdapter = new _27_TrinhThiVietTrinh_C3.JollibeeDatabaseDataSetTableAdapters.MonAnTableAdapter();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jollibeeDatabaseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.monAnBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvmon
            // 
            this.dgvmon.AutoGenerateColumns = false;
            this.dgvmon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvmon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewCheckBoxColumn1});
            this.dgvmon.DataSource = this.monAnBindingSource;
            this.dgvmon.Location = new System.Drawing.Point(26, 23);
            this.dgvmon.Name = "dgvmon";
            this.dgvmon.Size = new System.Drawing.Size(544, 399);
            this.dgvmon.TabIndex = 0;
            this.dgvmon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvmon_CellClick);
            // 
            // llm
            // 
            this.llm.AutoSize = true;
            this.llm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llm.Location = new System.Drawing.Point(613, 179);
            this.llm.Name = "llm";
            this.llm.Size = new System.Drawing.Size(62, 15);
            this.llm.TabIndex = 33;
            this.llm.Text = "Loại Món:";
            // 
            // ldg
            // 
            this.ldg.AutoSize = true;
            this.ldg.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ldg.Location = new System.Drawing.Point(613, 124);
            this.ldg.Name = "ldg";
            this.ldg.Size = new System.Drawing.Size(52, 15);
            this.ldg.TabIndex = 30;
            this.ldg.Text = "Đơn Giá:";
            // 
            // lbltt
            // 
            this.lbltt.AutoSize = true;
            this.lbltt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltt.Location = new System.Drawing.Point(612, 239);
            this.lbltt.Name = "lbltt";
            this.lbltt.Size = new System.Drawing.Size(64, 15);
            this.lbltt.TabIndex = 27;
            this.lbltt.Text = "Trạng Thái:";
            // 
            // lmm
            // 
            this.lmm.AutoSize = true;
            this.lmm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lmm.Location = new System.Drawing.Point(613, 25);
            this.lmm.Name = "lmm";
            this.lmm.Size = new System.Drawing.Size(55, 15);
            this.lmm.TabIndex = 19;
            this.lmm.Text = "Mã Món:";
            // 
            // ltm
            // 
            this.ltm.AutoSize = true;
            this.ltm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ltm.Location = new System.Drawing.Point(612, 69);
            this.ltm.Name = "ltm";
            this.ltm.Size = new System.Drawing.Size(56, 15);
            this.ltm.TabIndex = 23;
            this.ltm.Text = "Tên Món:";
            // 
            // tbdg
            // 
            this.tbdg.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbdg.Location = new System.Drawing.Point(681, 121);
            this.tbdg.Name = "tbdg";
            this.tbdg.Size = new System.Drawing.Size(164, 23);
            this.tbdg.TabIndex = 31;
            // 
            // tblm
            // 
            this.tblm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tblm.Location = new System.Drawing.Point(681, 179);
            this.tblm.Name = "tblm";
            this.tblm.Size = new System.Drawing.Size(164, 23);
            this.tblm.TabIndex = 29;
            // 
            // tbtm
            // 
            this.tbtm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbtm.Location = new System.Drawing.Point(681, 69);
            this.tbtm.Name = "tbtm";
            this.tbtm.Size = new System.Drawing.Size(164, 23);
            this.tbtm.TabIndex = 25;
            // 
            // tbmm
            // 
            this.tbmm.BackColor = System.Drawing.Color.LightGray;
            this.tbmm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbmm.Location = new System.Drawing.Point(681, 25);
            this.tbmm.Name = "tbmm";
            this.tbmm.Size = new System.Drawing.Size(164, 23);
            this.tbmm.TabIndex = 21;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(728, 406);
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
            this.btnXoa.Location = new System.Drawing.Point(728, 349);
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
            this.btnSua.Location = new System.Drawing.Point(616, 349);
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
            this.btnThem.Location = new System.Drawing.Point(731, 287);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(96, 35);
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
            this.btnTimKiem.Location = new System.Drawing.Point(616, 287);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(97, 35);
            this.btnTimKiem.TabIndex = 26;
            this.btnTimKiem.Text = "TÌM KIẾM(TenMon)";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // cbtt
            // 
            this.cbtt.AutoSize = true;
            this.cbtt.Location = new System.Drawing.Point(698, 239);
            this.cbtt.Name = "cbtt";
            this.cbtt.Size = new System.Drawing.Size(15, 14);
            this.cbtt.TabIndex = 34;
            this.cbtt.UseVisualStyleBackColor = true;
            // 
            // jollibeeDatabaseDataSet
            // 
            this.jollibeeDatabaseDataSet.DataSetName = "JollibeeDatabaseDataSet";
            this.jollibeeDatabaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // monAnBindingSource
            // 
            this.monAnBindingSource.DataMember = "MonAn";
            this.monAnBindingSource.DataSource = this.jollibeeDatabaseDataSet;
            // 
            // monAnTableAdapter
            // 
            this.monAnTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "MaMon";
            this.dataGridViewTextBoxColumn1.HeaderText = "MaMon";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "TenMon";
            this.dataGridViewTextBoxColumn2.HeaderText = "TenMon";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "DonGia";
            this.dataGridViewTextBoxColumn3.HeaderText = "DonGia";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "LoaiMon";
            this.dataGridViewTextBoxColumn4.HeaderText = "LoaiMon";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.DataPropertyName = "TrangThai";
            this.dataGridViewCheckBoxColumn1.HeaderText = "TrangThai";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // UC_Mon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cbtt);
            this.Controls.Add(this.llm);
            this.Controls.Add(this.ldg);
            this.Controls.Add(this.lbltt);
            this.Controls.Add(this.lmm);
            this.Controls.Add(this.ltm);
            this.Controls.Add(this.tbdg);
            this.Controls.Add(this.tblm);
            this.Controls.Add(this.tbtm);
            this.Controls.Add(this.tbmm);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.dgvmon);
            this.Name = "UC_Mon";
            this.Size = new System.Drawing.Size(1073, 678);
            this.Load += new System.EventHandler(this.UC_Mon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvmon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jollibeeDatabaseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.monAnBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvmon;
        private System.Windows.Forms.Label llm;
        private System.Windows.Forms.Label ldg;
        private System.Windows.Forms.Label lbltt;
        private System.Windows.Forms.Label lmm;
        private System.Windows.Forms.Label ltm;
        private System.Windows.Forms.TextBox tbdg;
        private System.Windows.Forms.TextBox tblm;
        private System.Windows.Forms.TextBox tbtm;
        private System.Windows.Forms.TextBox tbmm;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.CheckBox cbtt;
        private System.Windows.Forms.DataGridViewTextBoxColumn maMonDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenMonDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn donGiaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loaiMonDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn trangThaiDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.BindingSource monAnBindingSource;
        private JollibeeDatabaseDataSet jollibeeDatabaseDataSet;
        private JollibeeDatabaseDataSetTableAdapters.MonAnTableAdapter monAnTableAdapter;
    }
}
