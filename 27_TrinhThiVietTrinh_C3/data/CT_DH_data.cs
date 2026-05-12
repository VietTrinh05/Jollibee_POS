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
    public class CT_DH_data
    {
        public DataTable LoadAll()
        {
            string query = @"
                SELECT 
                    dh.MaDH,
                    dh.NgayLap,
                    kh.TenKH,
                    kh.SoDT,
                    nv.HoTen AS TenNV,
                    dh.TongTien,
                    dh.DiemCong,
                    km.TenKM,
                    dh.GhiChu
                FROM DonHang dh
                LEFT JOIN KhachHang kh ON dh.MaKH = kh.MaKH
                LEFT JOIN NhanVien nv ON dh.MaNV = nv.MaNV
                LEFT JOIN KhuyenMai km ON dh.MaKM = km.MaKM
                ORDER BY dh.NgayLap DESC";

            return KetNoiCSDL.GetData(query);
        }

        // Load chi tiết của 1 đơn hàng
        public DataTable LoadChiTiet(int maDH)
        {
            string query = @"
        SELECT 
            ct.MaCT,
            ct.MaDH,
            ct.MaMon,
            ct.MaCombo,
            COALESCE(ma.TenMon, cb.TenCombo) AS TenSP,
            ct.SoLuong,
            ct.DonGia,
            ct.ThanhTien
        FROM CT_DonHang ct
        LEFT JOIN MonAn ma ON ct.MaMon = ma.MaMon
        LEFT JOIN Combo cb ON ct.MaCombo = cb.MaCombo
        WHERE ct.MaDH = @MaDH";

            return KetNoiCSDL.GetData(query, new SqlParameter("@MaDH", maDH));
        }



        // Tìm kiếm đơn hàng theo ngày
        public DataTable SearchByDate(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT 
                    dh.MaDH,
                    dh.NgayLap,
                    kh.TenKH,
                    kh.SoDT,
                    nv.HoTen AS TenNV,
                    dh.TongTien,
                    dh.DiemCong,
                    km.TenKM,
                    dh.GhiChu
                FROM DonHang dh
                LEFT JOIN KhachHang kh ON dh.MaKH = kh.MaKH
                LEFT JOIN NhanVien nv ON dh.MaNV = nv.MaNV
                LEFT JOIN KhuyenMai km ON dh.MaKM = km.MaKM
                WHERE CAST(dh.NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
                ORDER BY dh.NgayLap DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date)
            };

            return KetNoiCSDL.GetData(query, parameters);
        }

        // Tìm kiếm theo mã đơn hoặc SĐT khách
        public DataTable Search(string keyword)
        {
            string query = @"
                SELECT 
                    dh.MaDH,
                    dh.NgayLap,
                    kh.TenKH,
                    kh.SoDT,
                    nv.HoTen AS TenNV,
                    dh.TongTien,
                    dh.DiemCong,
                    km.TenKM,
                    dh.GhiChu
                FROM DonHang dh
                LEFT JOIN KhachHang kh ON dh.MaKH = kh.MaKH
                LEFT JOIN NhanVien nv ON dh.MaNV = nv.MaNV
                LEFT JOIN KhuyenMai km ON dh.MaKM = km.MaKM
                WHERE dh.MaDH LIKE @keyword 
                   OR kh.SoDT LIKE @keyword
                   OR kh.TenKH LIKE @keyword
                ORDER BY dh.NgayLap DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@keyword", "%" + keyword + "%")
            };

            return KetNoiCSDL.GetData(query, parameters);
        }

        // Báo cáo doanh thu theo ngày
        public DataTable BaoCaoDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT 
                    CAST(dh.NgayLap AS DATE) AS Ngay,
                    COUNT(dh.MaDH) AS SoDonHang,
                    SUM(dh.TongTien) AS TongDoanhThu,
                    AVG(dh.TongTien) AS TrungBinhDonHang,
                    MIN(dh.TongTien) AS DonHangThapNhat,
                    MAX(dh.TongTien) AS DonHangCaoNhat
                FROM DonHang dh
                WHERE CAST(dh.NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
                GROUP BY CAST(dh.NgayLap AS DATE)
                ORDER BY CAST(dh.NgayLap AS DATE) DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date)
            };

            return KetNoiCSDL.GetData(query, parameters);
        }

        // Báo cáo món bán chạy
        public DataTable MonBanChay(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT TOP 10
                    COALESCE(ma.TenMon, cb.TenCombo) AS TenMon,
                    SUM(ct.SoLuong) AS TongSoLuong,
                    SUM(ct.ThanhTien) AS TongDoanhThu,
                    COUNT(DISTINCT ct.MaDH) AS SoDonHang
                FROM CT_DonHang ct
                INNER JOIN DonHang dh ON ct.MaDH = dh.MaDH
                LEFT JOIN MonAn ma ON ct.MaMon = ma.MaMon
                LEFT JOIN Combo cb ON ct.MaCombo = cb.MaCombo
                WHERE CAST(dh.NgayLap AS DATE) BETWEEN @TuNgay AND @DenNgay
                GROUP BY COALESCE(ma.TenMon, cb.TenCombo)
                ORDER BY SUM(ct.SoLuong) DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date)
            };

            return KetNoiCSDL.GetData(query, parameters);
        }

        // Xóa đơn hàng (cẩn thận!)
        public bool Delete(int maDH)
        {
            try
            {
                using (SqlConnection conn = KetNoiCSDL.GetConnection())
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Xóa chi tiết trước
                        string queryCT = "DELETE FROM CT_DonHang WHERE MaDH = @MaDH";
                        SqlCommand cmdCT = new SqlCommand(queryCT, conn, transaction);
                        cmdCT.Parameters.AddWithValue("@MaDH", maDH);
                        cmdCT.ExecuteNonQuery();

                        // Xóa đơn hàng
                        string queryDH = "DELETE FROM DonHang WHERE MaDH = @MaDH";
                        SqlCommand cmdDH = new SqlCommand(queryDH, conn, transaction);
                        cmdDH.Parameters.AddWithValue("@MaDH", maDH);
                        cmdDH.ExecuteNonQuery();

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
    }

}

