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

namespace Hoá_Đơn_Bán_Hàng
{
    public partial class KhachHang : Form
    {
        private string filePath = @"D:\Youtube\HoaDonBanHang\Data\KhachHang.csv";
        private List<Khach> danhSachKhach = new List<Khach>();
        private bool isAdding = false;


        public KhachHang()
        {
            InitializeComponent();
            LoadData();
            HienThi();
        }

        // ===== CLASS KHÁCH HÀNG =====
        public class Khach
        {
            public string MaKhach { get; set; }
            public string TenKhach { get; set; }
            public string DiaChi { get; set; }
            public string DienThoai { get; set; }
        }

        // ====== ĐỌC FILE CSV ======
        private void LoadData()
        {
            danhSachKhach.Clear();
            if (!File.Exists(filePath)) return;

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length == 4)
                {
                    danhSachKhach.Add(new Khach
                    {
                        MaKhach = parts[0],
                        TenKhach = parts[1],
                        DiaChi = parts[2],
                        DienThoai = parts[3]
                    });
                }
            }
        }

        // ====== GHI FILE CSV ======
        private void SaveData()
        {
            var lines = danhSachKhach.Select(k =>
             $"{k.MaKhach},{k.TenKhach},{k.DiaChi},{k.DienThoai}");
            File.WriteAllLines(filePath, lines);
        }


        // ====== HIỂN THỊ LÊN DATAGRIDVIEW ======
        private void HienThi()
        {
            dvgKhachHang.DataSource = null;
            dvgKhachHang.DataSource = danhSachKhach;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            isAdding = true;
            txt_MaKhach.Clear();
            txt_TenKhach.Clear();
            txt_DiaChi.Clear();
            txt_DienThoai.Clear();
            txt_MaKhach.Focus();
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MaKhach.Text) || string.IsNullOrWhiteSpace(txt_TenKhach.Text))
            {
                MessageBox.Show("Mã và tên khách không được để trống!");
                return;
            }

            if (isAdding)
            {
                if (danhSachKhach.Any(k => k.MaKhach == txt_MaKhach.Text))
                {
                    MessageBox.Show("Mã khách đã tồn tại!");
                    return;
                }

                danhSachKhach.Add(new Khach
                {
                    MaKhach = txt_MaKhach.Text,
                    TenKhach = txt_TenKhach.Text,
                    DiaChi = txt_DiaChi.Text,
                    DienThoai = txt_DienThoai.Text
                });

                isAdding = false;
            }
            else
            {
                var khach = danhSachKhach.FirstOrDefault(k => k.MaKhach == txt_MaKhach.Text);
                if (khach != null)
                {
                    khach.TenKhach = txt_TenKhach.Text;
                    khach.DiaChi = txt_DiaChi.Text;
                    khach.DienThoai = txt_DienThoai.Text;
                }
            }

            SaveData();
            HienThi();
            MessageBox.Show("Đã lưu dữ liệu thành công!");
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (dvgKhachHang.CurrentRow == null) return;

            txt_MaKhach.Text = dvgKhachHang.CurrentRow.Cells["MaKhach"].Value.ToString();
            txt_TenKhach.Text = dvgKhachHang.CurrentRow.Cells["TenKhach"].Value.ToString();
            txt_DiaChi.Text = dvgKhachHang.CurrentRow.Cells["DiaChi"].Value.ToString();
            txt_DienThoai.Text = dvgKhachHang.CurrentRow.Cells["DienThoai"].Value.ToString();

            isAdding = false;
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dvgKhachHang.CurrentRow == null) return;

            string ma = dvgKhachHang.CurrentRow.Cells["MaKhach"].Value.ToString();
            var khach = danhSachKhach.FirstOrDefault(k => k.MaKhach == ma);

            if (khach != null)
            {
                danhSachKhach.Remove(khach);
                SaveData();
                HienThi();
                MessageBox.Show("Đã xóa khách hàng!");
            }
        }

        private void btn_BoQua_Click(object sender, EventArgs e)
        {
            txt_MaKhach.Clear();
            txt_TenKhach.Clear();
            txt_DiaChi.Clear();
            txt_DienThoai.Clear();
            isAdding = false;
        }

        private void btn_Dong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
