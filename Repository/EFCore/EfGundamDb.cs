using Microsoft.EntityFrameworkCore;

namespace G26W14WPFDataManager;

public class GundamDb : DbContext {
    public DbSet<Gundam> Gundams => Set<Gundam>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        // gundams.db 파일로 저장
        optionsBuilder.UseSqlite("Data Source=gundams.db");
    }
}
