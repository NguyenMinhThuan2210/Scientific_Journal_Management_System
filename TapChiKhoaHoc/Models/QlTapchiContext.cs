using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TapChiKhoaHoc.Models;

public partial class QlTapchiContext : DbContext
{
    public QlTapchiContext()
    {
    }

    public QlTapchiContext(DbContextOptions<QlTapchiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BaiBao> BaiBaos { get; set; }

    public virtual DbSet<BaiBaoBienTap> BaiBaoBienTaps { get; set; }

    public virtual DbSet<BaiBaoPhanBien> BaiBaoPhanBiens { get; set; }

    public virtual DbSet<BaiBaoSoTapChi> BaiBaoSoTapChis { get; set; }

    public virtual DbSet<BaiBaoTacGium> BaiBaoTacGia { get; set; }

    public virtual DbSet<BienTap> BienTaps { get; set; }

    public virtual DbSet<LinhVuc> LinhVucs { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<PhanBien> PhanBiens { get; set; }

    public virtual DbSet<SoTapChi> SoTapChis { get; set; }

    public virtual DbSet<TacGium> TacGia { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<TapChi> TapChis { get; set; }

    public virtual DbSet<TapTin> TapTins { get; set; }

    public virtual DbSet<ThongBao> ThongBaos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BaiBao>(entity =>
        {
            entity.HasKey(e => e.BaiBaoId).HasName("PK__BaiBao__9EF65A4D8BC3E156");

            entity.ToTable("BaiBao");

            entity.Property(e => e.BaiBaoId)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("bai_bao_id");
            entity.Property(e => e.FileNhanXetCuoiCungUrl)
                .HasMaxLength(500)
                .HasColumnName("file_nhan_xet_cuoi_cung_url");
            entity.Property(e => e.LinhVucId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("linh_vuc_id");
            entity.Property(e => e.LyDoTuChoiSoBo).HasColumnName("ly_do_tu_choi_so_bo");
            entity.Property(e => e.NgayGui)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_gui");
            entity.Property(e => e.NgayTongHopKetQuaPhanBien)
                .HasColumnType("datetime")
                .HasColumnName("ngay_tong_hop_ket_qua_phan_bien");
            entity.Property(e => e.NgayXuLySoBo)
                .HasColumnType("datetime")
                .HasColumnName("ngay_xu_ly_so_bo");
            entity.Property(e => e.NgayXuatBan)
                .HasColumnType("datetime")
                .HasColumnName("ngay_xuat_ban");
            entity.Property(e => e.NgonNgu)
                .HasMaxLength(20)
                .HasColumnName("ngon_ngu");
            entity.Property(e => e.QuyetDinhCuoiCung)
                .HasMaxLength(50)
                .HasColumnName("quyet_dinh_cuoi_cung");
            entity.Property(e => e.TaiLieuThamKhao).HasColumnName("tai_lieu_tham_khao");
            entity.Property(e => e.TieuDeEn)
                .HasMaxLength(255)
                .HasColumnName("tieu_de_EN");
            entity.Property(e => e.TieuDeVn)
                .HasMaxLength(255)
                .HasColumnName("tieu_de_VN");
            entity.Property(e => e.TomTatEn).HasColumnName("tom_tat_EN");
            entity.Property(e => e.TomTatVn).HasColumnName("tom_tat_VN");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Chờ duyệt sơ bộ")
                .HasColumnName("trang_thai");
            entity.Property(e => e.TuKhoa)
                .HasMaxLength(255)
                .HasColumnName("tu_khoa");

            entity.HasOne(d => d.LinhVuc).WithMany(p => p.BaiBaos)
                .HasForeignKey(d => d.LinhVucId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BaiBao__tai_lieu__5EBF139D");
        });

        modelBuilder.Entity<BaiBaoBienTap>(entity =>
        {
            entity.HasKey(e => new { e.BaiBaoId, e.BienTapId }).HasName("PK__BaiBao_B__F4E9B85E870DE4CB");

            entity.ToTable("BaiBao_BienTap");

            entity.Property(e => e.BaiBaoId)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("bai_bao_id");
            entity.Property(e => e.BienTapId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("bien_tap_id");
            entity.Property(e => e.NgayPhanCong)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_phan_cong");

            entity.HasOne(d => d.BaiBao).WithMany(p => p.BaiBaoBienTaps)
                .HasForeignKey(d => d.BaiBaoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BaiBao_Bi__bai_b__7D439ABD");

            entity.HasOne(d => d.BienTap).WithMany(p => p.BaiBaoBienTaps)
                .HasForeignKey(d => d.BienTapId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BaiBao_Bi__bien___7E37BEF6");
        });

        modelBuilder.Entity<BaiBaoPhanBien>(entity =>
        {
            entity.HasKey(e => new { e.BaiBaoId, e.PhanBienId }).HasName("PK__BaiBao_P__083A7F2DD6CEA87A");

            entity.ToTable("BaiBao_PhanBien");

            entity.Property(e => e.BaiBaoId)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("bai_bao_id");
            entity.Property(e => e.PhanBienId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("phan_bien_id");
            entity.Property(e => e.FileGopYUrl)
                .HasMaxLength(500)
                .HasColumnName("file_gop_y_url");
            entity.Property(e => e.HankethucPhanBien)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("hankethuc_phan_bien");
            entity.Property(e => e.KienNghiXuLy)
                .HasMaxLength(50)
                .HasColumnName("kien_nghi_xu_ly");
            entity.Property(e => e.LydoTuchoiDang)
                .HasMaxLength(500)
                .HasColumnName("lydo_tuchoi_dang");
            entity.Property(e => e.LydoTuchoiPhanbien)
                .HasMaxLength(500)
                .HasColumnName("lydo_tuchoi_phanbien");
            entity.Property(e => e.NgayPhanBien)
                .HasColumnType("datetime")
                .HasColumnName("ngay_phan_bien");
            entity.Property(e => e.NgayPhanHoi)
                .HasColumnType("datetime")
                .HasColumnName("ngay_phan_hoi");
            entity.Property(e => e.NgaybatdauPhanbien)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngaybatdau_phanbien");
            entity.Property(e => e.NhanXet).HasColumnName("nhan_xet");
            entity.Property(e => e.TienDoPhanBien)
                .HasMaxLength(30)
                .HasDefaultValue("Chờ xác nhận")
                .HasColumnName("tien_do_phan_bien");

            entity.HasOne(d => d.BaiBao).WithMany(p => p.BaiBaoPhanBiens)
                .HasForeignKey(d => d.BaiBaoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BaiBao_Ph__bai_b__76969D2E");

            entity.HasOne(d => d.PhanBien).WithMany(p => p.BaiBaoPhanBiens)
                .HasForeignKey(d => d.PhanBienId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BaiBao_Ph__phan___75A278F5");
        });

        modelBuilder.Entity<BaiBaoSoTapChi>(entity =>
        {
            entity.HasKey(e => new { e.BaiBaoId, e.SoId }).HasName("PK__BaiBao_S__BB93C298F490E857");

            entity.ToTable("BaiBao_SoTapChi");

            entity.Property(e => e.BaiBaoId)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("bai_bao_id");
            entity.Property(e => e.SoId).HasColumnName("so_id");
            entity.Property(e => e.TrangCuoi).HasColumnName("trang_cuoi");
            entity.Property(e => e.TrangDau).HasColumnName("trang_dau");

            entity.HasOne(d => d.BaiBao).WithMany(p => p.BaiBaoSoTapChis)
                .HasForeignKey(d => d.BaiBaoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BaiBao_So__bai_b__0C85DE4D");

            entity.HasOne(d => d.So).WithMany(p => p.BaiBaoSoTapChis)
                .HasForeignKey(d => d.SoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BaiBao_So__so_id__0D7A0286");
        });

        modelBuilder.Entity<BaiBaoTacGium>(entity =>
        {
            entity.HasKey(e => new { e.BaiBaoId, e.TacGiaId, e.VaiTro }).HasName("PK__BaiBao_T__F7481D90E7E8212F");

            entity.ToTable("BaiBao_TacGia");

            entity.Property(e => e.BaiBaoId)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("bai_bao_id");
            entity.Property(e => e.TacGiaId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("tac_gia_id");
            entity.Property(e => e.VaiTro)
                .HasMaxLength(50)
                .HasDefaultValue("Thành viên")
                .HasColumnName("vai_tro");

            entity.HasOne(d => d.BaiBao).WithMany(p => p.BaiBaoTacGia)
                .HasForeignKey(d => d.BaiBaoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BaiBao_Ta__bai_b__6754599E");

            entity.HasOne(d => d.TacGia).WithMany(p => p.BaiBaoTacGia)
                .HasForeignKey(d => d.TacGiaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BaiBao_Ta__tac_g__68487DD7");
        });

        modelBuilder.Entity<BienTap>(entity =>
        {
            entity.HasKey(e => e.BienTapId).HasName("PK__BienTap__A1FE2137A2DF2D94");

            entity.ToTable("BienTap");

            entity.Property(e => e.BienTapId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("bien_tap_id");
            entity.Property(e => e.NguoiDungId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("nguoi_dung_id");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.BienTaps)
                .HasForeignKey(d => d.NguoiDungId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BienTap__nguoi_d__797309D9");
        });

        modelBuilder.Entity<LinhVuc>(entity =>
        {
            entity.HasKey(e => e.LinhVucId).HasName("PK__LinhVuc__181A3E07FAAE26F0");

            entity.ToTable("LinhVuc");

            entity.HasIndex(e => e.TenLinhVuc, "UQ__LinhVuc__A976FAD5A8122E5D").IsUnique();

            entity.Property(e => e.LinhVucId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("linh_vuc_id");
            entity.Property(e => e.MoTa)
                .HasMaxLength(500)
                .HasColumnName("mo_ta");
            entity.Property(e => e.TenLinhVuc)
                .HasMaxLength(255)
                .HasColumnName("ten_linh_vuc");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.NguoiDungId).HasName("PK__NguoiDun__3F7CE077592E3D6E");

            entity.ToTable("NguoiDung");

            entity.HasIndex(e => e.Email, "UQ__NguoiDun__AB6E616451B58AE4").IsUnique();

            entity.Property(e => e.NguoiDungId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("nguoi_dung_id");
            entity.Property(e => e.AnhDaiDienUrl)
                .HasMaxLength(500)
                .HasColumnName("anh_dai_dien_URL");
            entity.Property(e => e.CoQuan)
                .HasMaxLength(255)
                .HasColumnName("co_quan");
            entity.Property(e => e.DiaChi)
                .HasMaxLength(255)
                .HasColumnName("dia_chi");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.GioiTinh)
                .HasMaxLength(6)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("gioi_tinh");
            entity.Property(e => e.HoTen)
                .HasMaxLength(100)
                .HasColumnName("ho_ten");
            entity.Property(e => e.HocVi)
                .HasMaxLength(50)
                .HasColumnName("hoc_vi");
            entity.Property(e => e.NgaySinh).HasColumnName("ngay_sinh");
            entity.Property(e => e.Orcid)
                .HasMaxLength(100)
                .HasColumnName("ORCID");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .HasColumnName("so_dien_thoai");
        });

        modelBuilder.Entity<PhanBien>(entity =>
        {
            entity.HasKey(e => e.PhanBienId).HasName("PK__PhanBien__6CC25608A96316E6");

            entity.ToTable("PhanBien");

            entity.Property(e => e.PhanBienId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("phan_bien_id");
            entity.Property(e => e.LinhVucId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("linh_vuc_id");
            entity.Property(e => e.NguoiDungId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("nguoi_dung_id");
            entity.Property(e => e.SoBaiPhanBien).HasColumnName("so_bai_phan_bien");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("Sẵn sàng")
                .HasColumnName("trang_thai");

            entity.HasOne(d => d.LinhVuc).WithMany(p => p.PhanBiens)
                .HasForeignKey(d => d.LinhVucId)
                .HasConstraintName("FK__PhanBien__linh_v__6E01572D");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.PhanBiens)
                .HasForeignKey(d => d.NguoiDungId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PhanBien__nguoi___6D0D32F4");
        });

        modelBuilder.Entity<SoTapChi>(entity =>
        {
            entity.HasKey(e => e.SoId).HasName("PK__SoTapChi__56598D53210D31DE");

            entity.ToTable("SoTapChi");

            entity.Property(e => e.SoId).HasColumnName("so_id");
            entity.Property(e => e.AnhBiaUrl)
                .HasMaxLength(500)
                .HasColumnName("anh_bia_url");
            entity.Property(e => e.NamPhatHanh).HasColumnName("nam_phat_hanh");
            entity.Property(e => e.NgayXuatBan).HasColumnName("ngay_xuat_ban");
            entity.Property(e => e.SoPhatHanh).HasColumnName("so_phat_hanh");
            entity.Property(e => e.TapChiId).HasColumnName("tap_chi_id");
            entity.Property(e => e.TrangThaiSoTapChi)
                .HasMaxLength(50)
                .HasDefaultValue("Đang biên tập")
                .HasColumnName("trang_thai_so_tap_chi");

            entity.HasOne(d => d.TapChi).WithMany(p => p.SoTapChis)
                .HasForeignKey(d => d.TapChiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SoTapChi__tap_ch__09A971A2");
        });

        modelBuilder.Entity<TacGium>(entity =>
        {
            entity.HasKey(e => e.TacGiaId).HasName("PK__TacGia__D10E7BF733718FA6");

            entity.Property(e => e.TacGiaId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("tac_gia_id");
            entity.Property(e => e.LinhVucId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("linh_vuc_id");
            entity.Property(e => e.NguoiDungId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("nguoi_dung_id");
            entity.Property(e => e.TieuSu).HasColumnName("tieu_su");

            entity.HasOne(d => d.LinhVuc).WithMany(p => p.TacGia)
                .HasForeignKey(d => d.LinhVucId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TacGia__linh_vuc__628FA481");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.TacGia)
                .HasForeignKey(d => d.NguoiDungId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TacGia__nguoi_du__619B8048");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.TaiKhoanId).HasName("PK__TaiKhoan__1284327CB1815053");

            entity.ToTable("TaiKhoan");

            entity.HasIndex(e => e.TenDangNhap, "UQ__TaiKhoan__363698B37EA1C019").IsUnique();

            entity.Property(e => e.TaiKhoanId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("tai_khoan_id");
            entity.Property(e => e.DaDoiMatKhauLanDau).HasColumnName("da_doi_mat_khau_lan_dau");
            entity.Property(e => e.MatKhau)
                .HasMaxLength(255)
                .HasColumnName("mat_khau");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NguoiDungId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("nguoi_dung_id");
            entity.Property(e => e.TenDangNhap)
                .HasMaxLength(50)
                .HasColumnName("ten_dang_nhap");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("Chưa kích hoạt")
                .HasColumnName("trang_thai");
            entity.Property(e => e.VaiTro)
                .HasMaxLength(20)
                .HasColumnName("vai_tro");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.TaiKhoans)
                .HasForeignKey(d => d.NguoiDungId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TaiKhoan__nguoi___5441852A");
        });

        modelBuilder.Entity<TapChi>(entity =>
        {
            entity.HasKey(e => e.TapChiId).HasName("PK__TapChi__503CB236D07B4EAD");

            entity.ToTable("TapChi");

            entity.Property(e => e.TapChiId).HasColumnName("tap_chi_id");
            entity.Property(e => e.Issn)
                .HasMaxLength(50)
                .HasColumnName("ISSN");
            entity.Property(e => e.TenTapChi)
                .HasMaxLength(255)
                .HasColumnName("ten_tap_chi");
        });

        modelBuilder.Entity<TapTin>(entity =>
        {
            entity.HasKey(e => e.TapTinId).HasName("PK__TapTin__C29F848D0A250655");

            entity.ToTable("TapTin");

            entity.Property(e => e.TapTinId).HasColumnName("tap_tin_id");
            entity.Property(e => e.BaiBaoId)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("bai_bao_id");
            entity.Property(e => e.FileUrl)
                .HasMaxLength(500)
                .HasColumnName("file_url");
            entity.Property(e => e.LoaiTapTin)
                .HasMaxLength(50)
                .HasColumnName("loai_tap_tin");
            entity.Property(e => e.NgayTai)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_tai");
            entity.Property(e => e.TenFile)
                .HasMaxLength(255)
                .HasColumnName("ten_file");

            entity.HasOne(d => d.BaiBao).WithMany(p => p.TapTins)
                .HasForeignKey(d => d.BaiBaoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TapTin__bai_bao___02FC7413");
        });

        modelBuilder.Entity<ThongBao>(entity =>
        {
            entity.HasKey(e => e.ThongBaoId).HasName("PK__ThongBao__3B25EB508236554F");

            entity.ToTable("ThongBao");

            entity.Property(e => e.ThongBaoId).HasColumnName("thong_bao_id");
            entity.Property(e => e.DaXem)
                .HasDefaultValue(false)
                .HasColumnName("da_xem");
            entity.Property(e => e.LinkLienKet)
                .HasMaxLength(500)
                .HasColumnName("link_lien_ket");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.NguoiDungId)
                .HasMaxLength(14)
                .IsUnicode(false)
                .HasColumnName("nguoi_dung_id");
            entity.Property(e => e.NoiDung).HasColumnName("noi_dung");
            entity.Property(e => e.TieuDe)
                .HasMaxLength(255)
                .HasColumnName("tieu_de");

            entity.HasOne(d => d.NguoiDung).WithMany(p => p.ThongBaos)
                .HasForeignKey(d => d.NguoiDungId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThongBao__nguoi___123EB7A3");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
