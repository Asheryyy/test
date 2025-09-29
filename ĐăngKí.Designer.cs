namespace Giao_Diện_Đăng_Nhập_Cờ_Vua
{
    partial class frmDK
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDK));
            this.btnĐK = new System.Windows.Forms.Button();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblTK = new System.Windows.Forms.Label();
            this.lblMK = new System.Windows.Forms.Label();
            this.lblNLMK = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTK = new System.Windows.Forms.TextBox();
            this.txtMK = new System.Windows.Forms.TextBox();
            this.txtNLMK = new System.Windows.Forms.TextBox();
            this.btnShow1 = new System.Windows.Forms.Button();
            this.btnShow2 = new System.Windows.Forms.Button();
            this.btnHide1 = new System.Windows.Forms.Button();
            this.btnHide2 = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnĐK
            // 
            this.btnĐK.BackColor = System.Drawing.Color.Lime;
            this.btnĐK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnĐK.Location = new System.Drawing.Point(334, 344);
            this.btnĐK.Name = "btnĐK";
            this.btnĐK.Size = new System.Drawing.Size(115, 38);
            this.btnĐK.TabIndex = 0;
            this.btnĐK.Text = "Đăng Kí";
            this.btnĐK.UseVisualStyleBackColor = false;
            this.btnĐK.Click += new System.EventHandler(this.btnĐK_Click);
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(63, 73);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(132, 23);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "Email";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTK
            // 
            this.lblTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTK.Location = new System.Drawing.Point(63, 133);
            this.lblTK.Name = "lblTK";
            this.lblTK.Size = new System.Drawing.Size(132, 23);
            this.lblTK.TabIndex = 2;
            this.lblTK.Text = "Tài Khoản";
            this.lblTK.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMK
            // 
            this.lblMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMK.Location = new System.Drawing.Point(63, 199);
            this.lblMK.Name = "lblMK";
            this.lblMK.Size = new System.Drawing.Size(132, 23);
            this.lblMK.TabIndex = 3;
            this.lblMK.Text = "Mật Khẩu";
            this.lblMK.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNLMK
            // 
            this.lblNLMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNLMK.Location = new System.Drawing.Point(63, 273);
            this.lblNLMK.Name = "lblNLMK";
            this.lblNLMK.Size = new System.Drawing.Size(191, 23);
            this.lblNLMK.TabIndex = 4;
            this.lblNLMK.Text = "Nhập Lại Mật Khẩu";
            this.lblNLMK.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(292, 69);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(268, 27);
            this.txtEmail.TabIndex = 5;
            // 
            // txtTK
            // 
            this.txtTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTK.Location = new System.Drawing.Point(292, 129);
            this.txtTK.Name = "txtTK";
            this.txtTK.Size = new System.Drawing.Size(268, 27);
            this.txtTK.TabIndex = 6;
            // 
            // txtMK
            // 
            this.txtMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMK.Location = new System.Drawing.Point(292, 195);
            this.txtMK.Name = "txtMK";
            this.txtMK.Size = new System.Drawing.Size(268, 27);
            this.txtMK.TabIndex = 7;
            // 
            // txtNLMK
            // 
            this.txtNLMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNLMK.Location = new System.Drawing.Point(292, 269);
            this.txtNLMK.Name = "txtNLMK";
            this.txtNLMK.Size = new System.Drawing.Size(268, 27);
            this.txtNLMK.TabIndex = 8;
            // 
            // btnShow1
            // 
            this.btnShow1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShow1.Image = ((System.Drawing.Image)(resources.GetObject("btnShow1.Image")));
            this.btnShow1.Location = new System.Drawing.Point(521, 197);
            this.btnShow1.Name = "btnShow1";
            this.btnShow1.Size = new System.Drawing.Size(39, 25);
            this.btnShow1.TabIndex = 9;
            this.btnShow1.UseVisualStyleBackColor = true;
            this.btnShow1.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnShow2
            // 
            this.btnShow2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShow2.Image = ((System.Drawing.Image)(resources.GetObject("btnShow2.Image")));
            this.btnShow2.Location = new System.Drawing.Point(521, 271);
            this.btnShow2.Name = "btnShow2";
            this.btnShow2.Size = new System.Drawing.Size(39, 25);
            this.btnShow2.TabIndex = 10;
            this.btnShow2.UseVisualStyleBackColor = true;
            this.btnShow2.Click += new System.EventHandler(this.btnShow2_Click);
            // 
            // btnHide1
            // 
            this.btnHide1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHide1.Image = ((System.Drawing.Image)(resources.GetObject("btnHide1.Image")));
            this.btnHide1.Location = new System.Drawing.Point(521, 197);
            this.btnHide1.Name = "btnHide1";
            this.btnHide1.Size = new System.Drawing.Size(39, 25);
            this.btnHide1.TabIndex = 11;
            this.btnHide1.UseVisualStyleBackColor = true;
            this.btnHide1.Click += new System.EventHandler(this.btnHide1_Click);
            // 
            // btnHide2
            // 
            this.btnHide2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHide2.Image = ((System.Drawing.Image)(resources.GetObject("btnHide2.Image")));
            this.btnHide2.Location = new System.Drawing.Point(521, 271);
            this.btnHide2.Name = "btnHide2";
            this.btnHide2.Size = new System.Drawing.Size(39, 25);
            this.btnHide2.TabIndex = 12;
            this.btnHide2.UseVisualStyleBackColor = true;
            this.btnHide2.Click += new System.EventHandler(this.btnHide2_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmDK
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnHide2);
            this.Controls.Add(this.btnHide1);
            this.Controls.Add(this.btnShow2);
            this.Controls.Add(this.btnShow1);
            this.Controls.Add(this.txtNLMK);
            this.Controls.Add(this.txtMK);
            this.Controls.Add(this.txtTK);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblNLMK);
            this.Controls.Add(this.lblMK);
            this.Controls.Add(this.lblTK);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.btnĐK);
            this.Name = "frmDK";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng_Kí";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnĐK;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblTK;
        private System.Windows.Forms.Label lblMK;
        private System.Windows.Forms.Label lblNLMK;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtTK;
        private System.Windows.Forms.TextBox txtNLMK;
        private System.Windows.Forms.Button btnShow1;
        private System.Windows.Forms.Button btnShow2;
        private System.Windows.Forms.Button btnHide1;
        private System.Windows.Forms.Button btnHide2;
        private System.Windows.Forms.TextBox txtMK;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}