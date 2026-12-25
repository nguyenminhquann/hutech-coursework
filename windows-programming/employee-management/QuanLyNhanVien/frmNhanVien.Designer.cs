namespace QuanLyNhanVien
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
            label1 = new Label();
            txtMSNV = new TextBox();
            label2 = new Label();
            txtTenNV = new TextBox();
            label3 = new Label();
            txtLuongCB = new TextBox();
            btnDongY = new Button();
            btnBoQua = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 29);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 0;
            label1.Text = "MSNV:";
            // 
            // txtMSNV
            // 
            txtMSNV.Location = new Point(180, 22);
            txtMSNV.Name = "txtMSNV";
            txtMSNV.Size = new Size(262, 27);
            txtMSNV.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 76);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 2;
            label2.Text = "Tên nhân viên:";
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(180, 73);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(262, 27);
            txtTenNV.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 134);
            label3.Name = "label3";
            label3.Size = new Size(110, 20);
            label3.TabIndex = 4;
            label3.Text = "Lương căn bản:";
            // 
            // txtLuongCB
            // 
            txtLuongCB.Location = new Point(180, 131);
            txtLuongCB.Name = "txtLuongCB";
            txtLuongCB.Size = new Size(262, 27);
            txtLuongCB.TabIndex = 5;
            // 
            // btnDongY
            // 
            btnDongY.Location = new Point(180, 183);
            btnDongY.Name = "btnDongY";
            btnDongY.Size = new Size(94, 29);
            btnDongY.TabIndex = 6;
            btnDongY.Text = "Đồng ý";
            btnDongY.UseVisualStyleBackColor = true;
            btnDongY.Click += btnDongY_Click;
            // 
            // btnBoQua
            // 
            btnBoQua.Location = new Point(348, 183);
            btnBoQua.Name = "btnBoQua";
            btnBoQua.Size = new Size(94, 29);
            btnBoQua.TabIndex = 7;
            btnBoQua.Text = "Bỏ qua";
            btnBoQua.UseVisualStyleBackColor = true;
            btnBoQua.Click += btnBoQua_Click;
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(541, 263);
            Controls.Add(btnBoQua);
            Controls.Add(btnDongY);
            Controls.Add(txtLuongCB);
            Controls.Add(label3);
            Controls.Add(txtTenNV);
            Controls.Add(label2);
            Controls.Add(txtMSNV);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "frmNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhân viên";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMSNV;
        private Label label2;
        private TextBox txtTenNV;
        private Label label3;
        private TextBox txtLuongCB;
        private Button btnDongY;
        private Button btnBoQua;
    }
}