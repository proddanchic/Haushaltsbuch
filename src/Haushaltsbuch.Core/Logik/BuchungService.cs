using Haushaltsbuch.Core.Modelle;

namespace Haushaltsbuch.Core.Logik;

/// <summary>Erfasst, ändert und löscht Buchungen (REQ-01, REQ-02, REQ-03).</summary>
public class BuchungService
{
    private readonly Datenbestand _bestand;

    /// <summary>Erzeugt den Service für einen Datenbestand.</summary>
    public BuchungService(Datenbestand bestand)
    {
        _bestand = bestand;
    }

    /// <summary>Liefert alle Buchungen, die neueste zuerst.</summary>
    public IReadOnlyList<Buchung> Alle()
    {
        return _bestand.Daten.Buchungen.OrderByDescending(b => b.Datum).ToList();
    }

    /// <summary>Prüft die Angaben und speichert sie als neue Buchung.</summary>
    /// <exception cref="EingabeException">Eine Angabe ist ungültig.</exception>
    public Buchung Erfassen(Buchungsangaben angaben)
    {
        Pruefe(angaben);

        var buchung = new Buchung();
        Uebernimm(angaben, buchung);
        _bestand.Daten.Buchungen.Add(buchung);
        _bestand.Speichern();
        return buchung;
    }

    /// <summary>Prüft die Angaben und ändert eine vorhandene Buchung.</summary>
    /// <exception cref="EingabeException">Eine Angabe ist ungültig, die Buchung bleibt unverändert.</exception>
    public Buchung Aendern(Guid id, Buchungsangaben angaben)
    {
        Pruefe(angaben);

        Buchung buchung = _bestand.Daten.Buchungen.Single(b => b.Id == id);
        Uebernimm(angaben, buchung);
        _bestand.Speichern();
        return buchung;
    }

    /// <summary>Löscht eine Buchung.</summary>
    public void Loeschen(Guid id)
    {
        _bestand.Daten.Buchungen.RemoveAll(b => b.Id == id);
        _bestand.Speichern();
    }

    private void Pruefe(Buchungsangaben angaben)
    {
        Eingabepruefung.PruefeBetrag(angaben.Betrag);
        Eingabepruefung.PruefeBeschreibung(angaben.Beschreibung);

        if (!_bestand.Daten.Kategorien.Any(k => k.Id == angaben.KategorieId))
        {
            throw new EingabeException("Bitte wähle eine Kategorie aus.");
        }
    }

    private static void Uebernimm(Buchungsangaben angaben, Buchung buchung)
    {
        buchung.Art = angaben.Art;
        buchung.Betrag = angaben.Betrag;
        buchung.Datum = angaben.Datum;
        buchung.KategorieId = angaben.KategorieId!.Value;
        buchung.Beschreibung = angaben.Beschreibung;
    }
}
