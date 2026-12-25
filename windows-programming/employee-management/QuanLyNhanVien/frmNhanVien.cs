using System;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public partial class frmNhanVien : Form
    {
        public NhanVien? NhanVienKetQua { get; private set; }

        public frmNhanVien()
        {
            InitializeComponent();
        }

        public frmNhanVien(NhanVien nvCanSua) : this()
        {
            txtMSNV.Text = nvCanSua.MSNV;
            txtMSNV.ReadOnly = true; 
            txtTenNV.Text = nvCanSua.TenNV;
            txtLuongCB.Text = nvCanSua.LuongCB.ToString();
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMSNV.Text))
            {
                MessageBox.Show("Vui lòng nhập MSNV!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSNV.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhân viên!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNV.Focus();
                return;
            }

            if (!double.TryParse(txtLuongCB.Text.Trim(), out double luongCB) || luongCB < 0)
            {
                MessageBox.Show("Lương căn bản phải là số hợp lệ (>= 0)!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLuongCB.Focus();
                txtLuongCB.SelectAll();
                return;
            }

            NhanVienKetQua = new NhanVien(
                txtMSNV.Text.Trim(),
                txtTenNV.Text.Trim(),
                luongCB
            );

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}