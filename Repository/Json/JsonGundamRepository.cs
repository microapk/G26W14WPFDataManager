using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace G26W14WPFDataManager;

// 응용: DB 없이 JSON 파일(gundams.json)에 저장하는 세 번째 구현체
// IGundamRepository만 구현하면 되므로 ViewModel은 한 줄도 수정하지 않음 (OCP, DIP)
public sealed class JsonGundamRepository : IGundamRepository {
    private const string FileName = "gundams.json";

    // Encoder를 지정하지 않으면 한글이 건 같은 코드로 저장됨
    private static readonly JsonSerializerOptions Options = new() {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    private readonly List<Gundam> _items;

    public JsonGundamRepository() {
        if (File.Exists(FileName)) {
            _items = JsonSerializer.Deserialize<List<Gundam>>(File.ReadAllText(FileName)) ?? [];
            return;
        }

        // 파일이 없으면 초기 데이터로 새로 만듦
        _items = [];
        foreach (Gundam sample in SampleGundams.All()) {
            Add(sample);
        }
    }

    public List<Gundam> GetAll() => [.. _items.OrderBy(g => g.Id)];

    public void Add(Gundam gundam) {
        // DB의 AUTOINCREMENT가 해 주던 Id 부여를 직접 처리
        int nextId = _items.Count == 0 ? 1 : _items.Max(g => g.Id) + 1;

        // record는 불변이라서 with로 Id만 바꾼 복사본을 만듦
        _items.Add(gundam with { Id = nextId });
        Save();
    }

    public void Remove(int id) {
        _items.RemoveAll(g => g.Id == id);
        Save();
    }

    private void Save() =>
        File.WriteAllText(FileName, JsonSerializer.Serialize(_items, Options));
}
