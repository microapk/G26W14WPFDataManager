namespace G26W14WPFDataManager;

// EF Core(ORM) 방식: SQL 없이 LINQ와 객체로 SQLite 접근
public class EfGundamRepository : IGundamRepository {
    public EfGundamRepository() {
        using GundamDb db = new();
        // gundams.db가 없을 때만 Table을 만들고 true 반환
        if (db.Database.EnsureCreated()) {
            db.Gundams.AddRange(SampleGundams.All());
            db.SaveChanges();
        }
    }

    public List<Gundam> GetAll() {
        using GundamDb db = new();
        return db.Gundams.OrderBy(g => g.Id).ToList();
    }

    public void Add(Gundam gundam) {
        using GundamDb db = new();
        db.Gundams.Add(gundam);
        db.SaveChanges();
    }

    public void Remove(int id) {
        using GundamDb db = new();
        Gundam? found = db.Gundams.Find(id);
        if (found is null) return;
        db.Gundams.Remove(found);
        db.SaveChanges();
    }
}
