using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL;

public class SinhVienDAL
{
    public List<SinhVien> LayDanhSach()
    {
        using var db = new QuanLySinhVienDbContext();
        return db.SinhViens.Include(sv => sv.Khoa).OrderBy(sv => sv.MaSV).ToList();
    }

    public SinhVien? LayTheoId(int id)
    {
        using var db = new QuanLySinhVienDbContext();
        return db.SinhViens.Include(sv => sv.Khoa).FirstOrDefault(sv => sv.Id == id);
    }

    public bool KiemTraTrungMa(string maSV)
    {
        using var db = new QuanLySinhVienDbContext();
        return db.SinhViens.Any(sv => sv.MaSV == maSV);
    }

    public void ThemMoi(SinhVien sv)
    {
        using var db = new QuanLySinhVienDbContext();
        db.SinhViens.Add(sv);
        db.SaveChanges();
    }

    public void CapNhat(SinhVien sv)
    {
        using var db = new QuanLySinhVienDbContext();
        var svTrongDb = db.SinhViens.FirstOrDefault(x => x.Id == sv.Id);
        if (svTrongDb == null) throw new Exception("Không tìm thấy sinh viên cần cập nhật.");
        svTrongDb.HoTen = sv.HoTen;
        svTrongDb.NgaySinh = sv.NgaySinh;
        svTrongDb.GioiTinh = sv.GioiTinh;
        svTrongDb.KhoaId = sv.KhoaId;
        svTrongDb.DiemTB = sv.DiemTB;
        db.SaveChanges();
    }

    public void Xoa(int id)
    {
        using var db = new QuanLySinhVienDbContext();
        var svTrongDb = db.SinhViens.FirstOrDefault(x => x.Id == id);
        if (svTrongDb == null) return;
        db.SinhViens.Remove(svTrongDb);
        db.SaveChanges();
    }

    public List<SinhVien> TimKiem(string? tuKhoaVanBan, int? khoaId, double diemTu, double diemDen, bool baoGomChuaCoDiem)
    {
        using var db = new QuanLySinhVienDbContext();
        var truyVan = db.SinhViens.Include(sv => sv.Khoa).AsQueryable();
        if (!string.IsNullOrWhiteSpace(tuKhoaVanBan))
        {
            string kw = tuKhoaVanBan.Trim();
            truyVan = truyVan.Where(sv => sv.MaSV.Contains(kw) || sv.HoTen.Contains(kw));
        }
        if (khoaId.HasValue && khoaId.Value > 0)
            truyVan = truyVan.Where(sv => sv.KhoaId == khoaId.Value);

        return truyVan.ToList().Where(sv =>
            !sv.DiemTB.HasValue ? baoGomChuaCoDiem : (sv.DiemTB.Value >= diemTu && sv.DiemTB.Value <= diemDen)
        ).ToList();
    }
}
