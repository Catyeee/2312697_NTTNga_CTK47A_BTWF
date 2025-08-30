using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace BaiTapWindowsForm
{
    internal class HangHoa
    {
        public string MaHang { get; set; }
        public string TenHang {  get; set; }
        public string DVT {  get; set; }
        public int SoLuong { get; set; }
        public int DonGia { get; set; }

        //Ham khoi tao khong co tham so
        public HangHoa() 
        { 

        }

        //phuong thuc Hien Thi (hien trhi tat ca thong tin hang hoa)
        public string HienThi()
        {
            //return string.Format("{0}, {1}, {2}, {3}, {4}", MaHang, TenHang, DVT, SoLuong, DonGia);
            return string.Format("Mã hàng: {0}\n" +
                                "Tên hàng: {1}\n" +
                                "Đơn vị tính: {2}\n" +
                                "Số lượng: {3}\n" +
                                "Đơn giá: {4}\n", MaHang, TenHang, DVT, SoLuong, DonGia);
        }
       
    }
}
