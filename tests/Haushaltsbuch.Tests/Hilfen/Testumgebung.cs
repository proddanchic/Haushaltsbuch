using Haushaltsbuch.Core.Logik;
using Haushaltsbuch.Core.Modelle;

namespace Haushaltsbuch.Tests.Hilfen;

/// <summary>Baut alle Services mit einem <see cref="TestSpeicher"/> auf.</summary>
public class Testumgebung
{
    public Testumgebung()
    {
        Bestand = new Datenbestand(Speicher);
        Buchungen = new BuchungService(Bestand);
        Kategorien = new KategorieService(Bestand);
        Budgets = new BudgetService(Bestand);
        Uebersicht = new UebersichtService(Bestand);
    }

    public TestSpeicher Speicher { get; } = new();
    public Datenbestand Bestand { get; }
    public BuchungService Buchungen { get; }
    public KategorieService Kategorien { get; }
    public BudgetService Budgets { get; }
    public UebersichtService Uebersicht { get; }

    /// <summary>Sucht eine Kategorie anhand ihres Namens.</summary>
    public Kategorie Kategorie(string name) => Kategorien.Alle().Single(k => k.Name == name);

    /// <summary>Erzeugt gültige Angaben für eine Ausgabe am 10.12.2026.</summary>
    public Buchungsangaben Ausgabe(decimal betrag, string kategorie = "Freizeit") =>
        new(Buchungsart.Ausgabe, betrag, new DateOnly(2026, 12, 10), Kategorie(kategorie).Id, "");

    /// <summary>Erzeugt gültige Angaben für eine Einnahme am 10.12.2026.</summary>
    public Buchungsangaben Einnahme(decimal betrag, string kategorie = "Gehalt") =>
        new(Buchungsart.Einnahme, betrag, new DateOnly(2026, 12, 10), Kategorie(kategorie).Id, "");
}
