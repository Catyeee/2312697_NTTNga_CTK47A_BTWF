using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapWindowsFormBai4
{
    internal class XuLyBai3
    {
       public static void ChaoHoi(string hoten,bool giotinh)
       {
            if(giotinh)
                MessageBox.Show($"Chào Ông {hoten}","Thông báo");
            else
                MessageBox.Show($"Chào Bà {hoten}","Thông báo");

        }

        public static int USCLN(int m, int n)
        {
            int r;
            if (m < 0) m = -m;
            if(n < 0) n  =-n;
            while(n!=0)
            {
                r = m % n;
                m = n;
                n=r;
            }
            return m;
        }
    }
}
