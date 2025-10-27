namespace Hoá_Đơn_Bán_Hàng
{
    partial class DangNhap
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
            label1 = new Label();
            label2 = new Label();
            txt_DangNhap = new TextBox();
            txt_MatKhau = new TextBox();
            btn_DangNhap = new Button();
            btn_Thoat = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(133, 96);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 0;
            label1.Text = "Đăng nhập";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(133, 161);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 0;
            label2.Text = "Mật khẩu";
            // 
            // txt_DangNhap
            // 
            txt_DangNhap.Location = new Point(286, 93);
            txt_DangNhap.Name = "txt_DangNhap";
            txt_DangNhap.Size = new Size(249, 27);
            txt_DangNhap.TabIndex = 1;
            // 
            // txt_MatKhau
            // 
            txt_MatKhau.Location = new Point(286, 154);
            txt_MatKhau.Name = "txt_MatKhau";
            txt_MatKhau.PasswordChar = '*';
            txt_MatKhau.Size = new Size(249, 27);
            txt_MatKhau.TabIndex = 1;
            // 
            // btn_DangNhap
            // 
            btn_DangNhap.Location = new Point(133, 233);
            btn_DangNhap.Name = "btn_DangNhap";
            btn_DangNhap.Size = new Size(129, 29);
            btn_DangNhap.TabIndex = 2;
            btn_DangNhap.Text = "Đăng nhập";
            btn_DangNhap.UseVisualStyleBackColor = true;
            btn_DangNhap.Click += btn_DangNhap_Click;
            // 
            // btn_Thoat
            // 
            btn_Thoat.Location = new Point(406, 233);
            btn_Thoat.Name = "btn_Thoat";
            btn_Thoat.Size = new Size(129, 29);
            btn_Thoat.TabIndex = 2;
            btn_Thoat.Text = "Thoát";
            btn_Thoat.UseVisualStyleBackColor = true;
            // 
            // DangNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_Thoat);
            Controls.Add(btn_DangNhap);
            Controls.Add(txt_MatKhau);
            Controls.Add(txt_DangNhap);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "DangNhap";
            Text = "DangNhap";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txt_DangNhap;
        private TextBox txt_MatKhau;
        private Button btn_DangNhap;
        private Button btn_Thoat;
    }
}