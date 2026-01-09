using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace graduation_internship.Models;

public partial class BookStoreOnlineContext : DbContext
{
    public BookStoreOnlineContext()
    {
    }

    public BookStoreOnlineContext(DbContextOptions<BookStoreOnlineContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DanhGium> DanhGia { get; set; }

    public virtual DbSet<DanhMuc> DanhMucs { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<DonHangChiTiet> DonHangChiTiets { get; set; }

    public virtual DbSet<GiaoHang> GiaoHangs { get; set; }

    public virtual DbSet<GioHang> GioHangs { get; set; }

    public virtual DbSet<GioHangChiTiet> GioHangChiTiets { get; set; }

    public virtual DbSet<HoTroKhachHang> HoTroKhachHangs { get; set; }

    public virtual DbSet<Kho> Khos { get; set; }

    public virtual DbSet<KhuyenMai> KhuyenMais { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<NhaXuatBan> NhaXuatBans { get; set; }

    public virtual DbSet<Sach> Saches { get; set; }

    public virtual DbSet<TacGium> TacGia { get; set; }

    public virtual DbSet<ThanhToan> ThanhToans { get; set; }

    public virtual DbSet<TonKho> TonKhos { get; set; }

    public virtual DbSet<VaiTro> VaiTros { get; set; }

    public virtual DbSet<YeuThich> YeuThiches { get; set; }

      protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
          => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=BookStoreOnline;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DanhGium>(entity =>
        {
            entity.HasKey(e => e.DanhGiaId).HasName("PK__DanhGia__52C0CA2543F50D3F");

            entity.Property(e => e.NgayDanhGia).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.DanhGia).HasConstraintName("FK__DanhGia__NguoiDu__571DF1D5");

            entity.HasOne(d => d.Sach).WithMany(p => p.DanhGia).HasConstraintName("FK__DanhGia__SachID__5812160E");
        });

        modelBuilder.Entity<DanhMuc>(entity =>
        {
            entity.HasKey(e => e.DanhMucId).HasName("PK__DanhMuc__1C53BA7BFE59082C");

            entity.HasOne(d => d.DanhMucCha).WithMany(p => p.InverseDanhMucCha).HasConstraintName("FK__DanhMuc__DanhMuc__2C3393D0");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.DonHangId).HasName("PK__DonHang__D159F4DEB4B5FE58");

            entity.Property(e => e.NgayDat).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.DonHangs).HasConstraintName("FK__DonHang__NguoiDu__48CFD27E");
        });

        modelBuilder.Entity<DonHangChiTiet>(entity =>
        {
            entity.HasKey(e => new { e.DonHangId, e.SachId }).HasName("PK__DonHangC__6E69F13D067025BD");

            entity.HasOne(d => d.DonHang).WithMany(p => p.DonHangChiTiets)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DonHangCh__DonHa__4BAC3F29");

            entity.HasOne(d => d.Sach).WithMany(p => p.DonHangChiTiets)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DonHangCh__SachI__4CA06362");
        });

        modelBuilder.Entity<GiaoHang>(entity =>
        {
            entity.HasKey(e => e.GiaoHangId).HasName("PK__GiaoHang__A8AE3ABED523022E");

            entity.HasOne(d => d.DonHang).WithMany(p => p.GiaoHangs).HasConstraintName("FK__GiaoHang__DonHan__52593CB8");
        });

