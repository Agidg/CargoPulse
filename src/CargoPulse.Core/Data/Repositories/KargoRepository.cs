using CargoPulse.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoPulse.Core.Data.Repositories;

/// <summary>Kargoyu şube, müşteri, kurye, hareket ve analiz kayıtlarıyla birlikte getirir.</summary>
public class KargoRepository(CargoPulseDbContext db) : EfRepository<KargoBase>(db)
{
    public override List<KargoBase> Listele() =>
        Iliskilerle().AsNoTracking().OrderByDescending(k => k.OlusturmaTarihi).ToList();

    // İzlenen (tracked) nesne döner; üzerinde yapılan değişiklikler Kaydet() ile yazılır.
    public override KargoBase? Bul(int id) => Iliskilerle().FirstOrDefault(k => k.KargoId == id);

    private IQueryable<KargoBase> Iliskilerle() => Db.Kargolar
        .Include(k => k.Musteri)
        .Include(k => k.CikisSube)
        .Include(k => k.VarisSube)
        .Include(k => k.Kurye)
        .Include(k => k.Hareketler).ThenInclude(h => h.Sube)
        .Include(k => k.AiAnalizleri)
        .AsSplitQuery();
}
