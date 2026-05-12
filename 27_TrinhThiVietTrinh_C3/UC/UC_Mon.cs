using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _27_TrinhThiVietTrinh_C3;

namespace _27_TrinhThiVietTrinh_C3
{
    public partial class UC_Mon : UserControl
    {
        Mon_data monDAL = new Mon_data();
        string selectedMaMon = null;
        private void LoadData()
        {
            dgvmon.DataSource = monDAL.LoadAll();
            ClearInput();
        }
        public UC_Mon()
        {
            InitializeComponent();
            LoadData();
 
        }
        private void ClearInput()
        {
            selectedMaMon = null;
            tbmm.Clear();
            tbtm.Clear();
            tbdg.Clear();
            tblm.Clear();
            cbtt.Checked = false;
        }

        private void dgvmon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvmon.Rows[e.RowIndex];
            if (row.Cells[0].Value == null) return;

            selectedMaMon = row.Cells[0].Value.ToString();
            tbmm.Text = selectedMaMon;
            tbtm.Text = row.Cells[1].Value.ToString();
            tbdg.Text = row.Cells[2].Value.ToString();
            tblm.Text = row.Cells[3].Value.ToString();
            cbtt.Checked = Convert.ToBoolean(row.Cells[4].Value);
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbmm.Text))
            {
                MessageBox.Show("Mã món không được để trống!");
                return;
            }

            // Check trùng mã
            if (monDAL.Exists(tbmm.Text))
            {
                MessageBox.Show("Mã món đã tồn tại! Không thể thêm mới.",
                                "Lỗi khóa chính", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra tên món
            if (string.IsNullOrWhiteSpace(tbtm.Text))
            {
                MessageBox.Show("Tên món không được để trống!");
                return;
            }

            // Kiểm tra đơn giá
            if (!decimal.TryParse(tbdg.Text, out decimal donGia))
            {
                MessageBox.Show("Đơn giá phải là số!");
                return;
            }

            // Kiểm tra loại món
            if (string.IsNullOrWhiteSpace(tblm.Text))
            {
                MessageBox.Show("Loại món không được để trống!");
                return;
            }

            // Thực hiện thêm
            bool success = monDAL.Add(tbmm.Text, tbtm.Text, donGia, tblm.Text, cbtt.Checked);

            if (success)
            {
                MessageBox.Show("Thêm món thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }
        }


        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvmon.DataSource = monDAL.Search(tbtm.Text.Trim());
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedMaMon == null)
            {
                MessageBox.Show("Hãy chọn món để sửa!");
                return;
            }

            if (!decimal.TryParse(tbdg.Text, out decimal donGia))
            {
                MessageBox.Show("Đơn giá phải là số!");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbtm.Text))
            {
                MessageBox.Show("Tên món không được để trống!");
                return;
            }

            if (string.IsNullOrWhiteSpace(tblm.Text))
            {
                MessageBox.Show("Loại món không được để trống!");
                return;
            }

            bool success = monDAL.Update(selectedMaMon, tbtm.Text, donGia, tblm.Text, cbtt.Checked);

            if (success)
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedMaMon == null)
            {
                MessageBox.Show("Bạn phải chọn món cần xóa!");
                return;
            }

            if (MessageBox.Show("Xác nhận xóa món?", "Xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (monDAL.Delete(selectedMaMon))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void UC_Mon_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
