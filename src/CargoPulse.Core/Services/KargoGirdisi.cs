using CargoPulse.Core.Domain.Enums;

namespace CargoPulse.Core.Services;

/// <summary>Kargo formundan servise giden veriler.</summary>
public record KargoGirdisi(
    KargoTuru Tur, decimal AgirlikKg, int MusteriId, int CikisSubeId, int VarisSubeId, int? KuryeId);
