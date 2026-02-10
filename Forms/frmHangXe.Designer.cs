namespace QuanLyOTo.Forms
{
    partial class frmHangXe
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            btnChonAnh = new Button();
            txtMoTa = new TextBox();
            btnThoat = new Button();
            label6 = new Label();
            btnLamMoi = new Button();
            txtQuocGia = new TextBox();
            btnXoa = new Button();
            btnLuu = new Button();
            label5 = new Label();
            btnSua = new Button();
            txtDiaChi = new TextBox();
            btnThem = new Button();
            label4 = new Label();
            txtDienThoai = new TextBox();
            label3 = new Label();
            txtTenHangXe = new TextBox();
            label2 = new Label();
            groupBox3 = new GroupBox();
            picLogo = new PictureBox();
            groupBox2 = new GroupBox();
            dgvHangXe = new DataGridView();
            label7 = new Label();
            ID = new DataGridViewTextBoxColumn();
            TenHangXe = new DataGridViewTextBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            QuocGia = new DataGridViewTextBoxColumn();
            MoTa = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHangXe).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnChonAnh);
            groupBox1.Controls.Add(txtMoTa);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(txtQuocGia);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtDienThoai);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTenHangXe);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            groupBox1.Location = new Point(0, 71);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(821, 377);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hãng xe";
            // 
            // btnChonAnh
            // 
            btnChonAnh.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnChonAnh.Location = new Point(585, 245);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(154, 43);
            btnChonAnh.TabIndex = 6;
            btnChonAnh.Text = "Chọn ảnh";
            btnChonAnh.UseVisualStyleBackColor = true;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(174, 203);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(329, 85);
            txtMoTa.TabIndex = 5;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThoat.Location = new Point(672, 323);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(106, 40);
            btnThoat.TabIndex = 12;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(41, 206);
            label6.Name = "label6";
            label6.Size = new Size(64, 28);
            label6.TabIndex = 0;
            label6.Text = "Mô tả";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLamMoi.Location = new Point(546, 323);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(106, 40);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // txtQuocGia
            // 
            txtQuocGia.Location = new Point(174, 163);
            txtQuocGia.Name = "txtQuocGia";
            txtQuocGia.Size = new Size(329, 34);
            txtQuocGia.TabIndex = 4;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnXoa.Location = new Point(420, 323);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(106, 40);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLuu.Location = new Point(168, 323);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(106, 40);
            btnLuu.TabIndex = 8;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 166);
            label5.Name = "label5";
            label5.Size = new Size(91, 28);
            label5.TabIndex = 0;
            label5.Text = "Quốc gia";
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSua.Location = new Point(294, 323);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(106, 40);
            btnSua.TabIndex = 9;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(174, 123);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(329, 34);
            txtDiaChi.TabIndex = 3;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThem.Location = new Point(42, 323);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(106, 40);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 126);
            label4.Name = "label4";
            label4.Size = new Size(71, 28);
            label4.TabIndex = 0;
            label4.Text = "Địa chỉ";
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(174, 83);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(329, 34);
            txtDienThoai.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 86);
            label3.Name = "label3";
            label3.Size = new Size(102, 28);
            label3.TabIndex = 0;
            label3.Text = "Điện thoại";
            // 
            // txtTenHangXe
            // 
            txtTenHangXe.Location = new Point(174, 43);
            txtTenHangXe.Name = "txtTenHangXe";
            txtTenHangXe.Size = new Size(329, 34);
            txtTenHangXe.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 46);
            label2.Name = "label2";
            label2.Size = new Size(114, 28);
            label2.TabIndex = 0;
            label2.Text = "Tên hãng xe";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(picLogo);
            groupBox3.Location = new Point(569, 39);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(186, 200);
            groupBox3.TabIndex = 13;
            groupBox3.TabStop = false;
            groupBox3.Text = "Logo hãng xe";
            // 
            // picLogo
            // 
            picLogo.Location = new Point(12, 33);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(160, 160);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvHangXe);
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            groupBox2.Location = new Point(0, 468);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(821, 328);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách các hãng xe";
            // 
            // dgvHangXe
            // 
            dgvHangXe.AllowUserToAddRows = false;
            dgvHangXe.AllowUserToDeleteRows = false;
            dgvHangXe.AllowUserToResizeRows = false;
            dgvHangXe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHangXe.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvHangXe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHangXe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHangXe.Columns.AddRange(new DataGridViewColumn[] { ID, TenHangXe, DienThoai, DiaChi, QuocGia, MoTa });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvHangXe.DefaultCellStyle = dataGridViewCellStyle2;
            dgvHangXe.Dock = DockStyle.Fill;
            dgvHangXe.Location = new Point(3, 30);
            dgvHangXe.MultiSelect = false;
            dgvHangXe.Name = "dgvHangXe";
            dgvHangXe.ReadOnly = true;
            dgvHangXe.RowHeadersVisible = false;
            dgvHangXe.RowHeadersWidth = 51;
            dgvHangXe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHangXe.Size = new Size(815, 295);
            dgvHangXe.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label7.Location = new Point(275, 21);
            label7.Name = "label7";
            label7.Size = new Size(270, 38);
            label7.TabIndex = 5;
            label7.Text = "QUẢN LÝ HÃNG XE";
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // TenHangXe
            // 
            TenHangXe.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            TenHangXe.DataPropertyName = "TenHangXe";
            TenHangXe.HeaderText = "Tên hãng xe";
            TenHangXe.MinimumWidth = 6;
            TenHangXe.Name = "TenHangXe";
            TenHangXe.ReadOnly = true;
            TenHangXe.Width = 143;
            // 
            // DienThoai
            // 
            DienThoai.DataPropertyName = "DienThoai";
            DienThoai.HeaderText = "Điện thoại";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            DienThoai.ReadOnly = true;
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            DiaChi.ReadOnly = true;
            // 
            // QuocGia
            // 
            QuocGia.DataPropertyName = "QuocGia";
            QuocGia.HeaderText = "Quốc gia";
            QuocGia.MinimumWidth = 6;
            QuocGia.Name = "QuocGia";
            QuocGia.ReadOnly = true;
            // 
            // MoTa
            // 
            MoTa.HeaderText = "Mô tả";
            MoTa.MinimumWidth = 6;
            MoTa.Name = "MoTa";
            MoTa.ReadOnly = true;
            // 
            // frmHangXe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(821, 794);
            Controls.Add(label7);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmHangXe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ HÃNG XE";
            Load += frmHangXe_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHangXe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox1;
        private Button btnChonAnh;
        private PictureBox picLogo;
        private TextBox txtMoTa;
        private Label label6;
        private TextBox txtQuocGia;
        private Label label5;
        private TextBox txtDiaChi;
        private Label label4;
        private TextBox txtDienThoai;
        private Label label3;
        private TextBox txtTenHangXe;
        private Label label2;
        private Button btnThem;
        private Button btnLuu;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnThoat;
        private GroupBox groupBox2;
        private Label label7;
        private GroupBox groupBox3;
        private DataGridView dgvHangXe;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenHangXe;
        private DataGridViewTextBoxColumn DienThoai;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn QuocGia;
        private DataGridViewTextBoxColumn MoTa;
    }
}