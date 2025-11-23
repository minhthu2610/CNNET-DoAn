using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI_NhanVien.DAL;

namespace UI_NhanVien.BUS
{
    public class ChiTietLichHenBUS
    {
        private readonly ChiTietLichHenDAL dal = new ChiTietLichHenDAL();

        public DataTable GetByLichHen(int malh)
        {
            if (malh <= 0) return null;
            return dal.GetByLichHen(malh);
        }

        public int Add(int malh, int madv, string ghichu, decimal gia, int thoiluong)
        {
            if (malh <= 0 || madv <= 0) return 0;
            return dal.Add(malh, madv, ghichu, gia, thoiluong);
        }

        public int Delete(int mact)
        {
            if (mact <= 0) return 0;
            return dal.Delete(mact);
        }
    }
}
