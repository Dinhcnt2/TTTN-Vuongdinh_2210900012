using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[Table("KhuyenMai")]
public partial class KhuyenMai
{
    [Key]
    [Column("KhuyenMaiID")]
    public int KhuyenMaiId { get; set; }

    [StringLength(100)]
    public string? TenKhuyenMai { get; set; }

    public int? PhanTramGiam { get; set; }

    public DateOnly? NgayBatDau { get; set; }

    public DateOnly? NgayKetThuc { get; set; }

    [ForeignKey("KhuyenMaiId")]
    [InverseProperty("KhuyenMais")]
    public virtual ICollection<Sach> Saches { get; set; } = new List<Sach>();
}
