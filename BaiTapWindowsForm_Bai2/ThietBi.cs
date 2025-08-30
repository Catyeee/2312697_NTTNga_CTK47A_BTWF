using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapWindowsForm_Bai2
{
    internal class ThietBi
    {
        public string MaTB {  get; set; }
        public string TenTB {  get; set; }
        public string NuocSX { get; set; }
        public int DonGia { get; set; }
        public int SoLuong {  get; set; }  


        public ThietBi()
        {

        }

        public ThietBi(string maTB, string tenTB, string nuocSX, int donGia, int soLuong)
        {
            MaTB = maTB;
            TenTB = tenTB;
            NuocSX = nuocSX;
            DonGia = donGia;
            SoLuong = soLuong;          
        }

        public int ThanhTien()
        {
            return DonGia * SoLuong;
        }
        

        public string HienThi()
        {
           // return string.Format("{0}, {1}, {2}, {3}, {4}, {5}", MaTB, TenTB, NuocSX, DonGia, SoLuong, ThanhTien());
            return string.Format("Mã TB: {0}\n" +
                                "Tên TB: {1}\n" +
                                "Nước SX: {2}\n" +
                                "Đơn giá: {3}\n" +
                                "Số lượng: {4}\n" +
                                "Thành tiền: {5}", MaTB, TenTB, NuocSX, DonGia, SoLuong, ThanhTien());
        }
    }
}
