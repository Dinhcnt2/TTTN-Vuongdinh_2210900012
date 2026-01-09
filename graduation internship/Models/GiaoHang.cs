using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[Table("GiaoHang")]
public partial class GiaoHang
{
    [Key]
    [Column("GiaoHangID")]
    public int GiaoHangId { get; set; }

    [Column("DonHangID")]
    public int? DonHangId { get; set; }

    [StringLength(100)]
    public string? DonViVanChuyen { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? PhiShip { get; set; }

    [StringLength(50)]
    public string? TrangThai { get; set; }

    [ForeignKey("DonHangId")]
    [InverseProperty("GiaoHangs")]
    public virtual DonHang? DonHang { get; set; }
}
