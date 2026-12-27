using CargoPulse.Core.Domain.Entities;

namespace CargoPulse.Core.Data.Repositories;

/// <summary>
/// Unit of Work: bir işlemde kullanılan repository'leri toplar, tek Kaydet() ile hepsini birden yazar.
/// Servisler EF Core'u değil bu arayüzü tanır.
/// </summary>
public interface IVeriBirimi : IDisposable
{
    IRepository<KargoBase> Kargolar { get; }
    IRepository<T> Repository<T>() where T : class;
    void Kaydet();
}
