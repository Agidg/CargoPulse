using CargoPulse.Core.AI;
using CargoPulse.Core.Domain.Exceptions;
using DevExpress.XtraEditors;

namespace CargoPulse.App.Forms;

/// <summary>Hata yönetimi tek yerde: beklenen hatalar uyarı, beklenmeyenler hata olarak gösterilir.</summary>
internal static class Hata
{
    /// <summary>İşlemi çalıştırır; hata olursa gösterir. Başarılıysa true döner.</summary>
    public static bool Yakala(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception ex)
        {
            Goster(ex);
            return false;
        }
    }

    public static void Goster(Exception ex)
    {
        switch (ex)
        {
            case KargoKuralException:
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                break;
            case AiServisException:
                XtraMessageBox.Show(ex.Message, "Yapay zeka", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                break;
            default:
                XtraMessageBox.Show($"Beklenmeyen bir hata oluştu:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
        }
    }
}
