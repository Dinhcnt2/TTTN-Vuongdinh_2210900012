using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

[Table("GioHang")]
public partial class GioHang
{
    [Key]
    [Column("GioHangID")]
    public int GioHangId { get; set; }

    [Column("NguoiDungID")]
    public int? NguoiDungId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayTao { get; set; }

    [InverseProperty("GioHang")]
    public virtual ICollection<GioHangChiTiet> GioHangChiTiets { get; set; } = new List<GioHangChiTiet>();

    [ForeignKey("NguoiDungId")]
    [InverseProperty("GioHangs")]
    public virtual NguoiDung? NguoiDung { get; set; }
}
