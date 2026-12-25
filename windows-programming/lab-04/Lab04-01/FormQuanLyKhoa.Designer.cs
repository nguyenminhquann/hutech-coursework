namespace Lab04_01
{
    partial class FormQuanLyKhoa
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            chkChuaRoGV = new CheckBox();
            numTongSoGV = new NumericUpDown();
            label4 = new Label();
            chkChuaRoNam = new CheckBox();
            numNamThanhLap = new NumericUpDown();
            label3 = new Label();
            txtTenKhoa = new TextBox();
            label2 = new Label();
            dgvKhoa = new DataGridView();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblTongSoKhoa = new ToolStripStatusLabel();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTongSoGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNamThanhLap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.SkyBlue;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1016, 57);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ KHOA";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(chkChuaRoGV);
            groupBox1.Controls.Add(numTongSoGV);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(chkChuaRoNam);
            groupBox1.Controls.Add(numNamThanhLap);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTenKhoa);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(26, 95);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(346, 466);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông Tin Khoa";
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DarkGray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(180, 383);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(143, 60);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(16, 383);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(143, 60);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(180, 317);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(143, 60);
            btnSua.TabIndex = 9;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.SeaGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(16, 317);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(143, 60);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // chkChuaRoGV
            // 
            chkChuaRoGV.AutoSize = true;
            chkChuaRoGV.Checked = true;
            chkChuaRoGV.CheckState = CheckState.Checked;
            chkChuaRoGV.Location = new Point(184, 262);
            chkChuaRoGV.Name = "chkChuaRoGV";
            chkChuaRoGV.Size = new Size(101, 29);
            chkChuaRoGV.TabIndex = 7;
            chkChuaRoGV.Text = "Chưa rõ";
            chkChuaRoGV.UseVisualStyleBackColor = true;
            chkChuaRoGV.CheckedChanged += chkChuaRoGV_CheckedChanged;
            // 
            // numTongSoGV
            // 
            numTongSoGV.Location = new Point(16, 260);
            numTongSoGV.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numTongSoGV.Name = "numTongSoGV";
            numTongSoGV.Size = new Size(150, 31);
            numTongSoGV.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 223);
            label4.Name = "label4";
            label4.Size = new Size(181, 25);
            label4.TabIndex = 5;
            label4.Text = "Tổng số Giảng viên:";
            // 
            // chkChuaRoNam
            // 
            chkChuaRoNam.AutoSize = true;
            chkChuaRoNam.Checked = true;
            chkChuaRoNam.CheckState = CheckState.Checked;
            chkChuaRoNam.Location = new Point(184, 171);
            chkChuaRoNam.Name = "chkChuaRoNam";
            chkChuaRoNam.Size = new Size(101, 29);
            chkChuaRoNam.TabIndex = 4;
            chkChuaRoNam.Text = "Chưa rõ";
            chkChuaRoNam.UseVisualStyleBackColor = true;
            chkChuaRoNam.CheckedChanged += chkChuaRoNam_CheckedChanged;
            // 
            // numNamThanhLap
            // 
            numNamThanhLap.Location = new Point(16, 171);
            numNamThanhLap.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNamThanhLap.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numNamThanhLap.Name = "numNamThanhLap";
            numNamThanhLap.Size = new Size(150, 31);
            numNamThanhLap.TabIndex = 3;
            numNamThanhLap.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 130);
            label3.Name = "label3";
            label3.Size = new Size(143, 25);
            label3.TabIndex = 2;
            label3.Text = "Năm thành lập:";
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Location = new Point(16, 81);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(294, 31);
            txtTenKhoa.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 44);
            label2.Name = "label2";
            label2.Size = new Size(96, 25);
            label2.TabIndex = 0;
            label2.Text = "Tên Khoa:";
            // 
            // dgvKhoa
            // 
            dgvKhoa.AllowUserToAddRows = false;
            dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhoa.Location = new Point(378, 107);
            dgvKhoa.Name = "dgvKhoa";
            dgvKhoa.ReadOnly = true;
            dgvKhoa.RowHeadersWidth = 51;
            dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoa.Size = new Size(626, 454);
            dgvKhoa.TabIndex = 2;
            dgvKhoa.CellClick += dgvKhoa_CellClick;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSoKhoa });
            statusStrip1.Location = new Point(0, 574);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1016, 26);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(886, 20);
            lblTrangThai.Spring = true;
            lblTrangThai.Text = "Sẵn sàng";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTongSoKhoa
            // 
            lblTongSoKhoa.Name = "lblTongSoKhoa";
            lblTongSoKhoa.Size = new Size(115, 20);
            lblTongSoKhoa.Text = "Tổng số Khoa: 0";
            // 
            // FormQuanLyKhoa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1016, 600);
            Controls.Add(statusStrip1);
            Controls.Add(dgvKhoa);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "FormQuanLyKhoa";
            Text = "Quản lý Khoa";
            Load += FormQuanLyKhoa_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTongSoGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNamThanhLap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private CheckBox chkChuaRoNam;
        private NumericUpDown numNamThanhLap;
        private Label label3;
        private TextBox txtTenKhoa;
        private Label label2;
        private CheckBox chkChuaRoGV;
        private NumericUpDown numTongSoGV;
        private Label label4;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnThem;
        private DataGridView dgvKhoa;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel lblTongSoKhoa;
    }
}