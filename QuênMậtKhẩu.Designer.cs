namespace Giao_Diện_Đăng_Nhập_Cờ_Vua
{
    partial class frmQuenMk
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuenMk));
            this.txtQuenMK = new System.Windows.Forms.TextBox();
            this.lblQuenMK = new System.Windows.Forms.Label();
            this.btnGui = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtQuenMK
            // 
            this.txtQuenMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuenMK.Location = new System.Drawing.Point(363, 164);
            this.txtQuenMK.Name = "txtQuenMK";
            this.txtQuenMK.Size = new System.Drawing.Size(365, 27);
            this.txtQuenMK.TabIndex = 0;
            this.txtQuenMK.TextChanged += new System.EventHandler(this.txtQuenMK_TextChanged);
            // 
            // lblQuenMK
            // 
            this.lblQuenMK.BackColor = System.Drawing.Color.Transparent;
            this.lblQuenMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuenMK.Location = new System.Drawing.Point(12, 167);
            this.lblQuenMK.Name = "lblQuenMK";
            this.lblQuenMK.Size = new System.Drawing.Size(334, 23);
            this.lblQuenMK.TabIndex = 1;
            this.lblQuenMK.Text = "Nhập Email hoặc số điện thoại";
            // 
            // btnGui
            // 
            this.btnGui.BackColor = System.Drawing.Color.SpringGreen;
            this.btnGui.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGui.Location = new System.Drawing.Point(304, 285);
            this.btnGui.Name = "btnGui";
            this.btnGui.Size = new System.Drawing.Size(122, 33);
            this.btnGui.TabIndex = 2;
            this.btnGui.Text = "Gửi";
            this.btnGui.UseVisualStyleBackColor = false;
            // 
            // frmQuenMk
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnGui);
            this.Controls.Add(this.lblQuenMK);
            this.Controls.Add(this.txtQuenMK);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "frmQuenMk";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quên_Mật_Khẩu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtQuenMK;
        private System.Windows.Forms.Label lblQuenMK;
        private System.Windows.Forms.Button btnGui;
    }
}