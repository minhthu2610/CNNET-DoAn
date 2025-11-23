using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_NhanVien.Model
{
    public class GoiDichVu
    {
        // MAGOI INT IDENTITY(1,1) PRIMARY KEY
        public int MaGoi { get; set; }

        // TENGOI NVARCHAR(200) NOT NULL
        public string TenGoi { get; set; }

        // TONGGIA DECIMAL(18,0) NOT NULL
        public decimal TongGia { get; set; }

        // THOILUONGTONG INT
        public int ThoiLuongTong { get; set; }

        // MOTA NTEXT
        public string MoTa { get; set; }
    }
}
