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
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        private void btnXepLoai_Click(object sender, EventArgs e)
        {
            float dlt;
            float dth;
            if (float.TryParse(txtLyThuyet.Text, out dlt) && float.TryParse(txtThucHanh.Text, out dth) && (dlt <= 10 && dth <= 10)) 
            {
                if (dlt < 5 || dth < 5)
                {
                    lblXepLoai.Text = "Yếu";
                }
                else
                {
                    float dtb = TinhDiemXepLoai.DiemTB(dlt, dth);
                    if (dtb < 7)
                        lblXepLoai.Text = "Trung bình";
                    else if (dtb >= 7 && dtb < 8)
                        lblXepLoai.Text = "Khá";
                    else if (dtb >= 8 && dtb < 9)
                        lblXepLoai.Text = "Giỏi";
                    else
                        lblXepLoai.Text = "Xuất sắc";
                }
            }
            else
                MessageBox.Show("Vui lòng nhập điểm hợp lệ!", "Thông báo");
        }
    }
               
}
