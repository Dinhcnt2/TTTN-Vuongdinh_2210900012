using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[PrimaryKey("NguoiDungId", "SachId")]
[Table("YeuThich")]
public partial class YeuThich
{
    [Key]
    [Column("NguoiDungID")]
    public int NguoiDungId { get; set; }

    [Key]
    [Column("SachID")]
    public int SachId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayThem { get; set; }

    [ForeignKey("NguoiDungId")]
    [InverseProperty("YeuThiches")]
    public virtual NguoiDung NguoiDung { get; set; } = null!;

    [ForeignKey("SachId")]
    [InverseProperty("YeuThiches")]
    public virtual Sach Sach { get; set; } = null!;
}
