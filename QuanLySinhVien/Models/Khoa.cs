using System.ComponentModel;

namespace QuanLySinhVien.DAL.Models;

public class Khoa
{
    public int Id { get; set; }

    [DisplayName("Tên Khoa")]
    public string TenKhoa { get; set; } = "";

    [DisplayName("Năm thành lập")]
    public int? NamThanhLap { get; set; }

    [DisplayName("Tổng số Giảng viên")]
    public int? TongSoGiangVien { get; set; }

    public override string ToString() => TenKhoa;
}
