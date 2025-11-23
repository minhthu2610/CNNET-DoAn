using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_NhanVien.Model
{
    public class LichHen
    {
        // MALH INT IDENTITY(100,1) PRIMARY KEY
        public int MaLH { get; set; }

        // MAKH INT
        public int MaKH { get; set; }

        // NGAYHEN DATE
        public DateTime NgayHen { get; set; }

        // GIOBATDAU TIME
        public TimeSpan GioBatDau { get; set; }

        // TRANGTHAI NVARCHAR(50)
        public string TrangThai { get; set; }

        // Thêm property này để dễ hiển thị Tên Khách hàng trên DataGridView
        public string TenKhachHang { get; set; }

        // Dùng để lưu trữ chi tiết các dịch vụ/gói trong lịch hẹn này
        public List<ChiTietLichHen> ChiTietLichHen { get; set; } = new List<ChiTietLichHen>();
    }
}
