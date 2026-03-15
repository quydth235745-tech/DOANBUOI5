using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ClosedXML.Excel; // Thêm using cho ClosedXML

namespace QuanLyHosting
{
    public partial class frmLoaiHosting : Form
    {
        public frmLoaiHosting()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không?
        int id;
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenLoai.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmLoaiHosting_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            // Sử dụng Select để chỉ lấy ID và TenLoai, tránh dư cột GoiHostings
            var dsLoai = context.LoaiHosting
                        .Select(x => new { x.ID, x.TenLoai })
                        .ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = dsLoai;

            txtTenLoai.DataBindings.Clear();
            txtTenLoai.DataBindings.Add("Text", bindingSource, "TenLoai", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;

            // Đặt tên cột cho đẹp
            if (dataGridView.Columns["ID"] != null) dataGridView.Columns["ID"].HeaderText = "Mã Loại";
            if (dataGridView.Columns["TenLoai"] != null) dataGridView.Columns["TenLoai"].HeaderText = "Tên Loại Hosting";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true; // Phải có dòng này thì nút Lưu mới biết là đang thêm mới
            BatTatChucNang(true);
            txtTenLoai.Clear();
            txtTenLoai.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa loại sản phẩm?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                LoaiHosting lht = context.LoaiHosting.Find(id);
                if (lht != null)
                {
                    context.LoaiHosting.Remove(lht);
                }
                context.SaveChanges();
                frmLoaiHosting_Load(sender, e);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                LoaiHosting lht = new LoaiHosting();
                lht.TenLoai = txtTenLoai.Text;
                context.LoaiHosting.Add(lht);
            }
            else
            {
                var lsp = context.LoaiHosting.Find(id);
                if (lsp != null)
                {
                    lsp.TenLoai = txtTenLoai.Text;
                    context.LoaiHosting.Update(lsp);
                }
            }

            context.SaveChanges(); // Lưu xuống DB
            MessageBox.Show("Đã lưu thành công!", "Thông báo");

            // Gọi lại Load để làm mới DataGridView và tắt các nút
            frmLoaiHosting_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmLoaiHosting_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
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
                            var sheet = wb.Worksheet(1); // Lấy sheet đầu tiên
                            var rows = sheet.RangeUsed().RowsUsed().Skip(1); // Bỏ qua dòng tiêu đề

                            foreach (var row in rows)
                            {
                                string tenLoai = row.Cell(2).Value.ToString(); // Giả sử cột 2 là Tên Loại

                                // Kiểm tra nếu chưa có thì mới thêm (tránh trùng tên)
                                if (!context.LoaiHosting.Any(x => x.TenLoai == tenLoai))
                                {
                                    context.LoaiHosting.Add(new LoaiHosting { TenLoai = tenLoai });
                                }
                            }
                            context.SaveChanges();
                            MessageBox.Show("Nhập dữ liệu từ Excel thành công!", "Thông báo");
                            frmLoaiHosting_Load(sender, e); // Load lại Grid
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
                        // Khai báo các cột tương ứng với bảng Loại Hosting
                        table.Columns.Add("ID", typeof(int));
                        table.Columns.Add("TenLoai", typeof(string));

                        // Lấy dữ liệu từ database
                        var dsLoai = context.LoaiHosting.ToList();
                        foreach (var item in dsLoai)
                        {
                            table.Rows.Add(item.ID, item.TenLoai);
                        }

                        // Dùng ClosedXML để tạo file Excel
                        using (var wb = new ClosedXML.Excel.XLWorkbook())
                        {
                            var sheet = wb.Worksheets.Add(table, "LoaiHosting");
                            sheet.Columns().AdjustToContents(); // Tự căn chỉnh độ rộng cột
                            wb.SaveAs(saveFileDialog.FileName);
                        }
                        MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
