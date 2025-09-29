namespace Giao_Diện_Đăng_Nhập_Cờ_Vua
{
    partial class frmDN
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDN));
            this.lblMoiDen = new System.Windows.Forms.Label();
            this.chkLuu = new System.Windows.Forms.CheckBox();
            this.btnĐăngNhập = new System.Windows.Forms.Button();
            this.btnĐK = new System.Windows.Forms.Button();
            this.btnQMK = new System.Windows.Forms.Button();
            this.txtTK = new System.Windows.Forms.TextBox();
            this.txtMK = new System.Windows.Forms.TextBox();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.btnShow = new System.Windows.Forms.Button();
            this.btnHide = new System.Windows.Forms.Button();
            this.lblLuu = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblMoiDen
            // 
            this.lblMoiDen.BackColor = System.Drawing.Color.Transparent;
            this.lblMoiDen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoiDen.ForeColor = System.Drawing.Color.White;
            this.lblMoiDen.Location = new System.Drawing.Point(259, 510);
            this.lblMoiDen.Name = "lblMoiDen";
            this.lblMoiDen.Size = new System.Drawing.Size(149, 43);
            this.lblMoiDen.TabIndex = 0;
            this.lblMoiDen.Text = "Mới Đến ?";
            this.lblMoiDen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMoiDen.Click += new System.EventHandler(this.lblMoiDen_Click);
            // 
            // chkLuu
            // 
            this.chkLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkLuu.Location = new System.Drawing.Point(228, 297);
            this.chkLuu.Name = "chkLuu";
            this.chkLuu.Size = new System.Drawing.Size(17, 17);
            this.chkLuu.TabIndex = 1;
            this.chkLuu.UseVisualStyleBackColor = true;
            // 
            // btnĐăngNhập
            // 
            this.btnĐăngNhập.BackColor = System.Drawing.Color.Lime;
            this.btnĐăngNhập.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnĐăngNhập.Location = new System.Drawing.Point(328, 346);
            this.btnĐăngNhập.Name = "btnĐăngNhập";
            this.btnĐăngNhập.Size = new System.Drawing.Size(173, 48);
            this.btnĐăngNhập.TabIndex = 2;
            this.btnĐăngNhập.Text = "Đăng Nhập";
            this.btnĐăngNhập.UseVisualStyleBackColor = false;
            this.btnĐăngNhập.Click += new System.EventHandler(this.btnĐăngNhập_Click);
            // 
            // btnĐK
            // 
            this.btnĐK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnĐK.Location = new System.Drawing.Point(414, 510);
            this.btnĐK.Name = "btnĐK";
            this.btnĐK.Size = new System.Drawing.Size(384, 43);
            this.btnĐK.TabIndex = 3;
            this.btnĐK.Text = "Đăng kí - và bắt đầu chơi cờ ngay";
            this.btnĐK.UseVisualStyleBackColor = true;
            this.btnĐK.Click += new System.EventHandler(this.btnĐK_Click);
            // 
            // btnQMK
            // 
            this.btnQMK.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnQMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQMK.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnQMK.Location = new System.Drawing.Point(489, 285);
            this.btnQMK.Name = "btnQMK";
            this.btnQMK.Size = new System.Drawing.Size(188, 38);
            this.btnQMK.TabIndex = 4;
            this.btnQMK.Text = "Quên Mật Khẩu";
            this.btnQMK.UseVisualStyleBackColor = false;
            this.btnQMK.Click += new System.EventHandler(this.btnQMK_Click);
            // 
            // txtTK
            // 
            this.txtTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTK.Location = new System.Drawing.Point(246, 160);
            this.txtTK.Multiline = true;
            this.txtTK.Name = "txtTK";
            this.txtTK.Size = new System.Drawing.Size(300, 32);
            this.txtTK.TabIndex = 5;
            // 
            // txtMK
            // 
            this.txtMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMK.Location = new System.Drawing.Point(246, 231);
            this.txtMK.Multiline = true;
            this.txtMK.Name = "txtMK";
            this.txtMK.Size = new System.Drawing.Size(300, 32);
            this.txtMK.TabIndex = 6;
            this.txtMK.TextChanged += new System.EventHandler(this.txtMK_TextChanged);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.Lime;
            this.lblTieuDe.Location = new System.Drawing.Point(280, 56);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(139, 46);
            this.lblTieuDe.TabIndex = 9;
            this.lblTieuDe.Text = "Chess";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.DarkGray;
            this.btnShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShow.Image = ((System.Drawing.Image)(resources.GetObject("btnShow.Image")));
            this.btnShow.Location = new System.Drawing.Point(509, 232);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(37, 31);
            this.btnShow.TabIndex = 10;
            this.btnShow.Text = "S";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // btnHide
            // 
            this.btnHide.BackColor = System.Drawing.Color.DarkGray;
            this.btnHide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHide.Image = ((System.Drawing.Image)(resources.GetObject("btnHide.Image")));
            this.btnHide.Location = new System.Drawing.Point(509, 232);
            this.btnHide.Name = "btnHide";
            this.btnHide.Size = new System.Drawing.Size(37, 31);
            this.btnHide.TabIndex = 11;
            this.btnHide.Text = "H";
            this.btnHide.UseVisualStyleBackColor = false;
            this.btnHide.Click += new System.EventHandler(this.btnHide_Click);
            // 
            // lblLuu
            // 
            this.lblLuu.BackColor = System.Drawing.Color.Transparent;
            this.lblLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLuu.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblLuu.Location = new System.Drawing.Point(251, 291);
            this.lblLuu.Name = "lblLuu";
            this.lblLuu.Size = new System.Drawing.Size(100, 26);
            this.lblLuu.TabIndex = 12;
            this.lblLuu.Text = "Nhớ Tôi";
            this.lblLuu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmDN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(860, 781);
            this.Controls.Add(this.lblLuu);
            this.Controls.Add(this.btnHide);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.txtMK);
            this.Controls.Add(this.txtTK);
            this.Controls.Add(this.btnQMK);
            this.Controls.Add(this.btnĐK);
            this.Controls.Add(this.btnĐăngNhập);
            this.Controls.Add(this.chkLuu);
            this.Controls.Add(this.lblMoiDen);
            this.Name = "frmDN";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMoiDen;
        private System.Windows.Forms.CheckBox chkLuu;
        private System.Windows.Forms.Button btnĐăngNhập;
        private System.Windows.Forms.Button btnĐK;
        private System.Windows.Forms.Button btnQMK;
        private System.Windows.Forms.TextBox txtTK;
        private System.Windows.Forms.TextBox txtMK;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Button btnHide;
        private System.Windows.Forms.Label lblLuu;
    }
}

