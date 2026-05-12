using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _27_TrinhThiVietTrinh_C3
{
    public partial class Trangchu : Form
    {
        private string currentModule = "TRANGCHU";
        KhachHang_data khDAL = new KhachHang_data();
        KMai_data kMai_Data = new KMai_data();
        Mon_data mon_Data = new Mon_data();
        DonHang_data dh_Data = new DonHang_data();
        NVien_data nVien_Data = new NVien_data();
        TKhoan_data khoan_Data = new TKhoan_data();
        private string UserLogin;
        private string UserRole;
        UC_TKhoan uc = new UC_TKhoan("Admin");
        
        public Trangchu(string user, string role)
        {
            InitializeComponent();
            this.UserLogin = user;
            this.UserRole = role;

            lblchao.Text = $"Xin chào: {user} ({role})";

        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnQuanLyKhachHang_Click(object sender, EventArgs e)
        {
            OpenUserControl(new UC_KhachHang());
        }

        private void btnQuanLyTaiKhoan_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();

            UC_TKhoan uc = new UC_TKhoan(UserRole);
            uc.Dock = DockStyle.Fill;

            panelMain.Controls.Add(uc);
        }
        private void btnQuanLyNhanVien_Click(object sender, EventArgs e)
        {
            UC_NVien uc = new UC_NVien(UserRole);
            panelMain.Controls.Clear();
            panelMain.Controls.Add(uc);
            uc.Dock = DockStyle.Fill;

        }
        private void btnChinhSuaMon_Click(object sender, EventArgs e)
        {
           OpenUserControl(new UC_Mon());
        }
        private void btnKhuyenMai_Click(object sender, EventArgs e)
        {
            OpenUserControl(new UC_KMai());
        }
        private void btnDonHang_Click(object sender, EventArgs e)
        {
            OpenUserControl(new UC_Donhang());
        }
        private void btnBanHang_Click(object sender, EventArgs e)
        {
            BanHang bh = new BanHang(this);
            bh.Show();
            this.Hide();
        }
        private void OpenUserControl(UserControl uc)
        {
            // 1. Xóa tất cả UC cũ trên Panel
            panelMain.Controls.Clear();

            // 2. Thiết lập UC mới
            uc.Dock = DockStyle.Fill;

            // 3. Thêm UC mới vào Panel
            panelMain.Controls.Add(uc);
        }
        private void btnToggleQuanLy_Click(object sender, EventArgs e)
        {
            if (currentModule != "QUANLY")
            {
                ShowModuleQuanLy();
                ShowWelcomePage(); // Có thể hiển thị trang chào mừng hoặc giữ nội dung cũ
            }
        }
        private void btnToggleTrangChu_Click(object sender, EventArgs e)
        {
            if (currentModule != "TRANGCHU")
            {
                ShowModuleTrangChu();
                ShowWelcomePage(); // Có thể hiển thị trang chào mừng hoặc giữ nội dung cũ
            }
        }
        private void Trangchu_Load(object sender, EventArgs e)
        {
            CreateLogo();

            // Mặc định hiển thị module Trang Chủ
            ShowModuleTrangChu();

            // Hiển thị trang chào mừng
            ShowWelcomePage();
        }
        private void CreateLogo()
        {
            Bitmap bmp = new Bitmap(60, 60);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                // Vẽ hình tròn đỏ Jollibee
                g.FillEllipse(new SolidBrush(Color.FromArgb(230, 0, 0)), 5, 5, 50, 50);

                // Vẽ chữ J màu trắng
                g.DrawString("J", new Font("Arial", 24, FontStyle.Bold), Brushes.White, 15, 12);
            }
            pbLogo.Image = bmp;
        }
        private void ShowModuleTrangChu()
        {
            currentModule = "TRANGCHU";

            // Hiển thị Trang Chủ
            panelTrangChu.Visible = true;

            // Ẩn Quản Lý
            panelQuanLy.Visible = false;

            // Highlight button Trang Chủ, unhighlight Quản Lý
            btnToggleTrangChu.BackColor = Color.FromArgb(230, 0, 0);
            btnToggleTrangChu.ForeColor = Color.White;

            btnToggleQuanLy.BackColor = Color.FromArgb(200, 200, 200);
            btnToggleQuanLy.ForeColor = Color.FromArgb(60, 60, 60);
        }
        private void ShowModuleQuanLy()
        {
            currentModule = "QUANLY";

            // Ẩn Trang Chủ
            panelTrangChu.Visible = false;

            // Hiển thị Quản Lý
            panelQuanLy.Visible = true;

            // Highlight button Quản Lý, unhighlight Trang Chủ
            btnToggleQuanLy.BackColor = Color.FromArgb(230, 0, 0);
            btnToggleQuanLy.ForeColor = Color.White;

            btnToggleTrangChu.BackColor = Color.FromArgb(200, 200, 200);
            btnToggleTrangChu.ForeColor = Color.FromArgb(60, 60, 60);

            // Điều chỉnh vị trí panel Quản Lý lên vị trí của Trang Chủ
            panelQuanLy.Location = new Point(10, 60);
        }
        private void ShowWelcomePage()
        {
            panelMain.Controls.Clear();

            // Tiêu đề chào mừng
            Label lblWelcome = new Label
            {
                Text = "Chào mừng đến với Hệ Thống Quản Lý Jollibee",
                Location = new Point(50, 50),
                Size = new Size(900, 50),
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(230, 0, 0)
            };
            string moduleText = currentModule == "TRANGCHU" ? "Trang Chủ" : "Quản Lý";
            Label lblSubtitle = new Label
            {
                Text = $"Bạn đang ở module: {moduleText}. Vui lòng chọn chức năng từ menu bên trái.",
                Location = new Point(50, 110),
                Size = new Size(800, 30),
                Font = new Font("Segoe UI", 14),
                ForeColor = Color.Gray
            };

            // Thông tin hệ thống theo module
            Panel infoPanel = new Panel
            {
                Location = new Point(50, 180),
                Size = new Size(1000, 400),
                BackColor = Color.FromArgb(250, 250, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            string infoText = "";
            if (currentModule == "TRANGCHU")
            {
                infoText = "📍 MODULE TRANG CHỦ\n\n" +
                          "✓ Bán Hàng - Xử lý giao dịch bán hàng\n" +
                          "✓ Đơn Hàng - Quản lý đơn hàng tại cửa hàng\n" +
                          "✓ Kho - Quản lý tồn kho và nguyên liệu\n" +
                          "✓ Đơn Hàng Online - Xử lý đơn hàng từ kênh online";
            }
            else
            {
                infoText = "⚙️ MODULE QUẢN LÝ\n\n" +
                          "✓ Khuyến Mãi & Giảm Giá - Quản lý chương trình khuyến mãi\n" +
                          "✓ Chỉnh Sửa Món - Cập nhật thực đơn và món ăn\n" +
                          "✓ Quản Lý Tài Khoản - Quản lý tài khoản hệ thống\n" +
                          "✓ Quản Lý Nhân Viên - Quản lý thông tin nhân viên\n" +
                          "✓ Quản Lý Khách Hàng - Quản lý database khách hàng\n" +
                          "✓ Kết Nối - Kết nối với hệ thống bên ngoài";
            }

            Label lblInfo = new Label
            {
                Text = infoText,
                Location = new Point(30, 30),
                Size = new Size(900, 300),
                Font = new Font("Segoe UI", 13),
                ForeColor = Color.FromArgb(60, 60, 60)
            };
            infoPanel.Controls.Add(lblInfo);

            panelMain.Controls.Add(lblWelcome);
            panelMain.Controls.Add(lblSubtitle);
            panelMain.Controls.Add(infoPanel);
        }
        private void LoadUserControl(UserControl uc)
        {
            panelMain.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
        }
        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panelMain_Paint_1(object sender, PaintEventArgs e)
        {

        }
        private void lblBrand_Click(object sender, EventArgs e)
        {

        }

        private void btndx_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Bạn có chắc muốn đăng xuất không?",
        "Xác nhận đăng xuất",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                // Ẩn Form Trang Chủ
                this.Hide();

                // Mở lại Form Login
                Login login = new Login();

                // Khi login đóng → đóng luôn form hiện tại
                login.FormClosed += (s, args) => this.Close();

                login.Show();
            }
            else
            {
                // Không làm gì
                return;
            }
        }
    }
}
