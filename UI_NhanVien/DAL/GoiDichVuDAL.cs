using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_NhanVien.DAL
{
    public class GoiDichVuDAL
    {
        public DataTable GetAllGoi()
        {
            return DBConnection.Query("SELECT * FROM GOIDICHVU");
        }

        public DataTable GetChiTietGoi(int maGoi)
        {
            string sql =
                "SELECT CT.MADV, DV.TENDV, CT.SOLUONG, DV.GIATIEN " +
                "FROM CHITIETGOIDICHVU CT " +
                "JOIN DICHVU DV ON CT.MADV = DV.MADV " +
                "WHERE CT.MAGOI = @id";

            SqlParameter[] pr = { new SqlParameter("@id", maGoi) };

            return DBConnection.Query(sql, pr);
        }
    }
}
