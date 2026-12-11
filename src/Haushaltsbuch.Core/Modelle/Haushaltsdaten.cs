namespace Haushaltsbuch.Core.Modelle;

/// <summary>Alle Daten des Haushaltsbuchs. Dieses Objekt wird als Ganzes gespeichert.</summary>
public class Haushaltsdaten
{
    private static readonly string[] Startkategorien =
        ["Miete", "Lebensmittel", "Freizeit", "Transport", "Gehalt", "Sonstiges"];

    /// <summary>Alle Kategorien.</summary>
    public List<Kategorie> Kategorien { get; init; } = [];

    /// <summary>Alle Buchungen.</summary>
    public List<Buchung> Buchungen { get; init; } = [];

    /// <summary>Erzeugt die Daten für den allerersten Start.</summary>
    public static Haushaltsdaten MitStartkategorien()
    {
        return new Haushaltsdaten
        {
            Kategorien = Startkategorien.Select(name => new Kategorie { Name = name }).ToList()
        };
    }

    /// <summary>Alle Buchungen eines Kalendermonats.</summary>
    public IEnumerable<Buchung> BuchungenImMonat(int jahr, int monat)
    {
        return Buchungen.Where(b => b.Datum.Year == jahr && b.Datum.Month == monat);
    }

    /// <summary>Summe der Ausgaben einer Kategorie in einem Kalendermonat.</summary>
    public decimal SummeAusgaben(Guid kategorieId, int jahr, int monat)
    {
        return BuchungenImMonat(jahr, monat)
            .Where(b => b.KategorieId == kategorieId && b.Art == Buchungsart.Ausgabe)
            .Sum(b => b.Betrag);
    }
}
