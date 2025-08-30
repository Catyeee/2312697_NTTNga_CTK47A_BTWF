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
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        private void btnXemKq_Click(object sender, EventArgs e)
        {
            int n;
            long kq;
            if (int.TryParse(txtNhapSoN.Text, out n))
            {
                if (rdTinhTong.Checked)
                {
                    kq = TinhToanBai2.TinhTong(n);
                }
                else
                {
                    kq = TinhToanBai2.TinhGiaiThua(n);
                }
                lblThongBao.Text = kq.ToString();
            }
            else
                MessageBox.Show("Vui lòng nhập một số hợp lệ", "Thông báo");
            

        }
    }
}
