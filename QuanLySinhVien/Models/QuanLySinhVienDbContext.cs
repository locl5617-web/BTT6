using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL;

public class QuanLySinhVienDbContext : DbContext
{
    public DbSet<SinhVien> SinhViens { get; set; } = null!;
    public DbSet<Khoa> Khoas { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=.\SQLEXPRESS;Database=Lab05_QuanLySV;Trusted_Connection=True;TrustServerCertificate=True;",
            sql => sql.EnableRetryOnFailure());
    }
}
