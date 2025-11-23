using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI_NhanVien.DAL;

namespace UI_NhanVien.BUS
{
    public class KhachHangBUS
    {
        private readonly KhachHangDAL dal = new KhachHangDAL();

        public DataTable GetAllKhachHang()
        {
            return dal.GetAllKhachHang();
        }

        public DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllKhachHang();

            return dal.Search(keyword.Trim());
        }

        public int Add(string hoten, string sdt, DateTime ngaysinh, string gioitinh, string diachi)
        {
            if (string.IsNullOrWhiteSpace(hoten)) return 0;
            if (string.IsNullOrWhiteSpace(sdt)) return 0;

            return dal.Add(hoten, sdt, ngaysinh, gioitinh, diachi);
        }
        public int Update(int makh, string hoten, string sdt, DateTime ngaysinh, string gioitinh, string diachi)
        {
            if (makh <= 0) return 0;
            if (string.IsNullOrWhiteSpace(hoten)) return 0;

            return dal.Update(makh, hoten, sdt, ngaysinh, gioitinh, diachi);
        }

        public int Delete(int makh)
        {
            if (makh <= 0) return 0;

            return dal.Delete(makh);
        }
    }
}
