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
using static _27_TrinhThiVietTrinh_C3.NVien_data;

namespace _27_TrinhThiVietTrinh_C3
{
    public partial class UC_NVien : UserControl
    {
        NhanVien_data nvDAL = new NhanVien_data();
        private int selectedMaNV = -1;

        // Giả định: UserPermission được lưu ở đây sau khi đăng nhập
        private string UserPermission = "Admin";

        public UC_NVien()
        {
            InitializeComponent();
            SetupControls();
            LoadData();
        }

        public UC_NVien(string permission)
        {
            InitializeComponent();
            this.UserPermission = permission;
            SetupControls();
            LoadData();
        }


        private void SetupControls()
        {
            tbmnv.ReadOnly = true;
            dgvNVien.AutoGenerateColumns = true;

            // Đăng ký sự kiện CellClick
            dgvNVien.CellClick += dgvNVien_CellClick;

            if (UserPermission != "Admin")
            {
                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                MessageBox.Show("Bạn chỉ có quyền xem thông tin nhân viên.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadData()
        {
            try
            {
                dgvNVien.DataSource = nvDAL.LoadAll();

                if (dgvNVien.Columns.Count > 0)
                {
                    // Định dạng cột (kiểm tra lại tên cột chính xác)
                    dgvNVien.Columns[0].HeaderText = "Mã NV";
                    dgvNVien.Columns[1].HeaderText = "Họ Tên";
                    dgvNVien.Columns[2].HeaderText = "Chức Vụ";
                    dgvNVien.Columns[3].HeaderText = "Ngày Vào Làm";
                    dgvNVien.Columns[4].HeaderText = "Số ĐT";
                    dgvNVien.Columns[5].HeaderText = "Trạng Thái";
                }
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ClearInputFields();
        }

        private void ClearInputFields(bool clearAll = true)
        {
            selectedMaNV = -1;
            tbmnv.Clear();
            if (clearAll)
            {
                tbtnv.Clear();
            }

            txtsdt.Clear();
            tbcv.Clear();
            dtpnvl.Value = DateTime.Now;
            cbtt.Checked = true;
        }

        private void dgvNVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvNVien.Rows.Count)
            {
                try
                {
                    DataGridViewRow row = dgvNVien.Rows[e.RowIndex];

                    // Kiểm tra xem hàng có dữ liệu không
                    if (row.Cells[0].Value != null)
                    {
                        selectedMaNV = Convert.ToInt32(row.Cells[0].Value);

                        // Hiển thị thông tin lên các TextBox
                        tbmnv.Text = row.Cells[0].Value?.ToString() ?? "";
                        tbtnv.Text = row.Cells[1].Value?.ToString() ?? "";
                        tbcv.Text = row.Cells[2].Value?.ToString() ?? "";

                        // Xử lý ngày tháng
                        if (row.Cells[3].Value != null && row.Cells[3].Value != DBNull.Value)
                        {
                            dtpnvl.Value = Convert.ToDateTime(row.Cells[3].Value);
                        }
                        else
                        {
                            dtpnvl.Value = DateTime.Now;
                        }

                        txtsdt.Text = row.Cells[4].Value?.ToString() ?? "";

                        // Xử lý checkbox trạng thái
                        if (row.Cells[5].Value != null && row.Cells[5].Value != DBNull.Value)
                        {
                            cbtt.Checked = Convert.ToBoolean(row.Cells[5].Value);
                        }
                        else
                        {
                            cbtt.Checked = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi hiển thị thông tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = tbtnv.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadData(); // Nếu ô tìm kiếm trống, tải lại toàn bộ dữ liệu
                return;
            }

            // Gọi hàm SearchByName từ DAL
            dgvNVien.DataSource = nvDAL.SearchByName(keyword);

            if (dgvNVien.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nhân viên nào với tên này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Sau khi tìm kiếm, xóa các ô khác để chuẩn bị cho thao tác tiếp theo
            ClearInputFields(false);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (UserPermission != "Admin") { MessageBox.Show("Chỉ Admin mới có quyền Thêm.", "Lỗi"); return; }
            // Kiểm tra validation (rỗng, định dạng...)
            if (string.IsNullOrWhiteSpace(tbtnv.Text) || string.IsNullOrWhiteSpace(txtsdt.Text))
            {
                MessageBox.Show("Họ tên và Số điện thoại không được để trống.", "Cảnh báo");
                return;
            }

            // Lấy giá trị từ các control
            string hoTen = tbtnv.Text;
            string chucVu = tbcv.Text;
            DateTime ngayVaoLam = dtpnvl.Value;
            string soDT = txtsdt.Text;
            bool trangThai = cbtt.Checked;

            // Hàm Add trả về số dòng ảnh hưởng (1 nếu thành công)
            if (nvDAL.Add(hoTen, chucVu, ngayVaoLam, soDT, trangThai) > 0)
            {
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo");
                LoadData();
            }
            else
            {
                MessageBox.Show("Thêm thất bại.", "Lỗi");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (UserPermission != "Admin") { MessageBox.Show("Chỉ Admin mới có quyền Sửa.", "Lỗi"); return; }
            if (selectedMaNV == -1) { MessageBox.Show("Vui lòng chọn nhân viên cần sửa.", "Cảnh báo"); return; }

            // Lấy giá trị sau khi sửa
            string hoTen = tbtnv.Text;
            string chucVu =tbcv.Text;
            DateTime ngayVaoLam = dtpnvl.Value;
            string soDT = txtsdt.Text;
            bool trangThai = cbtt.Checked;

            try
            {
                // Trigger TRG_BlockUpdate_NhanVien sẽ chạy khi lệnh này được gửi
                if (nvDAL.Update(selectedMaNV, hoTen, chucVu, ngayVaoLam, soDT, trangThai))
                {
                    MessageBox.Show("Cập nhật nhân viên thành công.", "Thông báo");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại.", "Lỗi");
                }
            }
            catch (SqlException ex)
            {
                // Bắt lỗi RAISERROR từ Trigger (nếu có lỗi phân quyền nghiêm ngặt)
                if (ex.Message.Contains("Chỉ Admin được quyền chỉnh sửa"))
                {
                    MessageBox.Show("Thao tác bị chặn: Bạn không phải Admin hệ thống.", "Lỗi Phân quyền");
                }
                else
                {
                    MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi");
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (UserPermission != "Admin") { MessageBox.Show("Chỉ Admin mới có quyền Xóa.", "Lỗi"); return; }
            if (selectedMaNV == -1) { MessageBox.Show("Vui lòng chọn nhân viên cần xóa.", "Cảnh báo"); return; }

            if (MessageBox.Show("Xác nhận xóa nhân viên này? (Thao tác này sẽ bị chặn nếu nhân viên có tài khoản/đơn hàng liên quan)", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    if (nvDAL.Delete(selectedMaNV))
                    {
                        MessageBox.Show("Xóa nhân viên thành công!", "Thông báo");
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại.", "Lỗi");
                    }
                }
                catch (SqlException ex)
                {
                    // Xử lý lỗi từ Trigger hoặc Khóa Ngoại
                    if (ex.Message.Contains("Chỉ Admin được quyền chỉnh sửa"))
                    {
                        MessageBox.Show("Thao tác bị chặn: Bạn không phải Admin hệ thống.", "Lỗi Phân quyền");
                    }
                    else if (ex.Number == 547)
                    {
                        MessageBox.Show("Xóa thất bại: Nhân viên này đang liên kết với Tài khoản hoặc Đơn hàng.", "Lỗi Khóa Ngoại");
                    }
                    else
                    {
                        MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi");
                    }
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            LoadData();
        }

        private void UC_NVien_Load(object sender, EventArgs e)
        {

        }

        private void dgvNVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
