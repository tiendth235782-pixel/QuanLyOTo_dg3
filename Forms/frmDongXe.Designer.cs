namespace QuanLyOTo.Forms
{
    partial class frmDongXe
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
            dgvDongXe = new DataGridView();
            groupBox2 = new GroupBox();
            label2 = new Label();
            groupBox1 = new GroupBox();
            cboHangXe = new ComboBox();
            label6 = new Label();
            btnThoat = new Button();
            txtTenDongXe = new TextBox();
            btnLamMoi = new Button();
            label3 = new Label();
            btnXoa = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtMoTa = new TextBox();
            colID = new DataGridViewTextBoxColumn();
            TenDongXe = new DataGridViewTextBoxColumn();
            HangXe = new DataGridViewTextBoxColumn();
            MoTa = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvDongXe).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label7.Location = new Point(385, 24);
            label7.Name = "label7";
            label7.Size = new Size(271, 38);
            label7.TabIndex = 15;
            label7.Text = "QUẢN LÝ DÒNG XE";
            // 
            // dgvDongXe
            // 
            dgvDongXe.AllowUserToAddRows = false;
            dgvDongXe.AllowUserToDeleteRows = false;
            dgvDongXe.AllowUserToResizeRows = false;
            dgvDongXe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDongXe.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDongXe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDongXe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDongXe.Columns.AddRange(new DataGridViewColumn[] { colID, TenDongXe, HangXe, MoTa });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDongXe.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDongXe.Dock = DockStyle.Fill;
            dgvDongXe.Location = new Point(3, 30);
            dgvDongXe.MultiSelect = false;
            dgvDongXe.Name = "dgvDongXe";
            dgvDongXe.ReadOnly = true;
            dgvDongXe.RowHeadersVisible = false;
            dgvDongXe.RowHeadersWidth = 51;
            dgvDongXe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDongXe.Size = new Size(526, 295);
            dgvDongXe.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvDongXe);
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            groupBox2.Location = new Point(513, 65);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(532, 328);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách các dòng xe";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 46);
            label2.Name = "label2";
            label2.Size = new Size(83, 28);
            label2.TabIndex = 0;
            label2.Text = "Hãng xe";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboHangXe);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(txtTenDongXe);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtMoTa);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            groupBox1.Location = new Point(12, 65);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(477, 325);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin dòng xe";
            // 
            // cboHangXe
            // 
            cboHangXe.FormattingEnabled = true;
            cboHangXe.Location = new Point(174, 41);
            cboHangXe.Name = "cboHangXe";
            cboHangXe.Size = new Size(289, 36);
            cboHangXe.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(41, 126);
            label6.Name = "label6";
            label6.Size = new Size(64, 28);
            label6.TabIndex = 0;
            label6.Text = "Mô tả";
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThoat.Location = new Point(319, 274);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(106, 40);
            btnThoat.TabIndex = 21;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // txtTenDongXe
            // 
            txtTenDongXe.Location = new Point(174, 83);
            txtTenDongXe.Name = "txtTenDongXe";
            txtTenDongXe.Size = new Size(289, 34);
            txtTenDongXe.TabIndex = 2;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLamMoi.Location = new Point(185, 274);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(106, 40);
            btnLamMoi.TabIndex = 20;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 86);
            label3.Name = "label3";
            label3.Size = new Size(117, 28);
            label3.TabIndex = 0;
            label3.Text = "Tên dòng xe";
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnXoa.Location = new Point(51, 274);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(106, 40);
            btnXoa.TabIndex = 19;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLuu.Location = new Point(185, 228);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(106, 40);
            btnLuu.TabIndex = 17;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSua.Location = new Point(319, 228);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(106, 40);
            btnSua.TabIndex = 18;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThem.Location = new Point(51, 228);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(106, 40);
            btnThem.TabIndex = 16;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(174, 123);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(289, 85);
            txtMoTa.TabIndex = 5;
            // 
            // colID
            // 
            colID.DataPropertyName = "ID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // TenDongXe
            // 
            TenDongXe.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            TenDongXe.DataPropertyName = "TenDongXe";
            TenDongXe.HeaderText = "Tên dòng xe";
            TenDongXe.MinimumWidth = 6;
            TenDongXe.Name = "TenDongXe";
            TenDongXe.ReadOnly = true;
            TenDongXe.Width = 146;
            // 
            // HangXe
            // 
            HangXe.DataPropertyName = "TenHangXe";
            HangXe.HeaderText = "Hãng xe";
            HangXe.MinimumWidth = 6;
            HangXe.Name = "HangXe";
            HangXe.ReadOnly = true;
            HangXe.Resizable = DataGridViewTriState.True;
            // 
            // MoTa
            // 
            MoTa.DataPropertyName = "MoTa";
            MoTa.HeaderText = "Mô tả";
            MoTa.MinimumWidth = 6;
            MoTa.Name = "MoTa";
            MoTa.ReadOnly = true;
            // 
            // frmDongXe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1041, 391);
            Controls.Add(label7);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmDongXe";
            Text = "QUẢN LÝ DÒNG XE";
            Load += frmDongXe_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDongXe).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label7;
        private GroupBox groupBox2;
        private TextBox txtTenHangXe;
        private Label label2;
        private GroupBox groupBox1;
        private Button btnChonAnh;
        private PictureBox picLogo;
        private TextBox txtMoTa;
        private Label label6;
        private TextBox txtQuocGia;
        private Label label5;
        private TextBox txtDiaChi;
        private Label label4;
        private TextBox txtTenDongXe;
        private Label label3;
        private Button btnThoat;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnLuu;
        private Button btnSua;
        private Button btnThem;
        private ComboBox cboHangXe;
        private System.Windows.Forms.DataGridView dgvDongXe;
        private DataGridViewTextBoxColumn s;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn TenDongXe;
        private DataGridViewTextBoxColumn HangXe;
        private DataGridViewTextBoxColumn MoTa;
    }
}