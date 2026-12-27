using Microsoft.EntityFrameworkCore;

namespace CargoPulse.Core.Data.Repositories;

public class EfRepository<T>(CargoPulseDbContext db) : IRepository<T> where T : class
{
    protected CargoPulseDbContext Db { get; } = db;

    public virtual List<T> Listele() => Db.Set<T>().AsNoTracking().ToList();
    public virtual T? Bul(int id) => Db.Set<T>().Find(id);
    public void Ekle(T varlik) => Db.Set<T>().Add(varlik);
    public void Guncelle(T varlik) => Db.Set<T>().Update(varlik);
    public void Sil(T varlik) => Db.Set<T>().Remove(varlik);
}
