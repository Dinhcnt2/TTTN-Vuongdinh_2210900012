using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[PrimaryKey("GioHangId", "SachId")]
[Table("GioHangChiTiet")]
public partial class GioHangChiTiet
{
    [Key]
    [Column("GioHangID")]
    public int GioHangId { get; set; }

    [Key]
    [Column("SachID")]
    public int SachId { get; set; }

    public int? SoLuong { get; set; }

    [ForeignKey("GioHangId")]
    [InverseProperty("GioHangChiTiets")]
    public virtual GioHang GioHang { get; set; } = null!;

    [ForeignKey("SachId")]
    [InverseProperty("GioHangChiTiets")]
    public virtual Sach Sach { get; set; } = null!;
}
