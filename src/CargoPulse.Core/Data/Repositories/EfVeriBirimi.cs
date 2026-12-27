using CargoPulse.Core.Domain.Entities;
using CargoPulse.Core.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CargoPulse.Core.Data.Repositories;

public sealed class EfVeriBirimi(string veritabaniYolu) : IVeriBirimi
{
    private readonly CargoPulseDbContext _db = new(veritabaniYolu);

    public IRepository<KargoBase> Kargolar => new KargoRepository(_db);
    public IRepository<T> Repository<T>() where T : class => new EfRepository<T>(_db);

    public void Kaydet()
    {
        try
        {
            _db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            throw new KargoKuralException(
                "İşlem yapılamadı. Bu kayıt başka kayıtlarda kullanılıyor (ör. kargosu olan müşteri) veya aynı değer zaten var.", ex);
        }
    }

    public void Dispose() => _db.Dispose();
}
