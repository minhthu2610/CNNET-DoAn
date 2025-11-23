using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_NhanVien.Model
{
    // Class này ánh xạ với bảng DICHVU trong SQL
    public class DichVu
    {
        // MADV INT IDENTITY(1,1) PRIMARY KEY
        public int MaDV { get; set; }

        // TENDV NVARCHAR(200) NOT NULL
        public string TenDV { get; set; }

        // THOILUONG INT (Phút)
        public int ThoiLuong { get; set; }

        // GIATIEN DECIMAL(18,0) NOT NULL
        public decimal GiaTien { get; set; }

        // MOTA NTEXT
        public string MoTa { get; set; }

        // MALOAIDV INT (Foreign Key)
        public int MaLoaiDV { get; set; }
    }
}
