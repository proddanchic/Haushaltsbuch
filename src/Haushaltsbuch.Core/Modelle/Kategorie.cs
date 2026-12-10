namespace Haushaltsbuch.Core.Modelle;

/// <summary>Ordnet Buchungen einem Bereich zu, zum Beispiel „Lebensmittel“.</summary>
public class Kategorie
{
    /// <summary>Eindeutige Kennung, bleibt beim Umbenennen gleich.</summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>Angezeigter Name, 1 bis 30 Zeichen.</summary>
    public string Name { get; set; } = "";

    /// <summary>Budget pro Kalendermonat in Euro oder <c>null</c>, wenn es keins gibt.</summary>
    public decimal? Monatsbudget { get; set; }
}
