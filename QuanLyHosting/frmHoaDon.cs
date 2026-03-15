using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyHosting
{
    public partial class frmHoaDon : Form
    {
        public frmHoaDon()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        int id;

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadDataGridView();
        }
        private void LoadDataGridView()
        {
            // Lấy danh sách hóa đơn kèm tên Nhân viên và Khách hàng
            var ds = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen, // Tùy tên cột trong bảng NhanVien
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                TongTienHoaDon = (double?)r.TongTien,
                XemChiTiet = "Xem chi tiết"
            }).ToList();

            dataGridView.DataSource = ds;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
                LoadDataGridView(); // <-- PHẢI CÓ DÒNG NÀY để cập nhật danh sách
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (id <= 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Thông báo");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này và toàn bộ chi tiết của nó?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // 1. Tìm các chi tiết hóa đơn liên quan để xóa trước
                    var chiTiets = context.ChiTietHoaDon.Where(ct => ct.HoaDonID == id).ToList();
                    context.ChiTietHoaDon.RemoveRange(chiTiets);

                    // 2. Xóa hóa đơn chính
                    var hoadon = context.HoaDon.Find(id);
                    if (hoadon != null)
                    {
                        context.HoaDon.Remove(hoadon);
                        context.SaveChanges();
                        MessageBox.Show("Xóa hóa đơn thành công!");
                        LoadDataGridView(); // Load lại lưới
                        id = 0; // Reset id
                    }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi khi xóa: " + ex.Message); }
            }

        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        DataTable table = new DataTable();
                        table.Columns.Add("Mã HĐ", typeof(int));
                        table.Columns.Add("Nhân Viên", typeof(string));
                        table.Columns.Add("Khách Hàng", typeof(string));
                        table.Columns.Add("Ngày Lập", typeof(DateTime));
                        table.Columns.Add("Tổng Tiền", typeof(double));

                        var ds = context.HoaDon.Select(r => new {
                            r.ID,
                            NV = r.NhanVien.HoVaTen,
                            KH = r.KhachHang.HoVaTen,
                            r.NgayLap,
                            Tong = r.TongTien
                        }).ToList();

                        foreach (var item in ds)
                        {
                            table.Rows.Add(item.ID, item.NV, item.KH, item.NgayLap, item.Tong);
                        }

                        using (var wb = new ClosedXML.Excel.XLWorkbook())
                        {
                            wb.Worksheets.Add(table, "DanhSachHoaDon").Columns().AdjustToContents();
                            wb.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Xuất file Excel thành công!");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        using (var wb = new ClosedXML.Excel.XLWorkbook(ofd.FileName))
                        {
                            var sheet = wb.Worksheet(1);
                            var rows = sheet.RangeUsed().RowsUsed().Skip(1); // Bỏ dòng tiêu đề
                            int count = 0;

                            foreach (var row in rows)
                            {
                                try
                                {
                                    // Đọc tên từ Excel
                                    string tenNV = row.Cell(2).GetValue<string>()?.Trim();
                                    string tenKH = row.Cell(3).GetValue<string>()?.Trim();

                                    // Xử lý ngày lập
                                    DateTime ngayLap;
                                    if (!DateTime.TryParse(row.Cell(4).Value.ToString(), out ngayLap))
                                        ngayLap = DateTime.Now;

                                    // TÌM ID TƯƠNG ỨNG TRONG DATABASE
                                    var nv = context.NhanVien.FirstOrDefault(x => x.HoVaTen == tenNV);
                                    var kh = context.KhachHang.FirstOrDefault(x => x.HoVaTen == tenKH);

                                    if (nv != null && kh != null)
                                    {
                                        HoaDon hd = new HoaDon
                                        {
                                            NhanVienID = nv.ID,
                                            KhachHangID = kh.ID,
                                            NgayLap = ngayLap,
                                            TongTien = 0 // Mới tạo "vỏ" nên tổng tiền bằng 0
                                        };
                                        context.HoaDon.Add(hd);
                                        count++;
                                    }
                                }
                                catch { continue; }
                            }

                            context.SaveChanges();
                            MessageBox.Show($"Đã nhập thành công {count} hóa đơn mới! \nHãy mở chi tiết để thêm dịch vụ.", "Thông báo");
                            LoadDataGridView(); // Load lại lưới chính
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi hệ thống: " + ex.Message); }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy ID từ cột "ID" của dòng đang chọn
                id = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);
            }
        }
    }
}
