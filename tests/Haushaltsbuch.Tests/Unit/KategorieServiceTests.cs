using Haushaltsbuch.Core.Logik;
using Haushaltsbuch.Core.Modelle;
using Haushaltsbuch.Tests.Hilfen;

namespace Haushaltsbuch.Tests.Unit;

[Trait("Anforderung", "REQ-06")]
public class KategorieServiceTests
{
    private readonly Testumgebung _test = new();

    [Fact]
    public void Alle_ErsterStart_LiefertSechsStartkategorien()
    {
        string[] erwartet =
            ["Freizeit", "Gehalt", "Lebensmittel", "Miete", "Sonstiges", "Transport"];

        Assert.Equal(erwartet, _test.Kategorien.Alle().Select(k => k.Name));
    }

    [Fact(DisplayName = "TC-06.1 Neue Kategorie ist auswählbar")]
    public void Anlegen_NeuerName_SpeichertKategorie()
    {
        _test.Kategorien.Anlegen("  Haustier ");

        Assert.Contains(_test.Kategorien.Alle(), k => k.Name == "Haustier");
    }

    [Fact(DisplayName = "TC-06.2 Doppelter Name wird abgelehnt")]
    public void Anlegen_DoppelterName_LoestFehlerAus()
    {
        Assert.Throws<EingabeException>(() => _test.Kategorien.Anlegen("freizeit"));
        Assert.Equal(6, _test.Kategorien.Alle().Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Dieser Name ist mehr als dreißig Zeichen lang")]
    public void Anlegen_UngueltigerName_LoestFehlerAus(string name)
    {
        Assert.Throws<EingabeException>(() => _test.Kategorien.Anlegen(name));
    }

    [Fact]
    public void Loeschen_OhneBuchungen_EntferntKategorie()
    {
        _test.Kategorien.Loeschen(_test.Kategorie("Transport").Id);

        Assert.DoesNotContain(_test.Kategorien.Alle(), k => k.Name == "Transport");
    }

    [Fact(DisplayName = "TC-06.3 Kategorie mit Buchungen bleibt erhalten")]
    public void Loeschen_MitBuchungen_LoestFehlerAus()
    {
        _test.Buchungen.Erfassen(_test.Ausgabe(10, "Freizeit"));

        Assert.Throws<EingabeException>(
            () => _test.Kategorien.Loeschen(_test.Kategorie("Freizeit").Id));
        Assert.Contains(_test.Kategorien.Alle(), k => k.Name == "Freizeit");
    }

    [Fact(DisplayName = "TC-06.4 Umbenannte Kategorie behält ihre Buchungen")]
    public void Umbenennen_MitBuchungen_BehaeltZuordnung()
    {
        Buchung buchung = _test.Buchungen.Erfassen(_test.Ausgabe(10, "Freizeit"));

        _test.Kategorien.Umbenennen(_test.Kategorie("Freizeit").Id, "Hobby");

        Assert.Equal(_test.Kategorie("Hobby").Id, buchung.KategorieId);
    }

    [Fact]
    public void Umbenennen_NurAndereSchreibweise_IstErlaubt()
    {
        _test.Kategorien.Umbenennen(_test.Kategorie("Freizeit").Id, "FREIZEIT");

        Assert.Contains(_test.Kategorien.Alle(), k => k.Name == "FREIZEIT");
    }

    [Fact]
    public void Umbenennen_VergebenerName_LoestFehlerAus()
    {
        Assert.Throws<EingabeException>(
            () => _test.Kategorien.Umbenennen(_test.Kategorie("Freizeit").Id, "Miete"));
    }
}
