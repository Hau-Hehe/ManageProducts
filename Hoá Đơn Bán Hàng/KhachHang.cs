using Hoá_Đơn_Bán_Hàng;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang
{
    public partial class KhachHang : Form
    {
        private string filePath = @"C:\Users\Admin\Desktop\Project_GiuaKy\QuanLyHangHoa\Hoá Đơn Bán Hàng\bin\Debug\net8.0-windows\khachhang.csv";
        private List<Khach> danhSachKhach = new List<Khach>();
        private bool isAdding = false;
        public KhachHang()
        {
            InitializeComponent();
        }

        private void DocFileCSV()
        {
            //danhSachKhach.Clear();

            //if (!File.Exists(filePath))
            //{
            //    File.Create(filePath).Close();
            //    return;
            //}

            //var lines = File.ReadAllLines(filePath);
            //foreach (var line in lines)
            //{
            //    if (string.IsNullOrWhiteSpace(line)) continue;
            //    var parts = line.Split(',');
            //    if (parts.Length == 4)
            //    {
            //        danhSachKhach.Add(new Khach(parts[0], parts[1], parts[2], parts[3]));
            //    }
            //}

            danhSachKhach.Clear();

            if (!File.Exists(filePath))
            {
                using (var fs = new StreamWriter(filePath, false, new UTF8Encoding(true)))
                {
                    fs.WriteLine("MaKhach,TenKhach,DiaChi,DienThoai");
                }
                return;
            }
            var lines = File.ReadAllLines(filePath, new UTF8Encoding(true));
            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(',');
                if (parts.Length == 4)
                {
                    danhSachKhach.Add(new Khach(parts[0], parts[1], parts[2], parts[3]));
                }
            }
        }

        private bool XoaKhachTheoMa(string maKhach)
        {
            var khach = danhSachKhach.FirstOrDefault(k => k.MaKhach.Equals(maKhach, StringComparison.OrdinalIgnoreCase));

            if (khach != null)
            {
                danhSachKhach.Remove(khach);
                GhiFileCSV();
                return true;
            }
            return false;
        }

        private void GhiFileCSV()
        {
            var sb = new StringBuilder();
            sb.AppendLine("MaKhach,TenKhach,DiaChi,DienThoai");

            foreach (var kh in danhSachKhach)
            {
                sb.AppendLine($"{kh.MaKhach},{kh.TenKhach},{kh.DiaChi},{kh.DienThoai}");
            }
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        private void HienThiDanhSach()
        {
            dgvKhachHang.DataSource = null;
            dgvKhachHang.DataSource = danhSachKhach;
        }

        private void ClearText()
        {
            txt_MaKhach.Clear();
            txt_TenKhach.Clear();
            txt_DiaChi.Clear();
            txt_DienThoai.Clear();
        }

        private void SetEnable(bool enable)
        {
            txt_MaKhach.Enabled = enable;
            txt_TenKhach.Enabled = enable;
            txt_DiaChi.Enabled = enable;
            txt_DienThoai.Enabled = enable;

            btn_Luu.Enabled = enable;
            btn_BoQua.Enabled = enable;
            btn_Them.Enabled = !enable;
            btn_Sua.Enabled = !enable;
            btn_Xoa.Enabled = !enable;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            isAdding = true;
            ClearText();
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (isAdding)
            {
                var kh = new Khach(
                    txt_MaKhach.Text,
                    txt_TenKhach.Text,
                    txt_DiaChi.Text,
                    txt_DienThoai.Text
                );
                danhSachKhach.Add(kh);
            }
            else
            {
                var kh = (Khach)dgvKhachHang.CurrentRow.DataBoundItem;
                kh.MaKhach = txt_MaKhach.Text;
                kh.TenKhach = txt_TenKhach.Text;
                kh.DiaChi = txt_DiaChi.Text;
                kh.DienThoai = txt_DienThoai.Text;
            }

            GhiFileCSV();
            HienThiDanhSach();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow == null) return;
            isAdding = false;
            SetEnable(true);
        }

        private void btn_BoQua_Click(object sender, EventArgs e)
        {
            ClearText();
        }

        private void btn_Dong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvKhachHang_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow == null) return;
            var kh = (Khach)dgvKhachHang.CurrentRow.DataBoundItem;
            txt_MaKhach.Text = kh.MaKhach;
            txt_TenKhach.Text = kh.TenKhach;
            txt_DiaChi.Text = kh.DiaChi;
            txt_DienThoai.Text = kh.DienThoai;
        }

        private void KhachHang_Load(object sender, EventArgs e)
        {
            DocFileCSV();
            HienThiDanhSach();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string maKhach = txt_MaKhach.Text.Trim();

            if (string.IsNullOrEmpty(maKhach))
            {
                MessageBox.Show("Vui lòng nhập mã khách cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng có mã '{maKhach}' không?",
                                          "Xác nhận xóa",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                bool ketQua = XoaKhachTheoMa(maKhach);
                if (ketQua)
                {
                    MessageBox.Show("Đã xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HienThiDanhSach();
                    ClearText();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khách hàng có mã này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
