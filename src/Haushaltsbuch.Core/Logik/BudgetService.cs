using Haushaltsbuch.Core.Modelle;

namespace Haushaltsbuch.Core.Logik;

/// <summary>Verwaltet Monatsbudgets und prüft, ob sie überschritten sind (REQ-04, REQ-05).</summary>
public class BudgetService
{
    private readonly Datenbestand _bestand;

    /// <summary>Erzeugt den Service für einen Datenbestand.</summary>
    public BudgetService(Datenbestand bestand)
    {
        _bestand = bestand;
    }

    /// <summary>Legt das Monatsbudget einer Kategorie fest oder ändert es.</summary>
    /// <exception cref="EingabeException">Der Betrag ist ungültig.</exception>
    public void Festlegen(Guid kategorieId, decimal betrag)
    {
        Eingabepruefung.PruefeBetrag(betrag);
        Hole(kategorieId).Monatsbudget = betrag;
        _bestand.Speichern();
    }

    /// <summary>Entfernt das Monatsbudget einer Kategorie.</summary>
    public void Entfernen(Guid kategorieId)
    {
        Hole(kategorieId).Monatsbudget = null;
        _bestand.Speichern();
    }

    /// <summary>
    /// Prüft nach dem Speichern einer Buchung, ob das Budget ihrer Kategorie im Monat der
    /// Buchung überschritten ist.
    /// </summary>
    /// <returns>Eine Warnung oder <c>null</c>, wenn alles in Ordnung ist.</returns>
    public Budgetwarnung? Pruefe(Buchung buchung)
    {
        if (buchung.Art == Buchungsart.Einnahme)
        {
            return null;
        }

        Kategorie kategorie = Hole(buchung.KategorieId);
        decimal ausgaben = _bestand.Daten.SummeAusgaben(
            kategorie.Id, buchung.Datum.Year, buchung.Datum.Month);

        // Ohne Budget (null) ist der Vergleich immer falsch, es gibt dann also keine Warnung.
        return ausgaben > kategorie.Monatsbudget
            ? new Budgetwarnung(kategorie.Name, kategorie.Monatsbudget.Value, ausgaben)
            : null;
    }

    private Kategorie Hole(Guid kategorieId)
    {
        return _bestand.Daten.Kategorien.Single(k => k.Id == kategorieId);
    }
}
