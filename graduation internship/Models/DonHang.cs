using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[Table("DonHang")]
public partial class DonHang
{
    [Key]
    [Column("DonHangID")]
    public int DonHangId { get; set; }

    [Column("NguoiDungID")]
    public int? NguoiDungId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayDat { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal? TongTien { get; set; }

    [StringLength(50)]
    public string? TrangThai { get; set; }

    [InverseProperty("DonHang")]
    public virtual ICollection<DonHangChiTiet> DonHangChiTiets { get; set; } = new List<DonHangChiTiet>();

    [InverseProperty("DonHang")]
    public virtual ICollection<GiaoHang> GiaoHangs { get; set; } = new List<GiaoHang>();

    [ForeignKey("NguoiDungId")]
    [InverseProperty("DonHangs")]
    public virtual NguoiDung? NguoiDung { get; set; }

    [InverseProperty("DonHang")]
    public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();
}
