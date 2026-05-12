using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static _27_TrinhThiVietTrinh_C3.KetNoiCSDL;

namespace _27_TrinhThiVietTrinh_C3
{
    public partial class BanHang : Form
    {
        KhachHang_data khDAL = new KhachHang_data();
        KMai_data kMai_Data = new KMai_data();
        Mon_data mon_Data = new Mon_data();
        private object selectedMaKM;
        private int tienGiamKM;
        private Form TrangChu;
        private DataTable dtToanBoMenu;
        private string CurrentMaKM = null;
        private string CurrentLoaiKM = null;
        private decimal CurrentGiaTri = 0;
        private string CurrentTenKM = null;
        private string currentPaymentMethod = null;
        private string currentMaKH = null; // Lưu mã khách hàng đang chọn
        private string currentMenuMode = "MON"; // "MON", "DOUONG", "COMBO", "KHUYENMAI"
        private Button lastSelectedMenuButton = null;
        public BanHang(Form trangChu)
        {
            InitializeComponent();
            InitializeData();
            TrangChu = trangChu;
        }
        private void InitializeData()
        {

        }
        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            currentPaymentMethod = "TIENMAT";
            HighlightPaymentButton(sender as Button);
        }

        private void btnMon_Click(object sender, EventArgs e)
        {

        }

        private void PanelMenu_Paint(object sender, PaintEventArgs e)
        {

        }
        private void ItemPanel_Click(object sender, EventArgs e)
        {

        }






        private void LoadDraftOrders()
        {


        }
        private void DraftOrderPanel_Click(object sender, EventArgs e)
        {

        }


