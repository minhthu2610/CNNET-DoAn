using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_NhanVien.DAL
{
    public class ChiTietLichHenDAL
    {
        public DataTable GetByLichHen(int malh)
        {
            string sql =
                "SELECT CT.*, DV.TENDV, DV.GIA AS GIA_DV " +
                "FROM CHITIET_LICHHEN CT " +
                "JOIN DICHVU DV ON CT.MADV = DV.MADV " +
                "WHERE CT.MALH = @id";

            SqlParameter[] pr = { new SqlParameter("@id", malh) };
            return DBConnection.Query(sql, pr);
        }

        public int Add(int malh, int madv, string ghichu, decimal gia, int thoiluong)
        {
            string sql =
                "INSERT INTO CHITIET_LICHHEN (MALH, MADV, GHICHU, GIA, THOILUONG) " +
                "VALUES (@lh, @dv, @gc, @g, @t)";

            SqlParameter[] pr =
            {
                new SqlParameter("@lh", malh),
                new SqlParameter("@dv", madv),
                new SqlParameter("@gc", ghichu),
                new SqlParameter("@g", gia),
                new SqlParameter("@t", thoiluong)
            };

            return DBConnection.Execute(sql, pr);
        }

        public int Delete(int mact)
        {
            string sql = "DELETE FROM CHITIET_LICHHEN WHERE MACT=@id";
            SqlParameter[] pr = { new SqlParameter("@id", mact) };
            return DBConnection.Execute(sql, pr);
        }
    }
}
