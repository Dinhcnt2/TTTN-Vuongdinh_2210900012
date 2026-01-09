using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[Table("Kho")]
public partial class Kho
{
    [Key]
    [Column("KhoID")]
    public int KhoId { get; set; }

    [StringLength(100)]
    public string? TenKho { get; set; }

    public string? DiaChi { get; set; }

    [InverseProperty("Kho")]
    public virtual ICollection<TonKho> TonKhos { get; set; } = new List<TonKho>();
}
