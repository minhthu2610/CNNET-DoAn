using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI_NhanVien.DAL;

namespace UI_NhanVien.BUS
{
    public class GoiDichVuBUS
    {
        private readonly GoiDichVuDAL dal = new GoiDichVuDAL();

        public DataTable GetAllGoi()
        {
            return dal.GetAllGoi();
        }

        public DataTable GetChiTietGoi(int magoi)
        {
            return dal.GetChiTietGoi(magoi);
        }
    }
}
