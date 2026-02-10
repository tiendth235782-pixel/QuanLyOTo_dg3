namespace QuanLyOTo.Forms
{
    partial class frmMain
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
            panelTrai = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            btnXe = new Button();
            panelTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelTrai
            // 
            panelTrai.BackColor = Color.FromArgb(17, 17, 17);
            panelTrai.Controls.Add(btnXe);
            panelTrai.Controls.Add(label1);
            panelTrai.Controls.Add(pictureBox1);
            panelTrai.Dock = DockStyle.Left;
            panelTrai.Location = new Point(0, 0);
            panelTrai.Name = "panelTrai";
            panelTrai.Size = new Size(246, 653);
            panelTrai.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logo;
            pictureBox1.Location = new Point(17, 16);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(81, 40);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.ForeColor = Color.White;
            label1.Location = new Point(100, 21);
            label1.Name = "label1";
            label1.Size = new Size(132, 31);
            label1.TabIndex = 1;
            label1.Text = "TIEN AUTO";
            // 
            // btnXe
            // 
            btnXe.FlatAppearance.BorderSize = 0;
            btnXe.FlatStyle = FlatStyle.Flat;
            btnXe.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnXe.ForeColor = Color.White;
            btnXe.Location = new Point(17, 124);
            btnXe.Name = "btnXe";
            btnXe.Size = new Size(215, 55);
            btnXe.TabIndex = 2;
            btnXe.Text = "button1";
            btnXe.UseVisualStyleBackColor = true;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 653);
            Controls.Add(panelTrai);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PHẦN MỀM QUẢN LÝ CỬA HÀNG BÁN Ô TÔ";
            panelTrai.ResumeLayout(false);
            panelTrai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTrai;
        private PictureBox pictureBox1;
        private Label label1;
        private Button btnXe;
    }
}