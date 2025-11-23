using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_NhanVien.DAL
{
    public class DBConnection
    {
        private static SqlConnection conn =
       new SqlConnection("Data Source=LAPTOP-KTJHBSTC;Initial Catalog=QL_SPA; Integrated Security=True");

        public static DataTable Query(string sql, SqlParameter[] pr = null)
        {
            SqlCommand cmd = new SqlCommand(sql, conn);
            if (pr != null) cmd.Parameters.AddRange(pr);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static int Execute(string sql, SqlParameter[] pr = null)
        {
            SqlCommand cmd = new SqlCommand(sql, conn);
            if (pr != null) cmd.Parameters.AddRange(pr);

            if (conn.State == ConnectionState.Closed)
                conn.Open();

            int r = cmd.ExecuteNonQuery();
            conn.Close();
            return r;
        }
    }
}