        // Payment Method Click
        private void btnPaymentMethod_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

        }

        // Number Pad Click
        private void btnNumber_Click(object sender, EventArgs e)
        {

        }
        private void panelDanhSach_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();          // đóng form hiện tại
            TrangChu.Show();
        }

        private void pnlPaymentMethod_Paint(object sender, PaintEventArgs e)
        {

        }
        private void SetPlaceholder(TextBox txt, string placeholder)
        {
            txt.Text = placeholder;
            txt.ForeColor = Color.Gray;

            txt.Enter += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };

            txt.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };
        }
        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {

        }
        private void BanHang_Load(object sender, EventArgs e)
        {
            SetPlaceholder(txtSDT, "Nhập SDT khách hàng...");

            LoadDanhSachMon();
            LoadDraftOrders();
            if (btnHuyDon != null)
            {
                btnHuyDon.Click -= button28_Click_1; // Gỡ sự kiện cũ nếu có
                btnHuyDon.Click += button28_Click_1; // Gắn sự kiện mới
            }

            // Highlight nút Món chính khi mới load
            if (btnMon != null)
            {
                HighlightMenuButton(btnMon);
            }
        }
        private void LoadDanhSachMon()
        {
            DataTable dt = mon_Data.LoadAll();
            flowdsm.Controls.Clear();

            foreach (DataRow r in dt.Rows)
            {
                UC_MonLe uc = new UC_MonLe();
                uc.MaMon = r["MaMon"].ToString();
                uc.TenMon = r["TenMon"].ToString();
                uc.Gia = Convert.ToDecimal(r["DonGia"]);

                // GẮN EVENT
                uc.Click += MonItem_Click;

                flowdsm.Controls.Add(uc);
            }
        }

        void LoadMonDonHang()
        {
            flowdsm.Controls.Clear();
            DataTable dt = mon_Data.LoadAll();

            foreach (DataRow r in dt.Rows)
            {
                UC_MonLe uc = new UC_MonLe();

                uc.MaMon = r["MaMon"].ToString();
                uc.TenMon = r["TenMon"].ToString();
                uc.Gia = Convert.ToDecimal(r["GiaBan"]);

                // Quan trọng: Gắn sự kiện Click
                uc.Click += MonItem_Click;

                flowdsm.Controls.Add(uc);
            }
        }
        private void MonItem_Click(object sender, EventArgs e)
        {
            if (sender is UC_MonLe item)
            {
                AddItemToOrder(item.MaMon, item.TenMon, item.Gia);
            }
        }
        private void AddItemToOrder(string maMon, string tenMon, decimal donGia)
        {
            foreach (Control ctrl in flowDonHang.Controls)
            {
                if (ctrl is UC_DonHang_BH existing && existing.MaMon == maMon)
                {
                    // ← SỬA: Gọi method public
                    existing.TangSoLuong();
                    CapNhatTongTien();
                    return;
                }
            }

            // Thêm món mới
            UC_DonHang_BH uc = new UC_DonHang_BH(maMon, tenMon, donGia);
            uc.SoLuongChanged += Uc_SoLuongChanged;
            uc.XoaItem += Uc_XoaItem;
            uc.OnUpdateTongTien += () => CapNhatTongTien();

            flowDonHang.Controls.Add(uc);
            CapNhatTongTien();
        }
        private void Uc_SoLuongChanged(object sender, EventArgs e)
        {
            CapNhatTongTien();
        }

        private void Uc_XoaItem(object sender, EventArgs e)
        {
            if (sender is UC_DonHang_BH item)
            {
                flowDonHang.Controls.Remove(item);
                CapNhatTongTien();
            }
        }
        private void CapNhatTongTien()
        {
            decimal tong = 0;

            foreach (Control ctrl in flowDonHang.Controls)
            {
                if (ctrl is UC_DonHang_BH item)
                {
                    if (item.IsKhuyenMai)
                        tong += item.DonGia;
                    else
                        tong += item.ThanhTien;
                }
            }

            if (tong < 0) tong = 0;

            txtAmount.Text = tong.ToString("N0");
        }
        private void Uc_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }


        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelCustomer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblCustomerInfo_Click(object sender, EventArgs e)
        {

        }

        private void btnTimKhach_Click(object sender, EventArgs e)
        {
            string sdt = txtSDT.Text.Trim();

            // Reset placeholder
            if (sdt == "Nhập SDT khách hàng..." || string.IsNullOrWhiteSpace(sdt))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Thông báo");
                return;
            }

            try
            {
                // Tìm khách hàng trong database
                DataTable dt = khDAL.Search(sdt);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0]; // ← SỬA: Lấy dòng đầu tiên (index 0), không phải dòng thứ 4

                    // Lưu mã khách hàng
                    currentMaKH = row["MaKH"].ToString();

                    // Hiển thị thông tin khách hàng
                    string tenKH = row["TenKH"].ToString();
                    string sdtKH = row["SoDT"].ToString();
                    int diemTichLuy = Convert.ToInt32(row["DiemTichLuy"]);

                    // Cập nhật UI
                    if (lblTenKH != null)
                        lblTenKH.Text = $"Khách hàng: {tenKH}";

                    if (lblDiemKH != null)
                        lblDiemKH.Text = $"Điểm: {diemTichLuy}";

                    MessageBox.Show(
                        $"✓ Đã tìm thấy khách hàng\n\n" +
                        $"Tên: {tenKH}\n" +
                        $"SĐT: {sdtKH}\n" +
                        $"Điểm tích lũy: {diemTichLuy}",
                        "Thông tin khách hàng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    // Không tìm thấy -> Hỏi có muốn tạo mới không
                    DialogResult result = MessageBox.Show(
                       $"Không tìm thấy khách hàng với SĐT: {sdt}",
                "Không tìm thấy",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                    );

                        // Không tạo mới -> để null (khách vãng lai)
                        currentMaKH = null;
                        if (lblTenKH != null)
                            lblTenKH.Text = "Khách hàng: Khách vãng lai";
                        if (lblDiemKH != null)
                            lblDiemKH.Text = "Điểm: 0";
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm khách hàng: {ex.Message}", "Lỗi");
                currentMaKH = null;
            }
        }
        private void ThemKhachHangMoi(string sdt)
        {
            string tenKH = Microsoft.VisualBasic.Interaction.InputBox(
         "Nhập tên khách hàng:",
         "Thêm khách hàng mới",
         ""
     );

            if (string.IsNullOrWhiteSpace(tenKH))
            {
                MessageBox.Show("Tên khách hàng không được để trống!", "Cảnh báo");
                currentMaKH = null;
                return;
            }

            try
            {
                // Thêm vào database
                int maKH = khDAL.Add(tenKH, sdt);

                if (maKH > 0)
                {
                    currentMaKH = maKH.ToString();

                    MessageBox.Show(
                        $"✓ Đã thêm khách hàng mới thành công!\n\n" +
                        $"Mã KH: {maKH}\n" +
                        $"Tên: {tenKH}\n" +
                        $"SĐT: {sdt}\n" +
                        $"Điểm: 0",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    if (lblTenKH != null)
                        lblTenKH.Text = $"Khách hàng: {tenKH}";

                    if (lblDiemKH != null)
                        lblDiemKH.Text = "Điểm: 0";
                }
                else
                {
                    MessageBox.Show("Thêm khách hàng thất bại!", "Lỗi");
                    currentMaKH = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
                currentMaKH = null;
            }
        }

        private void lblSDT_Click(object sender, EventArgs e)
        {

        }

        private void txtSDT_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblThuongHieu_Click(object sender, EventArgs e)
        {

        }

        private void btnQuet_Click(object sender, EventArgs e)
        {
            currentPaymentMethod = "QUETTHE";
            HighlightPaymentButton(sender as Button);
        }

        private void pnlKeypad_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button28_Click(object sender, EventArgs e)
        {

        }

        private void button29_Click(object sender, EventArgs e)
        {

        }

        private void btnXoaHet_Click(object sender, EventArgs e)
        {

        }

        private void btn_Click(object sender, EventArgs e)
        {

        }


        private void btnNum000_Click(object sender, EventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

        }

        private void btnNum0_Click(object sender, EventArgs e)
        {

        }

        private void btnNum7_Click(object sender, EventArgs e)
        {

        }

        private void btnNum8_Click(object sender, EventArgs e)
        {

        }

        private void btnNum9_Click(object sender, EventArgs e)
        {

        }

        private void btnNum6_Click(object sender, EventArgs e)
        {

        }

        private void btnNum4_Click(object sender, EventArgs e)
        {

        }

        private void btnNum3_Click(object sender, EventArgs e)
        {

        }

        private void btnNum2_Click(object sender, EventArgs e)
        {

        }

        private void btnNum1_Click(object sender, EventArgs e)
        {

        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnChuyenKhoan_Click(object sender, EventArgs e)
        {
            currentPaymentMethod = "NGANHANG";
            HighlightPaymentButton(sender as Button);

        }

        private void btnMomo_Click(object sender, EventArgs e)
        {
            currentPaymentMethod = "MOMO";
            HighlightPaymentButton(sender as Button);
        }
        private Button lastSelectedPaymentButton = null;
        private void HighlightPaymentButton(Button btn)
        {
            // Reset nút cũ
            if (lastSelectedPaymentButton != null)
            {
                lastSelectedPaymentButton.BackColor = SystemColors.Control;
            }

            // Highlight nút mới
            btn.BackColor = Color.LightGreen;
            lastSelectedPaymentButton = btn;
        }
        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblMenu_Click(object sender, EventArgs e)
        {

        }

        private void btnMon_Click_1(object sender, EventArgs e)
        {
            currentMenuMode = "MON";
            LoadDanhSachMon();
            HighlightMenuButton(sender as Button);
        }
        private void HighlightMenuButton(Button btn)
        {
            // Reset nút cũ
            if (lastSelectedMenuButton != null)
            {
                lastSelectedMenuButton.BackColor = SystemColors.Control;
                lastSelectedMenuButton.ForeColor = Color.Black;
            }

            // Highlight nút mới
            if (btn != null)
            {
                btn.BackColor = Color.FromArgb(230, 126, 34); // Màu cam Jollibee
                btn.ForeColor = Color.White;
                lastSelectedMenuButton = btn;
            }
        }

        private void btnKhuyenMai_Click(object sender, EventArgs e)
        {
            currentMenuMode = "KHUYENMAI";
            flowdsm.Controls.Clear();

            DataTable dt = kMai_Data.LoadAll(); // nhớ viết hàm này
            foreach (DataRow r in dt.Rows)
            {
                UC_KM_BH km = new UC_KM_BH();
                km.MaKM = r["MaKM"].ToString();
                km.TenKM = r["TenKM"].ToString();
                km.GiaTri = Convert.ToDecimal(r["GiaTri"]);

                km.Click += KhuyenMai_Click;
                km.KhuyenMaiSelected += UcKhuyenMai_KhuyenMaiSelected;
                flowdsm.Controls.Add(km);
            }
        }
        private void KhuyenMai_Click(object sender, EventArgs e)
        {

            if (sender is UC_KM_BH km)
            {
                // Lưu thông tin KM đang chọn
                CurrentMaKM = km.MaKM;
                CurrentTenKM = km.TenKM;
                CurrentGiaTri = km.GiaTri;

                CapNhatTongTien();

                MessageBox.Show($"Đã áp dụng khuyến mãi: {km.TenKM}");
            }
        }

        private void UcKhuyenMai_KhuyenMaiSelected(object sender, UC_KM_BH.KhuyenMaiEventArgs e)
        {
            if (e.MaKM == null)
            {
                // Hủy KM → Xóa dòng KM trong đơn
                foreach (Control c in flowDonHang.Controls)
                {
                    if (c is UC_DonHang_BH dh && dh.IsKhuyenMai)
                    {
                        flowDonHang.Controls.Remove(dh);
                        break;
                    }
                }
                CapNhatTongTien();
                return;
            }

            // Xóa KM cũ nếu có
            foreach (Control c in flowDonHang.Controls)
            {
                if (c is UC_DonHang_BH dh && dh.IsKhuyenMai)
                {
                    flowDonHang.Controls.Remove(dh);
                    break;
                }
            }

            // Thêm dòng KM mới
            UC_DonHang_BH kmUC = new UC_DonHang_BH(
                e.MaKM,
                e.TenKM,
                e.GiaTri,
                true // đây là dòng khuyến mãi
            );

            flowDonHang.Controls.Add(kmUC);
            CapNhatTongTien();
        }


        private void pnlMenu_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void lblDanhSachMon_Click(object sender, EventArgs e)
        {

        }

        private void panelDanhSach_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void lvDanhSachMonDaChon_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void flowdsm_Paint(object sender, PaintEventArgs e)
        {

        }


        private string GetPaymentMethodText(string method)
        {
            switch (method)
            {
                case "TIENMAT":
                    return "Tiền mặt";
                case "QUETTHE":
                    return "Quẹt thẻ";
                case "NGANHANG":
                    return "Chuyển khoản";
                case "MOMO":
                    return "Momo";
                default:
                    return method;
            }
        }
        private void ResetBanHang()
        {
            flowDonHang.Controls.Clear();

            // Reset tổng tiền
            txtAmount.Text = "0";

            // Reset phương thức thanh toán
            currentPaymentMethod = null;

            // Reset highlight nút thanh toán
            if (lastSelectedPaymentButton != null)
            {
                lastSelectedPaymentButton.BackColor = SystemColors.Control;
                lastSelectedPaymentButton = null;
            }

            // Reset khuyến mãi
            CurrentMaKM = null;
            CurrentTenKM = null;
            CurrentGiaTri = 0;

            // Reset thông tin khách hàng
            currentMaKH = null;
            if (lblTenKH != null)
                lblTenKH.Text = "Khách hàng: Khách vãng lai";
            if (lblDiemKH != null)
                lblDiemKH.Text = "Điểm: 0";

            // Reset textbox SDT
            txtSDT.Text = "Nhập SDT khách hàng...";
            txtSDT.ForeColor = Color.Gray;

            // Load lại danh sách món
            LoadDanhSachMon();

            // Focus vào textbox SDT
            txtSDT.Focus();
        }

        private int LuuDonHang(string phuongThuc, decimal tongTien, string maKH = null, string maKM = null)
        {
            try
            {
                using (SqlConnection conn = KetNoiCSDL.GetConnection())
                {
                    conn.Open();

                    // Query khớp với cấu trúc bảng: MaKH, MaNV, NgayLap, TongTien, DiemCong, MaKM, GhiChu
                    string query = @"
                INSERT INTO DonHang (MaKH, MaNV, NgayLap, TongTien, DiemCong, MaKM, GhiChu)
                VALUES (@MaKH, @MaNV, @NgayLap, @TongTien, @DiemCong, @MaKM, @GhiChu);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Thêm các tham số
                    cmd.Parameters.AddWithValue("@MaKH", string.IsNullOrEmpty(maKH) ? (object)DBNull.Value : int.Parse(maKH));
                    cmd.Parameters.AddWithValue("@MaNV", 1); // TODO: Thay bằng MaNV thực tế từ đăng nhập
                    cmd.Parameters.AddWithValue("@NgayLap", DateTime.Now);
                    cmd.Parameters.AddWithValue("@TongTien", tongTien);

                    // Tính điểm cộng: 1 điểm cho mỗi 10,000 VNĐ
                    int diemCong = (int)(tongTien / 10000);
                    cmd.Parameters.AddWithValue("@DiemCong", diemCong);

                    cmd.Parameters.AddWithValue("@MaKM", string.IsNullOrEmpty(maKM) ? (object)DBNull.Value : maKM);

                    // GhiChu: Lưu phương thức thanh toán
                    string ghiChu = $"Thanh toán: {GetPaymentMethodText(phuongThuc)}";
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu);

                    object result = cmd.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi lưu đơn hàng: {ex.Message}\n\n" +
                    $"Chi tiết: {ex.StackTrace}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                throw;
            }
        }
        private void LuuCTDH(int maDonHang, List<OrderItem> items)
        {
            try
            {
                using (SqlConnection conn = KetNoiCSDL.GetConnection())
                {
                    conn.Open();

                    foreach (var item in items)
                    {
                        // Query khớp với cấu trúc bảng CT_DonHang: MaDH, MaMon, MaCombo, SoLuong, DonGia
                        string query = @"
                    INSERT INTO CT_DonHang (MaDH, MaMon, MaCombo, SoLuong, DonGia)
                    VALUES (@MaDH, @MaMon, @MaCombo, @SoLuong, @DonGia)
                ";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@MaDH", maDonHang);

                        // Kiểm tra xem là món ăn hay combo
                        if (!string.IsNullOrEmpty(item.MaMon))
                        {
                            cmd.Parameters.AddWithValue("@MaMon", item.MaMon);
                            cmd.Parameters.AddWithValue("@MaCombo", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@MaMon", DBNull.Value);
                            cmd.Parameters.AddWithValue("@MaCombo", DBNull.Value); // TODO: Cần thêm logic cho combo
                        }

                        cmd.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                        cmd.Parameters.AddWithValue("@DonGia", item.DonGia);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu chi tiết đơn hàng: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }
        public class OrderItem
        {
            public string MaMon { get; set; }
            public string TenMon { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
            public decimal ThanhTien { get; set; }
        }

        private void button27_Click_2(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentPaymentMethod))
            {
                MessageBox.Show("Vui lòng chọn phương thức thanh toán!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra có món trong đơn hàng không
            if (flowDonHang.Controls.Count == 0)
            {
                MessageBox.Show("Chưa có món nào trong đơn hàng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Tính tổng tiền và tạo danh sách items
            decimal tongTien = 0;
            List<OrderItem> items = new List<OrderItem>();

            foreach (Control ctrl in flowDonHang.Controls)
            {
                if (ctrl is UC_DonHang_BH item)
                {
                    // Nếu là dòng khuyến mãi, bỏ qua (không tính vào chi tiết)
                    if (item.IsKhuyenMai)
                    {
                        // Giảm giá đã được tính trong ThanhTien của các món
                        continue;
                    }

                    tongTien += item.ThanhTien;

                    items.Add(new OrderItem
                    {
                        MaMon = item.MaMon,
                        TenMon = item.TenMon,
                        SoLuong = item.SoLuong,
                        DonGia = item.DonGia,
                        ThanhTien = item.ThanhTien
                    });
                }
            }

            // 4. Lấy tên khách hàng để hiển thị
            string tenKHDisplay = "Khách vãng lai";
            if (!string.IsNullOrEmpty(currentMaKH))
            {
                if (lblTenKH != null && lblTenKH.Text.StartsWith("Khách hàng: "))
                {
                    tenKHDisplay = lblTenKH.Text.Replace("Khách hàng: ", "");
                }
            }

            // 5. Xác nhận thanh toán
            string phuongThucText = GetPaymentMethodText(currentPaymentMethod);
            DialogResult confirm = MessageBox.Show(
                $"Xác nhận thanh toán:\n\n" +
                $"Khách hàng: {tenKHDisplay}\n" +
                $"Phương thức: {phuongThucText}\n" +
                $"Tổng tiền: {tongTien:N0} VNĐ\n" +
                (CurrentMaKM != null ? $"Khuyến mãi: {CurrentTenKM}\n" : "") +
                $"\nBạn có chắc chắn muốn thanh toán?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                // 6. Lưu đơn hàng vào DB (truyền currentMaKH - có thể null nếu là khách vãng lai)
                int maDonHang = LuuDonHang(
                    currentPaymentMethod,
                    tongTien,
                    currentMaKH,  // ← Mã khách hàng từ tìm kiếm (null nếu là khách vãng lai)
                    CurrentMaKM   // ← Mã khuyến mãi (null nếu không có)
                );

                if (maDonHang <= 0)
                {
                    MessageBox.Show("Không thể tạo đơn hàng. Vui lòng thử lại!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 7. Lưu chi tiết đơn hàng
                LuuCTDH(maDonHang, items);

                // 8. Cập nhật điểm tích lũy cho khách hàng (nếu có)
                if (!string.IsNullOrEmpty(currentMaKH))
                {
                    int diemCong = (int)(tongTien / 10000); // 1 điểm / 10,000 VNĐ
                    CapNhatDiemKhachHang(currentMaKH, diemCong);
                }

                // 9. Thông báo THANH TOÁN THÀNH CÔNG
                MessageBox.Show(
                    $"✓ Thanh toán thành công!\n\n" +
                    $"Mã đơn hàng: #{maDonHang}\n" +
                    $"Khách hàng: {tenKHDisplay}\n" +
                    $"Phương thức: {phuongThucText}\n" +
                    $"Tổng tiền: {tongTien:N0} VNĐ\n" +
                    (!string.IsNullOrEmpty(currentMaKH) ? $"Điểm cộng: +{(int)(tongTien / 10000)} điểm\n" : "") +
                    $"Ngày: {DateTime.Now:dd/MM/yyyy HH:mm}",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // 10. Reset màn hình bán hàng (bao gồm cả reset currentMaKH)
                ResetBanHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi xử lý đơn hàng!\n\n" +
                    $"Chi tiết: {ex.Message}\n\n" +
                    $"Vui lòng kiểm tra:\n" +
                    $"1. Kết nối database\n" +
                    $"2. Cấu trúc bảng DonHang và DonHangChiTiet\n" +
                    $"3. Quyền truy cập database",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }
        private void CapNhatDiemKhachHang(string maKH, int diemCong)
        {
            try
            {
                using (SqlConnection conn = KetNoiCSDL.GetConnection())
                {
                    conn.Open();

                    string query = @"
                UPDATE KhachHang 
                SET DiemTichLuy = DiemTichLuy + @DiemCong
                WHERE MaKH = @MaKH
            ";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaKH", int.Parse(maKH));
                    cmd.Parameters.AddWithValue("@DiemCong", diemCong);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Không throw lỗi để không làm gián đoạn quá trình thanh toán
                MessageBox.Show($"Cảnh báo: Không thể cập nhật điểm tích lũy. {ex.Message}",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button28_Click_1(object sender, EventArgs e)
        {
            if (flowDonHang.Controls.Count == 0)
            {
                MessageBox.Show("Không có món nào để hủy!", "Thông báo");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn hủy toàn bộ đơn hàng?",
                "Xác nhận hủy đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                flowDonHang.Controls.Clear();
                txtAmount.Text = "0";
                CurrentMaKM = null;
                CurrentTenKM = null;
                CurrentGiaTri = 0;
                MessageBox.Show("Đã hủy đơn hàng!", "Thông báo");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
