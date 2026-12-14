using Haushaltsbuch.Core.Logik;
using Haushaltsbuch.Core.Modelle;
using Haushaltsbuch.Tests.Hilfen;

namespace Haushaltsbuch.Tests.Unit;

public class BuchungServiceTests
{
    private readonly Testumgebung _test = new();

    [Fact(DisplayName = "TC-01.1 Gültige Ausgabe steht in der Buchungsliste")]
    [Trait("Anforderung", "REQ-01")]
    public void Erfassen_GueltigeAngaben_SpeichertBuchung()
    {
        _test.Buchungen.Erfassen(_test.Ausgabe(25.50m, "Lebensmittel"));

        Buchung buchung = Assert.Single(_test.Buchungen.Alle());
        Assert.Equal(25.50m, buchung.Betrag);
        Assert.Equal(Buchungsart.Ausgabe, buchung.Art);
        Assert.Equal(_test.Kategorie("Lebensmittel").Id, buchung.KategorieId);
    }

    [Fact]
    [Trait("Anforderung", "REQ-01")]
    public void Erfassen_UngueltigerBetrag_SpeichertNichts()
    {
        Assert.Throws<EingabeException>(() => _test.Buchungen.Erfassen(_test.Ausgabe(0)));

        Assert.Empty(_test.Buchungen.Alle());
        Assert.Equal(0, _test.Speicher.AnzahlGespeichert);
    }

    [Fact(DisplayName = "TC-01.3 Buchung ohne Kategorie wird abgelehnt")]
    [Trait("Anforderung", "REQ-01")]
    public void Erfassen_OhneKategorie_SpeichertNichts()
    {
        Buchungsangaben angaben = _test.Ausgabe(10) with { KategorieId = null };

        Assert.Throws<EingabeException>(() => _test.Buchungen.Erfassen(angaben));
        Assert.Empty(_test.Buchungen.Alle());
    }

    [Fact]
    [Trait("Anforderung", "REQ-01")]
    public void Alle_MehrereBuchungen_NeuesteZuerst()
    {
        _test.Buchungen.Erfassen(_test.Ausgabe(1) with { Datum = new DateOnly(2026, 12, 1) });
        _test.Buchungen.Erfassen(_test.Ausgabe(2) with { Datum = new DateOnly(2026, 12, 5) });

        Assert.Equal(new DateOnly(2026, 12, 5), _test.Buchungen.Alle()[0].Datum);
    }

    [Fact(DisplayName = "TC-02.1 Geänderter Betrag wird übernommen")]
    [Trait("Anforderung", "REQ-02")]
    public void Aendern_GueltigeAngaben_UebernimmtWerte()
    {
        Buchung buchung = _test.Buchungen.Erfassen(_test.Ausgabe(25.50m));

        _test.Buchungen.Aendern(buchung.Id, _test.Ausgabe(22.50m));

        Assert.Equal(22.50m, Assert.Single(_test.Buchungen.Alle()).Betrag);
    }

    [Fact(DisplayName = "TC-02.2 Ungültige Änderung lässt den alten Wert stehen")]
    [Trait("Anforderung", "REQ-02")]
    public void Aendern_UngueltigerBetrag_BehaeltAltenWert()
    {
        Buchung buchung = _test.Buchungen.Erfassen(_test.Ausgabe(25.50m));

        Assert.Throws<EingabeException>(
            () => _test.Buchungen.Aendern(buchung.Id, _test.Ausgabe(-1)));

        Assert.Equal(25.50m, Assert.Single(_test.Buchungen.Alle()).Betrag);
    }

    [Fact(DisplayName = "TC-03.1 Gelöschte Buchung ist nicht mehr in der Liste")]
    [Trait("Anforderung", "REQ-03")]
    public void Loeschen_VorhandeneBuchung_EntferntNurDiese()
    {
        Buchung falsch = _test.Buchungen.Erfassen(_test.Ausgabe(10));
        Buchung richtig = _test.Buchungen.Erfassen(_test.Ausgabe(20));

        _test.Buchungen.Loeschen(falsch.Id);

        Assert.Equal(richtig.Id, Assert.Single(_test.Buchungen.Alle()).Id);
    }

    [Fact]
    [Trait("Anforderung", "REQ-08")]
    public void JedeAenderung_WirdSofortGespeichert()
    {
        Buchung buchung = _test.Buchungen.Erfassen(_test.Ausgabe(10));
        _test.Buchungen.Aendern(buchung.Id, _test.Ausgabe(20));
        _test.Buchungen.Loeschen(buchung.Id);

        Assert.Equal(3, _test.Speicher.AnzahlGespeichert);
    }
}
