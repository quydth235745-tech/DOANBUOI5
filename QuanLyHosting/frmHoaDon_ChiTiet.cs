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
    public partial class frmHoaDon_ChiTiet : Form
    {
        public frmHoaDon_ChiTiet(int? idHoaDon = null)
        {
            InitializeComponent();
            this.id = idHoaDon ?? 0;
        }
        QLHTDbContext context = new QLHTDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        int id; // Lấy mã hóa đơn (dùng cho Sửa và Xóa)
        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();

        public frmHoaDon_ChiTiet(int id)
        {

        }
        public void LayNhanVienVaoComboBox()
        {
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoVaTen";
        }
        public void LayKhachHangVaoComboBox()
        {
            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DisplayMember = "HoVaTen";
        }
        public void LayGoiHostingVaoComboBox()
        {
            cboGoiHosting.DataSource = context.GoiHosting.ToList();
            cboGoiHosting.ValueMember = "ID";
            cboGoiHosting.DisplayMember = "TenGoi";
        }
        public void LayTenMienVaoComboBox()
        {
            cboTenMien.DataSource = context.TenMien.ToList();
            cboTenMien.ValueMember = "ID";
            cboTenMien.DisplayMember = "TenMien";
        }
        public void BatTatChucNang()
        {
            if (id == 0 && dataGridView.Rows.Count == 0) // Thêm
            {
                // Xóa trắng các trường
                cboKhachHang.Text = "";
                cboNhanVien.Text = "";
                cboGoiHosting.Text = "";
                numSoLuong.Value = 1;
                numDonGia.Value = 0;
                numSoNam.Value = 1;
            }
            // Nút lưu và xóa chỉ sáng khi có sản phẩm
            btnLuuHoaDon.Enabled = dataGridView.Rows.Count > 0;
            btnXoa.Enabled = dataGridView.Rows.Count > 0;
        }

        private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            LayNhanVienVaoComboBox();
            LayKhachHangVaoComboBox();
            LayGoiHostingVaoComboBox();
            LayTenMienVaoComboBox();

            // Gán danh sách tạm vào Grid
            dataGridView.DataSource = hoaDonChiTiet;

            if (id != 0) // Nếu là sửa hóa đơn cũ
            {
                LoadDuLieuHoaDonCu();
            }

            BatTatChucNang();

        }
        private void LoadDuLieuHoaDonCu()
        {
            // 1. Tìm hóa đơn trong DB
            var hd = context.HoaDon.Find(id);
            if (hd != null)
            {
                // 2. Điền thông tin vào ComboBox
                cboKhachHang.SelectedValue = hd.KhachHangID;
                cboNhanVien.SelectedValue = hd.NhanVienID;

                // 3. Lấy chi tiết hóa đơn đổ vào hoaDonChiTiet
                var chiTiets = context.ChiTietHoaDon
                    .Where(ct => ct.HoaDonID == id)
                    .Select(r => new DanhSachHoaDon_ChiTiet
                    {
                        ID = r.ID,
                        GoiHostingID = (int)r.GoiHostingID,
                        TenGoi = r.GoiHosting.TenGoi, // Tên gói hosting
                        SoLuong = r.SoLuong,
                        SoNam = r.SoNam,
                        DonGia = r.DonGia
                    }).ToList();

                // Xóa trắng danh sách tạm và nạp lại từ DB
                hoaDonChiTiet.Clear();
                foreach (var item in chiTiets)
                {
                    hoaDonChiTiet.Add(item);
                }

               
                BatTatChucNang();
            }
        }

        private void btnXacNhanBan_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu Hosting (nếu chọn)
            if (cboGoiHosting.SelectedValue != null)
            {
                var item = new DanhSachHoaDon_ChiTiet
                {
                    GoiHostingID = (int)cboGoiHosting.SelectedValue,
                    TenGoi = "Hosting: " + cboGoiHosting.Text,
                    SoLuong = (int)numSoLuong.Value,
                    SoNam = (int)numSoNam.Value,
                    DonGia = numDonGia.Value // Lấy từ ô đơn giá ní đang có
                };
                hoaDonChiTiet.Add(item); // Thêm phát là Grid tự hiện ThanhTien luôn
            }

            // 2. Lấy dữ liệu Tên miền (nếu chọn)
            if (cboTenMien.SelectedValue != null)
            {
                var item = new DanhSachHoaDon_ChiTiet
                {
                    TenGoi = "Tên miền: " + cboTenMien.Text,
                    SoLuong = 1,
                    SoNam = (int)numSoNam.Value,
                    DonGia = 200000 // Ví dụ đơn giá tên miền
                };
                hoaDonChiTiet.Add(item);
            }

            // Reset giao diện sau khi thêm giống thầy làm
            BatTatChucNang();

            // Xóa sạch lựa chọn để nhập món tiếp theo
            cboGoiHosting.SelectedIndex = -1;
            cboTenMien.SelectedIndex = -1;
            dataGridView.ResetBindings();
            BatTatChucNang();
        }
        
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                var item = (DanhSachHoaDon_ChiTiet)dataGridView.CurrentRow.DataBoundItem;
                hoaDonChiTiet.Remove(item);
                // Không cần tính lại tổng vì ThanhTien nằm trong mỗi dòng rồi
                BatTatChucNang();
            }
            MessageBox.Show("Đã xóa sản phẩm khỏi hóa đơn!");
        }

        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            if (hoaDonChiTiet.Count == 0) return;

            using (var db = new QLHTDbContext())
            {
                HoaDon hd = new HoaDon();
                hd.NhanVienID = (int)cboNhanVien.SelectedValue;
                hd.KhachHangID = (int)cboKhachHang.SelectedValue;
                hd.NgayLap = DateTime.Now;
                hd.TongTien = (decimal)(double)hoaDonChiTiet.Sum(x => x.ThanhTien);

                db.HoaDon.Add(hd);
                db.SaveChanges(); // Lưu để lấy ID hóa đơn

                foreach (var item in hoaDonChiTiet)
                {
                    var ct = new ChiTietHoaDon
                    {
                        HoaDonID = hd.ID,
                        GoiHostingID = item.GoiHostingID,
                        SoLuong = item.SoLuong,
                        SoNam = item.SoNam,
                        DonGia = item.DonGia
                    };
                    db.ChiTietHoaDon.Add(ct);
                }
                db.SaveChanges();
                MessageBox.Show("Đã lưu hóa đơn!");
                
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (hoaDonChiTiet.Count == 0)
            {
                MessageBox.Show("Grid đang trống, có gì đâu mà xuất ní ơi!", "Thông báo");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = "ChiTietDonHang.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var wb = new ClosedXML.Excel.XLWorkbook();
                    var ws = wb.Worksheets.Add("ChiTiet");

                    // Tạo tiêu đề cột cho chắc chắn
                    ws.Cell(1, 1).Value = "Dịch vụ";
                    ws.Cell(1, 2).Value = "Số lượng";
                    ws.Cell(1, 3).Value = "Số năm";
                    ws.Cell(1, 4).Value = "Đơn giá";
                    ws.Cell(1, 5).Value = "Thành tiền";

                    // Đổ dữ liệu thủ công để tránh lỗi DataTable không nhận thuộc tính get-only
                    for (int i = 0; i < hoaDonChiTiet.Count; i++)
                    {
                        ws.Cell(i + 2, 1).Value = hoaDonChiTiet[i].TenGoi;
                        ws.Cell(i + 2, 2).Value = hoaDonChiTiet[i].SoLuong;
                        ws.Cell(i + 2, 3).Value = hoaDonChiTiet[i].SoNam;
                        ws.Cell(i + 2, 4).Value = hoaDonChiTiet[i].DonGia;
                        ws.Cell(i + 2, 5).Value = hoaDonChiTiet[i].ThanhTien;
                    }

                    ws.Columns().AdjustToContents();
                    wb.SaveAs(sfd.FileName);
                    MessageBox.Show("Xuất file ngon lành rồi nhé!");
                }
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Workbook|*.xlsx" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (var wb = new ClosedXML.Excel.XLWorkbook(ofd.FileName))
                    {
                        var sheet = wb.Worksheet(1);
                        var rows = sheet.RangeUsed().RowsUsed().Skip(1);
                        int count = 0;

                        foreach (var row in rows)
                        {
                            string tenTim = row.Cell(1).GetValue<string>()?.Trim();
                            // Nếu file Excel ní xuất ra có chữ "Hosting: " ở đầu thì phải cắt nó đi để tìm trong DB
                            string tenGoc = tenTim.Replace("Hosting: ", "").Trim();

                            var hosting = context.GoiHosting.FirstOrDefault(h => h.TenGoi == tenGoc);

                            if (hosting != null)
                            {
                                var item = new DanhSachHoaDon_ChiTiet
                                {
                                    GoiHostingID = hosting.ID,
                                    TenGoi = "Hosting: " + hosting.TenGoi,
                                    SoLuong = row.Cell(2).GetValue<int>(),
                                    SoNam = row.Cell(3).GetValue<int>(),
                                    // CHỖ NÀY: Kiểm tra kỹ xem trong DB ní đặt là .Gia hay .DonGia
                                    DonGia = (decimal)hosting.DonGia
                                };
                                hoaDonChiTiet.Add(item);
                                count++;
                            }
                        }
                        // Ép Grid cập nhật lại từ BindingList
                        dataGridView.DataSource = null;
                        dataGridView.DataSource = hoaDonChiTiet;
                        BatTatChucNang();
                        MessageBox.Show($"Đã nạp {count} món. Nếu vẫn thấy trắng, ní kiểm tra lại cột TenGoi trong DB nha!");
                    }
                }
            }
        }
    }
}
