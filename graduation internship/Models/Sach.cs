using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[Table("Sach")]
public partial class Sach
{
    [Key]
    [Column("SachID")]
    public int SachId { get; set; }

    [StringLength(200)]
    public string? TenSach { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? GiaBan { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? GiaNhap { get; set; }

    public string? MoTa { get; set; }

    public int? NamXuatBan { get; set; }

    public int? SoTrang { get; set; }

    [Column("ISBN")]
    [StringLength(20)]
    public string? Isbn { get; set; }

    [Column("DanhMucID")]
    public int? DanhMucId { get; set; }

    [Column("NhaXuatBanID")]
    public int? NhaXuatBanId { get; set; }

    [InverseProperty("Sach")]
    public virtual ICollection<DanhGium> DanhGia { get; set; } = new List<DanhGium>();

    [ForeignKey("DanhMucId")]
    [InverseProperty("Saches")]
    public virtual DanhMuc? DanhMuc { get; set; }

    [InverseProperty("Sach")]
    public virtual ICollection<DonHangChiTiet> DonHangChiTiets { get; set; } = new List<DonHangChiTiet>();

    [InverseProperty("Sach")]
    public virtual ICollection<GioHangChiTiet> GioHangChiTiets { get; set; } = new List<GioHangChiTiet>();

    [ForeignKey("NhaXuatBanId")]
    [InverseProperty("Saches")]
    public virtual NhaXuatBan? NhaXuatBan { get; set; }

    [InverseProperty("Sach")]
    public virtual ICollection<TonKho> TonKhos { get; set; } = new List<TonKho>();

    [InverseProperty("Sach")]
    public virtual ICollection<YeuThich> YeuThiches { get; set; } = new List<YeuThich>();

    [ForeignKey("SachId")]
    [InverseProperty("Saches")]
    public virtual ICollection<KhuyenMai> KhuyenMais { get; set; } = new List<KhuyenMai>();

    [ForeignKey("SachId")]
    [InverseProperty("Saches")]
    public virtual ICollection<TacGium> TacGia { get; set; } = new List<TacGium>();
}
