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
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            panelPhai.Parent = picNen;
            panelPhai.BackColor = Color.FromArgb(60, 0, 0, 0);
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text.Trim();
            string password = txtMatKhau.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            using (var db = new QLOTContext())
            {
                var user = db.TaiKhoan
                             .FirstOrDefault(t => t.TenDangNhap == username
                                               && t.MatKhau == password);

                if (user != null)
                {
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo");

                    frmMain f = new frmMain();
                    f.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi");
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Đóng ứng dụng
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text.Trim();

            if (username == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập trước!", "Thông báo");
                return;
            }

            using (var db = new QLOTContext())
            {
                var tk = db.TaiKhoan
                           .FirstOrDefault(x => x.TenDangNhap == username);

                if (tk != null)
                {
                    MessageBox.Show("Mật khẩu của bạn là: " + tk.MatKhau, "Quên mật khẩu");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy tài khoản!");
                }
            }

            chkQuenMatKhau.Checked = false;
        }
    }
}
