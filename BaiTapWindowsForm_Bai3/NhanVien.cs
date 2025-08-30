using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapWindowsForm_Bai3
{
    public class NhanVien
    {
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public float HeSoLuong { get; set; }
        public float HeSoPhuCap { get; set; }

        public NhanVien()
        {

        }
        public NhanVien(string manv, string hoten, DateTime nsinh, float hsluong, float hsphucap)
        {
            MaNV = manv;
            HoTen = hoten;
            NgaySinh = nsinh;
            HeSoLuong = hsluong;
            HeSoPhuCap = hsphucap;
        }

        public float TongLuong()
        {
            float tongluong = (HeSoLuong + HeSoPhuCap) * 1150000;
            return tongluong;
        }

        public string HienThi()
        {
           // return string.Format("{0}, {1}, {2}, {3}, {4}, {5}", MaNV, HoTen, NgaySinh, HeSoLuong, HeSoPhuCap, TongLuong());
            return string.Format("Mã NV: {0}\n" +
                                 "Họ Tên: {1}\n" +
                                 "Ngày sinh: {2}\n" +
                                 "Hệ số lương: {3}\n" +
                                 "Hệ số phụ cấp: {4}\n" +
                                 "Tổng lương: {5}", MaNV, HoTen, NgaySinh.ToShortDateString(), HeSoLuong, HeSoPhuCap, TongLuong());
        }
    }
}
