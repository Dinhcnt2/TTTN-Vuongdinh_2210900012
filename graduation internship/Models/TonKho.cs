using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[Table("TonKho")]
public partial class TonKho
{
    [Key]
    [Column("TonKhoID")]
    public int TonKhoId { get; set; }

    [Column("SachID")]
    public int? SachId { get; set; }

    [Column("KhoID")]
    public int? KhoId { get; set; }

    public int? SoLuong { get; set; }

    [ForeignKey("KhoId")]
    [InverseProperty("TonKhos")]
    public virtual Kho? Kho { get; set; }

    [ForeignKey("SachId")]
    [InverseProperty("TonKhos")]
    public virtual Sach? Sach { get; set; }
}
