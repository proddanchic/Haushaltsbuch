using Haushaltsbuch.Core.Modelle;

namespace Haushaltsbuch.Core.Logik;

/// <summary>Berechnet die Monatsübersicht (REQ-07).</summary>
public class UebersichtService
{
    private readonly Datenbestand _bestand;

    /// <summary>Erzeugt den Service für einen Datenbestand.</summary>
    public UebersichtService(Datenbestand bestand)
    {
        _bestand = bestand;
    }

    /// <summary>Berechnet Einnahmen, Ausgaben und eine Zeile pro Kategorie.</summary>
    /// <param name="jahr">Jahr, zum Beispiel 2026.</param>
    /// <param name="monat">Monat von 1 bis 12.</param>
    public Monatsuebersicht Erstelle(int jahr, int monat)
    {
        List<Buchung> buchungen = _bestand.Daten.BuchungenImMonat(jahr, monat).ToList();

        decimal einnahmen = buchungen.Where(b => b.Art == Buchungsart.Einnahme).Sum(b => b.Betrag);
        decimal ausgaben = buchungen.Where(b => b.Art == Buchungsart.Ausgabe).Sum(b => b.Betrag);

        List<Kategoriezeile> zeilen = _bestand.Daten.Kategorien
            .OrderBy(k => k.Name)
            .Select(k => new Kategoriezeile(
                k.Name,
                _bestand.Daten.SummeAusgaben(k.Id, jahr, monat),
                k.Monatsbudget))
            .ToList();

        return new Monatsuebersicht(einnahmen, ausgaben, zeilen);
    }
}
