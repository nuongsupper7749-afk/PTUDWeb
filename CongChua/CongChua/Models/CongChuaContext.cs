using System;
using Microsoft.EntityFrameworkCore;

namespace CongChua.Models;

/// <summary>
/// DbContext chuẩn Database-First khớp 1-1 với toàn bộ 31 bảng trong CSDL CongChua (CongChua_SQLServer_VN.sql).
/// Khi thay đổi bảng trên SQL Server, có thể chạy lại lệnh Scaffold-DbContext (xem DongBoCSDL.ps1) để tự động đồng bộ thư mục Models.
/// </summary>
public partial class CongChuaContext : DbContext
{
    public CongChuaContext()
    {
    }

    public CongChuaContext(DbContextOptions<CongChuaContext> options) : base(options)
    {
    }

    public virtual DbSet<ToaNha> ToaNha { get; set; } = null!;
    public virtual DbSet<Tang> Tang { get; set; } = null!;
    public virtual DbSet<LoaiPhong> LoaiPhong { get; set; } = null!;
    public virtual DbSet<Phong> Phong { get; set; } = null!;
    public virtual DbSet<KhachHang> KhachHang { get; set; } = null!;
    public virtual DbSet<DatPhong> DatPhong { get; set; } = null!;
    public virtual DbSet<ChiTietDatPhong> ChiTietDatPhong { get; set; } = null!;
    public virtual DbSet<DemDatPhong> DemDatPhong { get; set; } = null!;
    public virtual DbSet<DichVu> DichVu { get; set; } = null!;
    public virtual DbSet<DonNhaHang> DonNhaHang { get; set; } = null!;
    public virtual DbSet<HoaDon> HoaDon { get; set; } = null!;
    public virtual DbSet<ThanhToan> ThanhToan { get; set; } = null!;
    public virtual DbSet<GiaoDichThanhToan> GiaoDichThanhToan { get; set; } = null!;
    public virtual DbSet<CongViecBuongPhong> CongViecBuongPhong { get; set; } = null!;
    public virtual DbSet<YeuCauBaoTri> YeuCauBaoTri { get; set; } = null!;
    public virtual DbSet<PhongBan> PhongBan { get; set; } = null!;
    public virtual DbSet<NhanVien> NhanVien { get; set; } = null!;
    public virtual DbSet<NhaCungCap> NhaCungCap { get; set; } = null!;
    public virtual DbSet<KhoVatTu> KhoVatTu { get; set; } = null!;
    public virtual DbSet<NguoiDung> NguoiDung { get; set; } = null!;
    public virtual DbSet<VaiTro> VaiTro { get; set; } = null!;
    public virtual DbSet<Quyen> Quyen { get; set; } = null!;
    public virtual DbSet<NguoiDungVaiTro> NguoiDungVaiTro { get; set; } = null!;
    public virtual DbSet<VaiTroQuyen> VaiTroQuyen { get; set; } = null!;
    public virtual DbSet<UuDai> UuDai { get; set; } = null!;
    public virtual DbSet<TinTuc> TinTuc { get; set; } = null!;
    public virtual DbSet<DanhGia> DanhGia { get; set; } = null!;
    public virtual DbSet<TinNhanLienHe> TinNhanLienHe { get; set; } = null!;
    public virtual DbSet<CaiDatKhachSan> CaiDatKhachSan { get; set; } = null!;
    public virtual DbSet<PhienTroChuyen> PhienTroChuyen { get; set; } = null!;
    public virtual DbSet<TinNhanTroChuyen> TinNhanTroChuyen { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CaiDatKhachSan>(e =>
        {
            e.ToTable("CaiDatKhachSan");
            e.HasIndex(x => x.Khoa).IsUnique();
        });

        modelBuilder.Entity<NguoiDung>(e =>
        {
            e.ToTable("NguoiDung");
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.TenDangNhap).IsUnique();
        });

        modelBuilder.Entity<VaiTroQuyen>(e =>
        {
            e.ToTable("VaiTroQuyen");
            e.HasKey(x => new { x.MaVaiTro, x.MaQuyen });
            e.HasOne(x => x.VaiTro).WithMany(v => v.VaiTroQuyens).HasForeignKey(x => x.MaVaiTro);
            e.HasOne(x => x.Quyen).WithMany(q => q.VaiTroQuyens).HasForeignKey(x => x.MaQuyen);
        });

        modelBuilder.Entity<NguoiDungVaiTro>(e =>
        {
            e.ToTable("NguoiDungVaiTro");
            e.HasKey(x => new { x.MaNguoiDung, x.MaVaiTro });
            e.HasOne(x => x.NguoiDung).WithMany(u => u.NguoiDungVaiTros).HasForeignKey(x => x.MaNguoiDung);
            e.HasOne(x => x.VaiTro).WithMany(v => v.NguoiDungVaiTros).HasForeignKey(x => x.MaVaiTro);
        });

