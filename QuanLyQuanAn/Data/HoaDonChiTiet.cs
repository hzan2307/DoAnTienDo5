using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanAn.Data
{
    public class HoaDonChiTiet
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }
        public int MonAnID { get; set; }
        public int SoLuong { get; set; }
        public int DonGia { get; set; }

        public virtual HoaDon HoaDon { get; set; } = null!;
        public virtual MonAn MonAn { get; set; } = null!;
    }
}