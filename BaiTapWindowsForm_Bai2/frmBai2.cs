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
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        private void btnXemKq_Click(object sender, EventArgs e)
        {
            int sothunhat;
            int sothuhai;
            float kq = 0;

            if (int.TryParse(txtSoThuNhat.Text, out sothunhat) && int.TryParse(txtSoThuHai.Text, out sothuhai))
            {
                if (rdCong.Checked)
                    TinhToan.Cong(sothunhat, sothuhai, ref kq);

                else if (rdTru.Checked)
                    TinhToan.Tru(sothunhat, sothuhai, ref kq);

                else if (rdNhan.Checked)
                    TinhToan.Nhan(sothunhat, sothuhai, ref kq);

                else if (rdChia.Checked)
                {
                    if (sothuhai == 0)
                    {
                        MessageBox.Show("Không thể chia cho 0!", "Thông báo");
                        return;
                    }
                    TinhToan.Chia(sothunhat, sothuhai, ref kq);
                }
                lblKetQua.Text = kq.ToString();
            }
            else
                MessageBox.Show("Vui lòng nhập số", "Thông báo");
                
        }
    }
}
