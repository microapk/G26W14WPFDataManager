using Microsoft.Data.Sqlite;

namespace G26W14WPFDataManager;

// ADO.NET 방식: ORM 없이 SQL Query로 SQLite 접근
public sealed class SqlGundamRepository : IGundamRepository {
    private const string CreateTable = """
        CREATE TABLE IF NOT EXISTS Gundams (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            Model TEXT NOT NULL,
            Faction TEXT NOT NULL,
            ImageUrl TEXT
        );
        """;

    public SqlGundamRepository() {
        using SqliteConnection conn = Open();
        using SqliteCommand create = new(CreateTable, conn);
        create.ExecuteNonQuery();

        // 이미 데이터가 있으면 초기 데이터를 넣지 않음
        using SqliteCommand count = new("SELECT COUNT(*) FROM Gundams;", conn);
        if (Convert.ToInt64(count.ExecuteScalar()) > 0) return;

        foreach (Gundam sample in SampleGundams.All()) {
            Insert(conn, sample);
        }
    }

    private static SqliteConnection Open() {
        SqliteConnection conn = new("Data Source=gundams.db");
        conn.Open();
        return conn;
    }

    public List<Gundam> GetAll() {
        using SqliteConnection conn = Open();
        using SqliteCommand cmd = new(
            "SELECT Id, Name, Model, Faction, ImageUrl FROM Gundams ORDER BY Id;", conn);
        using SqliteDataReader reader = cmd.ExecuteReader();

        List<Gundam> result = [];
        while (reader.Read()) {
            result.Add(new Gundam(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4)));
        }
        return result;
    }

    public void Add(Gundam gundam) {
        using SqliteConnection conn = Open();
        Insert(conn, gundam);
    }

    // SQL Injection 방지
    // 값을 SQL 안에 직접 넣지 않고 이름 붙인 매개변수로 넘김
    private static void Insert(SqliteConnection conn, Gundam gundam) {
        using SqliteCommand cmd = new(
            "INSERT INTO Gundams (Name, Model, Faction, ImageUrl) VALUES (@name, @model, @faction, @imageUrl);",
            conn);
        cmd.Parameters.AddWithValue("@name", gundam.Name);
        cmd.Parameters.AddWithValue("@model", gundam.Model);
        cmd.Parameters.AddWithValue("@faction", gundam.Faction);
        cmd.Parameters.AddWithValue("@imageUrl", (object?)gundam.ImageUrl ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void Remove(int id) {
        using SqliteConnection conn = Open();
        using SqliteCommand cmd = new("DELETE FROM Gundams WHERE Id = @id;", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}
