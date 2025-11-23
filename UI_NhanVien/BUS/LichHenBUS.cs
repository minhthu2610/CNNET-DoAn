using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI_NhanVien.DAL;

namespace UI_NhanVien.BUS
{
    public class LichHenBUS
    {
        private readonly LichHenDAL dal = new LichHenDAL();

        public DataTable GetAll()
        {
            return dal.GetAllLichHen();
        }

        public DataTable GetByDate(DateTime date)
        {
            return dal.GetByDate(date);
        }

        public bool Add(int makh, DateTime ngayhen, TimeSpan giobatdau, string trangthai)
        {
            if (makh <= 0) return false;

            return dal.Add(makh, ngayhen, giobatdau, trangthai);
        }

        public bool Update(int malh, int makh, DateTime ngayhen, TimeSpan giobatdau, string trangthai)
        {
            if (malh <= 0 || makh <= 0) return false;

            return dal.Update(malh, makh, ngayhen, giobatdau, trangthai);
        }

        public bool Delete(int malh)
        {
            if (malh <= 0) return false;

            return dal.Delete(malh);
        }

        public DataTable GetFullLichHen()
        {
            return dal.GetFullLichHen();
        }
    }
}
