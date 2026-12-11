namespace Haushaltsbuch.Core.Modelle;

public class Buchung
{
    /// <summary>Eindeutige Kennung, bleibt beim Ändern der Buchung gleich.</summary>
    public Guid Id { get; init; } = Guid.NewGuid();

   
    public Buchungsart Art { get; set; }

  
    public decimal Betrag { get; set; }

    /// <summary>Tag, zu dem die Buchung gehört.</summary>
    public DateOnly Datum { get; set; }

    /// <summary>Verweist auf die <see cref="Kategorie.Id"/> der Kategorie.</summary>
    public Guid KategorieId { get; set; }

    /// <summary>Optionaler Text, höchstens 100 Zeichen.</summary>
    public string Beschreibung { get; set; } = "";
}
