using _27_TrinhThiVietTrinh_C3;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _27_TrinhThiVietTrinh_C3
{
    public class DonHang_data
    {

        public DataTable LoadAll()
        {
            string sql = "SELECT * FROM DonHang ORDER BY MaDH";
            return KetNoiCSDL.GetData(sql);
        }

        // Tìm theo MaDH / MaKH / MaNV
        public DataTable Search(string madh, string makh, string manv)
        {
            string sql = @"SELECT * FROM DonHang 
                       WHERE (@MaDH = '' OR MaDH LIKE '%' + @MaDH + '%')
                         AND (@MaKH = '' OR MaKH LIKE '%' + @MaKH + '%')
                         AND (@MaNV = '' OR MaNV LIKE '%' + @MaNV + '%')";

            SqlParameter[] p =
            {
            new SqlParameter("@MaDH", madh),
            new SqlParameter("@MaKH", makh),
            new SqlParameter("@MaNV", manv)
        };

            return KetNoiCSDL.GetData(sql, p);
        }

        // Xóa đơn hàng
        public bool Delete(int maDH)
        {
            string sql = "DELETE FROM DonHang WHERE MaDH = @MaDH";
            SqlParameter p = new SqlParameter("@MaDH", maDH);
            return KetNoiCSDL.Execute(sql, p) > 0;
        }

    }
}
