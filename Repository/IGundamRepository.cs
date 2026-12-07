namespace G26W14WPFDataManager;

// ViewModel은 구현체가 아니라 이 interface에만 의존함 (DIP)
public interface IGundamRepository {
    List<Gundam> GetAll();
    void Add(Gundam gundam);
    void Remove(int id);
}
