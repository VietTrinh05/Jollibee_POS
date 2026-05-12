using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _27_TrinhThiVietTrinh_C3;

namespace _27_TrinhThiVietTrinh_C3
{
    public partial class Login : Form
    {
        TKhoan_data tkDAL = new TKhoan_data();
        private static string connectionString = "Data Source=LAPTOP-5RJI90H3\\MSSQLSERVER4118;Initial Catalog=JollibeeDatabase;Integrated Security=True";

        public Login()
        {
            InitializeComponent();
            Apply();
        }

        private void leftPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rightPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();

            // Add shadow effect (rounded corners)
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 10, 10));
            try
            {
                using (SqlConnection cnn = new SqlConnection(connectionString))
                {
                    cnn.Open();
                    MessageBox.Show("Kết nối cơ sở dữ liệu thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối cơ sở dữ liệu thất bại! Lỗi: " + ex.Message);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usr = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            TKhoan_data tk = new TKhoan_data();
            DataRow acc = tk.CheckLogin(usr, pass);

            if (acc != null)
            {
                MessageBox.Show("Đăng nhập thành công!");

                string role = acc["Quyen"].ToString();

                Trangchu frm = new Trangchu(usr,role);
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
            }

        }

        

        

        private void forgotLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Vui lòng liên hệ với quản trị viên hệ thống để được hỗ trợ khôi phục mật khẩu.\n\n" +
                "Hotline: 1900-1533\nEmail: support@jollibee.com.vn",
                "Quên mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void BtnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.FromArgb(230, 28, 36);
        }
        private void BtnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Gray;
        }

        private void BtnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(200, 28, 36);
        }

        private void BtnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(230, 28, 36);
        }
        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        private void rightPanel_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void chkRemember_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblBrand_Click(object sender, EventArgs e)
        {

        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }
    }
}
