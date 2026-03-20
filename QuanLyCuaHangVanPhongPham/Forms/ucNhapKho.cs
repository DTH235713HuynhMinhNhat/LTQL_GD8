using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyCuaHangVanPhongPham.Forms
{
    public partial class ucNhapKho : UserControl
    {
        // Bảng tạm để lưu danh sách sản phẩm được chọn vào phiếu
        private DataTable dtChiTiet;

        public ucNhapKho()
        {
            InitializeComponent();
        }

        private void ucNhapKho_Load(object sender, EventArgs e)
        {
            TaoPhieuMoi();
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            // Giả lập dữ liệu Nhà Cung Cấp
            cboNhaCungCap.Items.Add("NCC01 - Tập đoàn Thiên Long");
            cboNhaCungCap.Items.Add("NCC02 - VPP Hồng Hà");
            cboNhaCungCap.Items.Add("NCC03 - Phân Phối Deli VN");
            if (cboNhaCungCap.Items.Count > 0) cboNhaCungCap.SelectedIndex = 0;

            // Giả lập dữ liệu Sản phẩm
            cboSanPham.Items.Add("SP01 - Bút bi Thiên Long");
            cboSanPham.Items.Add("SP02 - Vở 96 trang Campus");
            cboSanPham.Items.Add("SP03 - Giấy in A4 Double A");
            if (cboSanPham.Items.Count > 0) cboSanPham.SelectedIndex = 0;
        }

        private void TaoPhieuMoi()
        {
            // Tạo mã phiếu tự động (ví dụ: PN_20260330_2125)
            txtMaPN.Text = "PN_" + DateTime.Now.ToString("yyyyMMdd_HHmm");
            dtpNgayNhap.Value = DateTime.Now;

            // Khởi tạo bảng chi tiết trống
            dtChiTiet = new DataTable();
            dtChiTiet.Columns.Add("Mã SP");
            dtChiTiet.Columns.Add("Tên Sản Phẩm");
            dtChiTiet.Columns.Add("Số Lượng", typeof(int));
            dtChiTiet.Columns.Add("Giá Nhập", typeof(decimal));
            dtChiTiet.Columns.Add("Thành Tiền", typeof(decimal));

            dgvChiTietNhap.DataSource = dtChiTiet;
            TinhTongTien();

            txtSoLuong.Clear();
            txtGiaNhap.Clear();
        }

        private void TinhTongTien()
        {
            decimal tongTien = 0;
            foreach (DataRow row in dtChiTiet.Rows)
            {
                tongTien += Convert.ToDecimal(row["Thành Tiền"]);
            }
            // Format hiển thị tiền tệ
            txtTongTien.Text = tongTien.ToString("N0") + " VNĐ";
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoLuong.Text) || string.IsNullOrWhiteSpace(txtGiaNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập Số lượng và Giá nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int soLuong = int.Parse(txtSoLuong.Text);
                decimal giaNhap = decimal.Parse(txtGiaNhap.Text);
                decimal thanhTien = soLuong * giaNhap;

                // Tách Mã SP và Tên SP từ ComboBox
                string spSelected = cboSanPham.SelectedItem.ToString();
                string maSP = spSelected.Split('-')[0].Trim();
                string tenSP = spSelected.Split('-')[1].Trim();

                // Thêm vào lưới (Data Table)
                dtChiTiet.Rows.Add(maSP, tenSP, soLuong, giaNhap, thanhTien);

                // Reset ô nhập
                txtSoLuong.Clear();
                txtGiaNhap.Clear();
                cboSanPham.Focus();

                TinhTongTien();
            }
            catch
            {
                MessageBox.Show("Số lượng và Giá nhập phải là số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvChiTietNhap.CurrentRow != null)
            {
                int index = dgvChiTietNhap.CurrentRow.Index;
                dtChiTiet.Rows.RemoveAt(index);
                TinhTongTien();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng sản phẩm cần xóa trên lưới!", "Thông báo");
            }
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Phiếu nhập chưa có sản phẩm nào!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn lưu phiếu nhập này và cập nhật tồn kho?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Ở đây sau này bạn sẽ viết code Insert vào bảng PhieuNhap và ChiTietPhieuNhap trong CSDL
                MessageBox.Show("Đã lưu phiếu nhập thành công!", "Thông báo");
                TaoPhieuMoi(); // Reset lại toàn bộ form
            }
        }

        private void btnHuyPhieu_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn muốn hủy phiếu nhập hiện tại?", "Hủy", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                TaoPhieuMoi();
            }
        }
    }
}