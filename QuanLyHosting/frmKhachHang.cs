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
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
        }

        QLHTDbContext context = new QLHTDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        int id; // Lấy mã khách hàng (dùng cho Sửa và Xóa)

        // Hàm bật tắt các ô nhập liệu
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtEmail.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            // BƯỚC 1: Khóa chặt, không cho tự đẻ cột mới (Phải để dòng này ĐẦU TIÊN)
            dataGridView.AutoGenerateColumns = false;

            // BƯỚC 2: Lấy dữ liệu
            var dsKH = context.KhachHang.Select(k => new
            {
                ID = k.ID, // Dữ liệu tên là ID
                HoVaTen = k.HoVaTen,
                DienThoai = k.DienThoai,
                Email = k.Email
            }).ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = dsKH;

            // BƯỚC 3: Gán dữ liệu vào Grid (Lúc này nó sẽ chui vào đúng DataPropertyName ní đã đặt)
            dataGridView.DataSource = bs;

            // BƯỚC 4: Binding lên TextBox
            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bs, "HoVaTen", false, DataSourceUpdateMode.Never);

            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bs, "DienThoai", false, DataSourceUpdateMode.Never);

            txtEmail.DataBindings.Clear();
            txtEmail.DataBindings.Add("Text", bs, "Email", false, DataSourceUpdateMode.Never);
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            xuLyThem = true; // CỰC KỲ QUAN TRỌNG
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtEmail.Clear();
            txtHoVaTen.Focus();
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                // Phải dùng "colID" mới đúng cái Name ní vừa đặt ở Bước 1
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value);

                xuLyThem = false;
                BatTatChucNang(true);
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value.ToString());
                KhachHang kh = context.KhachHang.Find(id);
                if (kh != null)
                {
                    context.KhachHang.Remove(kh);
                }
                context.SaveChanges();
                frmKhachHang_Load(sender, e);
            }
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo");
                return;
            }

            if (xuLyThem)
            {
                KhachHang kh = new KhachHang
                {
                    HoVaTen = txtHoVaTen.Text,
                    DienThoai = txtDienThoai.Text,
                    Email = txtEmail.Text
                };
                context.KhachHang.Add(kh);
            }
            else
            {
                var kh = context.KhachHang.Find(id);
                if (kh != null)
                {
                    kh.HoVaTen = txtHoVaTen.Text;
                    kh.DienThoai = txtDienThoai.Text;
                    kh.Email = txtEmail.Text;
                }
            }

            context.SaveChanges();
            MessageBox.Show("Đã lưu thành công!", "Thông báo");
            frmKhachHang_Load(sender, e); // Load lại để cập nhật GridView
        }

        private void btnHuyBo_Click_1(object sender, EventArgs e)
        {
            frmKhachHang_Load(sender, e);
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        DataTable table = new DataTable();
                        // Tạo 4 cột khớp với form
                        table.Columns.Add("ID", typeof(int));
                        table.Columns.Add("Họ và Tên", typeof(string));
                        table.Columns.Add("Điện thoại", typeof(string));
                        table.Columns.Add("Email", typeof(string));

                        var ds = context.KhachHang.ToList();
                        foreach (var kh in ds)
                        {
                            table.Rows.Add(kh.ID, kh.HoVaTen, kh.DienThoai, kh.Email);
                        }

                        using (var wb = new ClosedXML.Excel.XLWorkbook())
                        {
                            wb.Worksheets.Add(table, "KhachHang").Columns().AdjustToContents();
                            wb.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Xuất danh sách khách hàng thành công!", "Thông báo");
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
                            var rows = sheet.RangeUsed().RowsUsed().Skip(1);
                            int count = 0;

                            foreach (var row in rows)
                            {
                                try
                                {
                                    if (row.Cell(2).IsEmpty()) continue; // Bỏ qua nếu tên trống

                                    string hoTen = row.Cell(2).GetValue<string>()?.Trim();
                                    string sdt = row.Cell(3).GetValue<string>()?.Trim();
                                    string email = row.Cell(4).GetValue<string>()?.Trim();

                                    // Kiểm tra trùng SĐT trước khi thêm
                                    if (!context.KhachHang.Any(x => x.DienThoai == sdt))
                                    {
                                        KhachHang kh = new KhachHang
                                        {
                                            HoVaTen = hoTen,
                                            DienThoai = sdt,
                                            Email = email
                                        };
                                        context.KhachHang.Add(kh);
                                        count++;
                                    }
                                }
                                catch { continue; }
                            }
                            context.SaveChanges();
                            MessageBox.Show($"Đã nhập thành công {count} khách hàng mới!", "Thông báo");
                            frmKhachHang_Load(sender, e); // Load lại danh sách
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }
    }

}
