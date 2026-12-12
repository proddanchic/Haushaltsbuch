using Haushaltsbuch.Core.Modelle;
using Haushaltsbuch.Core.Speicherung;

namespace Haushaltsbuch.Tests.Hilfen;

/// <summary>
/// Ersetzt in Unit-Tests die echte JSON-Datei. Die Tests sind dadurch schnell und
/// voneinander unabhängig.
/// </summary>
public class TestSpeicher : IDatenspeicher
{
    /// <summary>Zählt, wie oft gespeichert wurde.</summary>
    public int AnzahlGespeichert { get; private set; }

    public Ladeergebnis Laden() => new(Haushaltsdaten.MitStartkategorien(), null);

    public void Speichern(Haushaltsdaten daten) => AnzahlGespeichert++;
}
