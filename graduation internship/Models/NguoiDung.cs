using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[Table("NguoiDung")]
[Index("Email", Name = "UQ__NguoiDun__A9D10534EF776327", IsUnique = true)]
public partial class NguoiDung
{
    [Key]
    [Column("NguoiDungID")]
    public int NguoiDungId { get; set; }

    [StringLength(100)]
    public string? HoTen { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(255)]
    public string? MatKhau { get; set; }

    [StringLength(20)]
    public string? DienThoai { get; set; }

    public string? DiaChi { get; set; }

    [Column("VaiTroID")]
    public int? VaiTroId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayTao { get; set; }

    public bool? TrangThai { get; set; }

    [InverseProperty("NguoiDung")]
    public virtual ICollection<DanhGium> DanhGia { get; set; } = new List<DanhGium>();

    [InverseProperty("NguoiDung")]
    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();

    [InverseProperty("NguoiDung")]
    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    [InverseProperty("NguoiDung")]
    public virtual ICollection<HoTroKhachHang> HoTroKhachHangs { get; set; } = new List<HoTroKhachHang>();

    [ForeignKey("VaiTroId")]
    [InverseProperty("NguoiDungs")]
    public virtual VaiTro? VaiTro { get; set; }

    [InverseProperty("NguoiDung")]
    public virtual ICollection<YeuThich> YeuThiches { get; set; } = new List<YeuThich>();
}
