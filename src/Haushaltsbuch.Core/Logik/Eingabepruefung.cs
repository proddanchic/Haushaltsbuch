using System.Globalization;

namespace Haushaltsbuch.Core.Logik;

/// <summary>Prüft Eingaben an einer zentralen Stelle, damit überall dieselben Regeln gelten.</summary>
public static class Eingabepruefung
{
    /// <summary>Größter erlaubter Betrag in Euro.</summary>
    public const decimal MaxBetrag = 1_000_000m;

    /// <summary>Höchstlänge einer Beschreibung.</summary>
    public const int MaxLaengeBeschreibung = 100;

    /// <summary>Höchstlänge eines Kategorienamens.</summary>
    public const int MaxLaengeKategorie = 30;

    private static readonly CultureInfo Deutsch = CultureInfo.GetCultureInfo("de-DE");

    // Tausenderpunkte sind absichtlich nicht erlaubt: Sonst würde „25.50“ als 2550 gelesen.
    private const NumberStyles Zahlenformat =
        NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign |
        NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;

    /// <summary>Wandelt einen eingegebenen Text in einen geprüften Betrag um.</summary>
    /// <exception cref="EingabeException">Der Text ist keine Zahl oder kein gültiger Betrag.</exception>
    public static decimal LeseBetrag(string? text)
    {
        if (!decimal.TryParse(text, Zahlenformat, Deutsch, out decimal betrag))
        {
            throw new EingabeException("Bitte gib den Betrag als Zahl ein, zum Beispiel 25,50.");
        }

        PruefeBetrag(betrag);
        return betrag;
    }

    /// <summary>Prüft, ob ein Betrag erlaubt ist.</summary>
    /// <exception cref="EingabeException">Der Betrag ist nicht erlaubt.</exception>
    public static void PruefeBetrag(decimal betrag)
    {
        if (betrag <= 0)
        {
            throw new EingabeException("Der Betrag muss größer als 0 sein.");
        }

        if (betrag > MaxBetrag)
        {
            throw new EingabeException("Der Betrag darf höchstens 1.000.000 € sein.");
        }

        if (betrag != Math.Round(betrag, 2))
        {
            throw new EingabeException("Der Betrag darf höchstens zwei Nachkommastellen haben.");
        }
    }

    /// <summary>Prüft die Länge einer Beschreibung.</summary>
    /// <exception cref="EingabeException">Die Beschreibung ist zu lang.</exception>
    public static void PruefeBeschreibung(string beschreibung)
    {
        if (beschreibung.Length > MaxLaengeBeschreibung)
        {
            throw new EingabeException(
                $"Die Beschreibung darf höchstens {MaxLaengeBeschreibung} Zeichen haben.");
        }
    }

    /// <summary>Entfernt Leerzeichen am Rand und prüft die Länge eines Kategorienamens.</summary>
    /// <returns>Der bereinigte Name.</returns>
    /// <exception cref="EingabeException">Der Name ist leer oder zu lang.</exception>
    public static string PruefeKategoriename(string? name)
    {
        string bereinigt = (name ?? "").Trim();

        if (bereinigt.Length == 0)
        {
            throw new EingabeException("Bitte gib einen Namen für die Kategorie ein.");
        }

        if (bereinigt.Length > MaxLaengeKategorie)
        {
            throw new EingabeException(
                $"Der Name darf höchstens {MaxLaengeKategorie} Zeichen haben.");
        }

        return bereinigt;
    }
}
