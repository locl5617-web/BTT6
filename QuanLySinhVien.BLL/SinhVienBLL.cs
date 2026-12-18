using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL;

public class SinhVienBLL
{
    private readonly SinhVienDAL sinhVienDAL = new SinhVienDAL();

    public List<SinhVien> LayDanhSach() => sinhVienDAL.LayDanhSach();

    public SinhVien? LayTheoId(int id) => sinhVienDAL.LayTheoId(id);

    private void ValidateDuLieu(string maSV, string hoTen, int khoaId, string? diemTBText, out double? diemTB)
    {
        if (string.IsNullOrWhiteSpace(maSV))
            throw new Exception("Mã sinh viên không được để trống.");

        if (string.IsNullOrWhiteSpace(hoTen))
            throw new Exception("Họ tên sinh viên không được để trống.");

        if (khoaId <= 0)
            throw new Exception("Vui lòng chọn Khoa hợp lệ.");

        diemTB = null;
        if (!string.IsNullOrWhiteSpace(diemTBText))
        {
            if (!double.TryParse(diemTBText.Trim(), out double diem))
                throw new Exception("Điểm trung bình phải là số hợp lệ.");

            if (diem < 0 || diem > 10)
                throw new Exception("Điểm trung bình phải nằm trong khoảng 0 đến 10.");

            diemTB = diem;
        }
    }

    public void ThemMoi(string maSV, string hoTen, DateTime ngaySinh, string gioiTinh, int khoaId, string? diemTBText)
    {
        ValidateDuLieu(maSV, hoTen, khoaId, diemTBText, out double? diemTB);

        string maChuan = maSV.Trim();
        if (sinhVienDAL.KiemTraTrungMa(maChuan))
            throw new Exception($"Mã sinh viên \"{maChuan}\" đã tồn tại.");

        sinhVienDAL.ThemMoi(new SinhVien
        {
            MaSV = maChuan,
            HoTen = hoTen.Trim(),
            NgaySinh = ngaySinh,
            GioiTinh = gioiTinh,
            KhoaId = khoaId,
            DiemTB = diemTB
        });
    }

    public void CapNhat(int id, string maSVHienTai, string hoTen, DateTime ngaySinh, string gioiTinh, int khoaId, string? diemTBText)
    {
        if (id <= 0)
            throw new Exception("Vui lòng chọn sinh viên cần cập nhật.");

        ValidateDuLieu(maSVHienTai, hoTen, khoaId, diemTBText, out double? diemTB);

        sinhVienDAL.CapNhat(new SinhVien
        {
            Id = id,
            MaSV = maSVHienTai.Trim(),
            HoTen = hoTen.Trim(),
            NgaySinh = ngaySinh,
            GioiTinh = gioiTinh,
            KhoaId = khoaId,
            DiemTB = diemTB
        });
    }

    public void Xoa(int id)
    {
        if (id <= 0)
            throw new Exception("Vui lòng chọn sinh viên cần xóa.");

        sinhVienDAL.Xoa(id);
    }

    public List<SinhVien> TimKiem(string? tuKhoaVanBan, int? khoaId, double diemTu, double diemDen, bool baoGomChuaCoDiem)
    {
        if (diemTu > diemDen)
            throw new Exception("Điểm bắt đầu không được lớn hơn điểm kết thúc.");

        return sinhVienDAL.TimKiem(tuKhoaVanBan, khoaId, diemTu, diemDen, baoGomChuaCoDiem);
    }
}
