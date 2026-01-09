using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[Table("HoTroKhachHang")]
public partial class HoTroKhachHang
{
    [Key]
    [Column("HoTroID")]
    public int HoTroId { get; set; }

    [Column("NguoiDungID")]
    public int? NguoiDungId { get; set; }

    [StringLength(200)]
    public string? TieuDe { get; set; }

    public string? NoiDung { get; set; }

    [StringLength(50)]
    public string? TrangThai { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayGui { get; set; }

    [ForeignKey("NguoiDungId")]
    [InverseProperty("HoTroKhachHangs")]
    public virtual NguoiDung? NguoiDung { get; set; }
}
