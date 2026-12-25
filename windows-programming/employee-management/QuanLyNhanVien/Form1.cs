using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public partial class Form1 : Form
    {
        private BindingList<NhanVien> dsNhanVien = new BindingList<NhanVien>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dsNhanVien.Add(new NhanVien("NV001", "Nguyễn Thị Thu Hiền", 8500000));

            dgvNhanVien.DataSource = dsNhanVien;

            dgvNhanVien.RowHeadersVisible = false;
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmNhanVien frm = new frmNhanVien();
            if (frm.ShowDialog() == DialogResult.OK && frm.NhanVienKetQua != null)
            {
                // Kiểm tra trùng MSNV
                bool daTonTai = dsNhanVien.Any(nv =>
                    nv.MSNV.Equals(frm.NhanVienKetQua.MSNV, StringComparison.OrdinalIgnoreCase));

                if (daTonTai)
                {
                    MessageBox.Show($"Mã nhân viên '{frm.NhanVienKetQua.MSNV}' đã tồn tại!", "Trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dsNhanVien.Add(frm.NhanVienKetQua);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NhanVien? nvDangChon = dgvNhanVien.CurrentRow.DataBoundItem as NhanVien;
            if (nvDangChon == null) return;

            frmNhanVien frm = new frmNhanVien(nvDangChon);
            if (frm.ShowDialog() == DialogResult.OK && frm.NhanVienKetQua != null)
            {
                nvDangChon.TenNV = frm.NhanVienKetQua.TenNV;
                nvDangChon.LuongCB = frm.NhanVienKetQua.LuongCB;
                dgvNhanVien.Refresh(); // Vẽ lại dòng vừa sửa trên bảng
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NhanVien? nvDangChon = dgvNhanVien.CurrentRow.DataBoundItem as NhanVien;
            if (nvDangChon == null) return;

            DialogResult kq = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa nhân viên \"{nvDangChon.TenNV}\" ({nvDangChon.MSNV})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                dsNhanVien.Remove(nvDangChon);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}