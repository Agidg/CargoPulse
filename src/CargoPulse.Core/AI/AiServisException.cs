namespace CargoPulse.Core.AI;

/// <summary>Yapay zeka servisine ulaşılamadığında veya yanıt kullanılamadığında fırlatılır.</summary>
public class AiServisException(string mesaj, Exception? icHata = null) : Exception(mesaj, icHata);
