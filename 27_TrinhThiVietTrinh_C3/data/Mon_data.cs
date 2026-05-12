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
    public class Mon_data
    {
        public DataTable LoadAll()
        {
            string sql = "SELECT MaMon, TenMon, DonGia, LoaiMon, TrangThai FROM MonAn";
            return KetNoiCSDL.GetData(sql);
        }
        public bool Exists(string maMon)
        {
            string sql = "SELECT COUNT(*) FROM MonAn WHERE MaMon = @MaMon";
            SqlParameter p = new SqlParameter("@MaMon", maMon);

            DataTable dt = KetNoiCSDL.GetData(sql, p);
            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0][0]) > 0;
            }
            return false;
        }
        // Tìm theo tên món
        public DataTable Search(string keyword)
        {
            string sql = @"SELECT MaMon, TenMon, DonGia, LoaiMon, TrangThai 
                       FROM MonAn
                       WHERE TenMon LIKE '%' + @kw + '%'";

            SqlParameter p = new SqlParameter("@kw", keyword);
            return KetNoiCSDL.GetData(sql, p);
        }

        // Thêm món
        public bool Add(string mamon,string tenMon, decimal donGia, string loaiMon, bool trangThai)
        {
            string sql = @"INSERT INTO MonAn ( MaMon,TenMon, DonGia, LoaiMon, TrangThai)
                       VALUES (@MaMon, @TenMon, @DonGia, @LoaiMon, @TrangThai)";

            SqlParameter[] p =
            {
             new SqlParameter("@MaMon", mamon),
            new SqlParameter("@TenMon", tenMon),
            new SqlParameter("@DonGia", donGia),
            new SqlParameter("@LoaiMon", loaiMon),
            new SqlParameter("@TrangThai", trangThai)
        };

            return KetNoiCSDL.Execute(sql, p) > 0;
        }

        // Update món
        public bool Update(string maMon, string tenMon, decimal donGia, string loaiMon, bool trangThai)
        {
            string sql = @"UPDATE MonAn SET TenMon=@TenMon, DonGia=@DonGia,
                       LoaiMon=@LoaiMon, TrangThai=@TrangThai WHERE MaMon=@MaMon";

            SqlParameter[] p =
            {
            new SqlParameter("@MaMon", maMon),
            new SqlParameter("@TenMon", tenMon),
            new SqlParameter("@DonGia", donGia),
            new SqlParameter("@LoaiMon", loaiMon),
            new SqlParameter("@TrangThai", trangThai)
        };

            return KetNoiCSDL.Execute(sql, p) > 0;
        }

        // Xóa món
        public bool Delete(string maMon)
        {
            string sql = "DELETE FROM MonAn WHERE MaMon = @MaMon";
            SqlParameter p = new SqlParameter("@MaMon", maMon);

            return KetNoiCSDL.Execute(sql, p) > 0;
        }
    }
}
