using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using _27_TrinhThiVietTrinh_C3;

namespace _27_TrinhThiVietTrinh_C3
{
    public class TKhoan_data
    {
        private string HashPassword(string password)
        {
            using (MD5 md5Hash = MD5.Create())
            {
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sBuilder = new StringBuilder();
                for (int i = 0; i < data.Length; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }
                return sBuilder.ToString();
            }
        }

        // ----------------------------------------------------------------------
        // 1. LẤY DỮ LIỆU (READ)
        // ----------------------------------------------------------------------

        public DataTable LoadAll()
        {
            // JOIN với NhanVien để hiển thị HoTen NV
            string query = @"
                SELECT TK.TenDangNhap, TK.MatKhau, TK.Quyen, TK.MaNV 
                FROM TaiKhoan TK 
                JOIN NhanVien NV ON TK.MaNV = NV.MaNV 
                ORDER BY TK.Quyen DESC, TK.TenDangNhap ASC";
            return KetNoiCSDL.GetData(query);
        }

        // Lấy danh sách Nhân viên CHƯA CÓ tài khoản (dùng cho ComboBox)
        public DataTable LoadNhanVienChuaCoTK()
        {
            string query = @"
                SELECT MaNV 
                FROM NhanVien 
                WHERE MaNV NOT IN (SELECT MaNV FROM TaiKhoan)";
            return KetNoiCSDL.GetData(query);
        }

        // Thêm Tài khoản mới (CREATE)
        public bool Add(string tenDangNhap, string matKhau, string quyen, int maNV)
        {
            string query = "INSERT INTO TaiKhoan (TenDangNhap, MatKhau, Quyen, MaNV) " +
                           "VALUES (@TenDangNhap, @MatKhau, @Quyen, @MaNV)";

            SqlParameter[] parameters =
            {
        new SqlParameter("@TenDangNhap", tenDangNhap),
        new SqlParameter("@MatKhau", matKhau), 
        new SqlParameter("@Quyen", quyen),
        new SqlParameter("@MaNV", maNV)
    };
            return KetNoiCSDL.Execute(query, parameters) > 0;
        }


        // Cập nhật Mật khẩu và Quyền (UPDATE)
        public bool Update(string tenDangNhap, string matKhauMoi, string quyen)
        {
            string query = "UPDATE TaiKhoan SET MatKhau = @MatKhau, Quyen = @Quyen " +
                           "WHERE TenDangNhap = @TenDangNhap";

            SqlParameter[] parameters =
            {
        new SqlParameter("@MatKhau", matKhauMoi),
        new SqlParameter("@Quyen", quyen),
        new SqlParameter("@TenDangNhap", tenDangNhap)
    };

            return KetNoiCSDL.Execute(query, parameters) > 0;
        }


        // Xóa Tài khoản (DELETE)
        public bool Delete(string tenDangNhap)
        {
            string sql = "DELETE FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";
            SqlParameter p = new SqlParameter("@TenDangNhap", tenDangNhap);

            return KetNoiCSDL.Execute(sql, p) > 0;
        }

        public DataRow CheckLogin(string username, string password)
        {
            string sql = @"SELECT TenDangNhap, MatKhau, Quyen, MaNV
                   FROM TaiKhoan
                   WHERE TenDangNhap = @tdn AND MatKhau = @mk";

            SqlParameter[] p =
            {
        new SqlParameter("@tdn", username),
        new SqlParameter("@mk", password)   // KHÔNG MÃ HOÁ
    };

            DataTable dt = KetNoiCSDL.GetData(sql, p);

            if (dt.Rows.Count > 0)
                return dt.Rows[0];

            return null;
        }


    }
}

