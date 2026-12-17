using System.Diagnostics;
using Haushaltsbuch.Core.Modelle;
using Haushaltsbuch.Tests.Hilfen;

namespace Haushaltsbuch.Tests.Integration;

/// <summary>Systemtests: mehrere Services arbeiten in einem typischen Ablauf zusammen.</summary>
public class SystemTests
{
    private readonly Testumgebung _test = new();

    [Fact]
    [Trait("Anforderung", "REQ-05")]
    public void GanzerMonat_VonGehaltBisBudgetwarnung()
    {
        // Der Nutzer legt eine Kategorie mit Budget an und erfasst mehrere Buchungen.
        Kategorie haustier = _test.Kategorien.Anlegen("Haustier");
        _test.Budgets.Festlegen(haustier.Id, 50);
        _test.Buchungen.Erfassen(_test.Einnahme(900));
        Buchung futter = _test.Buchungen.Erfassen(_test.Ausgabe(40, "Haustier"));
        Assert.Null(_test.Budgets.Pruefe(futter));

        // Er hat sich vertippt und korrigiert den Betrag. Jetzt ist das Budget überschritten.
        _test.Buchungen.Aendern(futter.Id, _test.Ausgabe(65, "Haustier"));
        Assert.Equal(15, _test.Budgets.Pruefe(futter)!.Ueberschreitung);

        // Die Übersicht zeigt das richtige Ergebnis.
        Monatsuebersicht uebersicht = _test.Uebersicht.Erstelle(2026, 12);
        Assert.Equal(835, uebersicht.Saldo);
        Assert.True(uebersicht.Zeilen.Single(z => z.Kategorie == "Haustier").IstUeberschritten);

        // Nach dem Löschen der Buchung passt wieder alles.
        _test.Buchungen.Loeschen(futter.Id);
        Assert.Equal(900, _test.Uebersicht.Erstelle(2026, 12).Saldo);
    }

    [Fact(DisplayName = "TC-NFR-01 Übersicht mit 1.000 Buchungen in höchstens 1 Sekunde")]
    [Trait("Anforderung", "NFR-01")]
    public void Uebersicht_Mit1000Buchungen_IstSchnellGenug()
    {
        for (int i = 0; i < 1000; i++)
        {
            _test.Buchungen.Erfassen(_test.Ausgabe(10));
        }

        Stopwatch uhr = Stopwatch.StartNew();
        Monatsuebersicht uebersicht = _test.Uebersicht.Erstelle(2026, 12);
        uhr.Stop();

        Assert.Equal(10_000, uebersicht.Ausgaben);
        Assert.True(
            uhr.Elapsed < TimeSpan.FromSeconds(1),
            $"Die Berechnung dauerte {uhr.ElapsedMilliseconds} ms.");
    }
}
