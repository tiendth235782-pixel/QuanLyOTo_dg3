namespace QuanLyOTo.Forms
{
    partial class frmXe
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
            label7 = new Label();
            groupBox1 = new GroupBox();
            btnThoat = new Button();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnThem = new Button();
            cboTinhTrang = new ComboBox();
            groupBox2 = new GroupBox();
            picHinhXe = new PictureBox();
            cboDongXe = new ComboBox();
            cboHangXe = new ComboBox();
            btnChonAnh = new Button();
            txtMoTa = new TextBox();
            label6 = new Label();
            txtSoLuong = new TextBox();
            txtGiaBan = new TextBox();
            txtMauSac = new TextBox();
            txtNamSanXuat = new TextBox();
            label8 = new Label();
            label10 = new Label();
            label1 = new Label();
            label9 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txtTenXe = new TextBox();
            label2 = new Label();
            groupBox3 = new GroupBox();
            dgvXe = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            TenXe = new DataGridViewTextBoxColumn();
            HangXe = new DataGridViewTextBoxColumn();
            DongXe = new DataGridViewTextBoxColumn();
            NamSanXuat = new DataGridViewTextBoxColumn();
            GiaBan = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            MauSac = new DataGridViewTextBoxColumn();
            TinhTrang = new DataGridViewTextBoxColumn();
            MoTa = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhXe).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvXe).BeginInit();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label7.Location = new Point(408, 22);
            label7.Name = "label7";
            label7.Size = new Size(179, 38);
            label7.TabIndex = 6;
            label7.Text = "QUẢN LÝ XE";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(cboTinhTrang);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(cboDongXe);
            groupBox1.Controls.Add(cboHangXe);
            groupBox1.Controls.Add(btnChonAnh);
            groupBox1.Controls.Add(txtMoTa);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtSoLuong);
            groupBox1.Controls.Add(txtGiaBan);
            groupBox1.Controls.Add(txtMauSac);
            groupBox1.Controls.Add(txtNamSanXuat);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTenXe);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            groupBox1.Location = new Point(13, 63);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(969, 467);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin xe";
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThoat.Location = new Point(810, 407);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(106, 40);
            btnThoat.TabIndex = 27;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLamMoi.Location = new Point(676, 407);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(106, 40);
            btnLamMoi.TabIndex = 26;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnXoa.Location = new Point(542, 407);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(106, 40);
            btnXoa.TabIndex = 25;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLuu.Location = new Point(676, 361);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(106, 40);
            btnLuu.TabIndex = 23;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSua.Location = new Point(810, 361);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(106, 40);
            btnSua.TabIndex = 24;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThem.Location = new Point(542, 361);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(106, 40);
            btnThem.TabIndex = 22;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(174, 323);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(199, 36);
            cboTinhTrang.TabIndex = 14;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(picHinhXe);
            groupBox2.Location = new Point(560, 43);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(344, 250);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "Hình ảnh xe";
            // 
            // picHinhXe
            // 
            picHinhXe.Location = new Point(6, 33);
            picHinhXe.Name = "picHinhXe";
            picHinhXe.Size = new Size(332, 211);
            picHinhXe.SizeMode = PictureBoxSizeMode.Zoom;
            picHinhXe.TabIndex = 2;
            picHinhXe.TabStop = false;
            // 
            // cboDongXe
            // 
            cboDongXe.FormattingEnabled = true;
            cboDongXe.Location = new Point(174, 122);
            cboDongXe.Name = "cboDongXe";
            cboDongXe.Size = new Size(288, 36);
            cboDongXe.TabIndex = 8;
            // 
            // cboHangXe
            // 
            cboHangXe.FormattingEnabled = true;
            cboHangXe.Location = new Point(174, 82);
            cboHangXe.Name = "cboHangXe";
            cboHangXe.Size = new Size(199, 36);
            cboHangXe.TabIndex = 8;
            // 
            // btnChonAnh
            // 
            btnChonAnh.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnChonAnh.Location = new Point(655, 299);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(154, 43);
            btnChonAnh.TabIndex = 6;
            btnChonAnh.Text = "Chọn ảnh";
            btnChonAnh.UseVisualStyleBackColor = true;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(174, 364);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(329, 85);
            txtMoTa.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(41, 367);
            label6.Name = "label6";
            label6.Size = new Size(64, 28);
            label6.TabIndex = 0;
            label6.Text = "Mô tả";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(174, 283);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(62, 34);
            txtSoLuong.TabIndex = 4;
            // 
            // txtGiaBan
            // 
            txtGiaBan.Location = new Point(174, 203);
            txtGiaBan.Name = "txtGiaBan";
            txtGiaBan.Size = new Size(175, 34);
            txtGiaBan.TabIndex = 4;
            // 
            // txtMauSac
            // 
            txtMauSac.Location = new Point(174, 243);
            txtMauSac.Name = "txtMauSac";
            txtMauSac.Size = new Size(118, 34);
            txtMauSac.TabIndex = 4;
            // 
            // txtNamSanXuat
            // 
            txtNamSanXuat.Location = new Point(174, 163);
            txtNamSanXuat.Name = "txtNamSanXuat";
            txtNamSanXuat.Size = new Size(118, 34);
            txtNamSanXuat.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(41, 327);
            label8.Name = "label8";
            label8.Size = new Size(101, 28);
            label8.TabIndex = 0;
            label8.Text = "Tình trạng";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(41, 286);
            label10.Name = "label10";
            label10.Size = new Size(92, 28);
            label10.TabIndex = 0;
            label10.Text = "Số lượng";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 206);
            label1.Name = "label1";
            label1.Size = new Size(79, 28);
            label1.TabIndex = 0;
            label1.Text = "Giá bán";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(41, 246);
            label9.Name = "label9";
            label9.Size = new Size(83, 28);
            label9.TabIndex = 0;
            label9.Text = "Màu sắc";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 166);
            label5.Name = "label5";
            label5.Size = new Size(130, 28);
            label5.TabIndex = 0;
            label5.Text = "Năm sản xuất";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 126);
            label4.Name = "label4";
            label4.Size = new Size(85, 28);
            label4.TabIndex = 0;
            label4.Text = "Dòng xe";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 86);
            label3.Name = "label3";
            label3.Size = new Size(83, 28);
            label3.TabIndex = 0;
            label3.Text = "Hãng xe";
            // 
            // txtTenXe
            // 
            txtTenXe.Location = new Point(174, 43);
            txtTenXe.Name = "txtTenXe";
            txtTenXe.Size = new Size(329, 34);
            txtTenXe.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 46);
            label2.Name = "label2";
            label2.Size = new Size(65, 28);
            label2.TabIndex = 0;
            label2.Text = "Tên xe";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvXe);
            groupBox3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            groupBox3.Location = new Point(0, 548);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(994, 381);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Danh sách các xe";
            // 
            // dgvXe
            // 
            dgvXe.AllowUserToAddRows = false;
            dgvXe.AllowUserToDeleteRows = false;
            dgvXe.AllowUserToResizeRows = false;
            dgvXe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXe.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvXe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvXe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvXe.Columns.AddRange(new DataGridViewColumn[] { colID, TenXe, HangXe, DongXe, NamSanXuat, GiaBan, SoLuong, MauSac, TinhTrang, MoTa });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvXe.DefaultCellStyle = dataGridViewCellStyle2;
            dgvXe.Dock = DockStyle.Fill;
            dgvXe.Location = new Point(3, 30);
            dgvXe.MultiSelect = false;
            dgvXe.Name = "dgvXe";
            dgvXe.ReadOnly = true;
            dgvXe.RowHeadersVisible = false;
            dgvXe.RowHeadersWidth = 51;
            dgvXe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvXe.Size = new Size(988, 348);
            dgvXe.TabIndex = 0;
            // 
            // colID
            // 
            colID.DataPropertyName = "XeID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // TenXe
            // 
            TenXe.DataPropertyName = "TenXe";
            TenXe.HeaderText = "Tên xe";
            TenXe.MinimumWidth = 6;
            TenXe.Name = "TenXe";
            TenXe.ReadOnly = true;
            // 
            // HangXe
            // 
            HangXe.DataPropertyName = "TenHangXe";
            HangXe.HeaderText = "Hãng xe";
            HangXe.MinimumWidth = 6;
            HangXe.Name = "HangXe";
            HangXe.ReadOnly = true;
            // 
            // DongXe
            // 
            DongXe.DataPropertyName = "TenDongXe";
            DongXe.HeaderText = "Dòng xe";
            DongXe.MinimumWidth = 6;
            DongXe.Name = "DongXe";
            DongXe.ReadOnly = true;
            // 
            // NamSanXuat
            // 
            NamSanXuat.DataPropertyName = "NamSanXuat";
            NamSanXuat.HeaderText = "Năm sản xuất";
            NamSanXuat.MinimumWidth = 6;
            NamSanXuat.Name = "NamSanXuat";
            NamSanXuat.ReadOnly = true;
            // 
            // GiaBan
            // 
            GiaBan.DataPropertyName = "GiaBan";
            GiaBan.HeaderText = "Giá bán";
            GiaBan.MinimumWidth = 6;
            GiaBan.Name = "GiaBan";
            GiaBan.ReadOnly = true;
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            SoLuong.ReadOnly = true;
            // 
            // MauSac
            // 
            MauSac.DataPropertyName = "MauSac";
            MauSac.HeaderText = "Màu sắc";
            MauSac.MinimumWidth = 6;
            MauSac.Name = "MauSac";
            MauSac.ReadOnly = true;
            // 
            // TinhTrang
            // 
            TinhTrang.DataPropertyName = "TinhTrang";
            TinhTrang.HeaderText = "Tình trạng";
            TinhTrang.MinimumWidth = 6;
            TinhTrang.Name = "TinhTrang";
            TinhTrang.ReadOnly = true;
            // 
            // MoTa
            // 
            MoTa.DataPropertyName = "MoTa";
            MoTa.HeaderText = "Mô tả";
            MoTa.MinimumWidth = 6;
            MoTa.Name = "MoTa";
            MoTa.ReadOnly = true;
            // 
            // frmXe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(994, 928);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(label7);
            Name = "frmXe";
            Text = "QUẢN LÝ XE";
            Load += frmXe_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picHinhXe).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvXe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label7;
        private GroupBox groupBox1;
        private Button btnChonAnh;
        private PictureBox picHinhXe;
        private TextBox txtMoTa;
        private Label label6;
        private TextBox txtNamSanXuat;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtTenXe;
        private Label label2;
        private TextBox txtGiaBan;
        private Label label8;
        private Label label1;
        private GroupBox groupBox2;
        private ComboBox cboDongXe;
        private ComboBox cboHangXe;
        private ComboBox cboTinhTrang;
        private TextBox txtSoLuong;
        private TextBox txtMauSac;
        private Label label10;
        private Label label9;
        private Button btnThoat;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnLuu;
        private Button btnSua;
        private Button btnThem;
        private GroupBox groupBox3;
        private DataGridView dgvXe;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn TenXe;
        private DataGridViewTextBoxColumn HangXe;
        private DataGridViewTextBoxColumn DongXe;
        private DataGridViewTextBoxColumn NamSanXuat;
        private DataGridViewTextBoxColumn GiaBan;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn MauSac;
        private DataGridViewTextBoxColumn TinhTrang;
        private DataGridViewTextBoxColumn MoTa;
    }
}