using System.Text.Json;
using System.Text.Json.Serialization;
using Haushaltsbuch.Core.Modelle;

namespace Haushaltsbuch.Core.Speicherung;

/// <summary>Speichert die Daten in einer JSON-Datei auf dem eigenen Rechner (REQ-08).</summary>
public class JsonDatenspeicher : IDatenspeicher
{
    private static readonly JsonSerializerOptions Optionen = new()
    {
        WriteIndented = true,
        RespectNullableAnnotations = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _pfad;

    /// <summary>Erzeugt den Speicher für die angegebene Datei.</summary>
    public JsonDatenspeicher(string pfad)
    {
        _pfad = pfad;
    }

    /// <summary>
    /// Lädt die Datei. Gibt es sie noch nicht, entstehen die Startkategorien. Ist sie
    /// beschädigt, wird sie als Sicherungskopie behalten (NFR-04).
    /// </summary>
    public Ladeergebnis Laden()
    {
        if (!File.Exists(_pfad))
        {
            return new Ladeergebnis(Haushaltsdaten.MitStartkategorien(), null);
        }

        try
        {
            Haushaltsdaten daten =
                JsonSerializer.Deserialize<Haushaltsdaten>(File.ReadAllText(_pfad), Optionen)
                ?? throw new JsonException("Die Datei enthält keine Daten.");
            return new Ladeergebnis(daten, null);
        }
        catch (JsonException)
        {
            string sicherung = SichereBeschaedigteDatei();
            return new Ladeergebnis(
                Haushaltsdaten.MitStartkategorien(),
                "Die Datendatei war beschädigt. Das Haushaltsbuch startet deshalb leer. " +
                $"Die alte Datei findest du hier: {sicherung}");
        }
    }

    /// <summary>
    /// Schreibt erst in eine temporäre Datei und ersetzt dann die alte. Stürzt der Rechner
    /// währenddessen ab, bleibt der alte Stand erhalten (NFR-04).
    /// </summary>
    public void Speichern(Haushaltsdaten daten)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_pfad))!);

        string temporaer = _pfad + ".tmp";
        File.WriteAllText(temporaer, JsonSerializer.Serialize(daten, Optionen));
        File.Move(temporaer, _pfad, overwrite: true);
    }

    private string SichereBeschaedigteDatei()
    {
        string sicherung = $"{_pfad}.defekt-{DateTime.Now:yyyyMMdd-HHmmss}";
        File.Move(_pfad, sicherung, overwrite: true);
        return sicherung;
    }
}
