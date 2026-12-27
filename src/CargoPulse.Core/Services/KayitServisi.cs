using CargoPulse.Core.Data.Repositories;
using CargoPulse.Core.Domain.Interfaces;

namespace CargoPulse.Core.Services;

/// <summary>Şube, kurye ve müşteri için tek generic CRUD servisi.</summary>
public class KayitServisi<T>(Func<IVeriBirimi> veriAc) where T : class, IVarlik
{
    public List<T> Listele()
    {
        using IVeriBirimi veri = veriAc();
        return veri.Repository<T>().Listele();
    }

    public void Kaydet(T varlik)
    {
        varlik.Dogrula();
        using IVeriBirimi veri = veriAc();
        if (varlik.Id == 0) veri.Repository<T>().Ekle(varlik);
        else veri.Repository<T>().Guncelle(varlik);
        veri.Kaydet();
    }

    public void Sil(int id)
    {
        using IVeriBirimi veri = veriAc();
        if (veri.Repository<T>().Bul(id) is not T varlik) return;
        veri.Repository<T>().Sil(varlik);
        veri.Kaydet();
    }
}
