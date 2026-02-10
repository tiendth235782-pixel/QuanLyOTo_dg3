using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyOTo.Data;

namespace QuanLyOTo.Forms
{
    public partial class frmXe : Form
    {
        QLOTContext context = new QLOTContext();
        bool xuLyThem = false;
        int id;
        string imagesFolder = Application.StartupPath.Replace("bin\\Debug\\net6.0-windows", "Images");
        public frmXe()
        {
            InitializeComponent();
        }

        public void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            txtTenXe.Enabled = giaTri;
            cboHangXe.Enabled = giaTri;
            cboDongXe.Enabled = giaTri;
            txtNamSanXuat.Enabled = giaTri;
            txtGiaBan.Enabled = giaTri;
            txtMauSac.Enabled = giaTri;
            txtSoLuong.Enabled = giaTri;
            cboTinhTrang.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnChonAnh.Enabled = giaTri;
        }

        public void LayHangXeVaoComboBox()
        {
            cboHangXe.DataSource = context.HangXe.ToList();
            cboHangXe.ValueMember = "ID";
            cboHangXe.DisplayMember = "TenHangXe";
        }

        public void LayDongXeVaoComboBox()
        {
            cboDongXe.DataSource = context.DongXe.ToList();
            cboDongXe.ValueMember = "ID";
            cboDongXe.DisplayMember = "TenDongXe";
        }

        private void frmXe_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            LayHangXeVaoComboBox();
            LayDongXeVaoComboBox();

            dgvXe.AutoGenerateColumns = false;

            var ds = context.Xe
.Select(x => new
{
    x.XeID,
    x.TenXe,

    x.HangXeID,
    x.DongXeID,

    HangXe = context.HangXe
        .Where(h => h.ID == x.HangXeID)
        .Select(h => h.TenHangXe)
        .FirstOrDefault(),

    DongXe = context.DongXe
        .Where(d => d.ID == x.DongXeID)
        .Select(d => d.TenDongXe)
        .FirstOrDefault(),

    x.NamSanXuat,
    x.GiaBan,
    x.SoLuong,
    x.TinhTrang,
    x.MoTa
}).ToList();

            cboHangXe.SelectedIndex = -1;
            cboDongXe.SelectedIndex = -1;

            BindingSource bs = new BindingSource();
            bs.DataSource = ds;

            dgvXe.DataSource = bs;

            txtTenXe.DataBindings.Clear();
            txtTenXe.DataBindings.Add("Text", bs, "TenXe", false, DataSourceUpdateMode.Never);

            txtNamSanXuat.DataBindings.Clear();
            txtNamSanXuat.DataBindings.Add("Text", bs, "NamSanXuat", false, DataSourceUpdateMode.Never);

            txtGiaBan.DataBindings.Clear();
            txtGiaBan.DataBindings.Add("Text", bs, "GiaBan", false, DataSourceUpdateMode.Never);

            txtSoLuong.DataBindings.Clear();
            txtSoLuong.DataBindings.Add("Text", bs, "SoLuong", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bs, "MoTa", false, DataSourceUpdateMode.Never);

            cboHangXe.DataBindings.Clear();
            cboHangXe.DataBindings.Add("SelectedValue", bs, "HangXeID", false, DataSourceUpdateMode.Never);

            cboDongXe.DataBindings.Clear();
            cboDongXe.DataBindings.Add("SelectedValue", bs, "DongXeID", false, DataSourceUpdateMode.Never);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            frmXe_Load(sender, e);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenXe.Clear();
            txtNamSanXuat.Clear();
            txtGiaBan.Clear();
            txtSoLuong.Clear();
            txtMoTa.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvXe.CurrentRow.Cells["XeID"].Value);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenXe.Text))
            {
                MessageBox.Show("Vui lòng nhập tên xe");
            }
            else
            {
                if (xuLyThem)
                {
                    Xe x = new Xe();
                    x.TenXe = txtTenXe.Text;
                    x.HangXeID = Convert.ToInt32(cboHangXe.SelectedValue);
                    x.DongXeID = Convert.ToInt32(cboDongXe.SelectedValue);
                    x.NamSanXuat = Convert.ToInt32(txtNamSanXuat.Text);
                    x.GiaBan = Convert.ToDecimal(txtGiaBan.Text);
                    x.SoLuong = Convert.ToInt32(txtSoLuong.Text);
                    x.TinhTrang = cboTinhTrang.Text;
                    x.MoTa = txtMoTa.Text;


                    context.Xe.Add(x);
                }
                else
                {
                    Xe x = context.Xe.Find(id);

                    if (x != null)
                    {
                        x.TenXe = txtTenXe.Text;
                        x.HangXeID = Convert.ToInt32(cboHangXe.SelectedValue);
                        x.DongXeID = Convert.ToInt32(cboDongXe.SelectedValue);
                        x.NamSanXuat = Convert.ToInt32(txtNamSanXuat.Text);
                        x.GiaBan = Convert.ToDecimal(txtGiaBan.Text);
                        x.SoLuong = Convert.ToInt32(txtSoLuong.Text);
                        x.TinhTrang = cboTinhTrang.Text;
                        x.MoTa = txtMoTa.Text;

                        context.Xe.Update(x);
                    }
                }

                context.SaveChanges();
                frmXe_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa xe này?", "Xóa",
        MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvXe.CurrentRow.Cells["colID"].Value);

                Xe x = context.Xe.Find(id);

                if (x != null)
                {
                    context.Xe.Remove(x);
                    context.SaveChanges();
                }

                frmXe_Load(sender, e);
            }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Chọn hình ảnh xe";
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(openFileDialog.FileName);
                string fileSavePath = Path.Combine(imagesFolder, fileName);

                File.Copy(openFileDialog.FileName, fileSavePath, true);

                picHinhXe.Image = Image.FromFile(fileSavePath);
                picHinhXe.Tag = fileName; // lưu tên ảnh tạm
            }
        }
    }

}
