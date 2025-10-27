namespace QuanLyBanHang
{
    partial class KhachHang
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
            btn_BoQua = new Button();
            btn_Luu = new Button();
            btn_Sua = new Button();
            btn_Xoa = new Button();
            btn_Them = new Button();
            splitContainer1 = new SplitContainer();
            txt_TenKhach = new TextBox();
            txt_DienThoai = new TextBox();
            txt_DiaChi = new TextBox();
            txt_MaKhach = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvKhachHang = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_Dong);
            panel1.Controls.Add(btn_BoQua);
            panel1.Controls.Add(btn_Luu);
            panel1.Controls.Add(btn_Sua);
            panel1.Controls.Add(btn_Xoa);
            panel1.Controls.Add(btn_Them);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 459);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 62);
            panel1.TabIndex = 0;
            // 
            // btn_Dong
            // 
            btn_Dong.Location = new Point(669, 17);
            btn_Dong.Name = "btn_Dong";
            btn_Dong.Size = new Size(94, 29);
            btn_Dong.TabIndex = 0;
            btn_Dong.Text = "Đóng";
            btn_Dong.UseVisualStyleBackColor = true;
            btn_Dong.Click += btn_Dong_Click;
            // 
            // btn_BoQua
            // 
            btn_BoQua.Location = new Point(544, 17);
            btn_BoQua.Name = "btn_BoQua";
            btn_BoQua.Size = new Size(94, 29);
            btn_BoQua.TabIndex = 0;
            btn_BoQua.Text = "Bỏ Qua";
            btn_BoQua.UseVisualStyleBackColor = true;
            btn_BoQua.Click += btn_BoQua_Click;
            // 
            // btn_Luu
            // 
            btn_Luu.Location = new Point(416, 17);
            btn_Luu.Name = "btn_Luu";
            btn_Luu.Size = new Size(94, 29);
            btn_Luu.TabIndex = 0;
            btn_Luu.Text = "Lưu";
            btn_Luu.UseVisualStyleBackColor = true;
            btn_Luu.Click += btn_Luu_Click;
            // 
            // btn_Sua
            // 
            btn_Sua.Location = new Point(286, 17);
            btn_Sua.Name = "btn_Sua";
            btn_Sua.Size = new Size(94, 29);
            btn_Sua.TabIndex = 0;
            btn_Sua.Text = "Sửa";
            btn_Sua.UseVisualStyleBackColor = true;
            btn_Sua.Click += btn_Sua_Click;
            // 
            // btn_Xoa
            // 
            btn_Xoa.Location = new Point(166, 17);
            btn_Xoa.Name = "btn_Xoa";
            btn_Xoa.Size = new Size(94, 29);
            btn_Xoa.TabIndex = 0;
            btn_Xoa.Text = "Xoá";
            btn_Xoa.UseVisualStyleBackColor = true;
            btn_Xoa.Click += btn_Xoa_Click;
            // 
            // btn_Them
            // 
            btn_Them.Location = new Point(46, 17);
            btn_Them.Name = "btn_Them";
            btn_Them.Size = new Size(94, 29);
            btn_Them.TabIndex = 0;
            btn_Them.Text = "Thêm";
            btn_Them.UseVisualStyleBackColor = true;
            btn_Them.Click += btn_Them_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(txt_TenKhach);
            splitContainer1.Panel1.Controls.Add(txt_DienThoai);
            splitContainer1.Panel1.Controls.Add(txt_DiaChi);
            splitContainer1.Panel1.Controls.Add(txt_MaKhach);
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvKhachHang);
            splitContainer1.Size = new Size(800, 459);
            splitContainer1.SplitterDistance = 152;
            splitContainer1.TabIndex = 1;
            // 
            // txt_TenKhach
            // 
            txt_TenKhach.Location = new Point(123, 89);
            txt_TenKhach.Name = "txt_TenKhach";
            txt_TenKhach.Size = new Size(257, 27);
            txt_TenKhach.TabIndex = 2;
            // 
            // txt_DienThoai
            // 
            txt_DienThoai.Location = new Point(483, 89);
            txt_DienThoai.Name = "txt_DienThoai";
            txt_DienThoai.Size = new Size(291, 27);
            txt_DienThoai.TabIndex = 2;
            // 
            // txt_DiaChi
            // 
            txt_DiaChi.Location = new Point(483, 48);
            txt_DiaChi.Name = "txt_DiaChi";
            txt_DiaChi.Size = new Size(291, 27);
            txt_DiaChi.TabIndex = 2;
            // 
            // txt_MaKhach
            // 
            txt_MaKhach.Location = new Point(123, 48);
            txt_MaKhach.Name = "txt_MaKhach";
            txt_MaKhach.Size = new Size(257, 27);
            txt_MaKhach.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(393, 92);
            label5.Name = "label5";
            label5.Size = new Size(81, 20);
            label5.TabIndex = 1;
            label5.Text = "Điện Thoại";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(395, 55);
            label4.Name = "label4";
            label4.Size = new Size(57, 20);
            label4.TabIndex = 1;
            label4.Text = "Địa Chỉ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 96);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 1;
            label3.Text = "Tên Khách";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 55);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 1;
            label2.Text = "Mã Khách";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(286, 23);
            label1.Name = "label1";
            label1.Size = new Size(188, 20);
            label1.TabIndex = 0;
            label1.Text = "DANH MỤC KHÁCH HÀNG";
            // 
            // dgvKhachHang
            // 
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhachHang.Dock = DockStyle.Fill;
            dgvKhachHang.Location = new Point(0, 0);
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.RowHeadersWidth = 51;
            dgvKhachHang.Size = new Size(800, 303);
            dgvKhachHang.TabIndex = 0;
            dgvKhachHang.SelectionChanged += dgvKhachHang_SelectionChanged;
            // 
            // KhachHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 521);
            Controls.Add(splitContainer1);
            Controls.Add(panel1);
            Name = "KhachHang";
            Text = "DANH MỤC KHÁCH HÀNG";
            Load += KhachHang_Load;
            panel1.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private SplitContainer splitContainer1;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btn_Dong;
        private Button btn_BoQua;
        private Button btn_Luu;
        private Button btn_Sua;
        private Button btn_Xoa;
        private Button btn_Them;
        private TextBox txt_TenKhach;
        private TextBox txt_DienThoai;
        private TextBox txt_DiaChi;
        private TextBox txt_MaKhach;
        private Label label5;
        private Label label4;
        private DataGridView dgvKhachHang;
    }
}