        modelBuilder.Entity<KhoVatTu>(e =>
        {
            e.ToTable("KhoVatTu");
            e.HasOne(x => x.NhaCungCap).WithMany(s => s.KhoVatTus).HasForeignKey(x => x.MaNhaCungCap)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<KhachHang>(e =>
        {
            e.ToTable("KhachHang");
            e.HasOne(x => x.NguoiDung).WithMany(u => u.KhachHangs).HasForeignKey(x => x.MaNguoiDung)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Phong>(e =>
        {
            e.ToTable("Phong");
            e.HasIndex(x => x.SoPhong).IsUnique();
            e.HasOne(x => x.ToaNha).WithMany(t => t.Phongs).HasForeignKey(x => x.MaToaNha)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Tang).WithMany(t => t.Phongs).HasForeignKey(x => x.MaTang)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.LoaiPhong).WithMany(l => l.Phongs).HasForeignKey(x => x.MaLoaiPhong)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DatPhong>(e =>
        {
            e.ToTable("DatPhong");
            e.HasIndex(x => x.MaCode).IsUnique();
            e.HasOne(x => x.KhachHang).WithMany(k => k.DatPhongs).HasForeignKey(x => x.MaKhachHang);
        });

        modelBuilder.Entity<YeuCauBaoTri>(e =>
        {
            e.ToTable("YeuCauBaoTri");
            e.HasOne(x => x.Phong).WithMany(p => p.YeuCauBaoTris).HasForeignKey(x => x.MaPhong)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<DemDatPhong>(e =>
        {
            e.ToTable("DemDatPhong");
            e.HasOne(x => x.DatPhong).WithMany(d => d.DemDatPhongs).HasForeignKey(x => x.MaDatPhong);
            e.HasOne(x => x.LoaiPhong).WithMany(l => l.DemDatPhongs).HasForeignKey(x => x.MaLoaiPhong)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Phong).WithMany(p => p.DemDatPhongs).HasForeignKey(x => x.MaPhong)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ChiTietDatPhong>(e =>
        {
            e.ToTable("ChiTietDatPhong");
            e.HasOne(x => x.DatPhong).WithMany(d => d.ChiTietDatPhongs).HasForeignKey(x => x.MaDatPhong);
            e.HasOne(x => x.LoaiPhong).WithMany(l => l.ChiTietDatPhongs).HasForeignKey(x => x.MaLoaiPhong)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Phong).WithMany(p => p.ChiTietDatPhongs).HasForeignKey(x => x.MaPhong)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ThanhToan>(e =>
        {
            e.ToTable("ThanhToan");
            e.HasOne(x => x.HoaDon).WithMany(h => h.ThanhToans).HasForeignKey(x => x.MaHoaDon);
            e.HasIndex(x => x.MaDonNgoai).IsUnique().HasFilter("[MaDonNgoai] IS NOT NULL");
        });

        modelBuilder.Entity<GiaoDichThanhToan>(e =>
        {
            e.ToTable("GiaoDichThanhToan");
            e.HasIndex(x => x.MaDonGiaoDich).IsUnique();
            e.HasOne(x => x.DatPhong).WithMany(d => d.GiaoDichThanhToans).HasForeignKey(x => x.MaDatPhong)
                .OnDelete(DeleteBehavior.NoAction);
            e.HasOne(x => x.HoaDon).WithMany(h => h.GiaoDichThanhToans).HasForeignKey(x => x.MaHoaDon)
                .OnDelete(DeleteBehavior.NoAction);
            e.HasOne(x => x.DonNhaHang).WithMany(d => d.GiaoDichThanhToans).HasForeignKey(x => x.MaDonNhaHang)
                .OnDelete(DeleteBehavior.NoAction);
            e.HasOne(x => x.ThanhToan).WithMany(t => t.GiaoDichThanhToans).HasForeignKey(x => x.MaThanhToan)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<PhienTroChuyen>(e =>
        {
            e.ToTable("PhienTroChuyen");
            e.HasIndex(x => x.MaPhienCode).IsUnique();
            e.HasIndex(x => x.TrangThai);
            e.HasOne(x => x.NguoiDung).WithMany().HasForeignKey(x => x.MaNguoiDung)
                .OnDelete(DeleteBehavior.NoAction);
            e.HasOne(x => x.QuanLyPhuTrach).WithMany().HasForeignKey(x => x.MaQuanLyPhuTrach)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<TinNhanTroChuyen>(e =>
        {
            e.ToTable("TinNhanTroChuyen");
            e.HasIndex(x => x.MaPhien);
            e.HasOne(x => x.PhienTroChuyen).WithMany(p => p.TinNhanTroChuyens).HasForeignKey(x => x.MaPhien)
                .OnDelete(DeleteBehavior.Cascade);
        });

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var prop in entityType.GetProperties())
            {
                if (prop.ClrType == typeof(decimal) || prop.ClrType == typeof(decimal?))
                {
                    prop.SetPrecision(18);
                    prop.SetScale(2);
                }
            }
        }

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
