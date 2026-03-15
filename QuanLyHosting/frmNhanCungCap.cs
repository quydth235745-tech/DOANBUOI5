using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ClosedXML.Excel; // Thêm thư viện ClosedXML để xuất Excel
namespace QuanLyHosting
{
    public partial class frmNhanCungCap : Form
    {
        public frmNhanCungCap()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext();
        bool xuLyThem = false;
        int id;

        // Hàm Load dữ liệu (Xuất ra GridView)
        private void LoadData()
        {
            var ds = context.NhaCungCap
                        .Select(x => new { x.ID, x.TenNhaCungCap })
                        .ToList();
            dataGridView.DataSource = ds;
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenNCC.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmNhanCungCap_Load(object sender, EventArgs e)
        {
            // 1. Tắt các chức năng nhập liệu khi mới mở Form (chưa nhấn Thêm/Sửa)
            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;

            try
            {
                // 2. Lấy dữ liệu từ CSDL thông qua Entity Framework
              
                var dsNhaCungCap = context.NhaCungCap
                                          .Select(n => new
                                          {
                                              n.ID,
                                              Ten_NCC = n.TenNhaCungCap,

                                          })
                                          .ToList();

                // 3. Sử dụng BindingSource để quản lý dữ liệu và đồng bộ với TextBox
                BindingSource binSource = new BindingSource();
                binSource.DataSource = dsNhaCungCap;

                // 4. Xóa các liên kết cũ và thiết lập liên kết mới cho TextBox
                txtTenNCC.DataBindings.Clear();


                // Binding dữ liệu từ BindingSource vào thuộc tính Text của TextBox
                txtTenNCC.DataBindings.Add("Text", binSource, "Ten_NCC", false, DataSourceUpdateMode.Never);


                // 5. Đổ dữ liệu vào DataGridView
                dataGridView.DataSource = binSource;

                // 6. Chỉnh sửa tiêu đề cột cho đẹp (Tùy chọn)
                if (dataGridView.Columns["ID"] != null) dataGridView.Columns["ID"].HeaderText = "Mã số";
                if (dataGridView.Columns["Ten_NCC"] != null) dataGridView.Columns["Ten_NCC"].HeaderText = "Tên nhà cung cấp";
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true); // Hàm bật tắt các control ní đã viết
            txtTenNCC.Clear();
            txtTenNCC.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            xuLyThem = false;
            BatTatChucNang(true);

            // Lấy ID từ dòng đang chọn
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa nhà cung cấp này?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int idXoa = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
                var ncc = context.NhaCungCap.Find(idXoa);

                if (ncc != null)
                {
                    context.NhaCungCap.Remove(ncc);
                    context.SaveChanges();
                    LoadData();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp!");
                return;
            }

            if (xuLyThem)
            {
                NhaCungCap ncc = new NhaCungCap();
                ncc.TenNhaCungCap = txtTenNCC.Text;

                context.NhaCungCap.Add(ncc);
            }
            else
            {
                var ncc = context.NhaCungCap.Find(id);
                if (ncc != null)
                {
                    ncc.TenNhaCungCap = txtTenNCC.Text;

                }
            }

            context.SaveChanges(); // Lưu xuống SQL
            MessageBox.Show("Đã lưu dữ liệu thành công!");
            BatTatChucNang(false);
            LoadData();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNhanCungCap_Load(sender, e); // Tải lại dữ liệu để reset form về trạng thái ban đầu
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (var wb = new ClosedXML.Excel.XLWorkbook(openFileDialog.FileName))
                        {
                            var sheet = wb.Worksheet(1);
                            var rows = sheet.RangeUsed().RowsUsed().Skip(1); // Bỏ qua dòng tiêu đề

                            foreach (var row in rows)
                            {
                                // Lấy tên từ cột số 2 trong file Excel
                                string tenNCC = row.Cell(2).Value.ToString().Trim();

                                if (!string.IsNullOrEmpty(tenNCC))
                                {
                                    // Kiểm tra nếu chưa có tên này trong DB thì mới thêm
                                    if (!context.NhaCungCap.Any(x => x.TenNhaCungCap == tenNCC))
                                    {
                                        context.NhaCungCap.Add(new NhaCungCap { TenNhaCungCap = tenNCC });
                                    }
                                }
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập dữ liệu Nhà cung cấp thành công!", "Thông báo");

                            // Gọi lại hàm Load để cập nhật Grid ngay lập tức
                            frmNhanCungCap_Load(sender, e);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nhập file: " + ex.Message);
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        DataTable table = new DataTable();
                        // Khai báo các cột khớp với bảng Nhà Cung Cấp của ní
                        table.Columns.Add("ID", typeof(int));
                        table.Columns.Add("TenNhaCungCap", typeof(string));

                        // Lấy dữ liệu từ database (nhớ đổi context cho đúng tên ní đặt)
                        var dsNhaCC = context.NhaCungCap.ToList();
                        foreach (var item in dsNhaCC)
                        {
                            table.Rows.Add(item.ID, item.TenNhaCungCap);
                        }

                        using (var wb = new ClosedXML.Excel.XLWorkbook())
                        {
                            var sheet = wb.Worksheets.Add(table, "NhaCungCap");
                            sheet.Columns().AdjustToContents();
                            wb.SaveAs(saveFileDialog.FileName);
                        }
                        MessageBox.Show("Xuất danh sách Nhà cung cấp thành công!", "Thông báo");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất file: " + ex.Message);
            }
        }
    }
}
