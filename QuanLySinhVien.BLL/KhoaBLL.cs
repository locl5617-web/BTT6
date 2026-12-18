using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL;

public class KhoaBLL
{
    private readonly KhoaDAL khoaDAL = new KhoaDAL();

    public List<Khoa> LayDanhSach() => khoaDAL.LayDanhSach();

    public Khoa? LayTheoId(int id) => khoaDAL.LayTheoId(id);

    private void ValidateDuLieu(string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
    {
        if (string.IsNullOrWhiteSpace(tenKhoa))
            throw new Exception("Tên Khoa không được để trống.");

        if (namThanhLap.HasValue && (namThanhLap.Value < 1900 || namThanhLap.Value > DateTime.Now.Year))
            throw new Exception($"Năm thành lập phải từ 1900 đến {DateTime.Now.Year}.");

        if (tongSoGiangVien.HasValue && tongSoGiangVien.Value < 0)
            throw new Exception("Tổng số giảng viên không được là số âm.");
    }

    public void ThemMoi(string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
    {
        ValidateDuLieu(tenKhoa, namThanhLap, tongSoGiangVien);

        string tenChuan = tenKhoa.Trim();
        if (khoaDAL.KiemTraTrungTen(tenChuan))
            throw new Exception($"Tên Khoa \"{tenChuan}\" đã tồn tại.");

        khoaDAL.ThemMoi(new Khoa
        {
            TenKhoa = tenChuan,
            NamThanhLap = namThanhLap,
            TongSoGiangVien = tongSoGiangVien
        });
    }

    public void CapNhat(int id, string tenKhoa, int? namThanhLap, int? tongSoGiangVien)
    {
        if (id <= 0)
            throw new Exception("Vui lòng chọn Khoa cần cập nhật.");

        ValidateDuLieu(tenKhoa, namThanhLap, tongSoGiangVien);

        string tenChuan = tenKhoa.Trim();
        if (khoaDAL.KiemTraTrungTen(tenChuan, id))
            throw new Exception($"Tên Khoa \"{tenChuan}\" đã tồn tại.");

        khoaDAL.CapNhat(new Khoa
        {
            Id = id,
            TenKhoa = tenChuan,
            NamThanhLap = namThanhLap,
            TongSoGiangVien = tongSoGiangVien
        });
    }

    public void Xoa(int id)
    {
        if (id <= 0)
            throw new Exception("Vui lòng chọn Khoa cần xóa.");

        int soSinhVien = khoaDAL.DemSoSinhVienThuocKhoa(id);
        if (soSinhVien > 0)
            throw new Exception($"Không thể xóa Khoa này vì hiện đang có {soSinhVien} sinh viên.");

        khoaDAL.Xoa(id);
    }
}
