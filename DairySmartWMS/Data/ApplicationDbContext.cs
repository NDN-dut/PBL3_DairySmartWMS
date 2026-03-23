using DairySmartWMS.Models;
using Microsoft.EntityFrameworkCore;

namespace DairySmartWMS.Data
{
    // Kế thừa từ DbContext của Entity Framework
    public class ApplicationDbContext : DbContext
    {
        // Constructor nhận cấu hình (chuỗi kết nối) từ file Program.cs
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // ======================================================
        // PHẦN 1: KHAI BÁO CÁC BẢNG (DbSet)
        // ======================================================
        public DbSet<Partner> Partners { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<PoHeader> PoHeaders { get; set; }
        public DbSet<PoDetail> PoDetails { get; set; }
        public DbSet<Receipt> Receipts { get; set; }

        public DbSet<Batch> Batches { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<SysLog> SysLogs { get; set; }

        public DbSet<SoHeader> SoHeaders { get; set; }
        public DbSet<SoDetail> SoDetails { get; set; }
        public DbSet<WarehouseTask> WarehouseTasks { get; set; }
        public DbSet<Rma> Rmas { get; set; }

        // ======================================================
        // PHẦN 2: CẤU HÌNH FLUENT API & SEED DATA
        // ======================================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Cấu hình Khóa chính tổ hợp (Composite Keys)
            // Giúp EF Core hiểu rằng chi tiết đơn hàng cần 2 cột làm khóa chính
            modelBuilder.Entity<PoDetail>().HasKey(p => new { p.PO_ID, p.ProductID });
            modelBuilder.Entity<SoDetail>().HasKey(s => new { s.SO_ID, s.ProductID });

            // 2. Cấu hình Indexing (Điểm cộng cực lớn khi báo cáo)
            // Tìm kiếm sản phẩm hoặc quét mã vạch vị trí với độ phức tạp O(1)
            modelBuilder.Entity<Product>().HasIndex(p => p.SKU).IsUnique();
            modelBuilder.Entity<Location>().HasIndex(l => l.BinCode).IsUnique();

            // Index phục vụ trực tiếp cho thuật toán FEFO (Lấy hàng hết hạn trước)
            modelBuilder.Entity<Batch>().HasIndex(b => b.ExpDate);
            // Composite Index: Tìm lô hàng sắp hết hạn của MỘT sản phẩm cụ thể cực nhanh
            modelBuilder.Entity<Batch>().HasIndex(b => new { b.ProductID, b.ExpDate });

            // 3. Seed Data (Dữ liệu mẫu ban đầu)
            // Khi chạy lệnh tạo DB, 3 vị trí này sẽ tự động được chèn vào bảng MST_LOCATION
            modelBuilder.Entity<Location>().HasData(
                new Location { LocID = 1, BinCode = "A-01", ZoneType = "AMBIENT", CoordX = 0, CoordY = 0, IsOccupied = false },
                new Location { LocID = 2, BinCode = "B-01", ZoneType = "CHILLED", CoordX = 10, CoordY = 0, IsOccupied = false },
                new Location { LocID = 3, BinCode = "C-01", ZoneType = "FROZEN", CoordX = 20, CoordY = 0, IsOccupied = false }
            );
        }
    }
}
