using System;
using System.Windows.Forms;

namespace nhan
{
    public partial class Form1 : Form
    {
        private QuanLyCongViec qlcv = new QuanLyCongViec();

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cboTrangThai.Items.AddRange(new string[] {
                "Chưa bắt đầu",
                "Đang thực hiện",
                "Hoàn thành"
            });
            cboTrangThai.SelectedIndex = 0;
            HienThiDanhSach();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenCV.Text))
            {
                MessageBox.Show("Vui lòng nhập tên công việc!");
                return;
            }

            var cv = new CongViec(0, txtTenCV.Text, cboTrangThai.Text, dtpHanHoanThanh.Value);
            qlcv.Them(cv);
            HienThiDanhSach();
            XoaTrang();
            MessageBox.Show("Thêm thành công!");
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvCongViec.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn công việc cần sửa!");
                return;
            }

            int ma = int.Parse(dgvCongViec.SelectedRows[0].Cells[0].Value.ToString());
            qlcv.Sua(ma, txtTenCV.Text, cboTrangThai.Text, dtpHanHoanThanh.Value);
            HienThiDanhSach();
            MessageBox.Show("Sửa thành công!");
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvCongViec.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn công việc cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int ma = int.Parse(dgvCongViec.SelectedRows[0].Cells[0].Value.ToString());
                qlcv.Xoa(ma);
                HienThiDanhSach();
                XoaTrang();
                MessageBox.Show("Xóa thành công!");
            }
        }
        private void dgvCongViec_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtTenCV.Text = dgvCongViec.Rows[e.RowIndex].Cells[1].Value.ToString();
                cboTrangThai.Text = dgvCongViec.Rows[e.RowIndex].Cells[2].Value.ToString();
                dtpHanHoanThanh.Value = DateTime.Parse(dgvCongViec.Rows[e.RowIndex].Cells[3].Value.ToString());
            }
        }
        private void HienThiDanhSach()
        {
            dgvCongViec.Rows.Clear();
            foreach (var cv in qlcv.DanhSach)
            {
                dgvCongViec.Rows.Add(cv.Ma, cv.Ten, cv.TrangThai, cv.HanHoanThanh.ToString("dd/MM/yyyy"));
            }
        }
        private void XoaTrang()
        {
            txtTenCV.Clear();
            cboTrangThai.SelectedIndex = 0;
            dtpHanHoanThanh.Value = DateTime.Now;
        }
    }
}
