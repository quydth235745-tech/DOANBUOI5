namespace QuanLyHosting
{
    partial class frmNhanVien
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
            btnThem = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnLuu = new Button();
            btnHuyBo = new Button();
            btnThoat = new Button();
            groupBox3 = new GroupBox();
            label1 = new Label();
            txtEmail = new TextBox();
            btnTimKiem = new Button();
            btnXuat = new Button();
            btnNhap = new Button();
            txtMatKhau = new TextBox();
            txtTenDangNhap = new TextBox();
            cboQuyenHan = new ComboBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            txtDiaChi = new TextBox();
            txtDienThoai = new TextBox();
            txtHoVaTen = new TextBox();
            label7 = new Label();
            label5 = new Label();
            groupBox1 = new GroupBox();
            dataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            HovaTen = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            TenDangNhap = new DataGridViewTextBoxColumn();
            QuyenHan = new DataGridViewTextBoxColumn();
            groupBox3.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(224, 224, 224);
            btnThem.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnThem.Location = new Point(1109, 42);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(111, 44);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(224, 224, 224);
            btnXoa.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnXoa.Location = new Point(1109, 210);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(111, 44);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(224, 224, 224);
            btnSua.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnSua.Location = new Point(1109, 129);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(111, 44);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(224, 224, 224);
            btnLuu.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnLuu.Location = new Point(1255, 45);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(111, 44);
            btnLuu.TabIndex = 6;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = Color.FromArgb(224, 224, 224);
            btnHuyBo.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnHuyBo.Location = new Point(1255, 129);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(111, 44);
            btnHuyBo.TabIndex = 7;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(224, 224, 224);
            btnThoat.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThoat.Location = new Point(1255, 213);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(111, 44);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(txtEmail);
            groupBox3.Controls.Add(btnTimKiem);
            groupBox3.Controls.Add(btnXuat);
            groupBox3.Controls.Add(btnNhap);
            groupBox3.Controls.Add(txtMatKhau);
            groupBox3.Controls.Add(txtTenDangNhap);
            groupBox3.Controls.Add(cboQuyenHan);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(btnThoat);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(btnHuyBo);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(btnLuu);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(btnSua);
            groupBox3.Controls.Add(txtDiaChi);
            groupBox3.Controls.Add(btnXoa);
            groupBox3.Controls.Add(txtDienThoai);
            groupBox3.Controls.Add(btnThem);
            groupBox3.Controls.Add(txtHoVaTen);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(label5);
            groupBox3.Dock = DockStyle.Top;
            groupBox3.Location = new Point(0, 0);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1516, 289);
            groupBox3.TabIndex = 12;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông tin nhân viên";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(27, 232);
            label1.Name = "label1";
            label1.Size = new Size(70, 23);
            label1.TabIndex = 27;
            label1.Text = "Email :";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            txtEmail.Location = new Point(235, 225);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(294, 30);
            txtEmail.TabIndex = 26;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(224, 224, 224);
            btnTimKiem.Font = new Font("Times New Roman", 12F);
            btnTimKiem.Location = new Point(1402, 47);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(97, 42);
            btnTimKiem.TabIndex = 25;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.FromArgb(224, 224, 224);
            btnXuat.Font = new Font("Times New Roman", 12F);
            btnXuat.Location = new Point(1402, 130);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(97, 42);
            btnXuat.TabIndex = 24;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.BackColor = Color.FromArgb(224, 224, 224);
            btnNhap.Font = new Font("Times New Roman", 12F);
            btnNhap.Location = new Point(1402, 212);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(97, 43);
            btnNhap.TabIndex = 23;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = false;
            btnNhap.Click += btnNhap_Click;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            txtMatKhau.Location = new Point(769, 129);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(307, 30);
            txtMatKhau.TabIndex = 22;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            txtTenDangNhap.Location = new Point(769, 49);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(307, 30);
            txtTenDangNhap.TabIndex = 21;
            // 
            // cboQuyenHan
            // 
            cboQuyenHan.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            cboQuyenHan.FormattingEnabled = true;
            cboQuyenHan.Location = new Point(769, 187);
            cboQuyenHan.Name = "cboQuyenHan";
            cboQuyenHan.Size = new Size(307, 31);
            cboQuyenHan.TabIndex = 20;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(605, 197);
            label11.Name = "label11";
            label11.Size = new Size(113, 23);
            label11.TabIndex = 19;
            label11.Text = "Quyền hạn :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(605, 129);
            label10.Name = "label10";
            label10.Size = new Size(103, 23);
            label10.TabIndex = 18;
            label10.Text = "Mật khẩu :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(605, 59);
            label9.Name = "label9";
            label9.Size = new Size(144, 23);
            label9.TabIndex = 17;
            label9.Text = "Tên đăng nhập :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(27, 175);
            label8.Name = "label8";
            label8.Size = new Size(80, 23);
            label8.TabIndex = 16;
            label8.Text = "Địa chỉ :";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            txtDiaChi.Location = new Point(235, 168);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(294, 30);
            txtDiaChi.TabIndex = 15;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            txtDienThoai.Location = new Point(235, 111);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(294, 30);
            txtDienThoai.TabIndex = 14;
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            txtHoVaTen.Location = new Point(235, 56);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(294, 30);
            txtHoVaTen.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(27, 118);
            label7.Name = "label7";
            label7.Size = new Size(130, 23);
            label7.TabIndex = 11;
            label7.Text = "Số điện thoại :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(27, 63);
            label5.Name = "label5";
            label5.Size = new Size(109, 23);
            label5.TabIndex = 10;
            label5.Text = "Họ và Tên :";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridView);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 289);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1516, 766);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách nhân viên";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, HovaTen, Email, DienThoai, DiaChi, TenDangNhap, QuyenHan });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(3, 23);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(1510, 740);
            dataGridView.TabIndex = 0;
            dataGridView.CellContentClick += dataGridView_CellContentClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.FillWeight = 52.2891655F;
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // HovaTen
            // 
            HovaTen.DataPropertyName = "HovaTen";
            HovaTen.FillWeight = 119.916489F;
            HovaTen.HeaderText = "Họ và Tên";
            HovaTen.MinimumWidth = 6;
            HovaTen.Name = "HovaTen";
            HovaTen.ReadOnly = true;
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            Email.ReadOnly = true;
            // 
            // DienThoai
            // 
            DienThoai.DataPropertyName = "DienThoai";
            DienThoai.FillWeight = 119.916489F;
            DienThoai.HeaderText = "Điện Thoại";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            DienThoai.ReadOnly = true;
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.FillWeight = 119.916489F;
            DiaChi.HeaderText = "Địa Chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // TenDangNhap
            // 
            TenDangNhap.DataPropertyName = "TenDangNhap";
            TenDangNhap.FillWeight = 119.916489F;
            TenDangNhap.HeaderText = "Tên Đăng Nhập";
            TenDangNhap.MinimumWidth = 6;
            TenDangNhap.Name = "TenDangNhap";
            TenDangNhap.ReadOnly = true;
            // 
            // QuyenHan
            // 
            QuyenHan.DataPropertyName = "QuyenHan";
            QuyenHan.FillWeight = 119.916489F;
            QuyenHan.HeaderText = "Quyền Hạn";
            QuyenHan.MinimumWidth = 6;
            QuyenHan.Name = "QuyenHan";
            QuyenHan.ReadOnly = true;
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1516, 1055);
            Controls.Add(groupBox1);
            Controls.Add(groupBox3);
            Name = "frmNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ NHÂN VIÊN";
            WindowState = FormWindowState.Maximized;
            Load += frmNhanVien_Load;
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button btnThem;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLuu;
        private Button btnHuyBo;
        private Button btnThoat;
        private GroupBox groupBox3;
        private TextBox txtMatKhau;
        private TextBox txtTenDangNhap;
        private ComboBox cboQuyenHan;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private TextBox txtDiaChi;
        private TextBox txtDienThoai;
        private TextBox txtHoVaTen;
        private Label label7;
        private Label label5;
        private GroupBox groupBox1;
        private DataGridView dataGridView;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private Label label1;
        private TextBox txtEmail;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn HovaTen;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn DienThoai;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn TenDangNhap;
        private DataGridViewTextBoxColumn QuyenHan;
    }
}