using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI_NhanVien.Model
{
   // Class này ánh xạ với bảng KHACHHANG trong SQL
    public class KhachHang
    {
      // MAKH INT IDENTITY(1,1) PRIMARY KEY
         public int MaKH { get; set; }

      // HOTEN NVARCHAR(100) NOT NULL
         public string HoTen { get; set; }

      // SDT VARCHAR(11) UNIQUE
         public string Sdt { get; set; }

      // NGAYSINH DATE
         public DateTime? NgaySinh { get; set; } // Dùng DateTime? (nullable) vì cột DATE có thể NULL

      // GIOITINH NVARCHAR(4)
         public string GioiTinh { get; set; }

      // DIACHI NVARCHAR(200)
         public string DiaChi { get; set; }
    }
}