using QuanLyOTo.Data;
using System.IO;

namespace QuanLyOTo.Forms
{
    public partial class frmHangXe : Form
    {
        QLOTContext context = new QLOTContext();
        bool xuLyThem = false;
        int id;
        string duongDanAnh = "";

        public frmHangXe()
        {
            InitializeComponent();
        }

        void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnLamMoi.Enabled = giaTri;

            txtTenHangXe.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtQuocGia.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            picLogo.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnChonAnh.Enabled = giaTri;
        }


        private void frmHangXe_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            dgvHangXe.AutoGenerateColumns = false;

            List<HangXe> hx = context.HangXe.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = hx;

            txtTenHangXe.DataBindings.Clear();
            txtTenHangXe.DataBindings.Add("Text", bindingSource, "TenHangXe", false, DataSourceUpdateMode.Never);

            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", false, DataSourceUpdateMode.Never);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);

            txtQuocGia.DataBindings.Clear();
            txtQuocGia.DataBindings.Add("Text", bindingSource, "QuocGia", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            picLogo.DataBindings.Clear();
            picLogo.DataBindings.Add("ImageLocation", bindingSource, "Logo", false, DataSourceUpdateMode.Never);

            dgvHangXe.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenHangXe.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtQuocGia.Clear();
            txtMoTa.Clear();
            picLogo.Image = null;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenHangXe.Text))
            {
                MessageBox.Show("Vui lòng nhập tên hãng xe!", "Lỗi");
            }
            else
            {
                if (xuLyThem)
                {
                    HangXe hx = new HangXe();
                    hx.TenHangXe = txtTenHangXe.Text;
                    hx.DienThoai = txtDienThoai.Text;
                    hx.DiaChi = txtDiaChi.Text;
                    hx.QuocGia = txtQuocGia.Text;
                    hx.MoTa = txtMoTa.Text;
                    hx.Logo = duongDanAnh;

                    context.HangXe.Add(hx);
                    context.SaveChanges();
                }
                else
                {
                    HangXe hx = context.HangXe.Find(id);

                    if (hx != null)
                    {
                        hx.TenHangXe = txtTenHangXe.Text;
                        hx.DienThoai = txtDienThoai.Text;
                        hx.DiaChi = txtDiaChi.Text;
                        hx.QuocGia = txtQuocGia.Text;
                        hx.MoTa = txtMoTa.Text;
                        hx.Logo = duongDanAnh;

                        context.HangXe.Update(hx);
                        context.SaveChanges();
                    }
                }

                frmHangXe_Load(sender, e);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvHangXe.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa hãng xe " + txtTenHangXe.Text + "?",
        "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvHangXe.CurrentRow.Cells["ID"].Value.ToString());

                HangXe hx = context.HangXe.Find(id);

                if (hx != null)
                {
                    context.HangXe.Remove(hx);
                    context.SaveChanges();
                }

                frmHangXe_Load(sender, e);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            frmHangXe_Load(sender, e);
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Title = "Chọn hình ảnh";
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (open.ShowDialog() == DialogResult.OK)
            {
                duongDanAnh = open.FileName;

                // hiển thị lên PictureBox
                picLogo.Image = Image.FromFile(duongDanAnh);
                picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
