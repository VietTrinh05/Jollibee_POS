using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _27_TrinhThiVietTrinh_C3
{
    public class KetNoiCSDL
    {
        private static string connectionString = "Data Source=LAPTOP-5RJI90H3\\MSSQLSERVER4118;Initial Catalog=JollibeeDatabase;Integrated Security=True";
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
        public static bool CheckConnection(out string errorMessage)
        {
            errorMessage = null;
            try
            {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        // ⚠ VERY IMPORTANT: Gửi quyền vào SQL để Trigger nhận diện Admin
                        using (SqlCommand cmdRole = new SqlCommand("EXEC sp_set_session_context 'Role', 'Admin'", conn))
                        {
                            cmdRole.ExecuteNonQuery();
                        }

                    }

                    return true;
                
            }
            catch (SqlException ex)
            {
                // Bắt lỗi SQL cụ thể
                errorMessage = "Lỗi SQL: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                // Bắt lỗi chung chung khác
                errorMessage = "Lỗi kết nối chung: " + ex.Message;
                return false;
            }
        }

        public static DataTable GetData(string query, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                // Bạn có thể ghi lại lỗi (logging) ở đây
                System.Diagnostics.Debug.WriteLine("Lỗi GetData: " + ex.Message);
                // Thường trả về DataTable rỗng hoặc ném lỗi để xử lý ở tầng BLL/GUI
            }
            return dt;
        }



        public static int Execute(string query, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Ghi lại lỗi và trả về -1 (hoặc ném lỗi) để báo hiệu thao tác thất bại
                System.Diagnostics.Debug.WriteLine("Lỗi Execute: " + ex.Message);
                return -1;
            }
        }


    }
}
