using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[Table("NhaXuatBan")]
public partial class NhaXuatBan
{
    [Key]
    [Column("NhaXuatBanID")]
    public int NhaXuatBanId { get; set; }

    [Column("TenNXB")]
    [StringLength(100)]
    public string? TenNxb { get; set; }

    public string? DiaChi { get; set; }

    [StringLength(20)]
    public string? DienThoai { get; set; }

    [InverseProperty("NhaXuatBan")]
    public virtual ICollection<Sach> Saches { get; set; } = new List<Sach>();
}
