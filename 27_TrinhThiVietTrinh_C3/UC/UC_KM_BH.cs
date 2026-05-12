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

    public partial class UC_KM_BH : UserControl
    {
        KMai_data kmDAL = new KMai_data();
        public event EventHandler<KhuyenMaiEventArgs> KhuyenMaiSelected;
        private string CurrentMaKM = null;
        private string CurrentLoaiKM = null;
        private decimal CurrentGiaTri = 0;
        private string CurrentTenKM = null;

        public class KhuyenMaiEventArgs : EventArgs
        {
            public string MaKM { get; set; }
            public decimal GiaTri { get; set; }
            public string TenKM { get; set; }
        }
        public UC_KM_BH()
        {
            InitializeComponent();
            this.Cursor = Cursors.Hand;
            this.BorderStyle = BorderStyle.FixedSingle;

            // Bắt sự kiện click cho tất cả control con
            foreach (Control c in this.Controls)
            {
                c.Click += UC_Click;
            }
            this.Click += UC_Click;

        }
        public string MaKM
        { 
            get => lblMaKM.Text;
            set => lblMaKM.Text = value;
        }

        public string TenKM
        {
            get => lblTenKM.Text;
            set => lblTenKM.Text = value;
        }
        public decimal GiaTri
        {
            get => decimal.TryParse(lblGiaTri.Text, out var k) ? k : 0;
            set => lblGiaTri.Text = value.ToString("N0");
        }
        private void UC_KM_BH_Load(object sender, EventArgs e)
        {
            lblTenKM.Text = TenKM;
            lblGiaTri.Text = GiaTri.ToString();
        }

        private void btnBoApDung_Click(object sender, EventArgs e)
        {
            KhuyenMaiSelected?.Invoke(this, new KhuyenMaiEventArgs { MaKM = null });
            MessageBox.Show("Đã hủy áp dụng khuyến mãi.", "Thông báo");
        }
        private void UC_Click(object sender, EventArgs e)
        {
            KhuyenMaiSelected?.Invoke(this, new KhuyenMaiEventArgs
            {
                MaKM = this.MaKM,
                TenKM = this.TenKM,
                GiaTri = this.GiaTri
            }); // cho phép form cha bắt sự kiện click
        }


    }
}

