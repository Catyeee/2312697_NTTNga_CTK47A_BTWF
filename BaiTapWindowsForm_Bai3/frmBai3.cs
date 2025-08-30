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
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }
        private void btnTach_Click(object sender, EventArgs e)
        {
            string hoten = txtNhapHoTen.Text;
            string ho, ten;
            XuLyBai3.TachChuoi(hoten, out ho, out ten);
            txtHo.Text = ho;
            txtTen.Text = ten;
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            int n1, n2;
            if (int.TryParse(txtNhapSoTNhat.Text, out n1) && int.TryParse(txtNhapSoTHai.Text, out n2))
            {
                bool kq = XuLyBai3.ThuTu(n1, n2);
                lblThongBao.Text = kq ? "Hai số liên tiếp" : "Không liên tiếp";
            }
            else
            {
                MessageBox.Show("Hãy nhập số nguyên hợp lệ!","Thông báo");
            }
        }
    }
}
