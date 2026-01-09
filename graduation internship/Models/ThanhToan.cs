using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[Table("ThanhToan")]
public partial class ThanhToan
{
    [Key]
    [Column("ThanhToanID")]
    public int ThanhToanId { get; set; }

    [Column("DonHangID")]
    public int? DonHangId { get; set; }

    [StringLength(50)]
    public string? PhuongThuc { get; set; }

    [StringLength(50)]
    public string? TrangThai { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayThanhToan { get; set; }

    [ForeignKey("DonHangId")]
    [InverseProperty("ThanhToans")]
    public virtual DonHang? DonHang { get; set; }
}
