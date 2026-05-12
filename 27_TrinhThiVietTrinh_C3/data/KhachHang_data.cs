using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _27_TrinhThiVietTrinh_C3;

namespace _27_TrinhThiVietTrinh_C3
{
    public class KhachHang_data
    {
        public DataTable LoadAll()
        {
            string query = "SELECT MaKH, TenKH, SoDT, DiaChi, DiemTichLuy, NgayDangKy FROM KhachHang";
            return KetNoiCSDL.GetData(query);
        }

        // Tìm kiếm Khách hàng theo từ khóa (Tên KH hoặc Số ĐT)
        public DataTable Search(string sdt)
        {
            string query = @"
        SELECT MaKH, TenKH, SoDT, DiemTichLuy
        FROM KhachHang
        WHERE SoDT = @sdt";  // ← SỬA: SDT → SoDT

            SqlParameter[] parameters =
            {
        new SqlParameter("@sdt", sdt)
    };

            return KetNoiCSDL.GetData(query, parameters);
        }
        public int Add(string tenKH, string sdt)
        {
            try
            {
                string query = @"
            INSERT INTO KhachHang (TenKH, SoDT, DiemTichLuy)
            VALUES (@TenKH, @SoDT, 0);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@TenKH", tenKH),
            new SqlParameter("@SoDT", sdt)
                };

                using (SqlConnection conn = KetNoiCSDL.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddRange(parameters);

                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }

        // Cập nhật thông tin Khách hàng (UPDATE)
        public bool Update(int maKH, string tenKH, string soDT, string diaChi)
        {
            string query = "UPDATE KhachHang SET TenKH = @TenKH, SoDT = @SoDT, DiaChi = @DiaChi WHERE MaKH = @MaKH";

            SqlParameter[] parameters = new SqlParameter[]
            {
        // SỬA LỖI: Truyền thẳng giá trị
        new SqlParameter("@MaKH", maKH),
        new SqlParameter("@TenKH", tenKH),
        new SqlParameter("@SoDT", soDT), // Bỏ kích thước (15) nếu dùng cách này
        new SqlParameter("@DiaChi", diaChi)
            };

            return KetNoiCSDL.Execute(query, parameters) > 0;
        }

        // Xóa Khách hàng (DELETE)
        public bool Delete(int maKH)
        {
            string query = "DELETE FROM KhachHang WHERE MaKH = @MaKH";
            SqlParameter param = new SqlParameter("@MaKH", maKH);

            // Cần xử lý lỗi khóa ngoại ở tầng GUI/BLL (Exception Handling)
            return KetNoiCSDL.Execute(query, param) > 0;
        }
        public bool CongDiemTichLuy(string maKH, int diemCong)
        {
            try
            {
                string query = @"
                    UPDATE KhachHang
                    SET DiemTichLuy = DiemTichLuy + @diem
                    WHERE MaKH = @ma";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@diem", diemCong),
                    new SqlParameter("@ma", maKH)
                };

                return KetNoiCSDL.Execute(query, parameters) > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool TruDiemTichLuy(string maKH, int diemTru)
        {
            try
            {
                // Kiểm tra xem khách có đủ điểm không
                string checkQuery = @"
                    SELECT DiemTichLuy 
                    FROM KhachHang 
                    WHERE MaKH = @ma";

                DataTable dt = KetNoiCSDL.GetData(checkQuery,
                    new SqlParameter("@ma", maKH));

                if (dt.Rows.Count == 0)
                    return false;

                int diemHienTai = Convert.ToInt32(dt.Rows[0]["DiemTichLuy"]);

                if (diemHienTai < diemTru)
                    return false; // Không đủ điểm

                // Trừ điểm
                string query = @"
                    UPDATE KhachHang
                    SET DiemTichLuy = DiemTichLuy - @diem
                    WHERE MaKH = @ma";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@diem", diemTru),
                    new SqlParameter("@ma", maKH)
                };

                return KetNoiCSDL.Execute(query, parameters) > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
