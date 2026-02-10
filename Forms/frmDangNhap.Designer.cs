namespace QuanLyOTo.Forms
{
    partial class frmDangNhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picNen = new PictureBox();
            panelPhai = new Panel();
            btnThoat = new Button();
            btnDangNhap = new Button();
            chkQuenMatKhau = new CheckBox();
            txtMatKhau = new TextBox();
            label3 = new Label();
            txtTenDangNhap = new TextBox();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picNen).BeginInit();
            panelPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // picNen
            // 
            picNen.Dock = DockStyle.Fill;
            picNen.Image = Properties.Resources.Background_DangNhap;
            picNen.Location = new Point(0, 0);
            picNen.Name = "picNen";
            picNen.Size = new Size(706, 471);
            picNen.SizeMode = PictureBoxSizeMode.Zoom;
            picNen.TabIndex = 1;
            picNen.TabStop = false;
            // 
            // panelPhai
            // 
            panelPhai.BackColor = Color.Transparent;
            panelPhai.BackgroundImageLayout = ImageLayout.None;
            panelPhai.Controls.Add(btnThoat);
            panelPhai.Controls.Add(btnDangNhap);
            panelPhai.Controls.Add(chkQuenMatKhau);
            panelPhai.Controls.Add(txtMatKhau);
            panelPhai.Controls.Add(label3);
            panelPhai.Controls.Add(txtTenDangNhap);
            panelPhai.Controls.Add(label2);
            panelPhai.Controls.Add(label1);
            panelPhai.Controls.Add(pictureBox1);
            panelPhai.Dock = DockStyle.Right;
            panelPhai.ForeColor = Color.Transparent;
            panelPhai.Location = new Point(324, 0);
            panelPhai.Name = "panelPhai";
            panelPhai.Size = new Size(382, 471);
            panelPhai.TabIndex = 0;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.Transparent;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(209, 385);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(125, 48);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnDangNhap
            // 
            btnDangNhap.BackColor = Color.Gold;
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnDangNhap.ForeColor = Color.Black;
            btnDangNhap.Location = new Point(49, 385);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(125, 48);
            btnDangNhap.TabIndex = 7;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // chkQuenMatKhau
            // 
            chkQuenMatKhau.AutoSize = true;
            chkQuenMatKhau.Font = new Font("Segoe UI", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 163);
            chkQuenMatKhau.ForeColor = Color.White;
            chkQuenMatKhau.Location = new Point(33, 337);
            chkQuenMatKhau.Name = "chkQuenMatKhau";
            chkQuenMatKhau.Size = new Size(152, 27);
            chkQuenMatKhau.TabIndex = 6;
            chkQuenMatKhau.Text = "Quên mật khẩu!";
            chkQuenMatKhau.UseVisualStyleBackColor = true;
            chkQuenMatKhau.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtMatKhau.Location = new Point(33, 297);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(316, 34);
            txtMatKhau.TabIndex = 5;
            txtMatKhau.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label3.ForeColor = Color.White;
            label3.Location = new Point(33, 257);
            label3.Name = "label3";
            label3.Size = new Size(98, 28);
            label3.TabIndex = 4;
            label3.Text = "Mật khẩu:";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtTenDangNhap.Location = new Point(33, 207);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(316, 34);
            txtTenDangNhap.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.ForeColor = Color.White;
            label2.Location = new Point(33, 167);
            label2.Name = "label2";
            label2.Size = new Size(144, 28);
            label2.TabIndex = 2;
            label2.Text = "Tên đăng nhập:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.ForeColor = Color.White;
            label1.Location = new Point(53, 112);
            label1.Name = "label1";
            label1.Size = new Size(277, 31);
            label1.TabIndex = 1;
            label1.Text = "ĐĂNG NHẬP HỆ THỐNG";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.logo;
            pictureBox1.Location = new Point(151, 69);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(81, 40);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // frmDangNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(706, 471);
            Controls.Add(panelPhai);
            Controls.Add(picNen);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ĐĂNG NHẬP HỆ THỐNG";
            Load += frmDangNhap_Load;
            ((System.ComponentModel.ISupportInitialize)picNen).EndInit();
            panelPhai.ResumeLayout(false);
            panelPhai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picNen;
        private Panel panelPhai;
        private Button btnThoat;
        private Button btnDangNhap;
        private CheckBox chkQuenMatKhau;
        private TextBox txtMatKhau;
        private Label label3;
        private TextBox txtTenDangNhap;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox1;
    }
}