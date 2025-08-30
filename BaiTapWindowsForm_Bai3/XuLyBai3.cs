using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapWindowsForm_Bai3
{
    internal class XuLyBai3
    {
        public static void TachChuoi(string hoten, out string  s1,out string s2)
        {
            hoten=hoten.Trim(); // bỏ khoảng trắng đầu cuối 
            int ktc=hoten.LastIndexOf(' ');

            if(ktc>0)
            { 
                s1=hoten.Substring(0,ktc);
                s2=hoten.Substring(ktc+1);
            }
            else
            {
                s1 = "";
                s2= hoten;
            }
        }

        public static bool ThuTu(int n1, int n2)
        {
            return n2 == n1 + 1;
        }
    }
}
