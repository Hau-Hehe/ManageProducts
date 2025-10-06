namespace Hoá_Đơn_Bán_Hàng
{
    public partial class HoaDonBanHang : Form
    {
        public HoaDonBanHang()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            splitContainer1 = new SplitContainer();
            label2 = new Label();
            groupBox1 = new GroupBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            comboBox1 = new ComboBox();
            maskedTextBox1 = new MaskedTextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            groupBox2 = new GroupBox();
            panel2 = new Panel();
            panel3 = new Panel();
            dgv_HoaDon = new DataGridView();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            comboBox2 = new ComboBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            textBox9 = new TextBox();
            textBox10 = new TextBox();
            textBox11 = new TextBox();
            label17 = new Label();
            label18 = new Label();
            label19 = new Label();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_HoaDon).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 658);
            panel1.Name = "panel1";
            panel1.Size = new Size(1170, 55);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(89, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã hoá đơn";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(107, 14);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(298, 27);
            textBox1.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(437, 12);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "Tìm kiếm";
            button1.UseVisualStyleBackColor = true;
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
            splitContainer1.Panel1.Controls.Add(groupBox1);
            splitContainer1.Panel1.Controls.Add(label2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBox2);
            splitContainer1.Size = new Size(1170, 658);
            splitContainer1.SplitterDistance = 240;
            splitContainer1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.HotTrack;
            label2.Location = new Point(523, 9);
            label2.Name = "label2";
            label2.Size = new Size(188, 23);
            label2.TabIndex = 0;
            label2.Text = "HOÁ ĐƠN BÁN HÀNG";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(maskedTextBox1);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(textBox6);
            groupBox1.Controls.Add(textBox5);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(3, 32);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1164, 175);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin chung";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 23);
            label3.Name = "label3";
            label3.Size = new Size(89, 20);
            label3.TabIndex = 0;
            label3.Text = "Mã hoá đơn";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(9, 62);
            label4.Name = "label4";
            label4.Size = new Size(73, 20);
            label4.TabIndex = 0;
            label4.Text = "Ngày bán";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(9, 142);
            label5.Name = "label5";
            label5.Size = new Size(99, 20);
            label5.TabIndex = 0;
            label5.Text = "Tên nhân viên";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(9, 101);
            label6.Name = "label6";
            label6.Size = new Size(97, 20);
            label6.TabIndex = 0;
            label6.Text = "Mã nhân viên";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(641, 23);
            label7.Name = "label7";
            label7.Size = new Size(109, 20);
            label7.TabIndex = 0;
            label7.Text = "Mã khách hàng";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(641, 62);
            label8.Name = "label8";
            label8.Size = new Size(111, 20);
            label8.TabIndex = 0;
            label8.Text = "Tên khách hàng";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(641, 142);
            label9.Name = "label9";
            label9.Size = new Size(78, 20);
            label9.TabIndex = 0;
            label9.Text = "Điên thoại";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(641, 101);
            label10.Name = "label10";
            label10.Size = new Size(55, 20);
            label10.TabIndex = 0;
            label10.Text = "Địa chỉ";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(127, 23);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(204, 27);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(127, 139);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(204, 27);
            textBox3.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(127, 62);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(204, 27);
            dateTimePicker1.TabIndex = 2;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(127, 98);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(204, 28);
            comboBox1.TabIndex = 3;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(761, 135);
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(218, 27);
            maskedTextBox1.TabIndex = 4;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(761, 94);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(218, 27);
            textBox4.TabIndex = 1;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(761, 61);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(218, 27);
            textBox5.TabIndex = 1;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(761, 23);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(218, 27);
            textBox6.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgv_HoaDon);
            groupBox2.Controls.Add(panel3);
            groupBox2.Controls.Add(panel2);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1170, 414);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin các mặt hàng";
            // 
            // panel2
            // 
            panel2.Controls.Add(button6);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(label19);
            panel2.Controls.Add(label18);
            panel2.Controls.Add(label17);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(3, 325);
            panel2.Name = "panel2";
            panel2.Size = new Size(1164, 86);
            panel2.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(textBox10);
            panel3.Controls.Add(textBox9);
            panel3.Controls.Add(textBox11);
            panel3.Controls.Add(textBox8);
            panel3.Controls.Add(textBox7);
            panel3.Controls.Add(comboBox2);
            panel3.Controls.Add(label16);
            panel3.Controls.Add(label15);
            panel3.Controls.Add(label14);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(label11);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(3, 23);
            panel3.Name = "panel3";
            panel3.Size = new Size(1164, 99);
            panel3.TabIndex = 1;
            // 
            // dgv_HoaDon
            // 
            dgv_HoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_HoaDon.Dock = DockStyle.Fill;
            dgv_HoaDon.Location = new Point(3, 122);
            dgv_HoaDon.Name = "dgv_HoaDon";
            dgv_HoaDon.RowHeadersWidth = 51;
            dgv_HoaDon.Size = new Size(1164, 203);
            dgv_HoaDon.TabIndex = 2;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(8, 9);
            label11.Name = "label11";
            label11.Size = new Size(67, 20);
            label11.TabIndex = 0;
            label11.Text = "Mã hàng";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(8, 57);
            label12.Name = "label12";
            label12.Size = new Size(69, 20);
            label12.TabIndex = 0;
            label12.Text = "Số lượng";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(403, 9);
            label13.Name = "label13";
            label13.Size = new Size(74, 20);
            label13.TabIndex = 0;
            label13.Text = "Tiền hàng";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(403, 57);
            label14.Name = "label14";
            label14.Size = new Size(85, 20);
            label14.TabIndex = 0;
            label14.Text = "Giảm giá %";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(792, 9);
            label15.Name = "label15";
            label15.Size = new Size(62, 20);
            label15.TabIndex = 0;
            label15.Text = "Đơn giá";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(792, 57);
            label16.Name = "label16";
            label16.Size = new Size(78, 20);
            label16.TabIndex = 0;
            label16.Text = "Thành tiền";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(103, 3);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(269, 28);
            comboBox2.TabIndex = 1;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(103, 54);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(269, 27);
            textBox7.TabIndex = 2;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(503, 6);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(269, 27);
            textBox8.TabIndex = 2;
            // 
            // textBox9
            // 
            textBox9.Location = new Point(503, 54);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(269, 27);
            textBox9.TabIndex = 2;
            textBox9.TextChanged += textBox9_TextChanged;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(869, 57);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(269, 27);
            textBox10.TabIndex = 2;
            // 
            // textBox11
            // 
            textBox11.Location = new Point(869, 9);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(269, 27);
            textBox11.TabIndex = 2;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.ForeColor = SystemColors.HotTrack;
            label17.Location = new Point(3, 3);
            label17.Name = "label17";
            label17.Size = new Size(192, 20);
            label17.TabIndex = 0;
            label17.Text = "Nháy đúp một dòng để xoá";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(596, 3);
            label18.Name = "label18";
            label18.Size = new Size(75, 20);
            label18.TabIndex = 1;
            label18.Text = "Tổng tiền:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(780, 3);
            label19.Name = "label19";
            label19.Size = new Size(74, 20);
            label19.TabIndex = 1;
            label19.Text = "Bằng chữ:";
            label19.Click += label19_Click;
            // 
            // button2
            // 
            button2.Location = new Point(37, 35);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "Thêm Đơn";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(187, 35);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 2;
            button3.Text = "Xoá Đơn";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(324, 35);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 2;
            button4.Text = "Huỷ Đơn";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(614, 35);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 2;
            button5.Text = "Đóng Đơn";
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(466, 35);
            button6.Name = "button6";
            button6.Size = new Size(94, 29);
            button6.TabIndex = 2;
            button6.Text = "In Đơn";
            button6.UseVisualStyleBackColor = true;
            // 
            // HoaDonBanHang
            // 
            ClientSize = new Size(1170, 713);
            Controls.Add(splitContainer1);
            Controls.Add(panel1);
            Name = "HoaDonBanHang";
            Text = "HOÁ ĐƠN BÁN HÀNG";
            Load += HoaDonBanHang_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_HoaDon).EndInit();
            ResumeLayout(false);

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void HoaDonBanHang_Load(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private Panel panel1;
        private Button button1;
        private TextBox textBox1;
        private SplitContainer splitContainer1;
        private GroupBox groupBox1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private MaskedTextBox maskedTextBox1;
        private ComboBox comboBox1;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private GroupBox groupBox2;
        private DataGridView dgv_HoaDon;
        private Panel panel3;
        private Label label16;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label label11;
        private Panel panel2;
        private TextBox textBox10;
        private TextBox textBox9;
        private TextBox textBox8;
        private TextBox textBox7;
        private ComboBox comboBox2;
        private TextBox textBox11;
        private Label label17;
        private Label label19;
        private Label label18;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Label label1;
    }
}
