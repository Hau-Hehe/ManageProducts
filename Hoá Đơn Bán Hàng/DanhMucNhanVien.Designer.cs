namespace Hoá_Đơn_Bán_Hàng
{
    partial class DanhMucNhanVien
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
            btn_esc = new Button();
            btn_skip = new Button();
            btn_luu = new Button();
            btn_sua = new Button();
            btn_xoa = new Button();
            btn_themnv = new Button();
            panel2 = new Panel();
            checkBox2 = new CheckBox();
            dtp_NgaySinh = new DateTimePicker();
            txt_sdt = new MaskedTextBox();
            checkBox1 = new CheckBox();
            txt_ten = new TextBox();
            txt_diachi = new TextBox();
            txt_manv = new TextBox();
            label7 = new Label();
            label4 = new Label();
            label6 = new Label();
            label3 = new Label();
            label5 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgv_nhanvien = new DataGridView();
            Manv = new DataGridViewTextBoxColumn();
            Tennv = new DataGridViewTextBoxColumn();
            NgaySinh = new DataGridViewTextBoxColumn();
            GioiTinh = new DataGridViewTextBoxColumn();
            dienthoai = new DataGridViewTextBoxColumn();
            Diachi = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_nhanvien).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_esc);
            panel1.Controls.Add(btn_skip);
            panel1.Controls.Add(btn_luu);
            panel1.Controls.Add(btn_sua);
            panel1.Controls.Add(btn_xoa);
            panel1.Controls.Add(btn_themnv);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 392);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 58);
            panel1.TabIndex = 0;
            // 
            // btn_esc
            // 
            btn_esc.Location = new Point(663, 17);
            btn_esc.Name = "btn_esc";
            btn_esc.Size = new Size(94, 29);
            btn_esc.TabIndex = 0;
            btn_esc.Text = "Đóng";
            btn_esc.UseVisualStyleBackColor = true;
            btn_esc.Click += btn_esc_Click;
            // 
            // btn_skip
            // 
            btn_skip.Location = new Point(540, 17);
            btn_skip.Name = "btn_skip";
            btn_skip.Size = new Size(94, 29);
            btn_skip.TabIndex = 0;
            btn_skip.Text = "Bỏ Qua";
            btn_skip.UseVisualStyleBackColor = true;
            btn_skip.Click += btn_skip_Click;
            // 
            // btn_luu
            // 
            btn_luu.Location = new Point(420, 17);
            btn_luu.Name = "btn_luu";
            btn_luu.Size = new Size(94, 29);
            btn_luu.TabIndex = 0;
            btn_luu.Text = "Lưu";
            btn_luu.UseVisualStyleBackColor = true;
            btn_luu.Click += btn_luu_Click;
            // 
            // btn_sua
            // 
            btn_sua.Location = new Point(295, 17);
            btn_sua.Name = "btn_sua";
            btn_sua.Size = new Size(94, 29);
            btn_sua.TabIndex = 0;
            btn_sua.Text = "Sửa";
            btn_sua.UseVisualStyleBackColor = true;
            btn_sua.Click += btn_sua_Click;
            // 
            // btn_xoa
            // 
            btn_xoa.Location = new Point(156, 17);
            btn_xoa.Name = "btn_xoa";
            btn_xoa.Size = new Size(94, 29);
            btn_xoa.TabIndex = 0;
            btn_xoa.Text = "Xoá";
            btn_xoa.UseVisualStyleBackColor = true;
            btn_xoa.Click += btn_xoa_Click;
            // 
            // btn_themnv
            // 
            btn_themnv.Location = new Point(25, 17);
            btn_themnv.Name = "btn_themnv";
            btn_themnv.Size = new Size(94, 29);
            btn_themnv.TabIndex = 0;
            btn_themnv.Text = "Thêm";
            btn_themnv.UseVisualStyleBackColor = true;
            btn_themnv.Click += btn_themnv_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(checkBox2);
            panel2.Controls.Add(dtp_NgaySinh);
            panel2.Controls.Add(txt_sdt);
            panel2.Controls.Add(checkBox1);
            panel2.Controls.Add(txt_ten);
            panel2.Controls.Add(txt_diachi);
            panel2.Controls.Add(txt_manv);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 129);
            panel2.TabIndex = 1;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(236, 98);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(51, 24);
            checkBox2.TabIndex = 6;
            checkBox2.Text = "Nữ";
            checkBox2.UseVisualStyleBackColor = true;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // dtp_NgaySinh
            // 
            dtp_NgaySinh.Format = DateTimePickerFormat.Short;
            dtp_NgaySinh.Location = new Point(467, 98);
            dtp_NgaySinh.Name = "dtp_NgaySinh";
            dtp_NgaySinh.Size = new Size(213, 27);
            dtp_NgaySinh.TabIndex = 5;
            // 
            // txt_sdt
            // 
            txt_sdt.Location = new Point(467, 65);
            txt_sdt.Name = "txt_sdt";
            txt_sdt.Size = new Size(213, 27);
            txt_sdt.TabIndex = 4;
            txt_sdt.TextChanged += txt_sdt_TextChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Checked = true;
            checkBox1.CheckState = CheckState.Checked;
            checkBox1.Location = new Point(156, 98);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(63, 24);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "Nam";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // txt_ten
            // 
            txt_ten.Location = new Point(156, 65);
            txt_ten.Name = "txt_ten";
            txt_ten.Size = new Size(221, 27);
            txt_ten.TabIndex = 2;
            txt_ten.TextChanged += txt_ten_TextChanged;
            // 
            // txt_diachi
            // 
            txt_diachi.Location = new Point(467, 36);
            txt_diachi.Name = "txt_diachi";
            txt_diachi.Size = new Size(213, 27);
            txt_diachi.TabIndex = 2;
            txt_diachi.TextChanged += txt_diachi_TextChanged;
            // 
            // txt_manv
            // 
            txt_manv.Location = new Point(156, 37);
            txt_manv.Name = "txt_manv";
            txt_manv.Size = new Size(221, 27);
            txt_manv.TabIndex = 2;
            txt_manv.TextChanged += txt_manv_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(383, 95);
            label7.Name = "label7";
            label7.Size = new Size(74, 20);
            label7.TabIndex = 1;
            label7.Text = "Ngày sinh";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 95);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 1;
            label4.Text = "Giới tính";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(383, 36);
            label6.Name = "label6";
            label6.Size = new Size(55, 20);
            label6.TabIndex = 1;
            label6.Text = "Địa chỉ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 36);
            label3.Name = "label3";
            label3.Size = new Size(97, 20);
            label3.TabIndex = 1;
            label3.Text = "Mã nhân viên";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(383, 65);
            label5.Name = "label5";
            label5.Size = new Size(78, 20);
            label5.TabIndex = 1;
            label5.Text = "Điện thoại";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 65);
            label2.Name = "label2";
            label2.Size = new Size(99, 20);
            label2.TabIndex = 1;
            label2.Text = "Tên nhân viên";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(295, 9);
            label1.Name = "label1";
            label1.Size = new Size(219, 25);
            label1.TabIndex = 0;
            label1.Text = "DANH MỤC NHÂN VIÊN";
            // 
            // 
            // dgv_nhanvien
            // 
            dgv_nhanvien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_nhanvien.Columns.AddRange(new DataGridViewColumn[] { Manv, Tennv, NgaySinh, GioiTinh, dienthoai, Diachi });
            dgv_nhanvien.Dock = DockStyle.Fill;
            dgv_nhanvien.Location = new Point(0, 129);
            dgv_nhanvien.Name = "dgv_nhanvien";
            dgv_nhanvien.RowHeadersWidth = 51;
            dgv_nhanvien.Size = new Size(800, 263);
            dgv_nhanvien.TabIndex = 3;
            dgv_nhanvien.CellFormatting += dgv_nhanvien_CellFormatting;
            // 
            // Manv
            // 
            Manv.DataPropertyName = "MaNV";
            Manv.HeaderText = "Mã NV";
            Manv.MinimumWidth = 6;
            Manv.Name = "Manv";
            Manv.Width = 83;
            // 
            // Tennv
            // 
            Tennv.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Tennv.DataPropertyName = "TenNV";
            Tennv.HeaderText = "Tên NV";
            Tennv.MinimumWidth = 6;
            Tennv.Name = "Tennv";
            Tennv.Width = 85;
            // 
            // NgaySinh
            // 
            NgaySinh.DataPropertyName = "NgaySinh";
            NgaySinh.HeaderText = "Ngày Sinh";
            NgaySinh.MinimumWidth = 6;
            NgaySinh.Name = "NgaySinh";
            NgaySinh.Width = 125;
            // 
            // GioiTinh
            // 
            GioiTinh.DataPropertyName = "GioiTinh";
            GioiTinh.HeaderText = "Giới Tính";
            GioiTinh.MinimumWidth = 6;
            GioiTinh.Name = "GioiTinh";
            GioiTinh.Width = 125;
            // 
            // dienthoai
            // 
            dienthoai.DataPropertyName = "DienThoai";
            dienthoai.HeaderText = "Điện Thoại";
            dienthoai.MinimumWidth = 6;
            dienthoai.Name = "dienthoai";
            dienthoai.Width = 125;
            // 
            // Diachi
            // 
            Diachi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Diachi.DataPropertyName = "DiaChi";
            Diachi.HeaderText = "Địa Chỉ";
            Diachi.MinimumWidth = 6;
            Diachi.Name = "Diachi";
            // 
            // DanhMucNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgv_nhanvien);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "DanhMucNhanVien";
            Text = "Danh Mục Nhân Viên";
            Load += DanhMucNhanVien_Load;
            FormClosing += DanhMucNhanVien_FormClosing;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_nhanvien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label7;
        private Label label4;
        private Label label6;
        private Label label3;
        private Label label5;
        private Label label2;
        private Label label1;
        private MaskedTextBox txt_sdt;
        private CheckBox checkBox1;
        private TextBox txt_ten;
        private TextBox txt_diachi;
        private TextBox txt_manv;
        private Button btn_xoa;
        private Button btn_themnv;
        private DateTimePicker dtp_NgaySinh;
        private Button btn_skip;
        private Button btn_luu;
        private Button btn_sua;
        private Button btn_esc;
        private DataGridView dgv_nhanvien;
        private DataGridViewTextBoxColumn Manv;
        private DataGridViewTextBoxColumn Tennv;
        private DataGridViewTextBoxColumn NgaySinh;
        private DataGridViewTextBoxColumn GioiTinh;
        private DataGridViewTextBoxColumn dienthoai;
        private DataGridViewTextBoxColumn Diachi;
        private CheckBox checkBox2;
    }
}
