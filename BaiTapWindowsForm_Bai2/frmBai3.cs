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
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }
       
        private void btnNoiChuoi_Click(object sender, EventArgs e)
        {
            string ho=txtNhapHo.Text;
            string ten=txtNhapTen.Text;
            string kq = "";
            XuLy.NoiChuoi(ho, ten, ref kq);
            lblKetQua.Text = kq;
        }

        private void btnGiaiThua_Click(object sender, EventArgs e)
        {
            int n;
            long kq;
            if (int.TryParse(txtNhapSoN.Text, out n))
            {
                if (n < 0)
                {
                    MessageBox.Show("Không thể tính giai thừa số bé hơn 0", "Thông báo");
                }               
                kq = XuLy.GiaiThua(n);
                lblKetQua.Text = kq.ToString();
            }
            else
                MessageBox.Show("Vui lòng nhập số", "Thông báo");
        }
    }
}

