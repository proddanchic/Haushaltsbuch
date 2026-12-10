using Haushaltsbuch.Core.Logik;
using Haushaltsbuch.Core.Modelle;
using Haushaltsbuch.Tests.Hilfen;

namespace Haushaltsbuch.Tests.Unit;

public class BudgetServiceTests
{
    private readonly Testumgebung _test = new();

    [Fact(DisplayName = "TC-04.1 Festgelegtes Budget wird gespeichert")]
    [Trait("Anforderung", "REQ-04")]
    public void Festlegen_GueltigerBetrag_SpeichertBudget()
    {
        _test.Budgets.Festlegen(_test.Kategorie("Freizeit").Id, 200);

        Assert.Equal(200, _test.Kategorie("Freizeit").Monatsbudget);
    }

    [Fact(DisplayName = "TC-04.2 Entferntes Budget ist weg")]
    [Trait("Anforderung", "REQ-04")]
    public void Entfernen_VorhandenesBudget_LoeschtEs()
    {
        _test.Budgets.Festlegen(_test.Kategorie("Freizeit").Id, 200);

        _test.Budgets.Entfernen(_test.Kategorie("Freizeit").Id);

        Assert.Null(_test.Kategorie("Freizeit").Monatsbudget);
    }

    [Theory(DisplayName = "TC-04.3 Ungültiges Budget wird abgelehnt")]
    [InlineData(0)]
    [InlineData(-10)]
    [Trait("Anforderung", "REQ-04")]
    public void Festlegen_UngueltigerBetrag_SpeichertNichts(int betrag)
    {
        Assert.Throws<EingabeException>(
            () => _test.Budgets.Festlegen(_test.Kategorie("Freizeit").Id, betrag));

        Assert.Null(_test.Kategorie("Freizeit").Monatsbudget);
    }

    [Fact(DisplayName = "TC-05.1 Warnung, wenn das Budget überschritten ist")]
    [Trait("Anforderung", "REQ-05")]
    public void Pruefe_BudgetUeberschritten_LiefertWarnung()
    {
        _test.Budgets.Festlegen(_test.Kategorie("Freizeit").Id, 200);
        _test.Buchungen.Erfassen(_test.Ausgabe(150));
        Buchung letzte = _test.Buchungen.Erfassen(_test.Ausgabe(100));

        Budgetwarnung? warnung = _test.Budgets.Pruefe(letzte);

        Assert.NotNull(warnung);
        Assert.Equal("Freizeit", warnung.Kategorie);
        Assert.Equal(50, warnung.Ueberschreitung);
    }

    [Fact(DisplayName = "TC-05.2 Keine Warnung, wenn das Budget genau erreicht ist")]
    [Trait("Anforderung", "REQ-05")]
    public void Pruefe_BudgetGenauErreicht_LiefertKeineWarnung()
    {
        _test.Budgets.Festlegen(_test.Kategorie("Freizeit").Id, 200);
        Buchung buchung = _test.Buchungen.Erfassen(_test.Ausgabe(200));

        Assert.Null(_test.Budgets.Pruefe(buchung));
    }

    [Fact]
    [Trait("Anforderung", "REQ-05")]
    public void Pruefe_KeinBudget_LiefertKeineWarnung()
    {
        Buchung buchung = _test.Buchungen.Erfassen(_test.Ausgabe(5000));

        Assert.Null(_test.Budgets.Pruefe(buchung));
    }

    [Fact]
    [Trait("Anforderung", "REQ-05")]
    public void Pruefe_AusgabenInAnderemMonat_ZaehlenNichtMit()
    {
        _test.Budgets.Festlegen(_test.Kategorie("Freizeit").Id, 200);
        _test.Buchungen.Erfassen(_test.Ausgabe(150) with { Datum = new DateOnly(2026, 11, 30) });
        Buchung buchung = _test.Buchungen.Erfassen(_test.Ausgabe(150));

        Assert.Null(_test.Budgets.Pruefe(buchung));
    }

    [Fact]
    [Trait("Anforderung", "REQ-05")]
    public void Pruefe_Einnahme_LiefertKeineWarnung()
    {
        _test.Budgets.Festlegen(_test.Kategorie("Freizeit").Id, 200);
        Buchung einnahme = _test.Buchungen.Erfassen(_test.Einnahme(500, "Freizeit"));

        Assert.Null(_test.Budgets.Pruefe(einnahme));
    }
}
