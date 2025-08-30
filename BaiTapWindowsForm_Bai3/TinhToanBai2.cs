using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapWindowsForm_Bai3
{
    internal class TinhToanBai2
    {
        public static int TinhTong(int n)
        {
            int tong = 0;
            for(int i = 1;i <=n;i++)
            {
                tong += i;
            }
            return tong;
        }

        public static long TinhGiaiThua(int n)
        {
            long kq = 1;
            for(long i = 1;i <=n; i++)
            {
                kq *= i;
            }
            return kq;
        }
    }
}
