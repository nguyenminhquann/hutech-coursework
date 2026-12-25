using Lab04_01.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Lab04_01
{
    public partial class FormTraCuu : Form
    {
        private bool _isLoading = true;

        public FormTraCuu()
        {
            InitializeComponent();
            this.Load += FormTraCuu_Load;
        }

        private void FormTraCuu_Load(object sender, EventArgs e)
        {
            LoadComboBoxKhoa();
            _isLoading = false;
            LocSinhVien();
        }

        private void LoadComboBoxKhoa()
        {
            using var db = new QuanLySinhVienDbContext();
            var dsKhoa = db.Khoas
                .OrderBy(k => k.TenKhoa)
                .Select(k => new { k.Id, k.TenKhoa })
                .ToList();

            dsKhoa.Insert(0, new { Id = 0, TenKhoa = "-- Tất cả Khoa --" });

            cboKhoa.DataSource = dsKhoa;
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "Id";
            cboKhoa.SelectedIndex = 0;
        }

        private void LocSinhVien()
        {
            if (_isLoading) return;

            using var db = new QuanLySinhVienDbContext();
            var query = db.SinhViens
                .Include(sv => sv.Khoa)
                .AsQueryable();

            string tuKhoa = txtTuKhoa.Text.Trim();
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(sv =>
                    sv.MaSV.Contains(tuKhoa) ||
                    sv.HoTen.Contains(tuKhoa));
            }

            if (cboKhoa.SelectedValue is int khoaId && khoaId > 0)
            {
                query = query.Where(sv => sv.KhoaId == khoaId);
            }

            double diemTu = (double)numDiemTu.Value;
            double diemDen = (double)numDiemDen.Value;
            bool baoGomChuaCoDiem = chkBaoGomChuaCoDiem.Checked;

            query = query.Where(sv =>
                (sv.DiemTB.HasValue && sv.DiemTB.Value >= diemTu && sv.DiemTB.Value <= diemDen)
                || (baoGomChuaCoDiem && !sv.DiemTB.HasValue));

            var ketQua = query
                .Select(sv => new
                {
                    sv.Id,
                    MaSV = sv.MaSV,
                    HoTen = sv.HoTen,
                    NgaySinh = sv.NgaySinh.ToString("d/M/yyyy"),
                    GioiTinh = sv.GioiTinh,
                    DiemTB = sv.DiemTB,
                    Khoa = sv.Khoa != null ? sv.Khoa.TenKhoa : ""
                })
                .ToList();

            dgvKetQua.DataSource = ketQua;

            dgvKetQua.Columns["Id"].HeaderText = "Id";
            dgvKetQua.Columns["MaSV"].HeaderText = "Mã SV";
            dgvKetQua.Columns["HoTen"].HeaderText = "Họ tên";
            dgvKetQua.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvKetQua.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvKetQua.Columns["DiemTB"].HeaderText = "Điểm TB";
            dgvKetQua.Columns["Khoa"].HeaderText = "Khoa";

            lblKetQua.Text = $"Tìm thấy: {ketQua.Count} sinh viên";
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            LocSinhVien();
        }

        private void btnXoaBoLoc_Click(object sender, EventArgs e)
        {
            _isLoading = true;
            txtTuKhoa.Clear();
            cboKhoa.SelectedIndex = 0;
            numDiemTu.Value = 0.0M;
            numDiemDen.Value = 10.0M;
            chkBaoGomChuaCoDiem.Checked = true;
            _isLoading = false;

            LocSinhVien();
        }
        private void txtTuKhoa_TextChanged(object sender, EventArgs e)
        {
            LocSinhVien();
        }

        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocSinhVien();
        }

        private void numDiemTu_ValueChanged(object sender, EventArgs e)
        {
            LocSinhVien();
        }

        private void numDiemDen_ValueChanged(object sender, EventArgs e)
        {
            LocSinhVien();
        }

        private void chkBaoGomChuaCoDiem_CheckedChanged(object sender, EventArgs e)
        {
            LocSinhVien();
        }
    }
}