using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_NhanVien.Model
{
    public class ChiTietLichHen
    {
        // MA_CTLH INT IDENTITY(1,1) PRIMARY KEY
        public int MaCTLH { get; set; }

        // MALH INT
        public int MaLH { get; set; }

        // MADV INT NULL (Nếu khách đặt dịch vụ lẻ)
        public int? MaDV { get; set; }

        // MAGOI INT NULL (Nếu khách đặt gói combo)
        public int? MaGoi { get; set; }

        // SOLUONG INT
        public int SoLuong { get; set; }

        // DONGIA DECIMAL(18,0)
        public decimal DonGia { get; set; }

        // THANHTIEN AS (SOLUONG * DONGIA) - Cột tự tính, chỉ cần get
        public decimal ThanhTien { get; }

        // Thêm 2 property này để dễ hiển thị lên DataGridView
        public string TenDichVuHienThi { get; set; }
    }
}
