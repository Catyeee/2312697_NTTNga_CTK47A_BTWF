using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapWindowsForm_Bai2
{
    public partial class frmBai1 : Form
    {
        public frmBai1()
        {
            InitializeComponent();
        }

        private void frmBai1_Load(object sender, EventArgs e)
        {
            ThietBi tb = new ThietBi();
            tb.MaTB = "TB001";
            tb.TenTB = "Màn Hình LG";
            tb.NuocSX = "Hàn Quốc";
            tb.DonGia = 1900000;
            tb.SoLuong = 2;

            lblThongBao.Text = tb.HienThi();
           

        }
    }
}
