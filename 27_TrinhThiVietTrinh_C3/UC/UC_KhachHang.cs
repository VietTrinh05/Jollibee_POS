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
    public partial class UC_KhachHang : UserControl
    {
        KhachHang_data khDAL = new KhachHang_data();
        private int selectedMaKH = -1;
        public UC_KhachHang()
        {
            InitializeComponent();
            SetupControls();
            LoadData();
        }
        private void SetupControls()
        {
            // Thiết lập ban đầu
            txtmakh.ReadOnly = true;
            // Đặt tên cột hiển thị
            dgvKhachHang.AutoGenerateColumns = true;
        }
        private void LoadData()
        {
            try
            {
                DataTable dtKhachHang = khDAL.LoadAll();
                dgvKhachHang.DataSource = dtKhachHang;
                //g
                if (dgvKhachHang.Columns.Count > 0)
                {
                    dgvKhachHang.Columns[0].HeaderText = "Mã KH";
                    dgvKhachHang.Columns[1].HeaderText = "Tên khách hàng";
                    dgvKhachHang.Columns[2].HeaderText = "Số điện thoại";
                    dgvKhachHang.Columns[3].HeaderText = "Địa chỉ";
                    dgvKhachHang.Columns[4].HeaderText = "Điểm tích lũy";
                    dgvKhachHang.Columns[5].HeaderText = "Ngày đăng ký";
                }
                    
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hàm xóa trắng các ô nhập liệu
        private void ClearInputFields()
        {
            selectedMaKH = -1;
            txtmakh.Clear();
            txtTenKH.Clear();
            txtSoDiem.Clear();
            txtDiaChi.Clear();
            txtSoDiem.Clear();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtsdt.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadData();
                return;
            }

            dgvKhachHang.DataSource = khDAL.Search(keyword);

            if (dgvKhachHang.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy khách hàng nào.");
            }
        }
        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];

                selectedMaKH = Convert.ToInt32(row.Cells[0].Value);   // MaKH
                txtmakh.Text = row.Cells[0].Value.ToString();
                txtTenKH.Text = row.Cells[1].Value.ToString();
                txtsdt.Text = row.Cells[2].Value.ToString();
                txtDiaChi.Text = row.Cells[3].Value.ToString();
                txtSoDiem.Text = row.Cells[4].Value.ToString();
            }

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            LoadData();
        }

        private void dgvKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKH.Text) ||
            string.IsNullOrWhiteSpace(txtsdt.Text))
            {
                MessageBox.Show("Tên khách hàng và SĐT không được để trống!");
                return;
            }

            int result = khDAL.Add(txtTenKH.Text, txtsdt.Text);
            if (result > 0) // Assuming a positive integer indicates success
            {
                MessageBox.Show("Thêm thành công");
                LoadData();
            }
            else
            {
                MessageBox.Show("Thêm thất bại (trùng SĐT?)");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedMaKH == -1)
            {
                MessageBox.Show("Hãy chọn khách hàng cần xóa.");
                return;
            }

            if (MessageBox.Show("Bạn chắc chắn muốn xóa?", "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (khDAL.Delete(selectedMaKH))
                {
                    MessageBox.Show("Xóa thành công.");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại. Có thể vì khóa ngoại.");
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedMaKH == -1)
            {
                MessageBox.Show("Hãy chọn khách hàng để sửa!");
                return;
            }

            if (khDAL.Update(selectedMaKH, txtTenKH.Text, txtsdt.Text, txtDiaChi.Text))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        private void lblmakh_Click(object sender, EventArgs e)
        {

        }

        private void txtmakh_TextChanged(object sender, EventArgs e)
        {

        }

        private void khachHangBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void txtTenKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSoDT_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDiaChi_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbltenkh_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblsdt_Click(object sender, EventArgs e)
        {

        }

        private void lbldc_Click(object sender, EventArgs e)
        {

        }

        private void lbldiem_Click(object sender, EventArgs e)
        {

        }

        private void UC_KhachHang_Load(object sender, EventArgs e)
        {

        }
    }
}
