using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyHosting.Data
{
    internal class NhanVien
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string HoVaTen { get; set; }

        public string DienThoai { get; set; }
        public string Email { get; set; }

        public string DiaChi { get; set; }

        [Required]
        public string TenDangNhap { get; set; }

        [Required]
        public string MatKhau { get; set; }

        public int QuyenHan { get; set; }

        public virtual ICollection<HoaDon> HoaDons { get; set; }
    }
}
