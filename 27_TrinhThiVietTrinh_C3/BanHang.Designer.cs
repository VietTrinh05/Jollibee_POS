using System.Drawing;
using System.Windows.Forms;

namespace _27_TrinhThiVietTrinh_C3
{
    partial class BanHang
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
        private void PlaceholderText(TextBox txt, string placeholder)
        {
            txt.Text = placeholder;
            txt.ForeColor = Color.Gray;

            txt.Enter += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };

            txt.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.panelCustomer = new System.Windows.Forms.Panel();
            this.lblTenKH = new System.Windows.Forms.Label();
            this.lblDiemKH = new System.Windows.Forms.Label();
            this.btnTimKhach = new System.Windows.Forms.Button();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblThuongHieu = new System.Windows.Forms.Label();
            this.btnQuayLai = new System.Windows.Forms.Button();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblMenu = new System.Windows.Forms.Label();
            this.btnMon = new System.Windows.Forms.Button();
            this.btnKhuyenMai = new System.Windows.Forms.Button();
            this.lblDanhSachMon = new System.Windows.Forms.Label();
            this.panelDanhSach = new System.Windows.Forms.Panel();
            this.flowdsm = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowDonHang = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDonHang = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.pnlPaymentMethod = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnQuet = new System.Windows.Forms.Button();
            this.btnChuyenKhoan = new System.Windows.Forms.Button();
            this.btnTienMat = new System.Windows.Forms.Button();
            this.btnMomo = new System.Windows.Forms.Button();
            this.pnlKeypad = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btn0 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnXoaHet = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnHuyDon = new System.Windows.Forms.Button();
            this.btn = new System.Windows.Forms.Button();
            this.button27 = new System.Windows.Forms.Button();
            this.btnNum000 = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.panelCustomer.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.panelDanhSach.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.pnlPaymentMethod.SuspendLayout();
            this.pnlKeypad.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.panelTop.Controls.Add(this.panelCustomer);
            this.panelTop.Controls.Add(this.lblThuongHieu);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1093, 80);
            this.panelTop.TabIndex = 0;
            this.panelTop.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTop_Paint);
            // 
            // panelCustomer
            // 
            this.panelCustomer.BackColor = System.Drawing.Color.White;
            this.panelCustomer.Controls.Add(this.lblTenKH);
            this.panelCustomer.Controls.Add(this.lblDiemKH);
            this.panelCustomer.Controls.Add(this.btnTimKhach);
            this.panelCustomer.Controls.Add(this.lblSDT);
            this.panelCustomer.Controls.Add(this.txtSDT);
            this.panelCustomer.Location = new System.Drawing.Point(742, 0);
            this.panelCustomer.Name = "panelCustomer";
            this.panelCustomer.Size = new System.Drawing.Size(351, 80);
            this.panelCustomer.TabIndex = 2;
            this.panelCustomer.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCustomer_Paint);
            // 
            // lblTenKH
            // 
            this.lblTenKH.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTenKH.ForeColor = System.Drawing.Color.Black;
            this.lblTenKH.Location = new System.Drawing.Point(66, 53);
            this.lblTenKH.Name = "lblTenKH";
            this.lblTenKH.Size = new System.Drawing.Size(194, 24);
            this.lblTenKH.TabIndex = 4;
            this.lblTenKH.Text = "Chưa có thông tin khách hàng";
            // 
            // lblDiemKH
            // 
            this.lblDiemKH.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDiemKH.ForeColor = System.Drawing.Color.Black;
            this.lblDiemKH.Location = new System.Drawing.Point(8, 53);
            this.lblDiemKH.Name = "lblDiemKH";
            this.lblDiemKH.Size = new System.Drawing.Size(34, 24);
            this.lblDiemKH.TabIndex = 3;
            this.lblDiemKH.Click += new System.EventHandler(this.lblCustomerInfo_Click);
            // 
            // btnTimKhach
            // 
            this.btnTimKhach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.btnTimKhach.FlatAppearance.BorderSize = 0;
            this.btnTimKhach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKhach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTimKhach.ForeColor = System.Drawing.Color.White;
            this.btnTimKhach.Location = new System.Drawing.Point(294, 26);
            this.btnTimKhach.Name = "btnTimKhach";
            this.btnTimKhach.Size = new System.Drawing.Size(45, 27);
            this.btnTimKhach.TabIndex = 2;
            this.btnTimKhach.Text = "🔍 Tìm khách";
            this.btnTimKhach.UseVisualStyleBackColor = false;
            this.btnTimKhach.Click += new System.EventHandler(this.btnTimKhach_Click);
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSDT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.lblSDT.Location = new System.Drawing.Point(3, 4);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(97, 19);
            this.lblSDT.TabIndex = 0;
            this.lblSDT.Text = "Số điện thoại";
            this.lblSDT.Click += new System.EventHandler(this.lblSDT_Click);
            // 
            // txtSDT
            // 
            this.txtSDT.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSDT.Location = new System.Drawing.Point(3, 26);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(285, 27);
            this.txtSDT.TabIndex = 1;
            this.txtSDT.TextChanged += new System.EventHandler(this.txtSDT_TextChanged);
            // 
            // lblThuongHieu
            // 
            this.lblThuongHieu.AutoSize = true;
            this.lblThuongHieu.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblThuongHieu.ForeColor = System.Drawing.Color.White;
            this.lblThuongHieu.Location = new System.Drawing.Point(21, 16);
            this.lblThuongHieu.Name = "lblThuongHieu";
            this.lblThuongHieu.Size = new System.Drawing.Size(319, 45);
            this.lblThuongHieu.TabIndex = 1;
            this.lblThuongHieu.Text = "JOLLIBEE VIỆT NAM";
            this.lblThuongHieu.Click += new System.EventHandler(this.lblThuongHieu_Click);
            // 
            // btnQuayLai
            // 
            this.btnQuayLai.BackColor = System.Drawing.Color.White;
            this.btnQuayLai.FlatAppearance.BorderSize = 0;
            this.btnQuayLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuayLai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnQuayLai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.btnQuayLai.Location = new System.Drawing.Point(1, 223);
            this.btnQuayLai.Name = "btnQuayLai";
            this.btnQuayLai.Size = new System.Drawing.Size(78, 72);
            this.btnQuayLai.TabIndex = 0;
            this.btnQuayLai.Text = "← Quay lại";
            this.btnQuayLai.UseVisualStyleBackColor = false;
            this.btnQuayLai.Click += new System.EventHandler(this.btnQuayLai_Click);
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.pnlLeft.Controls.Add(this.lblMenu);
            this.pnlLeft.Controls.Add(this.btnQuayLai);
            this.pnlLeft.Controls.Add(this.btnMon);
            this.pnlLeft.Controls.Add(this.btnKhuyenMai);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 80);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLeft.Size = new System.Drawing.Size(79, 530);
            this.pnlLeft.TabIndex = 1;
            this.pnlLeft.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLeft_Paint);
            // 
            // lblMenu
            // 
            this.lblMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.lblMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMenu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMenu.ForeColor = System.Drawing.Color.White;
            this.lblMenu.Location = new System.Drawing.Point(10, 10);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(59, 50);
            this.lblMenu.TabIndex = 0;
            this.lblMenu.Text = "MENU";
            this.lblMenu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenu.Click += new System.EventHandler(this.lblMenu_Click);
            // 
            // btnMon
            // 
            this.btnMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.btnMon.FlatAppearance.BorderSize = 0;
            this.btnMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMon.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnMon.ForeColor = System.Drawing.Color.White;
            this.btnMon.Location = new System.Drawing.Point(1, 82);
            this.btnMon.Name = "btnMon";
            this.btnMon.Size = new System.Drawing.Size(78, 50);
            this.btnMon.TabIndex = 1;
            this.btnMon.Text = "🍔 Món chính";
            this.btnMon.UseVisualStyleBackColor = false;
            this.btnMon.Click += new System.EventHandler(this.btnMon_Click_1);
            // 
            // btnKhuyenMai
            // 
            this.btnKhuyenMai.BackColor = System.Drawing.Color.White;
            this.btnKhuyenMai.FlatAppearance.BorderSize = 0;
            this.btnKhuyenMai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKhuyenMai.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKhuyenMai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.btnKhuyenMai.Location = new System.Drawing.Point(0, 140);
            this.btnKhuyenMai.Name = "btnKhuyenMai";
            this.btnKhuyenMai.Size = new System.Drawing.Size(78, 77);
            this.btnKhuyenMai.TabIndex = 5;
            this.btnKhuyenMai.Text = "🔥 Khuyến mãi";
            this.btnKhuyenMai.UseVisualStyleBackColor = false;
            this.btnKhuyenMai.Click += new System.EventHandler(this.btnKhuyenMai_Click);
            // 
            // lblDanhSachMon
            // 
            this.lblDanhSachMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.lblDanhSachMon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDanhSachMon.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblDanhSachMon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.lblDanhSachMon.Location = new System.Drawing.Point(15, 15);
            this.lblDanhSachMon.Name = "lblDanhSachMon";
            this.lblDanhSachMon.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblDanhSachMon.Size = new System.Drawing.Size(247, 30);
            this.lblDanhSachMon.TabIndex = 0;
            this.lblDanhSachMon.Text = "DANH SÁCH MÓN";
            this.lblDanhSachMon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDanhSachMon.Click += new System.EventHandler(this.lblDanhSachMon_Click);
            // 
            // panelDanhSach
            // 
            this.panelDanhSach.BackColor = System.Drawing.Color.White;
            this.panelDanhSach.Controls.Add(this.flowdsm);
            this.panelDanhSach.Controls.Add(this.lblDanhSachMon);
            this.panelDanhSach.Location = new System.Drawing.Point(0, 0);
            this.panelDanhSach.Name = "panelDanhSach";
            this.panelDanhSach.Padding = new System.Windows.Forms.Padding(15);
            this.panelDanhSach.Size = new System.Drawing.Size(277, 524);
            this.panelDanhSach.TabIndex = 2;
            this.panelDanhSach.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDanhSach_Paint_1);
            // 
            // flowdsm
            // 
            this.flowdsm.AutoScroll = true;
            this.flowdsm.Location = new System.Drawing.Point(6, 89);
            this.flowdsm.Name = "flowdsm";
            this.flowdsm.Size = new System.Drawing.Size(265, 423);
            this.flowdsm.TabIndex = 1;
            this.flowdsm.Paint += new System.Windows.Forms.PaintEventHandler(this.flowdsm_Paint);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.flowDonHang);
            this.panel1.Controls.Add(this.lblDonHang);
            this.panel1.Location = new System.Drawing.Point(283, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(374, 524);
            this.panel1.TabIndex = 6;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // flowDonHang
            // 
            this.flowDonHang.AutoScroll = true;
            this.flowDonHang.Location = new System.Drawing.Point(5, 89);
            this.flowDonHang.Name = "flowDonHang";
            this.flowDonHang.Size = new System.Drawing.Size(366, 423);
            this.flowDonHang.TabIndex = 2;
            // 
            // lblDonHang
            // 
            this.lblDonHang.BackColor = System.Drawing.Color.White;
            this.lblDonHang.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDonHang.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblDonHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.lblDonHang.Location = new System.Drawing.Point(0, 0);
            this.lblDonHang.Name = "lblDonHang";
            this.lblDonHang.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblDonHang.Size = new System.Drawing.Size(374, 47);
            this.lblDonHang.TabIndex = 0;
            this.lblDonHang.Text = "ĐƠN HÀNG";
            this.lblDonHang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDonHang.Click += new System.EventHandler(this.label1_Click);
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.White;
            this.pnlMenu.Controls.Add(this.panel1);
            this.pnlMenu.Controls.Add(this.pnlPaymentMethod);
            this.pnlMenu.Controls.Add(this.panelDanhSach);
            this.pnlMenu.Controls.Add(this.pnlKeypad);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenu.Location = new System.Drawing.Point(79, 80);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Padding = new System.Windows.Forms.Padding(15);
            this.pnlMenu.Size = new System.Drawing.Size(1014, 530);
            this.pnlMenu.TabIndex = 2;
            this.pnlMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMenu_Paint_1);
            // 
            // pnlPaymentMethod
            // 
            this.pnlPaymentMethod.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlPaymentMethod.Controls.Add(this.label1);
            this.pnlPaymentMethod.Controls.Add(this.btnQuet);
            this.pnlPaymentMethod.Controls.Add(this.btnChuyenKhoan);
            this.pnlPaymentMethod.Controls.Add(this.btnTienMat);
            this.pnlPaymentMethod.Controls.Add(this.btnMomo);
            this.pnlPaymentMethod.Location = new System.Drawing.Point(663, 0);
            this.pnlPaymentMethod.Name = "pnlPaymentMethod";
            this.pnlPaymentMethod.Size = new System.Drawing.Size(100, 524);
            this.pnlPaymentMethod.TabIndex = 6;
            this.pnlPaymentMethod.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlPaymentMethod_Paint);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label1.Location = new System.Drawing.Point(7, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 55);
            this.label1.TabIndex = 16;
            this.label1.Text = "THANH TOÁN";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnQuet
            // 
            this.btnQuet.BackColor = System.Drawing.Color.White;
            this.btnQuet.FlatAppearance.BorderSize = 0;
            this.btnQuet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnQuet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.btnQuet.Location = new System.Drawing.Point(7, 299);
            this.btnQuet.Name = "btnQuet";
            this.btnQuet.Size = new System.Drawing.Size(85, 58);
            this.btnQuet.TabIndex = 3;
            this.btnQuet.Text = "💳 Quẹt thẻ";
            this.btnQuet.UseVisualStyleBackColor = false;
            this.btnQuet.Click += new System.EventHandler(this.btnQuet_Click);
            // 
            // btnChuyenKhoan
            // 
            this.btnChuyenKhoan.BackColor = System.Drawing.Color.White;
            this.btnChuyenKhoan.FlatAppearance.BorderSize = 0;
            this.btnChuyenKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenKhoan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnChuyenKhoan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.btnChuyenKhoan.Location = new System.Drawing.Point(7, 210);
            this.btnChuyenKhoan.Name = "btnChuyenKhoan";
            this.btnChuyenKhoan.Size = new System.Drawing.Size(85, 77);
            this.btnChuyenKhoan.TabIndex = 2;
            this.btnChuyenKhoan.Text = "🏦 Chuyển khoản";
            this.btnChuyenKhoan.UseVisualStyleBackColor = false;
            this.btnChuyenKhoan.Click += new System.EventHandler(this.btnChuyenKhoan_Click);
            // 
            // btnTienMat
            // 
            this.btnTienMat.BackColor = System.Drawing.Color.White;
            this.btnTienMat.FlatAppearance.BorderSize = 0;
            this.btnTienMat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTienMat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTienMat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.btnTienMat.Location = new System.Drawing.Point(7, 70);
            this.btnTienMat.Name = "btnTienMat";
            this.btnTienMat.Size = new System.Drawing.Size(85, 58);
            this.btnTienMat.TabIndex = 0;
            this.btnTienMat.Text = "💵 Tiền mặt";
            this.btnTienMat.UseVisualStyleBackColor = false;
            this.btnTienMat.Click += new System.EventHandler(this.button5_Click);
            // 
            // btnMomo
            // 
            this.btnMomo.BackColor = System.Drawing.Color.White;
            this.btnMomo.FlatAppearance.BorderSize = 0;
            this.btnMomo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMomo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMomo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.btnMomo.Location = new System.Drawing.Point(7, 140);
            this.btnMomo.Name = "btnMomo";
            this.btnMomo.Size = new System.Drawing.Size(85, 58);
            this.btnMomo.TabIndex = 1;
            this.btnMomo.Text = "📱 Momo";
            this.btnMomo.UseVisualStyleBackColor = false;
            this.btnMomo.Click += new System.EventHandler(this.btnMomo_Click);
            // 
            // pnlKeypad
            // 
            this.pnlKeypad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.pnlKeypad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKeypad.Controls.Add(this.lblTotal);
            this.pnlKeypad.Controls.Add(this.btn0);
            this.pnlKeypad.Controls.Add(this.btn7);
            this.pnlKeypad.Controls.Add(this.btn8);
            this.pnlKeypad.Controls.Add(this.btn9);
            this.pnlKeypad.Controls.Add(this.btn6);
            this.pnlKeypad.Controls.Add(this.btn5);
            this.pnlKeypad.Controls.Add(this.btn4);
            this.pnlKeypad.Controls.Add(this.btn3);
            this.pnlKeypad.Controls.Add(this.btn2);
            this.pnlKeypad.Controls.Add(this.btn1);
            this.pnlKeypad.Controls.Add(this.txtAmount);
            this.pnlKeypad.Controls.Add(this.btnXoaHet);
            this.pnlKeypad.Controls.Add(this.btnXoa);
            this.pnlKeypad.Controls.Add(this.btnHuyDon);
            this.pnlKeypad.Controls.Add(this.btn);
            this.pnlKeypad.Controls.Add(this.button27);
            this.pnlKeypad.Controls.Add(this.btnNum000);
            this.pnlKeypad.Location = new System.Drawing.Point(769, 3);
            this.pnlKeypad.Name = "pnlKeypad";
            this.pnlKeypad.Size = new System.Drawing.Size(238, 524);
            this.pnlKeypad.TabIndex = 0;
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblTotal.Location = new System.Drawing.Point(3, 3);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(226, 25);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "TỔNG TIỀN:";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn0
            // 
            this.btn0.Location = new System.Drawing.Point(83, 285);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(70, 40);
            this.btn0.TabIndex = 10;
            this.btn0.Text = "0";
            this.btn0.UseVisualStyleBackColor = true;
            this.btn0.Click += new System.EventHandler(this.btnNum0_Click);
            // 
            // btn7
            // 
            this.btn7.Location = new System.Drawing.Point(7, 219);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(70, 40);
            this.btn7.TabIndex = 9;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.btnNum7_Click);
            // 
            // btn8
            // 
            this.btn8.Location = new System.Drawing.Point(83, 219);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(70, 40);
            this.btn8.TabIndex = 8;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = true;
            this.btn8.Click += new System.EventHandler(this.btnNum8_Click);
            // 
            // btn9
            // 
            this.btn9.Location = new System.Drawing.Point(159, 219);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(70, 40);
            this.btn9.TabIndex = 7;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = true;
            this.btn9.Click += new System.EventHandler(this.btnNum9_Click);
            // 
            // btn6
            // 
            this.btn6.Location = new System.Drawing.Point(159, 145);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(70, 40);
            this.btn6.TabIndex = 6;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.btnNum6_Click);
            // 
            // btn5
            // 
            this.btn5.Location = new System.Drawing.Point(83, 145);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(70, 40);
            this.btn5.TabIndex = 5;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = true;
            this.btn5.Click += new System.EventHandler(this.button13_Click);
            // 
            // btn4
            // 
            this.btn4.Location = new System.Drawing.Point(7, 145);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(70, 40);
            this.btn4.TabIndex = 4;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.btnNum4_Click);
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(159, 75);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(70, 40);
            this.btn3.TabIndex = 3;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.btnNum3_Click);
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(83, 75);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(70, 40);
            this.btn2.TabIndex = 2;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.btnNum2_Click);
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(7, 75);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(70, 40);
            this.btn1.TabIndex = 1;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btnNum1_Click);
            // 
            // txtAmount
            // 
            this.txtAmount.BackColor = System.Drawing.Color.White;
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.txtAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.txtAmount.Location = new System.Drawing.Point(3, 25);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.ReadOnly = true;
            this.txtAmount.Size = new System.Drawing.Size(226, 34);
            this.txtAmount.TabIndex = 1;
            this.txtAmount.Text = "0";
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnXoaHet
            // 
            this.btnXoaHet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.btnXoaHet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaHet.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(200)))), ((int)(((byte)(220)))));
            this.btnXoaHet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(210)))), ((int)(((byte)(220)))));
            this.btnXoaHet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaHet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXoaHet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnXoaHet.Location = new System.Drawing.Point(32, 342);
            this.btnXoaHet.Name = "btnXoaHet";
            this.btnXoaHet.Size = new System.Drawing.Size(70, 40);
            this.btnXoaHet.TabIndex = 3;
            this.btnXoaHet.Text = "C\n";
            this.btnXoaHet.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(200)))), ((int)(((byte)(220)))));
            this.btnXoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(220)))), ((int)(((byte)(235)))));
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnXoa.Location = new System.Drawing.Point(134, 342);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(70, 40);
            this.btnXoa.TabIndex = 15;
            this.btnXoa.Text = "←";
            this.btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnHuyDon
            // 
            this.btnHuyDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnHuyDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyDon.FlatAppearance.BorderSize = 0;
            this.btnHuyDon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(35)))), ((int)(((byte)(51)))));
            this.btnHuyDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDon.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnHuyDon.ForeColor = System.Drawing.Color.White;
            this.btnHuyDon.Location = new System.Drawing.Point(137, 408);
            this.btnHuyDon.Name = "btnHuyDon";
            this.btnHuyDon.Size = new System.Drawing.Size(95, 50);
            this.btnHuyDon.TabIndex = 2;
            this.btnHuyDon.Text = "Hủy Đơn";
            this.btnHuyDon.UseVisualStyleBackColor = false;
            this.btnHuyDon.Click += new System.EventHandler(this.button28_Click_1);
            // 
            // btn
            // 
            this.btn.BackColor = System.Drawing.Color.White;
            this.btn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(225)))));
            this.btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btn.Location = new System.Drawing.Point(159, 286);
            this.btn.Name = "btn";
            this.btn.Size = new System.Drawing.Size(70, 40);
            this.btn.TabIndex = 4;
            this.btn.Text = "0.000";
            this.btn.UseVisualStyleBackColor = false;
            // 
            // button27
            // 
            this.button27.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.button27.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button27.FlatAppearance.BorderSize = 0;
            this.button27.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(136)))), ((int)(((byte)(56)))));
            this.button27.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button27.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.button27.ForeColor = System.Drawing.Color.White;
            this.button27.Location = new System.Drawing.Point(7, 408);
            this.button27.Name = "button27";
            this.button27.Size = new System.Drawing.Size(95, 50);
            this.button27.TabIndex = 5;
            this.button27.Text = "Bán\nhàng";
            this.button27.UseVisualStyleBackColor = false;
            this.button27.Click += new System.EventHandler(this.button27_Click_2);
            // 
            // btnNum000
            // 
            this.btnNum000.BackColor = System.Drawing.Color.White;
            this.btnNum000.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNum000.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(225)))));
            this.btnNum000.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.btnNum000.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btnNum000.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnNum000.Location = new System.Drawing.Point(7, 285);
            this.btnNum000.Name = "btnNum000";
            this.btnNum000.Size = new System.Drawing.Size(70, 40);
            this.btnNum000.TabIndex = 6;
            this.btnNum000.Text = "000";
            this.btnNum000.UseVisualStyleBackColor = false;
            // 
            // BanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1093, 610);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.panelTop);
            this.Name = "BanHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BanHang";
            this.Load += new System.EventHandler(this.BanHang_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelCustomer.ResumeLayout(false);
            this.panelCustomer.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.panelDanhSach.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            this.pnlPaymentMethod.ResumeLayout(false);
            this.pnlKeypad.ResumeLayout(false);
            this.pnlKeypad.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Button btnQuayLai;
        private System.Windows.Forms.Button btnMon;
        private System.Windows.Forms.Panel panelDanhSach;
        private System.Windows.Forms.Button btnKhuyenMai;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.Label lblDanhSachMon;
        private System.Windows.Forms.Label lblThuongHieu;
        private System.Windows.Forms.Form modalThanhToan;
        private System.Windows.Forms.Label lblTrangThaiThanhToan;
        private System.Windows.Forms.Button btnInMaQR;
        private System.Windows.Forms.Button btnInHoaDon;
        private System.Windows.Forms.Button btnHuyGiaoDich;
        private System.Windows.Forms.Button btnChonPhuongThucKhac;
        private System.Windows.Forms.ListView lvDanhSachMonDaChon;
        private System.Windows.Forms.Panel panelCustomer;
        private System.Windows.Forms.Label lblDiemKH;
        private System.Windows.Forms.Button btnTimKhach;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private Panel panel1;
        private Label lblDonHang;
        private Panel pnlMenu;
        private Button btnTienMat;
        private Button btnMomo;
        private Button btnChuyenKhoan;
        private Button btnQuet;
        private Panel pnlKeypad;
        private Button btnHuyDon;
        private Button btnXoaHet;
        private Button btn;
        private Button button27;
        private Button btnNum000;
        private Button btnXoa;
        private Button btn0;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private TextBox txtAmount;
        private Panel pnlPaymentMethod;
        private Label lblTotal;
        private Label label1;
        private FlowLayoutPanel flowdsm;
        private FlowLayoutPanel flowDonHang;
        private Label lblTenKH;
    }
}