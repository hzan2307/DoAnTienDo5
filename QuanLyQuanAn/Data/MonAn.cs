using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanAn.Data
{
    public class MonAn
    {
        public int ID { get; set; }
        public int LoaiMonID { get; set; }
        public string TenMon { get; set; }
        public int DonGia { get; set; }
        public string? MoTa { get; set; }
        public string? HinhAnh { get; set; }

        public virtual LoaiMon LoaiMon { get; set; } = null!;
        public virtual ObservableCollectionListSource<HoaDonChiTiet> HoaDonChiTiet { get; } = new();
    }
}