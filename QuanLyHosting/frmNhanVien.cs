using BCrypt.Net; // Thêm using cho BCrypt
using ClosedXML.Excel;
using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;


namespace QuanLyHosting
{
    public partial class frmNhanVien : Form
    {
        public frmNhanVien()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext();
        bool xuLyThem = false;
        int id = 0;

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            // BƯỚC QUAN TRỌNG: Dùng Select để chỉ lấy những gì cần hiện lên màn hình
            var dsHienThi = context.NhanVien
                .Select(x => new
                {
                    x.ID,
                    HoVaTen = x.HoVaTen,
                    DienThoai = x.DienThoai,
                    DiaChi = x.DiaChi,
                    TenDangNhap = x.TenDangNhap,
                    // Chuyển số 0, 1 thành chữ cho người dùng dễ đọc
                    QuyenHan = x.QuyenHan == 1 ? "Quản trị" : "Nhân viên"
                })
                .ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = dsHienThi;

            // Thiết lập cho DataGridView
            dataGridView.DataSource = bs;

            // Đổi tên tiêu đề cột cho tiếng Việt có dấu cho chuyên nghiệp
            dataGridView.Columns["HoVaTen"].HeaderText = "Họ và Tên";
            dataGridView.Columns["DienThoai"].HeaderText = "Điện thoại";
            dataGridView.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dataGridView.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            dataGridView.Columns["QuyenHan"].HeaderText = "Quyền hạn";

            // Ẩn cột ID nếu ní không muốn hiện
            if (dataGridView.Columns["ID"] != null) dataGridView.Columns["ID"].Visible = false;

            // Binding dữ liệu ngược lại TextBox (để click vào dòng là hiện lên ô nhập)
            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bs, "HoVaTen", false, DataSourceUpdateMode.Never);

