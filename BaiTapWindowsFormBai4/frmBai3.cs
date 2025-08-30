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
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }

        private void btnChaoHoi_Click(object sender, EventArgs e)
        {           
            string hoten=txtHoTen.Text;
            bool gioitinh = rdNam.Checked;
                XuLyBai3.ChaoHoi(hoten, gioitinh);
            txtHoTen.Text = "";
            txtHoTen.Focus();
        }

        private void btnUSCLN_Click(object sender, EventArgs e)
        {
            int m, n;
            int kq;
            if (int.TryParse(txtNhapM.Text, out m) && int.TryParse(txtNhapN.Text, out n))
            {
                kq = XuLyBai3.USCLN(m, n);
                lblKetQua.Text = kq.ToString();
            }
            else
                MessageBox.Show("Vui lòng nhập số nguyên!", "Thông báo");
            txtNhapM.Text = "";
            txtNhapN.Text = "";
            txtNhapM.Focus();
        }
    }
}
