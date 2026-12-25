namespace Lab04_01
{
    partial class FormChinh
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStripChinh = new MenuStrip();
            tệpToolStripMenuItem = new ToolStripMenuItem();
            dữLiệuToolStripMenuItem = new ToolStripMenuItem();
            mnuXoaKhoa = new ToolStripMenuItem();
            mnuQuanLyKhoa = new ToolStripMenuItem();
            mnuTimKiem = new ToolStripMenuItem();
            grpThongTin = new GroupBox();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtDiemTB = new TextBox();
            label6 = new Label();
            btnThemKhoa = new Button();
            cboKhoa = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            label3 = new Label();
            dtpNgaySinh = new DateTimePicker();
            label2 = new Label();
            label1 = new Label();
            txtHoTen = new TextBox();
            txtMaSV = new TextBox();
            lblTieuDe = new Label();
            dgvSinhVien = new DataGridView();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblTongSo = new ToolStripStatusLabel();
            menuStripChinh.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripChinh
            // 
            menuStripChinh.ImageScalingSize = new Size(20, 20);
            menuStripChinh.Items.AddRange(new ToolStripItem[] { tệpToolStripMenuItem, dữLiệuToolStripMenuItem });
            menuStripChinh.Location = new Point(0, 0);
            menuStripChinh.Name = "menuStripChinh";
            menuStripChinh.Size = new Size(1000, 28);
            menuStripChinh.TabIndex = 0;
            menuStripChinh.Text = "menuStrip1";
            // 
            // tệpToolStripMenuItem
            // 
            tệpToolStripMenuItem.Name = "tệpToolStripMenuItem";
            tệpToolStripMenuItem.Size = new Size(48, 24);
            tệpToolStripMenuItem.Text = "Tệp";
            // 
            // dữLiệuToolStripMenuItem
            // 
            dữLiệuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuXoaKhoa, mnuQuanLyKhoa, mnuTimKiem });
            dữLiệuToolStripMenuItem.Name = "dữLiệuToolStripMenuItem";
            dữLiệuToolStripMenuItem.Size = new Size(71, 24);
            dữLiệuToolStripMenuItem.Text = "Dữ liệu";
            // 
            // mnuXoaKhoa
            // 
            mnuXoaKhoa.Name = "mnuXoaKhoa";
            mnuXoaKhoa.Size = new Size(228, 26);
            mnuXoaKhoa.Text = "Xóa khoa đang chọn";
            mnuXoaKhoa.Click += mnuXoaKhoa_Click;
            // 
            // mnuQuanLyKhoa
            // 
            mnuQuanLyKhoa.Name = "mnuQuanLyKhoa";
            mnuQuanLyKhoa.ShortcutKeys = Keys.F1;
            mnuQuanLyKhoa.Size = new Size(228, 26);
            mnuQuanLyKhoa.Text = "Quản lý khoa";
            mnuQuanLyKhoa.Click += mnuQuanLyKhoa_Click;
            // 
            // mnuTimKiem
            // 
            mnuTimKiem.Name = "mnuTimKiem";
            mnuTimKiem.ShortcutKeys = Keys.Control | Keys.F;
            mnuTimKiem.Size = new Size(228, 26);
            mnuTimKiem.Text = "Tìm kiếm";
            mnuTimKiem.Click += mnuTimKiem_Click;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(txtDiemTB);
            grpThongTin.Controls.Add(label6);
            grpThongTin.Controls.Add(btnThemKhoa);
            grpThongTin.Controls.Add(cboKhoa);
            grpThongTin.Controls.Add(label5);
            grpThongTin.Controls.Add(label4);
            grpThongTin.Controls.Add(rdoNu);
            grpThongTin.Controls.Add(rdoNam);
            grpThongTin.Controls.Add(label3);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(label2);
            grpThongTin.Controls.Add(label1);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpThongTin.Location = new Point(31, 113);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(337, 590);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông Tin Sinh Viên";
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DarkGray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(178, 531);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(148, 45);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(13, 531);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(148, 45);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa ";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(178, 480);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(148, 45);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.DarkGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(13, 480);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(148, 45);
            btnThem.TabIndex = 14;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(13, 427);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(125, 27);
            txtDiemTB.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 404);
            label6.Name = "label6";
            label6.Size = new Size(73, 20);
            label6.TabIndex = 12;
            label6.Text = "Điểm TB:";
            // 
            // btnThemKhoa
            // 
            btnThemKhoa.BackColor = Color.Gold;
            btnThemKhoa.FlatStyle = FlatStyle.Flat;
            btnThemKhoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemKhoa.Location = new Point(259, 361);
            btnThemKhoa.Name = "btnThemKhoa";
            btnThemKhoa.Size = new Size(63, 30);
            btnThemKhoa.TabIndex = 11;
            btnThemKhoa.Text = "+";
            btnThemKhoa.UseVisualStyleBackColor = false;
            btnThemKhoa.Click += btnThemKhoa_Click;
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(13, 363);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(229, 28);
            cboKhoa.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 330);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 9;
            label5.Text = "Khoa:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 255);
            label4.Name = "label4";
            label4.Size = new Size(73, 20);
            label4.TabIndex = 8;
            label4.Text = "Giới tính:";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(98, 292);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(52, 24);
            rdoNu.TabIndex = 7;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Checked = true;
            rdoNam.Location = new Point(13, 292);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(64, 24);
            rdoNam.TabIndex = 6;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 172);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 5;
            label3.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(13, 211);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(309, 27);
            dtpNgaySinh.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 108);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 3;
            label2.Text = "Họ Tên:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 40);
            label1.Name = "label1";
            label1.Size = new Size(78, 20);
            label1.TabIndex = 2;
            label1.Text = "Mã Số SV:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(13, 131);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(313, 27);
            txtHoTen.TabIndex = 1;
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(13, 63);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(313, 27);
            txtMaSV.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.BackColor = Color.LightSkyBlue;
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.Blue;
            lblTieuDe.Location = new Point(0, 28);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(1000, 60);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(394, 113);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(594, 590);
            dgvSinhVien.TabIndex = 3;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSo });
            statusStrip1.Location = new Point(0, 718);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1000, 26);
            statusStrip1.TabIndex = 4;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(847, 20);
            lblTrangThai.Spring = true;
            lblTrangThai.Text = "Sẵn sàng";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTongSo
            // 
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(138, 20);
            lblTongSo.Text = "Tổng số sinh viên: 0";
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 744);
            Controls.Add(statusStrip1);
            Controls.Add(dgvSinhVien);
            Controls.Add(lblTieuDe);
            Controls.Add(grpThongTin);
            Controls.Add(menuStripChinh);
            MainMenuStrip = menuStripChinh;
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sinh Viên";
            Load += FormChinh_Load;
            menuStripChinh.ResumeLayout(false);
            menuStripChinh.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripChinh;
        private ToolStripMenuItem tệpToolStripMenuItem;
        private ToolStripMenuItem dữLiệuToolStripMenuItem;
        private GroupBox grpThongTin;
        private TextBox txtMaSV;
        private Label label1;
        private TextBox txtHoTen;
        private Label lblTieuDe;
        private RadioButton rdoNu;
        private RadioButton rdoNam;
        private Label label3;
        private DateTimePicker dtpNgaySinh;
        private Label label2;
        private Label label4;
        private Label label5;
        private Button btnThemKhoa;
        private ComboBox cboKhoa;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtDiemTB;
        private Label label6;
        private DataGridView dgvSinhVien;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel lblTongSo;
        private ToolStripMenuItem mnuXoaKhoa;
        private ToolStripMenuItem mnuQuanLyKhoa;
        private ToolStripMenuItem mnuTimKiem;
    }
}