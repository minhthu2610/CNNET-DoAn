using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI_NhanVien.Model;

namespace UI_NhanVien.DAL
{
    public class LichHenDAL
    {
        public DataTable GetAllLichHen()
        {
            string sql =
               "SELECT KH.HOTEN, KH.SDT, LH.NGAYHEN, LH.GIOBATDAU, LH.TRANGTHAI " +
               "FROM LICHHEN LH " +
               "JOIN KHACHHANG KH ON LH.MAKH = KH.MAKH " +
               "ORDER BY LH.MALH DESC";

            return DBConnection.Query(sql);
        }

        public DataTable GetByDate(DateTime date)
        {
            string sql =
                "SELECT LH.*, KH.HOTEN, KH.SDT " +
                "FROM LICHHEN LH " +
                "JOIN KHACHHANG KH ON LH.MAKH = KH.MAKH " +
                "WHERE LH.NGAYHEN = @d";

            SqlParameter[] pr =
            {
            new SqlParameter("@d", date)
        };

            return DBConnection.Query(sql, pr);
        }

        public bool Add(int makh, DateTime ngayhen, TimeSpan giobatdau, string trangthai)
        {
            string sql =
                "INSERT INTO LICHHEN (MAKH, NGAYHEN, GIOBATDAU, TRANGTHAI) " +
                "VALUES (@kh, @ngay, @gio, @tt)";

            SqlParameter[] pr =
            {
            new SqlParameter("@kh", makh),
            new SqlParameter("@ngay", ngayhen),
            new SqlParameter("@gio", giobatdau),
            new SqlParameter("@tt", trangthai)
        };

            return DBConnection.Execute(sql, pr) > 0;
        }

        public bool Update(int malh, int makh, DateTime ngayhen, TimeSpan giobatdau, string trangthai)
        {
            string sql =
                "UPDATE LICHHEN SET MAKH=@kh, NGAYHEN=@ngay, GIOBATDAU=@gio, TRANGTHAI=@tt " +
                "WHERE MALH=@id";

            SqlParameter[] pr =
            {
            new SqlParameter("@id", malh),
            new SqlParameter("@kh", makh),
            new SqlParameter("@ngay", ngayhen),
            new SqlParameter("@gio", giobatdau),
            new SqlParameter("@tt", trangthai)
        };

            return DBConnection.Execute(sql, pr) > 0;
        }

        public bool Delete(int malh)
        {
            string sql = "DELETE FROM LICHHEN WHERE MALH=@id";
            SqlParameter[] pr = { new SqlParameter("@id", malh) };

            return DBConnection.Execute(sql, pr) > 0;
        }

        public DataTable GetFullLichHen()
        {
            return GetAllLichHen();
        }
    }
}
