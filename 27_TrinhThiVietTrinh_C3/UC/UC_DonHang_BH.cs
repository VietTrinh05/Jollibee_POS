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
    public partial class UC_DonHang_BH : UserControl
    {
        public string MaMon { get; set; }
        public string TenMon { get; set; }
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
        public event EventHandler SoLuongChanged;
        public event EventHandler XoaItem;

        public decimal ThanhTien => SoLuong * DonGia;
        public event Action OnUpdateTongTien;
        public bool IsKhuyenMai { get; set; } = false;
        public UC_DonHang_BH(string maKM, string tenKM, decimal giaTriKM, bool isKhuyenMai)
        {
            InitializeComponent();

            IsKhuyenMai = true;
            MaMon = maKM;
            TenMon = tenKM;
            DonGia = -giaTriKM; // giảm tiền → dùng số âm
            SoLuong = 1;

            // Hiển thị đặc biệt cho khuyến mãi
            lblTenMon.Text = "KM: " + TenMon;
            lblDonGia.Text = "-" + giaTriKM.ToString("N0") + " đ";
            lblSoLuong.Visible = false;     // KM không có số lượng
            btnMinus.Visible = false;
            btnPlus.Visible = false;

            lblThanhTien.Text = "-" + giaTriKM.ToString("N0") + " đ";

            BackColor = Color.LightYellow; // phân biệt KM
        }


        public UC_DonHang_BH(string maMon, string tenMon, decimal donGia)
        {
            InitializeComponent();
            MaMon = maMon;
            TenMon = tenMon;
            DonGia = donGia;
            SoLuong = 1;
            CapNhatHienThi();

        }
        public void CapNhatHienThi()
        {
            lblTenMon.Text = TenMon;
            lblDonGia.Text = DonGia.ToString("N0") + " đ";
            lblSoLuong.Text = SoLuong.ToString();
            lblThanhTien.Text = ThanhTien.ToString("N0") + " đ";
        }
        public void TangSoLuong()
        {
            SoLuong++;
            CapNhatHienThi();
            OnUpdateTongTien?.Invoke();
            SoLuongChanged?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateThanhTien()
        {
            lblThanhTien.Text = (DonGia * SoLuong).ToString("N0") + " đ";

            // báo form cha cập nhật tổng tiền
            OnUpdateTongTien?.Invoke();
        }
        private void UC_DonHang_BH_Load(object sender, EventArgs e)
        {

        }
        private void nudSoLuong_ValueChanged(object sender, EventArgs e)
        {
            lblThanhTien.Text = ThanhTien.ToString("N0") + " đ";
            SoLuongChanged?.Invoke(this, EventArgs.Empty);
        }
        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (SoLuong > 1)
            {
                // Giảm bình thường
                SoLuong--;
                CapNhatHienThi();
                OnUpdateTongTien?.Invoke();
                SoLuongChanged?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                // Hiện thông báo hỏi có xóa hay không
                DialogResult result = MessageBox.Show(
                    $"Món \"{TenMon}\" chỉ còn 1.\nBạn có muốn xóa khỏi đơn hàng?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // Gọi event để Form cha xóa UserControl
                    XoaItem?.Invoke(this, EventArgs.Empty);
                }
                // Nếu chọn No thì không làm gì
            }
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            SoLuong++;
            CapNhatHienThi();
            OnUpdateTongTien?.Invoke();
            SoLuongChanged?.Invoke(this, EventArgs.Empty);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            XoaItem?.Invoke(this, EventArgs.Empty);
        }
    }
}
