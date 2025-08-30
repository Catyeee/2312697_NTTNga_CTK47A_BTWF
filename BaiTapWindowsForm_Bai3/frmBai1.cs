using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapWindowsForm_Bai3
{
    public partial class frmBai1 : Form
    {
        public frmBai1()
        {
            InitializeComponent();
        }

        private void frmBai1_Load(object sender, EventArgs e)
        {
            NhanVien nv = new NhanVien();
            nv.MaNV = "NV001";
            nv.HoTen = "Nguyễn Thị Trường Nga";
            nv.NgaySinh = DateTime.ParseExact("17/03/2005", "dd/MM/yyyy", null);
            nv.HeSoLuong = 1;
            nv.HeSoPhuCap = 2;

            lblThongBao.Text = nv.HienThi();
        }
    }
}
