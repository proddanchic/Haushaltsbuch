using Haushaltsbuch.Core.Modelle;
using Haushaltsbuch.Core.Speicherung;

namespace Haushaltsbuch.Core.Logik;

/// <summary>
/// Hält die geladenen Daten im Arbeitsspeicher. Alle Services arbeiten auf demselben Datenbestand.
/// </summary>
public class Datenbestand
{
    private readonly IDatenspeicher _speicher;

    /// <summary>Lädt die Daten aus dem angegebenen Speicher.</summary>
    public Datenbestand(IDatenspeicher speicher)
    {
        _speicher = speicher;

        Ladeergebnis ergebnis = speicher.Laden();
        Daten = ergebnis.Daten;
        Ladehinweis = ergebnis.Hinweis;
    }

    /// <summary>Die aktuellen Daten.</summary>
    public Haushaltsdaten Daten { get; }

    /// <summary>Hinweis für den Nutzer, falls es beim Laden ein Problem gab, sonst <c>null</c>.</summary>
    public string? Ladehinweis { get; }

    /// <summary>Speichert alle Daten. Wird nach jeder Änderung aufgerufen.</summary>
    public void Speichern()
    {
        _speicher.Speichern(Daten);
    }
}
