namespace QuanLyHosting
{
    partial class frmHoaDon_ChiTiet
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
            btnXuatExcel = new Button();
            btnThoat = new Button();
            btnInHoaDon = new Button();
            btnLuuHoaDon = new Button();
            btnXoa = new Button();
            btnXacNhanBan = new Button();
            cboGoiHosting = new ComboBox();
            label4 = new Label();
            numDonGia = new NumericUpDown();
            groupBox1 = new GroupBox();
            txtGhiChuHoaDon = new TextBox();
            label2 = new Label();
            cboNhanVien = new ComboBox();
            label1 = new Label();
            cboKhachHang = new ComboBox();
            label6 = new Label();
            numSoLuong = new NumericUpDown();
            label3 = new Label();
            btnNhap = new Button();
            groupBox2 = new GroupBox();
            numericUpDown2 = new NumericUpDown();
            label9 = new Label();
            numSoNam = new NumericUpDown();
            label8 = new Label();
            cboTenMien = new ComboBox();
            label7 = new Label();
            label5 = new Label();
            dataGridView = new DataGridView();
            STT = new DataGridViewTextBoxColumn();
            TenGoi = new DataGridViewTextBoxColumn();
            TenMien = new DataGridViewTextBoxColumn();
            SoNam = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoNam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Font = new Font("Times New Roman", 12F);
            btnXuatExcel.Location = new Point(875, 859);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(129, 47);
            btnXuatExcel.TabIndex = 29;
            btnXuatExcel.Text = "Xuất Excel...";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Times New Roman", 12F);
            btnThoat.ForeColor = Color.Red;
            btnThoat.Location = new Point(732, 860);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(108, 46);
            btnThoat.TabIndex = 28;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.Font = new Font("Times New Roman", 12F);
            btnInHoaDon.ForeColor = Color.Black;
            btnInHoaDon.Location = new Point(490, 860);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(194, 46);
            btnInHoaDon.TabIndex = 27;
            btnInHoaDon.Text = "In hóa đơn";
            btnInHoaDon.UseVisualStyleBackColor = true;
            btnInHoaDon.Click += btnInHoaDon_Click;
            // 
            // btnLuuHoaDon
            // 
            btnLuuHoaDon.Font = new Font("Times New Roman", 12F);
            btnLuuHoaDon.ForeColor = Color.Blue;
            btnLuuHoaDon.Location = new Point(264, 860);
            btnLuuHoaDon.Name = "btnLuuHoaDon";
            btnLuuHoaDon.Size = new Size(194, 46);
            btnLuuHoaDon.TabIndex = 26;
            btnLuuHoaDon.Text = "Lưu hóa đơn";
            btnLuuHoaDon.UseVisualStyleBackColor = true;
            btnLuuHoaDon.Click += btnLuuHoaDon_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(1307, 111);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(77, 58);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXacNhanBan
            // 
            btnXacNhanBan.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnXacNhanBan.Location = new Point(1128, 111);
            btnXacNhanBan.Name = "btnXacNhanBan";
            btnXacNhanBan.Size = new Size(147, 58);
            btnXacNhanBan.TabIndex = 35;
            btnXacNhanBan.Text = "Xác nhận bán";
            btnXacNhanBan.UseVisualStyleBackColor = true;
            btnXacNhanBan.Click += btnXacNhanBan_Click;
            // 
            // cboGoiHosting
            // 
            cboGoiHosting.FormattingEnabled = true;
            cboGoiHosting.Location = new Point(93, 77);
            cboGoiHosting.Name = "cboGoiHosting";
            cboGoiHosting.Size = new Size(308, 28);
            cboGoiHosting.TabIndex = 34;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F);
            label4.Location = new Point(93, 37);
            label4.Name = "label4";
            label4.Size = new Size(140, 22);
            label4.TabIndex = 33;
            label4.Text = "Gói Hosting (*):";
            // 
            // numDonGia
            // 
            numDonGia.Location = new Point(545, 76);
            numDonGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(216, 27);
            numDonGia.TabIndex = 32;
            numDonGia.ThousandsSeparator = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtGhiChuHoaDon);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cboKhachHang);
            groupBox1.Controls.Add(label6);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1443, 138);
            groupBox1.TabIndex = 23;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hóa đơn";
            // 
            // txtGhiChuHoaDon
            // 
            txtGhiChuHoaDon.Font = new Font("Times New Roman", 12F);
            txtGhiChuHoaDon.Location = new Point(194, 92);
            txtGhiChuHoaDon.Multiline = true;
            txtGhiChuHoaDon.Name = "txtGhiChuHoaDon";
            txtGhiChuHoaDon.Size = new Size(1218, 34);
            txtGhiChuHoaDon.TabIndex = 26;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F);
            label2.Location = new Point(30, 95);
            label2.Name = "label2";
            label2.Size = new Size(146, 22);
            label2.TabIndex = 25;
            label2.Text = "Ghi chú hóa đơn:";
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(194, 40);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(411, 28);
            cboNhanVien.TabIndex = 24;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F);
            label1.Location = new Point(30, 42);
            label1.Name = "label1";
            label1.Size = new Size(126, 22);
            label1.TabIndex = 23;
            label1.Text = "Nhân Viên (*):";
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(910, 42);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(425, 28);
            cboKhachHang.TabIndex = 22;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F);
            label6.Location = new Point(751, 44);
            label6.Name = "label6";
            label6.Size = new Size(140, 22);
            label6.TabIndex = 21;
            label6.Text = "Khách Hàng (*):";
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(875, 76);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(214, 27);
            numSoLuong.TabIndex = 31;
            numSoLuong.ThousandsSeparator = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F);
            label3.Location = new Point(545, 36);
            label3.Name = "label3";
            label3.Size = new Size(107, 22);
            label3.TabIndex = 30;
            label3.Text = "Đơn giá (*):";
            // 
            // btnNhap
            // 
            btnNhap.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNhap.Location = new Point(1026, 859);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(104, 47);
            btnNhap.TabIndex = 30;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(numericUpDown2);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(numSoNam);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(cboTenMien);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnXacNhanBan);
            groupBox2.Controls.Add(cboGoiHosting);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(numDonGia);
            groupBox2.Controls.Add(numSoLuong);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label5);
            groupBox2.Dock = DockStyle.Top;
            groupBox2.Location = new Point(0, 138);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1443, 235);
            groupBox2.TabIndex = 24;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết hóa đơn";
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(547, 172);
            numericUpDown2.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(214, 27);
            numericUpDown2.TabIndex = 41;
            numericUpDown2.ThousandsSeparator = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F);
            label9.Location = new Point(545, 131);
            label9.Name = "label9";
            label9.Size = new Size(107, 22);
            label9.TabIndex = 40;
            label9.Text = "Đơn giá (*):";
            // 
            // numSoNam
            // 
            numSoNam.Location = new Point(875, 170);
            numSoNam.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoNam.Name = "numSoNam";
            numSoNam.Size = new Size(214, 27);
            numSoNam.TabIndex = 39;
            numSoNam.ThousandsSeparator = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F);
            label8.Location = new Point(873, 129);
            label8.Name = "label8";
            label8.Size = new Size(107, 22);
            label8.TabIndex = 38;
            label8.Text = "Số Năm (*):";
            // 
            // cboTenMien
            // 
            cboTenMien.FormattingEnabled = true;
            cboTenMien.Location = new Point(93, 172);
            cboTenMien.Name = "cboTenMien";
            cboTenMien.Size = new Size(308, 28);
            cboTenMien.TabIndex = 37;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F);
            label7.Location = new Point(93, 132);
            label7.Name = "label7";
            label7.Size = new Size(120, 22);
            label7.TabIndex = 36;
            label7.Text = "Tên Miền (*):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F);
            label5.Location = new Point(873, 35);
            label5.Name = "label5";
            label5.Size = new Size(116, 22);
            label5.TabIndex = 29;
            label5.Text = "Số lượng (*):";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { STT, TenGoi, TenMien, SoNam, DonGia, SoLuong, ThanhTien });
            dataGridView.Dock = DockStyle.Top;
            dataGridView.Location = new Point(0, 373);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(1443, 466);
            dataGridView.TabIndex = 25;
            // 
            // STT
            // 
            STT.DataPropertyName = "ID";
            STT.FillWeight = 37.4331551F;
            STT.HeaderText = "ID";
            STT.MinimumWidth = 6;
            STT.Name = "STT";
            // 
            // TenGoi
            // 
            TenGoi.DataPropertyName = "TenGoi";
            TenGoi.FillWeight = 110.4278F;
            TenGoi.HeaderText = "Tên Gói Hosting";
            TenGoi.MinimumWidth = 6;
            TenGoi.Name = "TenGoi";
            // 
            // TenMien
            // 
            TenMien.DataPropertyName = "TenMien";
            TenMien.FillWeight = 110.4278F;
            TenMien.HeaderText = "Tên Miền";
            TenMien.MinimumWidth = 6;
            TenMien.Name = "TenMien";
            // 
            // SoNam
            // 
            SoNam.DataPropertyName = "SoNam";
            SoNam.FillWeight = 110.4278F;
            SoNam.HeaderText = "Số năm";
            SoNam.MinimumWidth = 6;
            SoNam.Name = "SoNam";
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            DonGia.FillWeight = 110.4278F;
            DonGia.HeaderText = "Đơn giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.FillWeight = 110.4278F;
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            ThanhTien.FillWeight = 110.4278F;
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            // 
            // frmHoaDon_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1443, 930);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnThoat);
            Controls.Add(btnInHoaDon);
            Controls.Add(btnLuuHoaDon);
            Controls.Add(btnNhap);
            Controls.Add(dataGridView);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmHoaDon_ChiTiet";
            Text = "Hóa Đơn Chi Tiết";
            Load += frmHoaDon_ChiTiet_Load;
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoNam).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnXuatExcel;
        private Button btnThoat;
        private Button btnInHoaDon;
        private Button btnLuuHoaDon;
        private Button btnXoa;
        private Button btnXacNhanBan;
        private ComboBox cboGoiHosting;
        private Label label4;
        private NumericUpDown numDonGia;
        private GroupBox groupBox1;
        private TextBox txtGhiChuHoaDon;
        private Label label2;
        private ComboBox cboNhanVien;
        private Label label1;
        private ComboBox cboKhachHang;
        private Label label6;
        private NumericUpDown numSoLuong;
        private Label label3;
        private Button btnNhap;
        private GroupBox groupBox2;
        private ComboBox cboTenMien;
        private Label label7;
        private Label label5;
        private DataGridView dataGridView;
        private NumericUpDown numericUpDown2;
        private Label label9;
        private NumericUpDown numSoNam;
        private Label label8;
        private DataGridViewTextBoxColumn STT;
        private DataGridViewTextBoxColumn TenGoi;
        private DataGridViewTextBoxColumn TenMien;
        private DataGridViewTextBoxColumn SoNam;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn ThanhTien;
    }
}