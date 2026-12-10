using Haushaltsbuch.Core.Logik;
using Haushaltsbuch.Core.Modelle;
using Haushaltsbuch.Core.Speicherung;

namespace Haushaltsbuch.Tests.Integration;

/// <summary>
/// Integrationstests: Logik und Speicherung laufen zusammen mit einer echten Datei in einem
/// temporären Ordner. Ein neuer <see cref="Datenbestand"/> entspricht einem Neustart.
/// </summary>
public sealed class JsonDatenspeicherTests : IDisposable
{
    private readonly string _ordner =
        Path.Combine(Path.GetTempPath(), "HaushaltsbuchTests", Guid.NewGuid().ToString());

    private string Datei => Path.Combine(_ordner, "haushaltsbuch.json");

    /// <summary>Räumt nach jedem Test auf.</summary>
    public void Dispose()
    {
        if (Directory.Exists(_ordner))
        {
            Directory.Delete(_ordner, recursive: true);
        }
    }

    [Fact]
    [Trait("Anforderung", "REQ-08")]
    public void ErsterStart_OhneDatei_LaedtStartkategorien()
    {
        Datenbestand bestand = Starte();

        Assert.Equal(6, bestand.Daten.Kategorien.Count);
        Assert.Null(bestand.Ladehinweis);
    }

    [Fact(DisplayName = "TC-08.1 Buchung ist nach dem Neustart noch da")]
    [Trait("Anforderung", "REQ-08")]
    public void Neustart_NachErfassen_LaedtBuchung()
    {
        Datenbestand vorher = Starte();
        Kategorie kategorie = vorher.Daten.Kategorien[0];
        Buchung buchung = new BuchungService(vorher).Erfassen(new Buchungsangaben(
            Buchungsart.Ausgabe, 25.50m, new DateOnly(2026, 12, 10), kategorie.Id, "Müsli & Öl"));

        Buchung geladen = Assert.Single(Starte().Daten.Buchungen);

        Assert.Equal(buchung.Id, geladen.Id);
        Assert.Equal(Buchungsart.Ausgabe, geladen.Art);
        Assert.Equal(25.50m, geladen.Betrag);
        Assert.Equal(new DateOnly(2026, 12, 10), geladen.Datum);
        Assert.Equal(kategorie.Id, geladen.KategorieId);
        Assert.Equal("Müsli & Öl", geladen.Beschreibung);
    }

    [Fact(DisplayName = "TC-08.2 Kategorie und Budget sind nach dem Neustart noch da")]
    [Trait("Anforderung", "REQ-08")]
    public void Neustart_NachAnlegen_LaedtKategorieUndBudget()
    {
        Datenbestand vorher = Starte();
        Kategorie kategorie = new KategorieService(vorher).Anlegen("Haustier");
        new BudgetService(vorher).Festlegen(kategorie.Id, 60);

        Kategorie geladen = Starte().Daten.Kategorien.Single(k => k.Name == "Haustier");

        Assert.Equal(60, geladen.Monatsbudget);
    }

    [Theory(DisplayName = "TC-NFR-04 Beschädigte Datei führt nicht zum Absturz")]
    [InlineData("das ist kein json")]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("{ \"Kategorien\": null }")]
    [Trait("Anforderung", "NFR-04")]
    public void BeschaedigteDatei_StartetLeerUndBehaeltKopie(string inhalt)
    {
        Directory.CreateDirectory(_ordner);
        File.WriteAllText(Datei, inhalt);

        Datenbestand bestand = Starte();

        Assert.NotNull(bestand.Ladehinweis);
        Assert.Equal(6, bestand.Daten.Kategorien.Count);
        string kopie = Assert.Single(Directory.GetFiles(_ordner, "*.defekt-*"));
        Assert.Equal(inhalt, File.ReadAllText(kopie));
    }

    private Datenbestand Starte() => new(new JsonDatenspeicher(Datei));
}
