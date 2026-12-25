//Nguyễn Minh Quân - 24800600783

namespace ListViewDemo
{
    public partial class frmListView : Form
    {
        public frmListView()
        {
            InitializeComponent();
        }

        private void ThemDong(string lastName, string firstName, string phone)
        {
            ListViewItem item = new ListViewItem(lastName); 
            item.SubItems.Add(firstName);                   
            item.SubItems.Add(phone);                       
            lvDanhSach.Items.Add(item);
        }

        private void XoaTrangONhap()
        {
            txtLastName.Clear();
            txtFirstName.Clear();
            txtPhone.Clear();
            txtLastName.Focus();
        }

        private void frmListView_Load(object sender, EventArgs e)
        {
            //ThemDong("Ly", "Thi Bong", "23456");
            //ThemDong("Nguyen", "Van Chinh", "4555");
            //ThemDong("Tran", "Chanh Truc", "123456");
        }

        private void lvDanhSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count > 0)
            {
                ListViewItem dong = lvDanhSach.SelectedItems[0];
                txtLastName.Text = dong.SubItems[0].Text;
                txtFirstName.Text = dong.SubItems[1].Text;
                txtPhone.Text = dong.SubItems[2].Text;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Last Name và First Name!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ThemDong(txtLastName.Text.Trim(), txtFirstName.Text.Trim(), txtPhone.Text.Trim());
            XoaTrangONhap();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 dòng trong bảng để sửa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Last Name và First Name không được để trống!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem dong = lvDanhSach.SelectedItems[0];
            dong.SubItems[0].Text = txtLastName.Text.Trim();
            dong.SubItems[1].Text = txtFirstName.Text.Trim();
            dong.SubItems[2].Text = txtPhone.Text.Trim();

            MessageBox.Show("Cập nhật thông tin thành công!",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 dòng trong bảng để xóa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult kq = MessageBox.Show("Bạn có chắc muốn xóa dòng đang chọn không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                lvDanhSach.Items.Remove(lvDanhSach.SelectedItems[0]);
                XoaTrangONhap();
            }
        }
    }
}