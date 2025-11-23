using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_NhanVien.DAL
{
    public class KhachHangDAL
    {
        public DataTable GetAllKhachHang()
        {
            return DBConnection.Query("SELECT * FROM KHACHHANG ORDER BY MAKH DESC");
        }

        public DataTable Search(string keyword)
        {
            string sql = "SELECT * FROM KHACHHANG WHERE SDT LIKE '%' + @s + '%' OR HOTEN LIKE '%' + @s + '%'";
            SqlParameter[] pr = { new SqlParameter("@s", keyword) };
            return DBConnection.Query(sql, pr);
        }

        public int Add(string hoten, string sdt, DateTime ngaysinh, string gioitinh, string diachi)
        {
            string sql =
                "INSERT INTO KHACHHANG (HOTEN, SDT, NGAYSINH, GIOITINH, DIACHI) " +
                "VALUES (@ht, @sdt, @ns, @gt, @dc)";

            SqlParameter[] pr =
            {
                new SqlParameter("@ht", hoten),
                new SqlParameter("@sdt", sdt),
                new SqlParameter("@ns", ngaysinh),
                new SqlParameter("@gt", gioitinh),
                new SqlParameter("@dc", diachi)
            };

            return DBConnection.Execute(sql, pr);
        }
        public int Update(int makh, string hoten, string sdt, DateTime ngaysinh, string gioitinh, string diachi)
        {
            string sql =
                "UPDATE KHACHHANG SET HOTEN=@ht, SDT=@sdt, NGAYSINH=@ns, GIOITINH=@gt, DIACHI=@dc " +
                "WHERE MAKH=@id";

            SqlParameter[] pr =
            {
        new SqlParameter("@id", makh),
        new SqlParameter("@ht", hoten),
        new SqlParameter("@sdt", sdt),
        new SqlParameter("@ns", ngaysinh),
        new SqlParameter("@gt", gioitinh),
        new SqlParameter("@dc", diachi)
    };

            return DBConnection.Execute(sql, pr);
        }

        public int Delete(int makh)
        {
            string sql = "DELETE FROM KHACHHANG WHERE MAKH=@id";
            SqlParameter[] pr = { new SqlParameter("@id", makh) };

            return DBConnection.Execute(sql, pr);
        }
    }
}
