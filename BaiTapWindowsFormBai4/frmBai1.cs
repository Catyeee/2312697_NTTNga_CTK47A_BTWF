using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapWindowsFormBai4
{
    public partial class frmBai1 : Form
    {
        public frmBai1()
        {
            InitializeComponent();
        }

        private void frmBai1_Load(object sender, EventArgs e)
        {
            SanPham sp =new SanPham();
            sp.MaSP = "SP001";
            sp.TenSP = "Nước giặt";
            sp.LoaiSP = "Làm sạch";
            sp.NgaySX=DateTime.Now;
            lblThongBao.Text = sp.HienThi();
        }
    }
}
