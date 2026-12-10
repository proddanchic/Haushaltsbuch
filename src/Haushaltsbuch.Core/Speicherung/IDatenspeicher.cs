using Haushaltsbuch.Core.Modelle;

namespace Haushaltsbuch.Core.Speicherung;

/// <summary>
/// Schnittstelle zum Speichern und Laden. Die Logik kennt nur diese Schnittstelle und weiß
/// nicht, dass die Daten in einer JSON-Datei liegen (siehe ADR-02).
/// </summary>
public interface IDatenspeicher
{
    /// <summary>Lädt alle Daten.</summary>
    Ladeergebnis Laden();

    /// <summary>Speichert alle Daten und ersetzt den bisherigen Stand.</summary>
    void Speichern(Haushaltsdaten daten);
}
