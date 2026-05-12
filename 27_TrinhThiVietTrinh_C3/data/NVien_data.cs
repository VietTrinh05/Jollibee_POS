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
    public class NVien_data
    {
        public class NhanVien_data
        {
            public DataTable LoadAll()
            {
                string query = "SELECT MaNV, HoTen, ChucVu, NgayVaoLam, SoDT, TrangThai FROM NhanVien ORDER BY MaNV ASC";
                return KetNoiCSDL.GetData(query);
            }

            public DataTable SearchByName(string keyword)
            {
                string query = @"
                SELECT MaNV, HoTen, ChucVu, NgayVaoLam, SoDT, TrangThai 
                FROM NhanVien 
                WHERE HoTen LIKE @Keyword 
                ORDER BY MaNV ASC";

                SqlParameter param = new SqlParameter("@Keyword", SqlDbType.NVarChar);
                param.Value = "%" + keyword + "%";

                return KetNoiCSDL.GetData(query, param);
            }

            public int Add(string hoTen, string chucVu, DateTime ngayVaoLam, string soDT, bool trangThai)
            {
                string query = @"
                INSERT INTO NhanVien (HoTen, ChucVu, NgayVaoLam, SoDT, TrangThai) 
                OUTPUT INSERTED.MaNV 
                VALUES (@HoTen, @ChucVu, @NgayVaoLam, @SoDT, @TrangThai)";

                SqlParameter[] parameters = new SqlParameter[]
                {
                new SqlParameter("@HoTen", hoTen),
                new SqlParameter("@ChucVu", chucVu),
                new SqlParameter("@NgayVaoLam", ngayVaoLam),
                new SqlParameter("@SoDT", soDT),
                new SqlParameter("@TrangThai", trangThai)
                };

                // Do cần lấy MaNV mới để tạo Tài khoản, ta dùng hàm ExecuteScalar hoặc viết hàm riêng
                // Giả định KetNoiCSDL có hàm ExecuteScalar
                // Nếu không, ta sẽ dùng cách đơn giản là ExecuteNonQuery và load lại
                // TẠM DÙNG ExecuteNonQuery (trả về số dòng ảnh hưởng)

                return KetNoiCSDL.Execute(query, parameters); // Trả về số dòng ảnh hưởng (1 nếu thành công)
            }

            // Cập nhật thông tin Nhân viên (UPDATE)
            public bool Update(int maNV, string hoTen, string chucVu, DateTime ngayVaoLam, string soDT, bool trangThai)
            {
                string query = @"
                UPDATE NhanVien SET 
                HoTen = @HoTen, ChucVu = @ChucVu, NgayVaoLam = @NgayVaoLam, SoDT = @SoDT, TrangThai = @TrangThai 
                WHERE MaNV = @MaNV";

                SqlParameter[] parameters = new SqlParameter[]
                {
                new SqlParameter("@MaNV", maNV),
                new SqlParameter("@HoTen", hoTen),
                new SqlParameter("@ChucVu", chucVu),
                new SqlParameter("@NgayVaoLam", ngayVaoLam),
                new SqlParameter("@SoDT", soDT),
                new SqlParameter("@TrangThai", trangThai)
                };

                return KetNoiCSDL.Execute(query, parameters) > 0;
            }

            // Xóa Nhân viên (DELETE)
            public bool Delete(int maNV)
            {
                // Lưu ý: Trigger TRG_BlockUpdate_NhanVien sẽ được kích hoạt tại đây.
                string query = "DELETE FROM NhanVien WHERE MaNV = @MaNV";
                SqlParameter param = new SqlParameter("@MaNV", maNV);

                return KetNoiCSDL.Execute(query, param) > 0;
            }
        }
    }
}
