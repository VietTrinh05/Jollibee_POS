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
    public partial class UC_KMai : UserControl
    {
        KMai_data kmDAL = new KMai_data();
        private string selectedMaKM = null;
        public UC_KMai()
        {
            InitializeComponent();
            LoadData();
            dgvkm.CellClick += dgvkm_CellClick;

        }

        private void LoadData()
        {
            try
            {
                DataTable dt = kmDAL.LoadAll();
                dgvkm.DataSource = dt;
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void ClearInput()
        {
            selectedMaKM = null;
            tbmkm.Clear();
            tbtkm.Clear();
            tblkm.Clear();
            tbgt.Clear();
            tbmmf.Clear();
            tbdd.Clear();
            dtpnbd.Value = DateTime.Now;
            dtpnkt.Value = DateTime.Now;
            cbtt.Checked = false;
        }

        private void dgvkm_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvkm.Rows[e.RowIndex];
            if (row.Cells[0].Value == null) return;

            // Các giá trị string
            object maKMValue = row.Cells[0].Value;
            selectedMaKM = (maKMValue == DBNull.Value || maKMValue == null) ? "" : maKMValue.ToString();

            tbmkm.Text = selectedMaKM;
            tbtkm.Text = row.Cells[1].Value.ToString();
            tblkm.Text = row.Cells[2].Value.ToString();
            tbgt.Text = row.Cells[3].Value.ToString();  
            tbmmf.Text = row.Cells[4].Value.ToString();
            tbdd.Text = row.Cells[5].Value.ToString();

            // Các giá trị DateTime
            if (row.Cells[6].Value != DBNull.Value)
                dtpnbd.Value = Convert.ToDateTime(row.Cells[6].Value);
            if (row.Cells[7].Value != DBNull.Value)
                dtpnkt.Value = Convert.ToDateTime(row.Cells[7].Value);

            // Trạng thái bool
            if (row.Cells[8].Value != DBNull.Value)
                cbtt.Checked = Convert.ToBoolean(row.Cells[8].Value);
            else
                cbtt.Checked = false;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {
            string keyword = tbtkm.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadData();
                return;
            }

            dgvkm.DataSource = kmDAL.Search(keyword);
        }
        private string GenerateNewMaKM()
        {
            DataTable dt = kmDAL.LoadAll();

            if (dt == null || dt.Rows.Count == 0)
            {
                return "KM001"; // Mã đầu tiên
            }

            string queryMax = "SELECT TOP 1 MaKM FROM KhuyenMai ORDER BY MaKM DESC";
            DataTable dtMax = KetNoiCSDL.GetData(queryMax);

            if (dtMax != null && dtMax.Rows.Count > 0)
            {
                string maxMaKM = dtMax.Rows[0]["MaKM"].ToString(); // Ví dụ: KM15
                if (maxMaKM.StartsWith("KM") && maxMaKM.Length > 2)
                {
                    // Lấy phần số và tăng lên 1
                    if (int.TryParse(maxMaKM.Substring(2), out int currentId))
                    {
                        int newId = currentId + 1;
                        // Format lại thành KM00N
                        return "KM" + newId.ToString("D3");
                    }
                }
            }

            // Fallback nếu không tìm được mã nào
            return "KM001";
        }
        private void btnThem_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbtkm.Text))
            {
                MessageBox.Show("Tên KM không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string loaiKM = tblkm.Text.Trim().ToUpper();
            decimal giaTri = 0;
            int diemDoi = 0;
            string maMonFree = null;


            // --- Trường hợp 1: KHUYẾN MÃI GIÁ TRỊ (%) hoặc (VND) ---
            if (loaiKM == "%" || loaiKM == "VND")
            {
                if (!decimal.TryParse(tbgt.Text, out giaTri) || giaTri <= 0)
                {
                    MessageBox.Show($"Giá trị {loaiKM} phải là số dương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (loaiKM == "%" && giaTri > 100)
                {
                    MessageBox.Show("Phần trăm giảm giá không được vượt quá 100%!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // --- Trường hợp 2: ĐỔI ĐIỂM HOẶC FREE_ITEM ---
            if (loaiKM == "FREE_ITEM")
            {
                // Kiểm tra Mã Món Free
                if (string.IsNullOrWhiteSpace(tbmmf.Text))
                {
                    MessageBox.Show("Cần chọn Mã Món Free cho loại khuyến mãi này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                maMonFree = tbmmf.Text; // Lấy mã món

                // Kiểm tra Điểm Đổi (nếu đây là chương trình đổi điểm)
                if (int.TryParse(tbdd.Text, out int tempDiemDoi) && tempDiemDoi > 0)
                {
                    diemDoi = tempDiemDoi;
                }
                else if (diemDoi == 0)
                {
                    MessageBox.Show("Chương trình Free Item cần có Điểm Đổi hợp lệ (VD: 20 điểm)", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // 3. Kiểm tra Ngày hợp lệ
            if (dtpnbd.Value.Date > dtpnkt.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không thể sau Ngày kết thúc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newMaKM = GenerateNewMaKM(); // Tạo mã mới

            // 4. Gọi hàm Add từ DAL (TRUYỀN MÃ KM VÀO ĐẦU HÀM)
            bool success = kmDAL.Add(
                newMaKM, // <-- Tham số MaKM mới
                tbtkm.Text,
                loaiKM,
                giaTri,
                maMonFree,
                diemDoi,
                dtpnbd.Value,
                dtpnkt.Value,
                cbtt.Checked
            );

            // 5. Thông báo kết quả
            if (success)
            {
                MessageBox.Show($"Thêm khuyến mãi {newMaKM} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInput();
            }
            else
            {
                MessageBox.Show("Thêm thất bại! (Kiểm tra xem Mã món miễn phí có tồn tại không).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            string selectedMaKM = tbmkm.Text.Trim(); // Lấy MaKM từ TextBox (hoặc biến lưu trữ)

            // 1. Kiểm tra khuyến mãi đã được chọn
            if (string.IsNullOrEmpty(selectedMaKM))
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Xác nhận xóa
            DialogResult confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa khuyến mãi có Mã: {selectedMaKM} không?",
                                                 "Xác nhận Xóa",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // 3. Thực hiện xóa
                    if (kmDAL.Delete(selectedMaKM))
                    {
                        MessageBox.Show("Xóa khuyến mãi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData(); // Tải lại DGV
                        ClearInput(); // Xóa dữ liệu trên các ô nhập
                    }
                    else
                    {
                        // Trường hợp xóa không thành công (Execute trả về 0)
                        MessageBox.Show("Xóa thất bại! Vui lòng kiểm tra kết nối hoặc xem lại mã khuyến mãi.", "Lỗi Xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (SqlException ex) when (ex.Number == 547) // 547 là mã lỗi Khóa Ngoại (Foreign Key Constraint)
                {
                    // Xử lý lỗi khóa ngoại (Khuyến mãi đang được sử dụng trong hóa đơn)
                    MessageBox.Show("Xóa thất bại! Khuyến mãi này đã được sử dụng trong các giao dịch khác (lỗi khóa ngoại).",
                                    "Lỗi Khóa Ngoại",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    // Xử lý các lỗi khác
                    MessageBox.Show($"Xóa thất bại do lỗi hệ thống: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            
                if (string.IsNullOrEmpty(selectedMaKM))
                {
                    MessageBox.Show("Vui lòng chọn khuyến mãi để sửa!");
                    return;
                }

                if (!decimal.TryParse(tbgt.Text, out decimal giaTri))
                {
                    MessageBox.Show("Giá trị phải là số!");
                    return;
                }

                if (!int.TryParse(tbdd.Text, out int diemDoi))
                {
                    diemDoi = 0;
                }

                bool success = kmDAL.Update(
                    selectedMaKM,
                    tbtkm.Text,
                    tblkm.Text,
                    giaTri,
                    string.IsNullOrWhiteSpace(tbmmf.Text) ? null : tbmmf.Text,
                    diemDoi,
                    dtpnbd.Value,
                    dtpnkt.Value,
                    cbtt.Checked
                );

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

        private void UC_KMai_Load(object sender, EventArgs e)
        {

        }

        private void btnLamMoi_Click_1(object sender, EventArgs e)
        {
            ClearInput();
            LoadData();
        }
    }
    
}
