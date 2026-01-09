using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

public partial class TacGium
{
    [Key]
    [Column("TacGiaID")]
    public int TacGiaId { get; set; }

    [StringLength(100)]
    public string? TenTacGia { get; set; }

    public string? TieuSu { get; set; }

    [ForeignKey("TacGiaId")]
    [InverseProperty("TacGia")]
    public virtual ICollection<Sach> Saches { get; set; } = new List<Sach>();
}
