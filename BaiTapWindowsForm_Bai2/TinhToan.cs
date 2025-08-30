using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapWindowsForm_Bai2
{
    internal class TinhToan
    {
        public static void Cong(int sothunhat, int sothuhai, ref float tong)
        {
            tong = sothunhat + sothuhai;
        }

        public static void Tru(int sothunhat, int sothuhai, ref float hieu)
        {
            hieu = sothunhat - sothuhai;
        }

        public static void Nhan(int sothunhat, int sothuhai, ref float tich)
        {
            tich = sothunhat * sothuhai;
        }

        public static void Chia(int sothunhat, int sothuhai, ref float thuong)
        {
            thuong = (float)sothunhat / sothuhai;//ep ve kieu float
        }

    }
}
