using Haushaltsbuch.Core.Modelle;
using Haushaltsbuch.Tests.Hilfen;

namespace Haushaltsbuch.Tests.Unit;

[Trait("Anforderung", "REQ-07")]
public class UebersichtServiceTests
{
    private readonly Testumgebung _test = new();

    [Fact(DisplayName = "TC-07.1 Saldo ist Einnahmen minus Ausgaben")]
    public void Erstelle_MitBuchungen_BerechnetSaldo()
    {
        _test.Buchungen.Erfassen(_test.Einnahme(1200));
        _test.Buchungen.Erfassen(_test.Ausgabe(600, "Miete"));
        _test.Buchungen.Erfassen(_test.Ausgabe(250, "Lebensmittel"));

        Monatsuebersicht uebersicht = _test.Uebersicht.Erstelle(2026, 12);

        Assert.Equal(1200, uebersicht.Einnahmen);
        Assert.Equal(850, uebersicht.Ausgaben);
        Assert.Equal(350, uebersicht.Saldo);
    }

    [Fact(DisplayName = "TC-07.2 Rest ist Budget minus Ausgaben")]
    public void Erstelle_MitBudget_BerechnetRest()
    {
        _test.Budgets.Festlegen(_test.Kategorie("Freizeit").Id, 200);
        _test.Buchungen.Erfassen(_test.Ausgabe(80));

        Kategoriezeile zeile = Zeile("Freizeit");

        Assert.Equal(120, zeile.Rest);
        Assert.False(zeile.IstUeberschritten);
    }

    [Fact(DisplayName = "TC-07.3 Monat ohne Buchungen zeigt überall 0")]
    public void Erstelle_OhneBuchungen_LiefertNull()
    {
        Monatsuebersicht uebersicht = _test.Uebersicht.Erstelle(2026, 1);

        Assert.Equal(0, uebersicht.Saldo);
        Assert.All(uebersicht.Zeilen, z => Assert.Equal(0, z.Ausgaben));
    }

    [Fact(DisplayName = "TC-05.3 Überschrittenes Budget ist markiert")]
    public void Erstelle_BudgetUeberschritten_MarkiertZeile()
    {
        _test.Budgets.Festlegen(_test.Kategorie("Freizeit").Id, 200);
        _test.Buchungen.Erfassen(_test.Ausgabe(250));

        Kategoriezeile zeile = Zeile("Freizeit");

        Assert.True(zeile.IstUeberschritten);
        Assert.Equal(-50, zeile.Rest);
    }

    [Fact]
    public void Erstelle_OhneBudget_HatKeinenRest()
    {
        _test.Buchungen.Erfassen(_test.Ausgabe(80));

        Kategoriezeile zeile = Zeile("Freizeit");

        Assert.Null(zeile.Rest);
        Assert.False(zeile.IstUeberschritten);
    }

    [Fact]
    public void Erstelle_GleicherMonatAnderesJahr_ZaehltNichtMit()
    {
        _test.Buchungen.Erfassen(_test.Ausgabe(80) with { Datum = new DateOnly(2025, 12, 10) });

        Assert.Equal(0, _test.Uebersicht.Erstelle(2026, 12).Ausgaben);
    }

    private Kategoriezeile Zeile(string kategorie) =>
        _test.Uebersicht.Erstelle(2026, 12).Zeilen.Single(z => z.Kategorie == kategorie);
}
