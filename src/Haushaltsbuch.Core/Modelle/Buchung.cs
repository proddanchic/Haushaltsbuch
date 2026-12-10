namespace Haushaltsbuch.Core.Modelle;

/// <summary>Eine einzelne gespeicherte Einnahme oder Ausgabe.</summary>
public class Buchung
{
    /// <summary>Eindeutige Kennung, bleibt beim Ändern der Buchung gleich.</summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>Einnahme oder Ausgabe.</summary>
    public Buchungsart Art { get; set; }

    /// <summary>Betrag in Euro, immer größer als 0.</summary>
    public decimal Betrag { get; set; }

    /// <summary>Tag, zu dem die Buchung gehört.</summary>
    public DateOnly Datum { get; set; }

    /// <summary>Verweist auf die <see cref="Kategorie.Id"/> der Kategorie.</summary>
    public Guid KategorieId { get; set; }

    /// <summary>Optionaler Text, höchstens 100 Zeichen.</summary>
    public string Beschreibung { get; set; } = "";
}
