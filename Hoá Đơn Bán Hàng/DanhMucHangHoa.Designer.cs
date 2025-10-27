namespace QuanLyBanHang
{
    partial class DanhMucHangHoa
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
            panel1 = new Panel();
            btn_Dong = new Button();
            btn_Luu = new Button();
            btn_Sua = new Button();
            btn_Xoa = new Button();
            btn_Them = new Button();
            panel2 = new Panel();
            txt_SoLuong = new TextBox();
            txt_Gia = new TextBox();
            txt_Loai = new TextBox();
            txt_TenHang = new TextBox();
            label4 = new Label();
            txt_Filter = new TextBox();
            txt_MaHang = new TextBox();
            label7 = new Label();
            label5 = new Label();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox1 = new GroupBox();
            dgv_HangHoa = new DataGridView();
            btn_ThanhToan = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_HangHoa).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_ThanhToan);
            panel1.Controls.Add(btn_Dong);
            panel1.Controls.Add(btn_Luu);
            panel1.Controls.Add(btn_Sua);
            panel1.Controls.Add(btn_Xoa);
            panel1.Controls.Add(btn_Them);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 495);
            panel1.Name = "panel1";
            panel1.Size = new Size(973, 67);
            panel1.TabIndex = 0;
            // 
            // btn_Dong
            // 
            btn_Dong.Location = new Point(664, 20);
            btn_Dong.Name = "btn_Dong";
            btn_Dong.Size = new Size(94, 29);
            btn_Dong.TabIndex = 0;
            btn_Dong.Text = "Đóng";
            btn_Dong.UseVisualStyleBackColor = true;
            btn_Dong.Click += btn_Dong_Click;
            // 
            // btn_Luu
            // 
            btn_Luu.Location = new Point(519, 20);
            btn_Luu.Name = "btn_Luu";
            btn_Luu.Size = new Size(94, 29);
            btn_Luu.TabIndex = 0;
            btn_Luu.Text = "Lưu";
            btn_Luu.UseVisualStyleBackColor = true;
            btn_Luu.Click += btn_Luu_Click;
            // 
            // btn_Sua
            // 
            btn_Sua.Location = new Point(365, 20);
            btn_Sua.Name = "btn_Sua";
            btn_Sua.Size = new Size(94, 29);
            btn_Sua.TabIndex = 0;
            btn_Sua.Text = "Sửa";
            btn_Sua.UseVisualStyleBackColor = true;
            btn_Sua.Click += btn_Sua_Click;
            // 
            // btn_Xoa
            // 
            btn_Xoa.Location = new Point(217, 20);
            btn_Xoa.Name = "btn_Xoa";
            btn_Xoa.Size = new Size(94, 29);
            btn_Xoa.TabIndex = 0;
            btn_Xoa.Text = "Xoá";
            btn_Xoa.UseVisualStyleBackColor = true;
            btn_Xoa.Click += btn_Xoa_Click;
            // 
            // btn_Them
            // 
            btn_Them.Location = new Point(68, 20);
            btn_Them.Name = "btn_Them";
            btn_Them.Size = new Size(94, 29);
            btn_Them.TabIndex = 0;
            btn_Them.Text = "Thêm";
            btn_Them.UseVisualStyleBackColor = true;
            btn_Them.Click += btn_Them_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(txt_SoLuong);
            panel2.Controls.Add(txt_Gia);
            panel2.Controls.Add(txt_Loai);
            panel2.Controls.Add(txt_TenHang);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txt_Filter);
            panel2.Controls.Add(txt_MaHang);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(groupBox1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(973, 285);
            panel2.TabIndex = 1;
            // 
            // txt_SoLuong
            // 
            txt_SoLuong.Location = new Point(601, 173);
            txt_SoLuong.Name = "txt_SoLuong";
            txt_SoLuong.Size = new Size(171, 27);
            txt_SoLuong.TabIndex = 4;
            // 
            // txt_Gia
            // 
            txt_Gia.Location = new Point(601, 135);
            txt_Gia.Name = "txt_Gia";
            txt_Gia.Size = new Size(171, 27);
            txt_Gia.TabIndex = 1;
            // 
            // txt_Loai
            // 
            txt_Loai.Location = new Point(601, 99);
            txt_Loai.Name = "txt_Loai";
            txt_Loai.Size = new Size(171, 27);
            txt_Loai.TabIndex = 1;
            // 
            // txt_TenHang
            // 
            txt_TenHang.Location = new Point(208, 172);
            txt_TenHang.Name = "txt_TenHang";
            txt_TenHang.Size = new Size(171, 27);
            txt_TenHang.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(477, 176);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 0;
            label4.Text = "Số lượng";
            // 
            // txt_Filter
            // 
            txt_Filter.Location = new Point(208, 102);
            txt_Filter.Name = "txt_Filter";
            txt_Filter.Size = new Size(171, 27);
            txt_Filter.TabIndex = 1;
            txt_Filter.TextChanged += txt_Filter_TextChanged;
            // 
            // txt_MaHang
            // 
            txt_MaHang.Location = new Point(208, 135);
            txt_MaHang.Name = "txt_MaHang";
            txt_MaHang.Size = new Size(171, 27);
            txt_MaHang.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(477, 138);
            label7.Name = "label7";
            label7.Size = new Size(91, 20);
            label7.TabIndex = 0;
            label7.Text = "Đơn giá bán";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(477, 103);
            label5.Name = "label5";
            label5.Size = new Size(37, 20);
            label5.TabIndex = 0;
            label5.Text = "Loại";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(84, 102);
            label6.Name = "label6";
            label6.Size = new Size(102, 20);
            label6.TabIndex = 0;
            label6.Text = "Tìm sản phẩm";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(84, 176);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 0;
            label3.Text = "Tên hàng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(84, 135);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 0;
            label2.Text = "Mã hàng";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(346, 9);
            label1.Name = "label1";
            label1.Size = new Size(203, 23);
            label1.TabIndex = 0;
            label1.Text = "DANH MỤC HÀNG HOÁ";
            // 
            // groupBox1
            // 
            groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.LightSalmon;
            groupBox1.Location = new Point(12, 48);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(949, 210);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin sản phẩm";
            // 
            // dgv_HangHoa
            // 
            dgv_HangHoa.AllowUserToAddRows = false;
            dgv_HangHoa.AllowUserToDeleteRows = false;
            dgv_HangHoa.AllowUserToOrderColumns = true;
            dgv_HangHoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_HangHoa.Dock = DockStyle.Fill;
            dgv_HangHoa.Location = new Point(0, 285);
            dgv_HangHoa.Name = "dgv_HangHoa";
            dgv_HangHoa.ReadOnly = true;
            dgv_HangHoa.RowHeadersWidth = 51;
            dgv_HangHoa.Size = new Size(973, 210);
            dgv_HangHoa.TabIndex = 2;
            // 
            // btn_ThanhToan
            // 
            btn_ThanhToan.Location = new Point(821, 20);
            btn_ThanhToan.Name = "btn_ThanhToan";
            btn_ThanhToan.Size = new Size(94, 29);
            btn_ThanhToan.TabIndex = 1;
            btn_ThanhToan.Text = "Thanh toán";
            btn_ThanhToan.UseVisualStyleBackColor = true;
            btn_ThanhToan.Click += btn_ThanhToan_Click;
            // 
            // DanhMucHangHoa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(973, 562);
            Controls.Add(dgv_HangHoa);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "DanhMucHangHoa";
            Text = "DANH MỤC HÀNG HOÁ";
            Load += DanhMucHangHoa_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_HangHoa).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button7;
        private Button btn_Dong;
        private Button btn_BoQua;
        private Button btn_Luu;
        private Button btn_Sua;
        private Button btn_Xoa;
        private Button btn_Them;
        private Panel panel2;
        private Label label7;
        private Label label5;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dgv_HangHoa;
        private TextBox txt_Gia;
        private TextBox txt_Loai;
        private TextBox txt_TenHang;
        private TextBox txt_MaHang;
        private TextBox txt_SoLuong;
        private Label label4;
        private TextBox txt_Filter;
        private Label label6;
        private GroupBox groupBox1;
        private Button btn_ThanhToan;
    }
}