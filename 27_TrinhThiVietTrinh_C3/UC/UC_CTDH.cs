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
    public partial class UC_CTDH : UserControl
    {
        private int maDH;
        private CT_DH_data chiTietData = new CT_DH_data();

        public event Action OnBack;
        public UC_CTDH(int maDH)
        {
            InitializeComponent();
            this.maDH = maDH;
            LoadChiTiet();
 
        }
        private void LoadChiTiet()
        {
            dgvDonHang.DataSource = chiTietData.LoadChiTiet(maDH);
        }

        private void UC_CTDH_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OnBack?.Invoke();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            tbmdh.Text = "";
            LoadChiTiet();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDonHang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Hãy chọn 1 dòng để xóa!");
                return;
            }

            int maCT = Convert.ToInt32(dgvDonHang.SelectedRows[0].Cells["MaCT"].Value);

            if (MessageBox.Show("Bạn có chắc muốn xóa chi tiết này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (chiTietData.Delete(maCT))
                {
                    MessageBox.Show("Đã xóa!");
                    LoadChiTiet();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbmdh.Text))
            {
                MessageBox.Show("Nhập Mã đơn để tìm kiếm!");
                return;
            }

            if (!int.TryParse(tbmdh.Text, out int maDonTK))
            {
                MessageBox.Show("Mã đơn phải là số!");
                return;
            }

            dgvDonHang.DataSource = chiTietData.LoadChiTiet(maDonTK);
        }
    }
}
