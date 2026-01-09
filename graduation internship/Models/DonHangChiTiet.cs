using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[PrimaryKey("DonHangId", "SachId")]
[Table("DonHangChiTiet")]
public partial class DonHangChiTiet
{
    [Key]
    [Column("DonHangID")]
    public int DonHangId { get; set; }

    [Key]
    [Column("SachID")]
    public int SachId { get; set; }

    public int? SoLuong { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? DonGia { get; set; }

    [ForeignKey("DonHangId")]
    [InverseProperty("DonHangChiTiets")]
    public virtual DonHang DonHang { get; set; } = null!;

    [ForeignKey("SachId")]
    [InverseProperty("DonHangChiTiets")]
    public virtual Sach Sach { get; set; } = null!;
}
