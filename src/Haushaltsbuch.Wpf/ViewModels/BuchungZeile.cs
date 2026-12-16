using Haushaltsbuch.Core.Modelle;

namespace Haushaltsbuch.Wpf.ViewModels;

/// <summary>Eine Zeile der Buchungsliste. Enthält den Kategorienamen statt der Id.</summary>
/// <param name="Buchung">Die angezeigte Buchung.</param>
/// <param name="Kategorie">Name der Kategorie.</param>
public record BuchungZeile(Buchung Buchung, string Kategorie)
{
    /// <summary>Tag der Buchung.</summary>
    public DateOnly Datum => Buchung.Datum;

    /// <summary>„Einnahme“ oder „Ausgabe“.</summary>
    public string Art => Buchung.Art.ToString();

    /// <summary>Optionaler Text.</summary>
    public string Beschreibung => Buchung.Beschreibung;

    /// <summary>Betrag mit Vorzeichen: Ausgaben sind negativ.</summary>
    public decimal Betrag => IstEinnahme ? Buchung.Betrag : -Buchung.Betrag;

    /// <summary>Gibt an, ob die Zeile grün dargestellt wird.</summary>
    public bool IstEinnahme => Buchung.Art == Buchungsart.Einnahme;
}