        modelBuilder.Entity<GioHang>(entity =>
        {
            entity.HasKey(e => e.GioHangId).HasName("PK__GioHang__4242280DDE5A8F83");

            entity.Property(e => e.NgayTao).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.GioHangs).HasConstraintName("FK__GioHang__NguoiDu__412EB0B6");
        });

        modelBuilder.Entity<GioHangChiTiet>(entity =>
        {
            entity.HasKey(e => new { e.GioHangId, e.SachId }).HasName("PK__GioHangC__FD722DEEE669E2BA");

            entity.HasOne(d => d.GioHang).WithMany(p => p.GioHangChiTiets)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GioHangCh__GioHa__440B1D61");

            entity.HasOne(d => d.Sach).WithMany(p => p.GioHangChiTiets)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GioHangCh__SachI__44FF419A");
        });

        modelBuilder.Entity<HoTroKhachHang>(entity =>
        {
            entity.HasKey(e => e.HoTroId).HasName("PK__HoTroKha__530870AE433A36FE");

            entity.Property(e => e.NgayGui).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.HoTroKhachHangs).HasConstraintName("FK__HoTroKhac__Nguoi__6754599E");
        });

        modelBuilder.Entity<Kho>(entity =>
        {
            entity.HasKey(e => e.KhoId).HasName("PK__Kho__C29CB7FF7610E718");
        });

        modelBuilder.Entity<KhuyenMai>(entity =>
        {
            entity.HasKey(e => e.KhuyenMaiId).HasName("PK__KhuyenMa__820D7477E6B1EE99");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.NguoiDungId).HasName("PK__NguoiDun__C4BBA4DD327ACCFD");

            entity.Property(e => e.NgayTao).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.TrangThai).HasDefaultValue(true);

            entity.HasOne(d => d.VaiTro).WithMany(p => p.NguoiDungs).HasConstraintName("FK__NguoiDung__VaiTr__29572725");
        });

        modelBuilder.Entity<NhaXuatBan>(entity =>
        {
            entity.HasKey(e => e.NhaXuatBanId).HasName("PK__NhaXuatB__E0587C6EC2AED0C2");
        });

        modelBuilder.Entity<Sach>(entity =>
        {
            entity.HasKey(e => e.SachId).HasName("PK__Sach__F3005E3A9D2A9E1B");

            entity.HasOne(d => d.DanhMuc).WithMany(p => p.Saches).HasConstraintName("FK__Sach__DanhMucID__32E0915F");

            entity.HasOne(d => d.NhaXuatBan).WithMany(p => p.Saches).HasConstraintName("FK__Sach__NhaXuatBan__33D4B598");

            entity.HasMany(d => d.KhuyenMais).WithMany(p => p.Saches)
                .UsingEntity<Dictionary<string, object>>(
                    "SachKhuyenMai",
                    r => r.HasOne<KhuyenMai>().WithMany()
                        .HasForeignKey("KhuyenMaiId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Sach_Khuy__Khuye__5EBF139D"),
                    l => l.HasOne<Sach>().WithMany()
                        .HasForeignKey("SachId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Sach_Khuy__SachI__5DCAEF64"),
                    j =>
                    {
                        j.HasKey("SachId", "KhuyenMaiId").HasName("PK__Sach_Khu__9B20897D79818025");
                        j.ToTable("Sach_KhuyenMai");
                        j.IndexerProperty<int>("SachId").HasColumnName("SachID");
                        j.IndexerProperty<int>("KhuyenMaiId").HasColumnName("KhuyenMaiID");
                    });

            entity.HasMany(d => d.TacGia).WithMany(p => p.Saches)
                .UsingEntity<Dictionary<string, object>>(
                    "SachTacGium",
                    r => r.HasOne<TacGium>().WithMany()
                        .HasForeignKey("TacGiaId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Sach_TacG__TacGi__37A5467C"),
                    l => l.HasOne<Sach>().WithMany()
                        .HasForeignKey("SachId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Sach_TacG__SachI__36B12243"),
                    j =>
                    {
                        j.HasKey("SachId", "TacGiaId").HasName("PK__Sach_Tac__7D807D363BC3F0E3");
                        j.ToTable("Sach_TacGia");
                        j.IndexerProperty<int>("SachId").HasColumnName("SachID");
                        j.IndexerProperty<int>("TacGiaId").HasColumnName("TacGiaID");
                    });
        });

        modelBuilder.Entity<TacGium>(entity =>
        {
            entity.HasKey(e => e.TacGiaId).HasName("PK__TacGia__E80230C924DC67DD");
        });

        modelBuilder.Entity<ThanhToan>(entity =>
        {
            entity.HasKey(e => e.ThanhToanId).HasName("PK__ThanhToa__24A8D6848B707606");

            entity.HasOne(d => d.DonHang).WithMany(p => p.ThanhToans).HasConstraintName("FK__ThanhToan__DonHa__4F7CD00D");
        });

        modelBuilder.Entity<TonKho>(entity =>
        {
            entity.HasKey(e => e.TonKhoId).HasName("PK__TonKho__41E26080FB984BAB");

            entity.HasOne(d => d.Kho).WithMany(p => p.TonKhos).HasConstraintName("FK__TonKho__KhoID__3D5E1FD2");

            entity.HasOne(d => d.Sach).WithMany(p => p.TonKhos).HasConstraintName("FK__TonKho__SachID__3C69FB99");
        });

        modelBuilder.Entity<VaiTro>(entity =>
        {
            entity.HasKey(e => e.VaiTroId).HasName("PK__VaiTro__477581366163794D");
        });

        modelBuilder.Entity<YeuThich>(entity =>
        {
            entity.HasKey(e => new { e.NguoiDungId, e.SachId }).HasName("PK__YeuThich__7B8BA13E0E503011");

            entity.Property(e => e.NgayThem).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.YeuThiches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__YeuThich__NguoiD__628FA481");

            entity.HasOne(d => d.Sach).WithMany(p => p.YeuThiches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__YeuThich__SachID__6383C8BA");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