            // Nạp lại danh sách vào ComboBox (đảm bảo không bị trống)
            if (cboQuyenHan.Items.Count == 0)
            {
                cboQuyenHan.Items.Add("Quản trị");
                cboQuyenHan.Items.Add("Nhân viên");
            }
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtTenDangNhap.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboQuyenHan.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        private void LoadNhanVien()
        {
            // Tạo context mới để đảm bảo dữ liệu luôn mới nhất
            using (var db = new QLHTDbContext())
            {
                var ds = db.NhanVien.Select(x => new
                {
                    Mã = x.ID,
                    Họ_Tên = x.HoVaTen,
                    SĐT = x.DienThoai,
                    Địa_Chỉ = x.DiaChi,
                    Tài_Khoản = x.TenDangNhap,
                    Quyền = x.QuyenHan == 1 ? "Quản trị" : "Nhân viên"
                }).ToList();

                BindingSource bs = new BindingSource();
                bs.DataSource = ds;
                dataGridView.DataSource = bs;

                // Làm mới Binding cho các TextBox
                txtHoVaTen.DataBindings.Clear();
                txtHoVaTen.DataBindings.Add("Text", bs, "Họ_Tên", false, DataSourceUpdateMode.Never);
                // Tương tự cho các ô khác nếu ní muốn...
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true; // Phải có dòng này thì nút Lưu mới biết là đang Thêm mới
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.SelectedIndex = 0;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                NhanVien nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    context.NhanVien.Remove(nv);
                }
                context.SaveChanges();
                frmNhanVien_Load(sender, e);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {

            if (!KiemTraDuLieu()) return;
            // 1. Kiểm tra trống
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
                MessageBox.Show("Vui lòng nhập họ tên!", "Lỗi");
            else if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Lỗi");
            else if (cboQuyenHan.SelectedIndex == -1) // Kiểm tra chưa chọn ComboBox
                MessageBox.Show("Vui lòng chọn quyền hạn!", "Lỗi");
            else
            {
                try
                {
                    if (xuLyThem)
                    {
                        if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                            MessageBox.Show("Vui lòng nhập mật khẩu!", "Lỗi");
                        else
                        {
                            // Nếu chữ NhanVien vẫn đỏ, ní thêm namespace vào: QuanLyHosting.Data.NhanVien
                            NhanVien nv = new NhanVien();
                            nv.HoVaTen = txtHoVaTen.Text;
                            nv.DienThoai = txtDienThoai.Text;
                            nv.DiaChi = txtDiaChi.Text;
                            nv.TenDangNhap = txtTenDangNhap.Text;

                            // Mã hóa mật khẩu (Nhớ cài Nuget BCrypt.Net-Next)
                            nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text);

                            // Gán 1 cho dòng đầu (Admin), 0 cho dòng sau (User)
                            nv.QuyenHan = (cboQuyenHan.SelectedIndex == 0) ? 1 : 0;

                            context.NhanVien.Add(nv);
                            context.SaveChanges();
                        }
                    }
                    else // Trường hợp SỬA
                    {
                        var nv = context.NhanVien.Find(id);
                        if (nv != null)
                        {
                            nv.HoVaTen = txtHoVaTen.Text;
                            nv.DienThoai = txtDienThoai.Text;
                            nv.DiaChi = txtDiaChi.Text;
                            nv.TenDangNhap = txtTenDangNhap.Text;
                            nv.QuyenHan = (cboQuyenHan.SelectedIndex == 0) ? 1 : 0;

                            if (!string.IsNullOrEmpty(txtMatKhau.Text))
                            {
                                // Nếu có nhập mật khẩu mới thì mới mã hóa và lưu
                                nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text);
                            }
                            // Nếu không nhập mật khẩu mới, EF sẽ tự giữ nguyên mật khẩu cũ trong DB

                            context.NhanVien.Update(nv);
                            context.SaveChanges();
                        }
                    }
                    frmNhanVien_Load(sender, e);
                    MessageBox.Show("Lưu thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNhanVien_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        bool KiemTraDuLieu()
        {

            // Họ tên
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên", "Lỗi");
                txtHoVaTen.Focus();
                return false;
            }
            // SĐT
            if (!string.IsNullOrWhiteSpace(txtDienThoai.Text))
            {
                string pattern = @"^\d{10}$"; // Giả sử SĐT phải là 10 chữ số
                if (!Regex.IsMatch(txtDienThoai.Text, pattern))
                {
                    MessageBox.Show("Số điện thoại không hợp lệ. Vui lòng nhập 10 chữ số.", "Lỗi");
                    txtDienThoai.Focus();
                    return false;
                }
            }
            // Địa chỉ
            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ", "Lỗi");
                txtDiaChi.Focus();
                return false;
            }
            return true;
            //Email
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!Regex.IsMatch(txtEmail.Text, emailPattern))
                {
                    MessageBox.Show("Email không hợp lệ. Vui lòng nhập đúng định dạng email.", "Lỗi");
                    txtEmail.Focus();
                    return false;
                }
            }
        }

        private void txtSDT_TextChanged(object sender, KeyPressEventArgs e)
        {

        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {


        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        using (var wb = new XLWorkbook(ofd.FileName))
                        {
                            var rows = wb.Worksheet(1).RangeUsed().RowsUsed().Skip(1);
                            int count = 0;

                            foreach (var row in rows)
                            {
                                try
                                {
                                    if (row.Cell(2).IsEmpty()) continue;

                                    string hoTen = row.Cell(2).GetValue<string>()?.Trim();
                                    string sdt = row.Cell(3).GetValue<string>()?.Trim();
                                    string diaChi = row.Cell(4).GetValue<string>()?.Trim();
                                    string email = row.Cell(5).GetValue<string>()?.Trim();
                                    string tenDN = row.Cell(5).GetValue<string>()?.Trim();
                                    string quyenChu = row.Cell(6).GetValue<string>()?.Trim();

                                    // Kiểm tra trùng Tên đăng nhập
                                    if (!context.NhanVien.Any(x => x.TenDangNhap == tenDN))
                                    {
                                        NhanVien nv = new NhanVien
                                        {
                                            HoVaTen = hoTen,
                                            DienThoai = sdt,
                                            DiaChi = diaChi,
                                            TenDangNhap = tenDN,
                                            Email = "", // Không có trong Excel thì để trống
                                            MatKhau = BCrypt.Net.BCrypt.HashPassword("123"), // Mật khẩu mặc định
                                            QuyenHan = (quyenChu == "Quản trị") ? 1 : 0
                                        };
                                        context.NhanVien.Add(nv);
                                        count++;
                                    }
                                }
                                catch { continue; }
                            }
                            context.SaveChanges();
                            MessageBox.Show($"Đã nhập thành công {count} nhân viên!");
                            frmNhanVien_Load(sender, e);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi nhập file: " + ex.Message); }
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
                        // Thiết kế 6 cột chuẩn bài
                        table.Columns.Add("ID", typeof(int));
                        table.Columns.Add("Họ Tên", typeof(string));
                        table.Columns.Add("Điện thoại", typeof(string));
                        table.Columns.Add("Địa chỉ", typeof(string));
                        table.Columns.Add("Tên đăng nhập", typeof(string));
                        table.Columns.Add("Email", typeof(string));
                        table.Columns.Add("Quyền hạn", typeof(string));

                        var ds = context.NhanVien.ToList();
                        foreach (var nv in ds)
                        {
                            // Chuyển số 1/0 thành chữ cho người ta dễ đọc
                            string quyen = nv.QuyenHan == 1 ? "Quản trị" : "Nhân viên";

                            // CHỖ NÀY QUAN TRỌNG: Chỉ add đúng 6 giá trị tương ứng 6 cột trên
                            table.Rows.Add(nv.ID, nv.HoVaTen, nv.DienThoai, nv.DiaChi, nv.TenDangNhap, quyen);
                        }

                        using (var wb = new XLWorkbook())
                        {
                            wb.Worksheets.Add(table, "NhanVien").Columns().AdjustToContents();
                            wb.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Xuất danh sách nhân viên thành công rồi nhé ní!");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xuất file: " + ex.Message); }
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
