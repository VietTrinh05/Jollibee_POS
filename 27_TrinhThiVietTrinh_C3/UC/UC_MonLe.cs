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
    public partial class UC_MonLe : UserControl
    {
        public UC_MonLe()
        {
            InitializeComponent();
            this.Cursor = Cursors.Hand;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Click += UC_MonLe_Click;
            lblTen.Click += UC_MonLe_Click;
            lblGia.Click += UC_MonLe_Click;
        }
        public string MaMon { get; set; }
        public string TenMon
        {
            get => lblTen.Text;
            set => lblTen.Text = value;
        }
        public decimal Gia
        {
            get
            {
                var text = lblGia.Text.Replace("đ", "")
                                .Replace(",", "")  // Xóa dấu phẩy (nếu dùng làm dấu phân cách hàng nghìn)
                                .Replace(".", "")  // Xóa dấu chấm (nếu dùng làm dấu phân cách hàng nghìn)
                                .Trim();

                // 2. Thử chuyển đổi: Sử dụng CultureInfo.InvariantCulture
                // để chuyển đổi số học một cách an toàn (tránh phụ thuộc vào cài đặt máy tính).
                if (decimal.TryParse(text,
                                     System.Globalization.NumberStyles.Any,
                                     System.Globalization.CultureInfo.InvariantCulture,
                                     out var result))
                {
                    return result;
                }
                return 0;
            }
            set
            {
                lblGia.Text = value.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + " đ";
            }
        }

        private void UC_MonLe_Click(object sender, EventArgs e)
        {
            this.Click -= UC_MonLe_Click;
            this.Click += UC_MonLe_Click;
        }
        private void UC_MonLe_Load(object sender, EventArgs e)
        {
            lblTen.Text = TenMon;
            lblGia.Text = Gia.ToString("N0") + " đ";
        }
    }
}
