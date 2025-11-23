using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_NhanVien.DAL
{
    public class DichVuDAL
    {
        public DataTable GetAllDichVu()
        {
            return DBConnection.Query("SELECT * FROM DICHVU");
        }

        public DataTable GetDVByLoai(int maloai)
        {
            string sql = "SELECT * FROM DICHVU WHERE MALOAIDV=@id";
            SqlParameter[] pr = { new SqlParameter("@id", maloai) };
            return DBConnection.Query(sql, pr);
        }
    }
}
