namespace Lab04_01
{
    partial class FormTraCuu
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
            label2 = new Label();
            txtTuKhoa = new TextBox();
            label3 = new Label();
            cboKhoa = new ComboBox();
            label4 = new Label();
            numDiemTu = new NumericUpDown();
            label5 = new Label();
            numDiemDen = new NumericUpDown();
            chkBaoGomChuaCoDiem = new CheckBox();
            btnXoaBoLoc = new Button();
            lblKetQua = new Label();
            dgvKetQua = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numDiemTu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiemDen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(797, 82);
            label1.TabIndex = 0;
            label1.Text = "TRA CỨU SINH VIÊN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F);
            label2.Location = new Point(73, 98);
            label2.Name = "label2";
            label2.Size = new Size(132, 23);
            label2.TabIndex = 1;
            label2.Text = "Mã SV / Họ tên:";
            // 
            // txtTuKhoa
            // 
            txtTuKhoa.Location = new Point(208, 95);
            txtTuKhoa.Name = "txtTuKhoa";
            txtTuKhoa.PlaceholderText = "Nhập Mã SV hoặc Họ tên...";
            txtTuKhoa.Size = new Size(293, 27);
            txtTuKhoa.TabIndex = 2;
            txtTuKhoa.TextChanged += txtTuKhoa_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F);
            label3.Location = new Point(73, 159);
            label3.Name = "label3";
            label3.Size = new Size(53, 23);
            label3.TabIndex = 3;
            label3.Text = "Khoa:";
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(208, 151);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(151, 28);
            cboKhoa.TabIndex = 4;
            cboKhoa.SelectedIndexChanged += cboKhoa_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F);
            label4.Location = new Point(73, 215);
            label4.Name = "label4";
            label4.Size = new Size(99, 23);
            label4.TabIndex = 5;
            label4.Text = "Điểm TB từ:";
            // 
            // numDiemTu
            // 
            numDiemTu.DecimalPlaces = 1;
            numDiemTu.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numDiemTu.Location = new Point(208, 214);
            numDiemTu.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDiemTu.Name = "numDiemTu";
            numDiemTu.Size = new Size(150, 27);
            numDiemTu.TabIndex = 6;
            numDiemTu.ValueChanged += numDiemTu_ValueChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F);
            label5.Location = new Point(411, 217);
            label5.Name = "label5";
            label5.Size = new Size(43, 23);
            label5.TabIndex = 7;
            label5.Text = "đến:";
            // 
            // numDiemDen
            // 
            numDiemDen.DecimalPlaces = 1;
            numDiemDen.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numDiemDen.Location = new Point(496, 213);
            numDiemDen.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDiemDen.Name = "numDiemDen";
            numDiemDen.Size = new Size(150, 27);
            numDiemDen.TabIndex = 8;
            numDiemDen.Value = new decimal(new int[] { 10, 0, 0, 0 });
            numDiemDen.ValueChanged += numDiemDen_ValueChanged;
            // 
            // chkBaoGomChuaCoDiem
            // 
            chkBaoGomChuaCoDiem.AutoSize = true;
            chkBaoGomChuaCoDiem.Checked = true;
            chkBaoGomChuaCoDiem.CheckState = CheckState.Checked;
            chkBaoGomChuaCoDiem.Font = new Font("Segoe UI", 10.2F);
            chkBaoGomChuaCoDiem.Location = new Point(73, 280);
            chkBaoGomChuaCoDiem.Name = "chkBaoGomChuaCoDiem";
            chkBaoGomChuaCoDiem.Size = new Size(234, 27);
            chkBaoGomChuaCoDiem.TabIndex = 9;
            chkBaoGomChuaCoDiem.Text = "Bao gồm SV chưa có điểm";
            chkBaoGomChuaCoDiem.UseVisualStyleBackColor = true;
            chkBaoGomChuaCoDiem.CheckedChanged += chkBaoGomChuaCoDiem_CheckedChanged;
            // 
            // btnXoaBoLoc
            // 
            btnXoaBoLoc.BackColor = Color.DarkGray;
            btnXoaBoLoc.FlatStyle = FlatStyle.Flat;
            btnXoaBoLoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaBoLoc.ForeColor = Color.White;
            btnXoaBoLoc.Location = new Point(347, 268);
            btnXoaBoLoc.Name = "btnXoaBoLoc";
            btnXoaBoLoc.Size = new Size(113, 46);
            btnXoaBoLoc.TabIndex = 10;
            btnXoaBoLoc.Text = "Xóa bộ lọc";
            btnXoaBoLoc.UseVisualStyleBackColor = false;
            btnXoaBoLoc.Click += btnXoaBoLoc_Click;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Font = new Font("Segoe UI", 10.2F);
            lblKetQua.Location = new Point(73, 335);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(166, 23);
            lblKetQua.TabIndex = 11;
            lblKetQua.Text = "Tìm thấy: 0 sinh viên";
            // 
            // dgvKetQua
            // 
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQua.Location = new Point(36, 373);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.ReadOnly = true;
            dgvKetQua.RowHeadersWidth = 51;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.Size = new Size(725, 363);
            dgvKetQua.TabIndex = 12;
            // 
            // FormTraCuu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(797, 760);
            Controls.Add(dgvKetQua);
            Controls.Add(lblKetQua);
            Controls.Add(btnXoaBoLoc);
            Controls.Add(chkBaoGomChuaCoDiem);
            Controls.Add(numDiemDen);
            Controls.Add(label5);
            Controls.Add(numDiemTu);
            Controls.Add(label4);
            Controls.Add(cboKhoa);
            Controls.Add(label3);
            Controls.Add(txtTuKhoa);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormTraCuu";
            Text = "Tra cứu Sinh viên";
            ((System.ComponentModel.ISupportInitialize)numDiemTu).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiemDen).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtTuKhoa;
        private Label label3;
        private ComboBox cboKhoa;
        private Label label4;
        private NumericUpDown numDiemTu;
        private Label label5;
        private NumericUpDown numDiemDen;
        private CheckBox chkBaoGomChuaCoDiem;
        private Button btnXoaBoLoc;
        private Label lblKetQua;
        private DataGridView dgvKetQua;
    }
}