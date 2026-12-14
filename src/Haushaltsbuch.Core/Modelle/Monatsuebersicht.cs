namespace Haushaltsbuch.Core.Modelle;

/// <summary>Auswertung eines Kalendermonats.</summary>
/// <param name="Einnahmen">Summe aller Einnahmen in Euro.</param>
/// <param name="Ausgaben">Summe aller Ausgaben in Euro.</param>
/// <param name="Zeilen">Eine Zeile pro Kategorie.</param>
public record Monatsuebersicht(
    decimal Einnahmen,
    decimal Ausgaben,
    IReadOnlyList<Kategoriezeile> Zeilen) // Liste kann man nur lesen
{
    /// <summary>Einnahmen minus Ausgaben.</summary>
    public decimal Saldo => Einnahmen - Ausgaben;
}
