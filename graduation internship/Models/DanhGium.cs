using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

public partial class DanhGium
{
    [Key]
    [Column("DanhGiaID")]
    public int DanhGiaId { get; set; }

    [Column("NguoiDungID")]
    public int? NguoiDungId { get; set; }

    [Column("SachID")]
    public int? SachId { get; set; }

    public int? SoSao { get; set; }

    public string? NoiDung { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayDanhGia { get; set; }

    [ForeignKey("NguoiDungId")]
    [InverseProperty("DanhGia")]
    public virtual NguoiDung? NguoiDung { get; set; }

    [ForeignKey("SachId")]
    [InverseProperty("DanhGia")]
    public virtual Sach? Sach { get; set; }
}
