using _27_TrinhThiVietTrinh_C3;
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

namespace _27_TrinhThiVietTrinh_C3
{
    public partial class UC_TKhoan : UserControl
    {
        TKhoan_data tkDAL = new TKhoan_data();

        private string selectedTenDangNhap = "";
        private string UserPermission = "Admin"; // Cần được truyền vào từ Form Trang Chủ

        public UC_TKhoan(string permission)
        {
            InitializeComponent();
            this.UserPermission = permission;
            SetupControls();
            LoadData();
            dgvTKhoan.CellClick += dgvTKhoan_CellClick;

        }
        public UC_TKhoan()
        {
            InitializeComponent();
            SetupControls();
            LoadData();
            dgvTKhoan.CellClick += dgvTKhoan_CellClick;
        }
        private void SetupControls()
        {
            // 3. Vô hiệu hóa các nút nếu không phải Admin
            if (UserPermission != "Admin")
            {
                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                MessageBox.Show("Bạn không có quyền quản lý tài khoản.", "Cảnh báo");
            }
        }

        private void LoadData()
        {
            try
            {
                dgvTKhoan.DataSource = tkDAL.LoadAll();

                if (dgvTKhoan.Columns.Count > 0)
                {

                    // Định dạng cột
                    dgvTKhoan.Columns[0].HeaderText = "Tên Đăng Nhập";
                    dgvTKhoan.Columns[1].HeaderText = "Mat Khau";
                    dgvTKhoan.Columns[2].HeaderText = "Quyền";
                    dgvTKhoan.Columns[3].HeaderText = "Ma NV";
                }
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi");
            }
        }

        private void ClearInputFields()
        {
            selectedTenDangNhap = "";
            tbtdn.Clear();
            tbmk.Clear();
            tbmnv.Clear();
            cbq.SelectedIndex = 0;
            // cboMaNV.SelectedIndex = -1; // Reset ComboBox NV
        }

        // ... (Các hàm khác: LoadData, btnLamMoi_Click, etc.)

        private void dgvTKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTKhoan.Rows[e.RowIndex];

            selectedTenDangNhap = row.Cells[0].Value?.ToString() ?? "";

            tbtdn.Text = selectedTenDangNhap;
            tbmk.Text = row.Cells[1].Value?.ToString() ?? "";
            cbq.Text = row.Cells[2].Value?.ToString() ?? "";
            tbmnv.Text = row.Cells[3].Value?.ToString() ?? "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (UserPermission?.Trim() != "Admin")
            {
                MessageBox.Show("Bạn không có quyền thêm tài khoản.", "Cảnh báo");
                return;
            }

            // Kiểm tra validation
            if (string.IsNullOrWhiteSpace(tbtdn.Text) ||
                string.IsNullOrWhiteSpace(tbmk.Text) ||
                string.IsNullOrWhiteSpace(tbmnv.Text))
            {
                MessageBox.Show("Nhập đủ Tên đăng nhập, Mật khẩu và Mã NV.", "Cảnh báo");
                return;
            }

            string tenDN = tbtdn.Text.Trim();
            string matKhau = tbmk.Text.Trim();
            string quyen = cbq.Text;
            int maNV;

            // Kiểm tra MaNV có phải số không
            if (!int.TryParse(tbmnv.Text.Trim(), out maNV))
            {
                MessageBox.Show("Mã nhân viên phải là số!", "Lỗi");
                return;
            }

            try
            {
                if (tkDAL.Add(tenDN, matKhau, quyen, maNV))
                {
                    MessageBox.Show("Tạo tài khoản thành công!", "Thông báo");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Tạo tài khoản thất bại (Tên đăng nhập hoặc Mã NV có thể bị trùng/sai).", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (UserPermission?.Trim() != "Admin")
            {
                MessageBox.Show("Bạn không có quyền Xóa Tài khoản. Chỉ Admin mới có quyền này.", "Lỗi Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // 2. Kiểm tra tài khoản được chọn
            if (string.IsNullOrEmpty(selectedTenDangNhap))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa.", "Cảnh báo");
                return;
            }

            if (MessageBox.Show("Xác nhận xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // 3. Thực hiện xóa
                    if (tkDAL.Delete(selectedTenDangNhap))
                    {
                        MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        // Nếu Execute trả về 0 (không có dòng nào bị ảnh hưởng)
                        MessageBox.Show("Xóa thất bại. Tài khoản có thể không tồn tại hoặc lỗi kết nối.", "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (SqlException ex)
                {
                    // 4. Bắt lỗi từ Trigger (nếu Trigger dùng RAISERROR)
                    if (ex.Message.Contains("Chỉ Admin được quyền chỉnh sửa bảng TaiKhoan!"))
                    {
                        MessageBox.Show("Thao tác bị chặn bởi Trigger: Bạn không phải Admin.", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        // Bắt lỗi SQL chung khác (ví dụ: lỗi kết nối nặng)
                        MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    // Bắt lỗi hệ thống chung
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (UserPermission?.Trim() != "Admin")
            {
                MessageBox.Show("Bạn không có quyền sửa tài khoản.", "Cảnh báo");
                return;
            }

            if (string.IsNullOrEmpty(selectedTenDangNhap))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa.", "Cảnh báo");
                return;
            }

            // Chỉ cho phép sửa Mật khẩu và Quyền
            if (string.IsNullOrWhiteSpace(tbmk.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới.", "Cảnh báo");
                return;
            }

            string matKhauMoi = tbmk.Text.Trim();
            string quyenMoi = cbq.Text;

            try
            {
                if (tkDAL.Update(selectedTenDangNhap, matKhauMoi, quyenMoi))
                {
                    MessageBox.Show("Cập nhật tài khoản thành công.", "Thông báo");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại.", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
            }
        }
        private void CheckCurrentPermission()
        {
            MessageBox.Show($"Quyền hiện tại: [{UserPermission}]\nĐộ dài: {UserPermission.Length}", "Debug");
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
            ClearInputFields();
        }

        private void UC_TKhoan_Load(object sender, EventArgs e)
        {
            MessageBox.Show($"Quyền: [{UserPermission}]", "Debug");
        }

        private void dgvTKhoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
