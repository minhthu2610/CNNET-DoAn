using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI_NhanVien.BUS;
using UI_NhanVien.Model;


namespace UI_NhanVien
{
    // Form chính (Dashboard) của Nhân viên
    public partial class FormNhanVien : Form
    {
        public FormNhanVien()
        {
            InitializeComponent();
            this.Text = "Dashboard Nhân Viên - Quản Lý SPA";
        }
        private LichHenBUS lichHenBUS = new LichHenBUS();
        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            dgvDSKhachHang.DataSource = lichHenBUS.GetAll();

        }

        private void dgvDSKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int row = e.RowIndex;
            if (row < 0) return;
            var gridRow = dgvDSKhachHang.Rows[row];
            txtTenKH.Text = gridRow.Cells["HOTEN"].Value?.ToString();
            txtSDT.Text = gridRow.Cells["SDT"].Value?.ToString();
            dtpNgayHen.Value = Convert.ToDateTime(gridRow.Cells["NGAYHEN"].Value);
            cboGioBatDau.Text = gridRow.Cells["GIOBATDAU"].Value?.ToString();
            cboTrangThai.Text = gridRow.Cells["TRANGTHAI"].Value?.ToString();
        }
        private KhachHangBUS khBUS = new KhachHangBUS();

        private void btnTim_Click(object sender, EventArgs e)
        {
            var dt = khBUS.Search(txtSDT.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                txtTenKH.Text = dt.Rows[0]["HOTEN"].ToString();
                lblThongBao.Text = "Khách hàng này tồn tại!";
            }
            else
            {
                txtTenKH.Text = "";
                lblThongBao.Text = "Không có KH. Nhấn Thêm mới.";
            }
        }

        private void btnThemKH_Click(object sender, EventArgs e)
        {
            int res = khBUS.Add(
                txtTenKH.Text,
                txtSDT.Text,
                dtpNgaySinh.Value,
                cboGioiTinh.Text,
                txtDiaChi.Text
            );
            if (res > 0) MessageBox.Show("Đã thêm khách hàng");
        }

        private void btnThemLH_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtTenKH.Text, out int makh) || makh <= 0)
            {
                MessageBox.Show("Mã khách hàng không hợp lệ!");
                return;
            }

            DateTime ngay = dtpNgayHen.Value;
            string trthai = cboTrangThai.Text;

            if (TimeSpan.TryParse(cboGioBatDau.Text, out TimeSpan gioSpan))
            {
                bool result = lichHenBUS.Add(makh, ngay, gioSpan, trthai);
                if (result)
                {
                    MessageBox.Show("Thêm lịch hẹn thành công!");
                    dgvDSKhachHang.DataSource = lichHenBUS.GetAll();
                }
                else
                {
                    MessageBox.Show("Thêm lịch hẹn thất bại!");
                }
            }
            else
            {
                MessageBox.Show("Giờ bắt đầu không hợp lệ!");
            }
        }
    }
}
