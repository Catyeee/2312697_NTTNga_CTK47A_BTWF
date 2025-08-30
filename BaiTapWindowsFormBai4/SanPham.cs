using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTapWindowsFormBai4
{
    internal class SanPham
    {
        public string MaSP {  get; set; }
        public string TenSP {  get; set; }
        public string LoaiSP {  get; set; }
        public DateTime NgaySX { get; set; }

        public SanPham()
        {

        }

        public SanPham(string maSP, string tenSP, string loaiSP, DateTime ngaySX)
        {
            MaSP = maSP;
            TenSP = tenSP;
            LoaiSP = loaiSP;
            NgaySX = DateTime.Now;
        }

        public int NamHetHan()
        {
            return NgaySX.Year + 3;

        }

        public string HienThi()
        {
            return string.Format("Mã SP: {0}\n" +
                                 "Tên SP: {1}\n" +
                                 "Loại SP: {2}\n" +
                                 "Ngày SX: {3}\n" +
                                 "Năm hết hạn: {4}",MaSP,TenSP,LoaiSP,NgaySX.ToShortDateString(),NamHetHan());
        }
    }
}
