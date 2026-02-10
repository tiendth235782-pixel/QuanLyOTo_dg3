using QuanLyOTo.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace QuanLyOTo.Forms
{
    public partial class frmDongXe : Form
    {
        QLOTContext context = new QLOTContext();
        bool xuLyThem = false;
        int id;
        public frmDongXe()
        {
            InitializeComponent();
        }

        void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            cboHangXe.Enabled = giaTri;
            txtTenDongXe.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmDongXe_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            dgvDongXe.AutoGenerateColumns = false;

            List<DanhSachDongXe> dx = context.DongXe
            .Select(r => new DanhSachDongXe
            {
                ID = r.ID,
                HangXeID = r.HangXeID,
                TenHangXe = context.HangXe
                             .Where(h => h.ID == r.HangXeID)
                             .Select(h => h.TenHangXe)
                             .FirstOrDefault(),
                TenDongXe = r.TenDongXe,
                MoTa = r.MoTa
            }).ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = dx;

            txtTenDongXe.DataBindings.Clear();
            txtTenDongXe.DataBindings.Add("Text", bindingSource, "TenDongXe", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            cboHangXe.DataBindings.Clear();
            cboHangXe.DataBindings.Add("SelectedValue", bindingSource, "HangXeID", false, DataSourceUpdateMode.Never);

            dgvDongXe.DataSource = bindingSource;

            LayHangXeVaoComboBox();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenDongXe.Clear();
            txtMoTa.Clear();
            cboHangXe.SelectedIndex = -1;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvDongXe.CurrentRow.Cells["colID"].Value);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDongXe.Text))
            {
                MessageBox.Show("Vui lòng nhập tên dòng xe");
                return;
            }

            if (xuLyThem)
            {
                DongXe dx = new DongXe();
                dx.TenDongXe = txtTenDongXe.Text;
                dx.HangXeID = Convert.ToInt32(cboHangXe.SelectedValue);
                dx.MoTa = txtMoTa.Text;

                context.DongXe.Add(dx);
            }
            else
            {
                DongXe dx = context.DongXe.Find(id);

                if (dx != null)
                {
                    dx.TenDongXe = txtTenDongXe.Text;
                    dx.HangXeID = Convert.ToInt32(cboHangXe.SelectedValue);
                    dx.MoTa = txtMoTa.Text;

                    context.DongXe.Update(dx);
                }
            }

            context.SaveChanges();
            frmDongXe_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa dòng xe?", "Xóa",
        MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvDongXe.CurrentRow.Cells["colID"].Value);

                DongXe dx = context.DongXe.Find(id);

                if (dx != null)
                    context.DongXe.Remove(dx);

                context.SaveChanges();
                frmDongXe_Load(sender, e);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            frmDongXe_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        public void LayHangXeVaoComboBox()
        {
            cboHangXe.DataSource = context.HangXe.ToList();
            cboHangXe.ValueMember = "ID";
            cboHangXe.DisplayMember = "TenHangXe";
        }
    }
}
