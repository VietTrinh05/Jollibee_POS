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
    public partial class UC_Donhang : UserControl
    {
        DonHang_data dhDAL = new DonHang_data();
        int selectedMaDH = -1;
        CT_DH_data ctData = new CT_DH_data();
        public UC_Donhang()
        {
            InitializeComponent();
            LoadData();
            dgvDonHang.CellClick += dgvDonHang_CellClick;
        }

        private void LoadData()
        {
            DataTable dt = dhDAL.LoadAll();

            if (dt == null)
            {
                MessageBox.Show("LoadAll() trả về NULL! Kiểm tra DAL.");
                return;
            }

            dgvDonHang.DataSource = dt;

            tbmdh.Clear();
            tbmkh.Clear();
            tbmnv.Clear();

            selectedMaDH = -1;
        }
        private void dgvDonHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dgvDonHang.Rows[e.RowIndex];

            if (r.Cells[0].Value == null) return;

            selectedMaDH = Convert.ToInt32(r.Cells[0].Value);
            tbmdh.Text = r.Cells[0].Value.ToString();
            tbmkh.Text = r.Cells[1].Value.ToString();
            tbmnv.Text = r.Cells[2].Value.ToString();

        }
        private void UC_Donhang_Load(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvDonHang.DataSource = dhDAL.Search(
            tbmdh.Text.Trim(),
            tbmkh.Text.Trim(),
            tbmnv.Text.Trim()
        );
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void panelList_Paint(object sender, PaintEventArgs e)
        {

        }
        private void ctnChiTietDonHang_Click(object sender, EventArgs e)
        {
            int maDH = LayMaDonDangChon();
            if (maDH == -1)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng để xem chi tiết!");
                return;
            }

            LoadUC_CTDH(maDH);
        }
        private void LoadUC_CTDH(int maDH)
        {
            panelList.Controls.Clear();

            UC_CTDH uc = new UC_CTDH(maDH);
            uc.Dock = DockStyle.Fill;

            // sự kiện quay lại trang chủ
            uc.OnBack += () =>
            {
                panelList.Controls.Clear();

                // Tạo lại UC_Donhang
                UC_Donhang ucDon = new UC_Donhang();
                ucDon.Dock = DockStyle.Fill;

                panelList.Controls.Add(ucDon);
            };
        }
        private int LayMaDonDangChon()
        {
            if (dgvDonHang.SelectedRows.Count == 0)
                return -1;

            return Convert.ToInt32(dgvDonHang.SelectedRows[0].Cells[0].Value);
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (selectedMaDH <= 0)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng để xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa đơn hàng này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                bool ok = dhDAL.Delete(selectedMaDH);

                if (ok)
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Không thể xóa! Có thể đơn hàng có chi tiết hoặc lỗi DAL.");
                }
            }
        }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {
            string maDH = tbmdh.Text.Trim();
            string maKH = tbmkh.Text.Trim();
            string maNV = tbmnv.Text.Trim();

            DataTable dt = dhDAL.Search(maDH, maKH, maNV);

            if (dt == null)
            {
                MessageBox.Show("Lỗi DAL.Search trả về NULL!");
                return;
            }

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy đơn hàng phù hợp!");
            }

            dgvDonHang.DataSource = dt;
        }

        private void btnLamMoi_Click_1(object sender, EventArgs e)
        {
            tbmdh.Clear();
            tbmkh.Clear();
            tbmnv.Clear();

            selectedMaDH = -1;

            LoadData();
        }
    }
}
