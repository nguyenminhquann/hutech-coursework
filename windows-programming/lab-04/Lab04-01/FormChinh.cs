using Lab04_01.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab04_01
{
    public partial class FormChinh : Form
    {
        private int? idDangSua = null;

        public FormChinh()
        {
            InitializeComponent();
        }

        private void FormChinh_Load(object sender, EventArgs e)
        {
            LayDanhSachKhoa();
            LayDanhSachSinhVien();
            LamMoiForm();
        }

        private void LayDanhSachKhoa()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listKhoa = db.Khoas.ToList();

                cboKhoa.DataSource = null;
                cboKhoa.DataSource = listKhoa;
                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải danh sách Khoa:\n{ex.Message}\n\n" +
                    "Kiểm tra: đã chạy Update-Database chưa? SQL Server có đang chạy không?",
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LayDanhSachSinhVien()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listStudent = db.SinhViens.Include(sv => sv.Khoa).ToList();

                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = listStudent;

                lblTongSo.Text = $"Tổng số sinh viên: {listStudent.Count}";
                lblTrangThai.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể kết nối cơ sở dữ liệu:\n{ex.Message}\n\n" +
                    "Kiểm tra: đã chạy Update-Database chưa? SQL Server có đang chạy không?",
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblTrangThai.Text = "Lỗi kết nối CSDL";
            }
        }

        private void LamMoiForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;

            txtMaSV.Enabled = true;
            idDangSua = null;
            dgvSinhVien.ClearSelection();
        }

        private bool KiemTraDuLieu(out double? diemTB)
        {
            diemTB = null;
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã SV và Họ tên!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cboKhoa.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Khoa (nhấn '+' để thêm Khoa trước)!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text.Trim(), out double diem))
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải nằm trong khoảng 0 - 10!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                diemTB = diem;
            }

            return true;
        }

        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            using var formThemKhoa = new FormThemKhoa();
            if (formThemKhoa.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string tenKhoaMoi = formThemKhoa.TenKhoaMoi!;
                    using var db = new QuanLySinhVienDbContext();

                    if (db.Khoas.Any(k => k.TenKhoa.ToLower() == tenKhoaMoi.ToLower()))
                    {
                        MessageBox.Show($"Khoa \"{tenKhoaMoi}\" đã tồn tại!", "Trùng dữ liệu",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    db.Khoas.Add(new Khoa { TenKhoa = tenKhoaMoi });
                    db.SaveChanges();

                    LayDanhSachKhoa();
                    MessageBox.Show("Thêm khoa mới thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu(out double? diemTB)) return;

            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            try
            {
                using var db = new QuanLySinhVienDbContext();

                if (db.SinhViens.Any(sv => sv.MaSV == maSV))
                {
                    MessageBox.Show($"Mã SV \"{maSV}\" đã tồn tại!", "Trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                db.SinhViens.Add(new SinhVien
                {
                    MaSV = maSV,
                    HoTen = hoTen,
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                    KhoaId = ((Khoa)cboKhoa.SelectedItem!).Id,
                    DiemTB = diemTB
                });
                db.SaveChanges();

                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVien sv) return;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            cboKhoa.SelectedValue = sv.KhoaId;
            txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString() : "";

            idDangSua = sv.Id;
            txtMaSV.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng click chọn một sinh viên để sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraDuLieu(out double? diemTB)) return;

            try
            {
                using var db = new QuanLySinhVienDbContext();
                var sv = db.SinhViens.Find(idDangSua.Value);
                if (sv == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên trong CSDL!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                sv.HoTen = txtHoTen.Text.Trim();
                sv.NgaySinh = dtpNgaySinh.Value;
                sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
                sv.KhoaId = ((Khoa)cboKhoa.SelectedItem!).Id;
                sv.DiemTB = diemTB;

                db.SaveChanges();

                MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng click chọn một sinh viên để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sinh viên \"{txtHoTen.Text}\" (Mã SV: {txtMaSV.Text})?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                using var db = new QuanLySinhVienDbContext();
                var sv = db.SinhViens.Find(idDangSua.Value);
                if (sv != null)
                {
                    db.SinhViens.Remove(sv);
                    db.SaveChanges();

                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LamMoiForm();
                    LayDanhSachSinhVien();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Xóa thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void mnuXoaKhoa_Click(object sender, EventArgs e)
        {
            if (cboKhoa.SelectedItem is not Khoa khoaDangChon) return;

            try
            {
                using var db = new QuanLySinhVienDbContext();
                int soSV = db.SinhViens.Count(sv => sv.KhoaId == khoaDangChon.Id);
                if (soSV > 0)
                {
                    MessageBox.Show(
                        $"Không thể xóa Khoa \"{khoaDangChon.TenKhoa}\" vì đang có {soSV} sinh viên thuộc khoa này (ràng buộc khóa ngoại).",
                        "Không thể xóa Khoa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa Khoa \"{khoaDangChon.TenKhoa}\"?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var khoaDb = db.Khoas.Find(khoaDangChon.Id);
                    if (khoaDb != null)
                    {
                        db.Khoas.Remove(khoaDb);
                        db.SaveChanges();
                        LayDanhSachKhoa();
                        MessageBox.Show("Đã xóa Khoa thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Xóa khoa thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuQuanLyKhoa_Click(object sender, EventArgs e)
        {
            using var frm = new FormQuanLyKhoa();
            frm.ShowDialog();
        }

        private void mnuTimKiem_Click(object sender, EventArgs e)
        {
            using var frm = new FormTraCuu();
            frm.ShowDialog();
        }
    }
}