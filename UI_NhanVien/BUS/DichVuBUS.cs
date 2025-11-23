using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UI_NhanVien.DAL;

namespace UI_NhanVien.BUS
{
    public class DichVuBUS
    {
        private readonly DichVuDAL dal = new DichVuDAL();

        public DataTable GetAllLoaiDV()
        {
            return dal.GetAllDichVu();
        }

        public DataTable GetDVByLoai(int maloai)
        {
            return dal.GetDVByLoai(maloai);
        }

        public DataTable GetAllDichVu()
        {
            return dal.GetAllDichVu();
        }
    }
}
