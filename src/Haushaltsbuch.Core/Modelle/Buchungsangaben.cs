namespace Haushaltsbuch.Core.Modelle;

/// <summary>
/// Die Angaben, die der Nutzer im Formular macht. Erst wenn sie geprüft sind, wird daraus
/// eine <see cref="Buchung"/>.
/// </summary>
/// <param name="Art">Einnahme oder Ausgabe.</param>
/// <param name="Betrag">Betrag in Euro.</param>
/// <param name="Datum">Tag der Buchung.</param>
/// <param name="KategorieId">Gewählte Kategorie oder <c>null</c>, wenn keine gewählt wurde.</param>
/// <param name="Beschreibung">Optionaler Text.</param>
public record Buchungsangaben(
    Buchungsart Art,
    decimal Betrag,
    DateOnly Datum,
    Guid? KategorieId,
    string Beschreibung);
