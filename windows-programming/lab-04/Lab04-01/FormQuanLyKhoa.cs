using Lab04_01.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Lab04_01
{
    public partial class FormQuanLyKhoa : Form
    {
        private int? _selectedKhoaId = null;

        public FormQuanLyKhoa()
        {
            InitializeComponent();
        }

        private void FormQuanLyKhoa_Load(object sender, EventArgs e)
        {
            ResetForm();
            LoadDanhSachKhoa();
        }

        private void chkChuaRoNam_CheckedChanged(object sender, EventArgs e)
        {
            numNamThanhLap.Enabled = !chkChuaRoNam.Checked;
        }

        private void chkChuaRoGV_CheckedChanged(object sender, EventArgs e)
        {
            numTongSoGV.Enabled = !chkChuaRoGV.Checked;
        }

        private void LoadDanhSachKhoa()
        {
            using var db = new QuanLySinhVienDbContext();
            var data = db.Khoas
                .Select(k => new
                {
                    k.Id,
                    TenKhoa = k.TenKhoa,
                    NamThanhLap = k.NamThanhLap.HasValue ? k.NamThanhLap.Value.ToString() : "Chưa có",
                    TongSoGiangVien = k.TongSoGiangVien.HasValue ? k.TongSoGiangVien.Value.ToString() : "Chưa có",
                    RawNam = k.NamThanhLap,
                    RawGV = k.TongSoGiangVien
                })
                .ToList();

            dgvKhoa.DataSource = data;

            dgvKhoa.Columns["Id"].Visible = false;
            dgvKhoa.Columns["RawNam"].Visible = false;
            dgvKhoa.Columns["RawGV"].Visible = false;

            dgvKhoa.Columns["TenKhoa"].HeaderText = "Tên Khoa";
            dgvKhoa.Columns["NamThanhLap"].HeaderText = "Năm thành lập";
            dgvKhoa.Columns["TongSoGiangVien"].HeaderText = "Tổng số Giảng viên";

            lblTongSoKhoa.Text = $"Tổng số Khoa: {data.Count}";
        }

        private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvKhoa.Rows[e.RowIndex];
            _selectedKhoaId = Convert.ToInt32(row.Cells["Id"].Value);
            txtTenKhoa.Text = row.Cells["TenKhoa"].Value?.ToString();

            var nam = row.Cells["RawNam"].Value as int?;
            chkChuaRoNam.Checked = !nam.HasValue;
            numNamThanhLap.Enabled = nam.HasValue;
            if (nam.HasValue) numNamThanhLap.Value = nam.Value;

            var gv = row.Cells["RawGV"].Value as int?;
            chkChuaRoGV.Checked = !gv.HasValue;
            numTongSoGV.Enabled = gv.HasValue;
            if (gv.HasValue) numTongSoGV.Value = gv.Value;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenKhoa = txtTenKhoa.Text.Trim();
            if (string.IsNullOrEmpty(tenKhoa))
            {
                MessageBox.Show("Vui lòng nhập Tên Khoa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhoa.Focus();
                return;
            }

            using var db = new QuanLySinhVienDbContext();
            if (db.Khoas.Any(k => k.TenKhoa.ToLower() == tenKhoa.ToLower()))
            {
                MessageBox.Show("Tên khoa này đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var khoa = new Khoa
            {
                TenKhoa = tenKhoa,
                NamThanhLap = chkChuaRoNam.Checked ? null : (int)numNamThanhLap.Value,
                TongSoGiangVien = chkChuaRoGV.Checked ? null : (int)numTongSoGV.Value
            };

            db.Khoas.Add(khoa);
            db.SaveChanges();

            LoadDanhSachKhoa();
            ResetForm();
            lblTrangThai.Text = "Đã thêm khoa mới thành công";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_selectedKhoaId == null)
            {
                MessageBox.Show("Vui lòng chọn một khoa trên bảng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenKhoa = txtTenKhoa.Text.Trim();
            if (string.IsNullOrEmpty(tenKhoa))
            {
                MessageBox.Show("Tên Khoa không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new QuanLySinhVienDbContext();
            var khoa = db.Khoas.Find(_selectedKhoaId.Value);
            if (khoa == null) return;

            khoa.TenKhoa = tenKhoa;
            khoa.NamThanhLap = chkChuaRoNam.Checked ? null : (int)numNamThanhLap.Value;
            khoa.TongSoGiangVien = chkChuaRoGV.Checked ? null : (int)numTongSoGV.Value;

            db.SaveChanges();

            LoadDanhSachKhoa();
            ResetForm();
            lblTrangThai.Text = "Đã cập nhật thông tin khoa";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedKhoaId == null)
            {
                MessageBox.Show("Vui lòng chọn một khoa trên bảng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new QuanLySinhVienDbContext();
            bool coSinhVien = db.SinhViens.Any(sv => sv.KhoaId == _selectedKhoaId.Value);
            if (coSinhVien)
            {
                MessageBox.Show("Không thể xóa khoa đang có sinh viên theo học!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var xacNhan = MessageBox.Show("Bạn có chắc chắn muốn xóa khoa này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (xacNhan == DialogResult.Yes)
            {
                var khoa = db.Khoas.Find(_selectedKhoaId.Value);
                if (khoa != null)
                {
                    db.Khoas.Remove(khoa);
                    db.SaveChanges();

                    LoadDanhSachKhoa();
                    ResetForm();
                    lblTrangThai.Text = "Đã xóa khoa thành công";
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            _selectedKhoaId = null;
            txtTenKhoa.Clear();
            numNamThanhLap.Value = 1900;
            chkChuaRoNam.Checked = true;
            numNamThanhLap.Enabled = false;
            numTongSoGV.Value = 0;
            chkChuaRoGV.Checked = true;
            numTongSoGV.Enabled = false;
            dgvKhoa.ClearSelection();
            lblTrangThai.Text = "Sẵn sàng";
        }
    }
}