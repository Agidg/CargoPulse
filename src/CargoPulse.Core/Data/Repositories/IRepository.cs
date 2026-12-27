namespace CargoPulse.Core.Data.Repositories;

/// <summary>Her varlık türü için aynı CRUD sözleşmesi (generic).</summary>
public interface IRepository<T> where T : class
{
    List<T> Listele();
    T? Bul(int id);
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(T varlik);
}
