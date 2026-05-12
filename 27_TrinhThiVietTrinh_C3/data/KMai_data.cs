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
    public class KMai_data
    {
 
            public DataTable LoadAll()
            {
                string sql = @"SELECT MaKM, TenKM, LoaiKM, GiaTri, MaMonFree, DiemDoi, NgayBD, NgayKT, TrangThai FROM KhuyenMai";
                return KetNoiCSDL.GetData(sql);
            }

            // Tìm kiếm khuyến mãi theo tên hoặc mã
            public DataTable Search(string keyword)
            {
                string sql = @"SELECT MaKM, TenKM, LoaiKM, GiaTri, MaMonFree, DiemDoi, NgayBD, NgayKT, TrangThai
                           FROM KhuyenMai
                           WHERE MaKM LIKE '%' + @kw + '%' OR TenKM LIKE '%' + @kw + '%'";
                SqlParameter p = new SqlParameter("@kw", keyword);
                return KetNoiCSDL.GetData(sql, p);
            }

        // Thêm khuyến mãi
        public bool Add(string maKM, string tenKM, string loaiKM, decimal giaTri, string maMonFree, int diemDoi,
            DateTime ngayBD, DateTime ngayKT, bool trangThai)
        {
            string sql = @"INSERT INTO KhuyenMai 
                   (MaKM, TenKM, LoaiKM, GiaTri, MaMonFree, DiemDoi, NgayBD, NgayKT, TrangThai) 
                   VALUES 
                   (@MaKM, @TenKM, @LoaiKM, @GiaTri, @MaMonFree, @DiemDoi, @NgayBD, @NgayKT, @TrangThai)";

            SqlParameter[] parameters = {
        // THÊM: Tham số MaKM
        new SqlParameter("@MaKM", maKM),

        new SqlParameter("@TenKM", tenKM),
        new SqlParameter("@LoaiKM", loaiKM),
        new SqlParameter("@GiaTri", giaTri),
        new SqlParameter("@MaMonFree", (object)maMonFree ?? DBNull.Value),
        new SqlParameter("@DiemDoi", diemDoi),
        new SqlParameter("@NgayBD", ngayBD),
        new SqlParameter("@NgayKT", ngayKT),
        new SqlParameter("@TrangThai", trangThai)
    };

            return KetNoiCSDL.Execute(sql, parameters) > 0;
        }


        // Cập nhật khuyến mãi
        public bool Update(string maKM, string tenKM, string loaiKM, decimal giaTri, string maMonFree, int diemDoi,
                               DateTime ngayBD, DateTime ngayKT, bool trangThai)
            {
                string sql = @"UPDATE KhuyenMai SET 
                           TenKM=@TenKM, LoaiKM=@LoaiKM, GiaTri=@GiaTri, MaMonFree=@MaMonFree, 
                           DiemDoi=@DiemDoi, NgayBD=@NgayBD, NgayKT=@NgayKT, TrangThai=@TrangThai
                           WHERE MaKM=@MaKM";
                SqlParameter[] p =
                {
                new SqlParameter("@MaKM", maKM),
                new SqlParameter("@TenKM", tenKM),
                new SqlParameter("@LoaiKM", loaiKM),
                new SqlParameter("@GiaTri", giaTri),
                new SqlParameter("@MaMonFree", maMonFree ?? (object)DBNull.Value),
                new SqlParameter("@DiemDoi", diemDoi),
                new SqlParameter("@NgayBD", ngayBD),
                new SqlParameter("@NgayKT", ngayKT),
                new SqlParameter("@TrangThai", trangThai)
            };
                return KetNoiCSDL.Execute(sql, p) > 0;
            }

            // Xóa khuyến mãi
            public bool Delete(string maKM)
            {
                string sql = "DELETE FROM KhuyenMai WHERE MaKM=@MaKM";
                SqlParameter p = new SqlParameter("@MaKM", maKM);
                return KetNoiCSDL.Execute(sql, p) > 0;
            }
        }
    }