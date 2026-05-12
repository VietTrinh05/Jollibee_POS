using System.Xml.Serialization;

namespace _27_TrinhThiVietTrinh_C3
{
    partial class Trangchu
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblchao = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelQuanLy = new System.Windows.Forms.Panel();
            this.btnQuanLyKhachHang = new System.Windows.Forms.Button();
            this.btnQuanLyNhanVien = new System.Windows.Forms.Button();
            this.btnQuanLyTaiKhoan = new System.Windows.Forms.Button();
            this.btnChinhSuaMon = new System.Windows.Forms.Button();
            this.btnKhuyenMai = new System.Windows.Forms.Button();
            this.panelTrangChu = new System.Windows.Forms.Panel();
            this.btnDonHang = new System.Windows.Forms.Button();
            this.btnBanHang = new System.Windows.Forms.Button();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnToggleQuanLy = new System.Windows.Forms.Button();
            this.btnToggleTrangChu = new System.Windows.Forms.Button();
            this.btndx = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.panelQuanLy.SuspendLayout();
            this.panelTrangChu.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panelHeader.Controls.Add(this.btndx);
            this.panelHeader.Controls.Add(this.lblchao);
            this.panelHeader.Controls.Add(this.lblBrand);
            this.panelHeader.Controls.Add(this.pbLogo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1258, 71);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHeader_Paint);
            // 
            // lblchao
            // 
            this.lblchao.AutoSize = true;
            this.lblchao.BackColor = System.Drawing.Color.White;
            this.lblchao.Location = new System.Drawing.Point(1026, 50);
            this.lblchao.Name = "lblchao";
            this.lblchao.Size = new System.Drawing.Size(0, 15);
            this.lblchao.TabIndex = 2;
            // 
            // lblBrand
            // 
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(95, 20);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(400, 40);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "JOLLIBEE VIỆT NAM";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBrand.Click += new System.EventHandler(this.lblBrand_Click);
            // 
            // pbLogo
            // 
            this.pbLogo.BackColor = System.Drawing.Color.White;
            this.pbLogo.Location = new System.Drawing.Point(20, 10);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(58, 55);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogo.TabIndex = 0;
            this.pbLogo.TabStop = false;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.Location = new System.Drawing.Point(181, 71);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(1077, 678);
            this.panelMain.TabIndex = 2;
            this.panelMain.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMain_Paint_1);
            // 
            // panelQuanLy
            // 
            this.panelQuanLy.BackColor = System.Drawing.Color.Transparent;
            this.panelQuanLy.Controls.Add(this.btnQuanLyKhachHang);
            this.panelQuanLy.Controls.Add(this.btnQuanLyNhanVien);
            this.panelQuanLy.Controls.Add(this.btnQuanLyTaiKhoan);
            this.panelQuanLy.Controls.Add(this.btnChinhSuaMon);
            this.panelQuanLy.Controls.Add(this.btnKhuyenMai);
            this.panelQuanLy.Location = new System.Drawing.Point(10, 277);
            this.panelQuanLy.Name = "panelQuanLy";
            this.panelQuanLy.Size = new System.Drawing.Size(154, 270);
            this.panelQuanLy.TabIndex = 3;
            this.panelQuanLy.Visible = false;
            // 
            // btnQuanLyKhachHang
            // 
            this.btnQuanLyKhachHang.BackColor = System.Drawing.Color.White;
            this.btnQuanLyKhachHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuanLyKhachHang.FlatAppearance.BorderSize = 0;
            this.btnQuanLyKhachHang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnQuanLyKhachHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuanLyKhachHang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuanLyKhachHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnQuanLyKhachHang.Location = new System.Drawing.Point(4, 198);
            this.btnQuanLyKhachHang.Name = "btnQuanLyKhachHang";
            this.btnQuanLyKhachHang.Size = new System.Drawing.Size(147, 50);
            this.btnQuanLyKhachHang.TabIndex = 4;
            this.btnQuanLyKhachHang.Text = "    👨‍👩‍👧‍👦 Quản Lý Khách Hàng";
            this.btnQuanLyKhachHang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuanLyKhachHang.UseVisualStyleBackColor = false;
            this.btnQuanLyKhachHang.Click += new System.EventHandler(this.btnQuanLyKhachHang_Click);
            // 
            // btnQuanLyNhanVien
            // 
            this.btnQuanLyNhanVien.BackColor = System.Drawing.Color.White;
            this.btnQuanLyNhanVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuanLyNhanVien.FlatAppearance.BorderSize = 0;
            this.btnQuanLyNhanVien.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnQuanLyNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuanLyNhanVien.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuanLyNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnQuanLyNhanVien.Location = new System.Drawing.Point(4, 152);
            this.btnQuanLyNhanVien.Name = "btnQuanLyNhanVien";
            this.btnQuanLyNhanVien.Size = new System.Drawing.Size(147, 40);
            this.btnQuanLyNhanVien.TabIndex = 3;
            this.btnQuanLyNhanVien.Text = "    👥 Quản Lý Nhân Viên";
            this.btnQuanLyNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuanLyNhanVien.UseVisualStyleBackColor = false;
            this.btnQuanLyNhanVien.Click += new System.EventHandler(this.btnQuanLyNhanVien_Click);
            // 
            // btnQuanLyTaiKhoan
            // 
            this.btnQuanLyTaiKhoan.BackColor = System.Drawing.Color.White;
            this.btnQuanLyTaiKhoan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuanLyTaiKhoan.FlatAppearance.BorderSize = 0;
            this.btnQuanLyTaiKhoan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnQuanLyTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuanLyTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuanLyTaiKhoan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnQuanLyTaiKhoan.Location = new System.Drawing.Point(4, 106);
            this.btnQuanLyTaiKhoan.Name = "btnQuanLyTaiKhoan";
            this.btnQuanLyTaiKhoan.Size = new System.Drawing.Size(147, 40);
            this.btnQuanLyTaiKhoan.TabIndex = 2;
            this.btnQuanLyTaiKhoan.Text = "    👤 Quản Lý Tài Khoản";
            this.btnQuanLyTaiKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuanLyTaiKhoan.UseVisualStyleBackColor = false;
            this.btnQuanLyTaiKhoan.Click += new System.EventHandler(this.btnQuanLyTaiKhoan_Click);
            // 
            // btnChinhSuaMon
            // 
            this.btnChinhSuaMon.BackColor = System.Drawing.Color.White;
            this.btnChinhSuaMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChinhSuaMon.FlatAppearance.BorderSize = 0;
            this.btnChinhSuaMon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnChinhSuaMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChinhSuaMon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnChinhSuaMon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnChinhSuaMon.Location = new System.Drawing.Point(4, 3);
            this.btnChinhSuaMon.Name = "btnChinhSuaMon";
            this.btnChinhSuaMon.Size = new System.Drawing.Size(147, 40);
            this.btnChinhSuaMon.TabIndex = 1;
            this.btnChinhSuaMon.Text = "    🍔 Chỉnh Sửa Món";
            this.btnChinhSuaMon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChinhSuaMon.UseVisualStyleBackColor = false;
            this.btnChinhSuaMon.Click += new System.EventHandler(this.btnChinhSuaMon_Click);
            // 
            // btnKhuyenMai
            // 
            this.btnKhuyenMai.BackColor = System.Drawing.Color.White;
            this.btnKhuyenMai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKhuyenMai.FlatAppearance.BorderSize = 0;
            this.btnKhuyenMai.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnKhuyenMai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKhuyenMai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnKhuyenMai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnKhuyenMai.Location = new System.Drawing.Point(4, 49);
            this.btnKhuyenMai.Name = "btnKhuyenMai";
            this.btnKhuyenMai.Size = new System.Drawing.Size(147, 51);
            this.btnKhuyenMai.TabIndex = 0;
            this.btnKhuyenMai.Text = "    🎁 Khuyến Mãi && Giảm Giá";
            this.btnKhuyenMai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKhuyenMai.UseVisualStyleBackColor = false;
            this.btnKhuyenMai.Click += new System.EventHandler(this.btnKhuyenMai_Click);
            // 
            // panelTrangChu
            // 
            this.panelTrangChu.BackColor = System.Drawing.Color.Transparent;
            this.panelTrangChu.Controls.Add(this.btnDonHang);
            this.panelTrangChu.Controls.Add(this.btnBanHang);
            this.panelTrangChu.Location = new System.Drawing.Point(10, 60);
            this.panelTrangChu.Name = "panelTrangChu";
            this.panelTrangChu.Size = new System.Drawing.Size(153, 142);
            this.panelTrangChu.TabIndex = 1;
            // 
            // btnDonHang
            // 
            this.btnDonHang.BackColor = System.Drawing.Color.White;
            this.btnDonHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDonHang.FlatAppearance.BorderSize = 0;
            this.btnDonHang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnDonHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDonHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDonHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDonHang.Location = new System.Drawing.Point(3, 49);
            this.btnDonHang.Name = "btnDonHang";
            this.btnDonHang.Size = new System.Drawing.Size(147, 40);
            this.btnDonHang.TabIndex = 1;
            this.btnDonHang.Text = "    📦 Đơn Hàng";
            this.btnDonHang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDonHang.UseVisualStyleBackColor = false;
            this.btnDonHang.Click += new System.EventHandler(this.btnDonHang_Click);
            // 
            // btnBanHang
            // 
            this.btnBanHang.BackColor = System.Drawing.Color.White;
            this.btnBanHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBanHang.FlatAppearance.BorderSize = 0;
            this.btnBanHang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnBanHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBanHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBanHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnBanHang.Location = new System.Drawing.Point(3, 3);
            this.btnBanHang.Name = "btnBanHang";
            this.btnBanHang.Size = new System.Drawing.Size(147, 40);
            this.btnBanHang.TabIndex = 0;
            this.btnBanHang.Text = "    💰 Bán Hàng";
            this.btnBanHang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBanHang.UseVisualStyleBackColor = false;
            this.btnBanHang.Click += new System.EventHandler(this.btnBanHang_Click);
            // 
            // panelSidebar
            // 
            this.panelSidebar.AutoScroll = true;
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.panelSidebar.Controls.Add(this.panelQuanLy);
            this.panelSidebar.Controls.Add(this.btnToggleQuanLy);
            this.panelSidebar.Controls.Add(this.panelTrangChu);
            this.panelSidebar.Controls.Add(this.btnToggleTrangChu);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 71);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Padding = new System.Windows.Forms.Padding(10);
            this.panelSidebar.Size = new System.Drawing.Size(175, 678);
            this.panelSidebar.TabIndex = 1;
            // 
            // btnToggleQuanLy
            // 
            this.btnToggleQuanLy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnToggleQuanLy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleQuanLy.FlatAppearance.BorderSize = 0;
            this.btnToggleQuanLy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnToggleQuanLy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleQuanLy.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnToggleQuanLy.ForeColor = System.Drawing.Color.White;
            this.btnToggleQuanLy.Location = new System.Drawing.Point(10, 235);
            this.btnToggleQuanLy.Name = "btnToggleQuanLy";
            this.btnToggleQuanLy.Size = new System.Drawing.Size(154, 45);
            this.btnToggleQuanLy.TabIndex = 2;
            this.btnToggleQuanLy.Text = "⚙️ QUẢN LÝ";
            this.btnToggleQuanLy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnToggleQuanLy.UseVisualStyleBackColor = false;
            this.btnToggleQuanLy.Click += new System.EventHandler(this.btnToggleQuanLy_Click);
            // 
            // btnToggleTrangChu
            // 
            this.btnToggleTrangChu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnToggleTrangChu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleTrangChu.FlatAppearance.BorderSize = 0;
            this.btnToggleTrangChu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnToggleTrangChu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleTrangChu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnToggleTrangChu.ForeColor = System.Drawing.Color.White;
            this.btnToggleTrangChu.Location = new System.Drawing.Point(10, 10);
            this.btnToggleTrangChu.Name = "btnToggleTrangChu";
            this.btnToggleTrangChu.Size = new System.Drawing.Size(153, 45);
            this.btnToggleTrangChu.TabIndex = 0;
            this.btnToggleTrangChu.Text = "📍 TRANG CHỦ";
            this.btnToggleTrangChu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnToggleTrangChu.UseVisualStyleBackColor = false;
            this.btnToggleTrangChu.Click += new System.EventHandler(this.btnToggleTrangChu_Click);
            // 
            // btndx
            // 
            this.btndx.Location = new System.Drawing.Point(1171, 3);
            this.btndx.Name = "btndx";
            this.btndx.Size = new System.Drawing.Size(75, 23);
            this.btndx.TabIndex = 3;
            this.btndx.Text = "Đăng xuất ";
            this.btndx.UseVisualStyleBackColor = true;
            this.btndx.Click += new System.EventHandler(this.btndx_Click);
            // 
            // Trangchu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1258, 749);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "Trangchu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Jollibee Vietnam - Hệ Thống Quản Lý";
            this.Load += new System.EventHandler(this.Trangchu_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.panelQuanLy.ResumeLayout(false);
            this.panelTrangChu.ResumeLayout(false);
            this.panelSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Button btnToggleQuanLy;
        private System.Windows.Forms.Button btnToggleTrangChu;
        private System.Windows.Forms.Panel panelTrangChu;
        private System.Windows.Forms.Panel panelQuanLy;
        private System.Windows.Forms.Button btnQuanLyTaiKhoan;
        private System.Windows.Forms.Button btnKhuyenMai;
        private System.Windows.Forms.Button btnChinhSuaMon;
        private System.Windows.Forms.Button btnQuanLyKhachHang;
        private System.Windows.Forms.Button btnQuanLyNhanVien;
        private System.Windows.Forms.Button btnDonHang;
        private System.Windows.Forms.Button btnBanHang;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Label lblchao;
        private System.Windows.Forms.Button btndx;
    }
}