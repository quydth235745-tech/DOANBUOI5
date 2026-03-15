namespace QuanLyHosting
{
    partial class frmGoiHosting
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            colIDHosting = new DataGridViewTextBoxColumn();
            TenLoai = new DataGridViewTextBoxColumn();
            TenNhaCungCap = new DataGridViewTextBoxColumn();
            TenGoi = new DataGridViewTextBoxColumn();
            DungLuong = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            HinhAnh = new DataGridViewImageColumn();
            btnXoay = new Button();
            btnDoiAnh = new Button();
            picHinhAnh = new PictureBox();
            numDonGia = new NumericUpDown();
            numDungLuong = new NumericUpDown();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            cboNhaCungCap = new ComboBox();
            cboLoaiHosting = new ComboBox();
            label3 = new Label();
            txtMoTa = new TextBox();
            label2 = new Label();
            txtTenGoi = new TextBox();
            btnXuat = new Button();
            btnNhap = new Button();
            btnTimKiem = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtBangThong = new TextBox();
            label7 = new Label();
            btnLuu = new Button();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDungLuong).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Dock = DockStyle.Top;
            groupBox2.Location = new Point(0, 325);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1443, 600);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách sản phẩm";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { colIDHosting, TenLoai, TenNhaCungCap, TenGoi, DungLuong, DonGia, HinhAnh });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(3, 23);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(1437, 574);
            dataGridView.TabIndex = 0;
            dataGridView.CellContentClick += dataGridView_CellContentClick;
            dataGridView.CellFormatting += dataGridView_CellFormatting;
            dataGridView.DataError += dataGridView_DataError;
            // 
            // colIDHosting
            // 
            colIDHosting.DataPropertyName = "ID";
            colIDHosting.FillWeight = 58.23354F;
            colIDHosting.HeaderText = "ID";
            colIDHosting.MinimumWidth = 6;
            colIDHosting.Name = "colIDHosting";
            colIDHosting.Resizable = DataGridViewTriState.True;
            // 
            // TenLoai
            // 
            TenLoai.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            TenLoai.DataPropertyName = "TenLoai";
            TenLoai.FillWeight = 95.83384F;
            TenLoai.HeaderText = "Phân loại";
            TenLoai.MinimumWidth = 6;
            TenLoai.Name = "TenLoai";
            // 
            // TenNhaCungCap
            // 
            TenNhaCungCap.DataPropertyName = "TenNhaCungCap";
            TenNhaCungCap.FillWeight = 125.947128F;
            TenNhaCungCap.HeaderText = "Nhà cung cấp";
            TenNhaCungCap.MinimumWidth = 6;
            TenNhaCungCap.Name = "TenNhaCungCap";
            // 
            // TenGoi
            // 
            TenGoi.DataPropertyName = "TenGoi";
            TenGoi.FillWeight = 125.947128F;
            TenGoi.HeaderText = "Tên Gói";
            TenGoi.MinimumWidth = 6;
            TenGoi.Name = "TenGoi";
            // 
            // DungLuong
            // 
            DungLuong.DataPropertyName = "DungLuong";
            DungLuong.FillWeight = 106.672188F;
            DungLuong.HeaderText = "Dung Lượng";
            DungLuong.MinimumWidth = 6;
            DungLuong.Name = "DungLuong";
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            DonGia.FillWeight = 106.672188F;
            DonGia.HeaderText = "Đơn Giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            // 
            // HinhAnh
            // 
            HinhAnh.DataPropertyName = "HinhAnh";
            HinhAnh.FillWeight = 106.672188F;
            HinhAnh.HeaderText = "Hình Ảnh";
            HinhAnh.MinimumWidth = 6;
            HinhAnh.Name = "HinhAnh";
            HinhAnh.Resizable = DataGridViewTriState.True;
            HinhAnh.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // btnXoay
            // 
            btnXoay.BackColor = Color.LightGray;
            btnXoay.Font = new Font("Times New Roman", 12F);
            btnXoay.Location = new Point(1279, 114);
            btnXoay.Name = "btnXoay";
            btnXoay.Size = new Size(153, 41);
            btnXoay.TabIndex = 31;
            btnXoay.Text = "Xoay Ảnh";
            btnXoay.UseVisualStyleBackColor = false;
            btnXoay.Click += btnXoay_Click;
            // 
            // btnDoiAnh
            // 
            btnDoiAnh.BackColor = Color.LightGray;
            btnDoiAnh.Font = new Font("Times New Roman", 12F);
            btnDoiAnh.Location = new Point(1279, 41);
            btnDoiAnh.Name = "btnDoiAnh";
            btnDoiAnh.Size = new Size(153, 41);
            btnDoiAnh.TabIndex = 30;
            btnDoiAnh.Text = "Đổi ảnh.....";
            btnDoiAnh.UseVisualStyleBackColor = false;
            btnDoiAnh.Click += btnDoiAnh_Click;
            // 
            // picHinhAnh
            // 
            picHinhAnh.Location = new Point(1027, 26);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(189, 218);
            picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picHinhAnh.TabIndex = 29;
            picHinhAnh.TabStop = false;
            // 
            // numDonGia
            // 
            numDonGia.Location = new Point(697, 138);
            numDonGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(245, 27);
            numDonGia.TabIndex = 28;
            numDonGia.ThousandsSeparator = true;
            // 
            // numDungLuong
            // 
            numDungLuong.Location = new Point(697, 41);
            numDungLuong.Maximum = new decimal(new int[] { 1215752192, 23, 0, 0 });
            numDungLuong.Name = "numDungLuong";
            numDungLuong.Size = new Size(245, 27);
            numDungLuong.TabIndex = 27;
            numDungLuong.ThousandsSeparator = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F);
            label6.Location = new Point(560, 140);
            label6.Name = "label6";
            label6.Size = new Size(112, 22);
            label6.TabIndex = 26;
            label6.Text = "Đơn Giá (*):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F);
            label5.Location = new Point(560, 41);
            label5.Name = "label5";
            label5.Size = new Size(136, 22);
            label5.TabIndex = 25;
            label5.Text = "Dung lượng (*):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F);
            label4.Location = new Point(11, 91);
            label4.Name = "label4";
            label4.Size = new Size(150, 22);
            label4.TabIndex = 24;
            label4.Text = "Nhà cung cấp (*):";
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(170, 89);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(371, 28);
            cboNhaCungCap.TabIndex = 23;
            // 
            // cboLoaiHosting
            // 
            cboLoaiHosting.FormattingEnabled = true;
            cboLoaiHosting.Location = new Point(170, 40);
            cboLoaiHosting.Name = "cboLoaiHosting";
            cboLoaiHosting.Size = new Size(371, 28);
            cboLoaiHosting.TabIndex = 22;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F);
            label3.Location = new Point(11, 143);
            label3.Name = "label3";
            label3.Size = new Size(114, 22);
            label3.TabIndex = 13;
            label3.Text = "Tên Gói (*) :";
            // 
            // txtMoTa
            // 
            txtMoTa.Font = new Font("Times New Roman", 12F);
            txtMoTa.Location = new Point(170, 185);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(809, 34);
            txtMoTa.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F);
            label2.Location = new Point(11, 188);
            label2.Name = "label2";
            label2.Size = new Size(74, 22);
            label2.TabIndex = 11;
            label2.Text = "Mô Tả :";
            // 
            // txtTenGoi
            // 
            txtTenGoi.Font = new Font("Times New Roman", 12F);
            txtTenGoi.Location = new Point(170, 131);
            txtTenGoi.Multiline = true;
            txtTenGoi.Name = "txtTenGoi";
            txtTenGoi.Size = new Size(371, 34);
            txtTenGoi.TabIndex = 21;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.LightGray;
            btnXuat.Font = new Font("Times New Roman", 12F);
            btnXuat.Location = new Point(1013, 265);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(112, 41);
            btnXuat.TabIndex = 10;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.BackColor = Color.LightGray;
            btnNhap.Font = new Font("Times New Roman", 12F);
            btnNhap.Location = new Point(1149, 265);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(112, 41);
            btnNhap.TabIndex = 9;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = false;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.LightGray;
            btnTimKiem.Font = new Font("Times New Roman", 12F);
            btnTimKiem.Location = new Point(867, 265);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(112, 41);
            btnTimKiem.TabIndex = 8;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.LightGray;
            btnThoat.Font = new Font("Times New Roman", 12F);
            btnThoat.Location = new Point(732, 265);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(112, 41);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click_1;
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = Color.LightGray;
            btnHuyBo.Font = new Font("Times New Roman", 12F);
            btnHuyBo.Location = new Point(598, 265);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(112, 41);
            btnHuyBo.TabIndex = 6;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click_1;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LightGray;
            btnXoa.Font = new Font("Times New Roman", 12F);
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(336, 265);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 41);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click_1;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.LightGray;
            btnSua.Font = new Font("Times New Roman", 12F);
            btnSua.Location = new Point(204, 265);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 41);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click_1;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.LightGray;
            btnThem.Font = new Font("Times New Roman", 12F);
            btnThem.Location = new Point(70, 265);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 41);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F);
            label1.Location = new Point(11, 46);
            label1.Name = "label1";
            label1.Size = new Size(123, 22);
            label1.TabIndex = 0;
            label1.Text = "Phân Loại (*):";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtBangThong);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(btnXoay);
            groupBox1.Controls.Add(btnDoiAnh);
            groupBox1.Controls.Add(picHinhAnh);
            groupBox1.Controls.Add(numDonGia);
            groupBox1.Controls.Add(numDungLuong);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cboNhaCungCap);
            groupBox1.Controls.Add(cboLoaiHosting);
            groupBox1.Controls.Add(txtTenGoi);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtMoTa);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1443, 325);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin gói hosting";
            // 
            // txtBangThong
            // 
            txtBangThong.Font = new Font("Times New Roman", 12F);
            txtBangThong.Location = new Point(697, 86);
            txtBangThong.Multiline = true;
            txtBangThong.Name = "txtBangThong";
            txtBangThong.Size = new Size(245, 34);
            txtBangThong.TabIndex = 33;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F);
            label7.Location = new Point(560, 89);
            label7.Name = "label7";
            label7.Size = new Size(133, 22);
            label7.TabIndex = 32;
            label7.Text = "Băng Thông(*):";
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.LightGray;
            btnLuu.Font = new Font("Times New Roman", 12F);
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(467, 265);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(112, 41);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click_1;
            // 
            // frmGoiHosting
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1443, 930);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmGoiHosting";
            Text = "Gói Hosting";
            Load += frmGoiHosting_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDungLuong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dataGridView;
        private Button btnXoay;
        private Button btnDoiAnh;
        private PictureBox picHinhAnh;
        private NumericUpDown numDonGia;
        private NumericUpDown numDungLuong;
        private Label label6;
        private Label label5;
        private Label label4;
        private ComboBox cboNhaCungCap;
        private ComboBox cboLoaiHosting;
        private Label label3;
        private TextBox txtMoTa;
        private Label label2;
        private TextBox txtTenGoi;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Label label1;
        private GroupBox groupBox1;
        private Button btnLuu;
        private DataGridViewTextBoxColumn colIDHosting;
        private DataGridViewTextBoxColumn TenLoai;
        private DataGridViewTextBoxColumn TenNhaCungCap;
        private DataGridViewTextBoxColumn TenGoi;
        private DataGridViewTextBoxColumn DungLuong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewImageColumn HinhAnh;
        private Label label7;
        private TextBox txtBangThong;
    }
}