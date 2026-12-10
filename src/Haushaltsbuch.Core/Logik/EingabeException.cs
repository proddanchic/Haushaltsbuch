namespace Haushaltsbuch.Core.Logik;

/// <summary>
/// Wird ausgelöst, wenn eine Eingabe des Nutzers ungültig ist. Der Text ist so geschrieben,
/// dass er dem Nutzer direkt angezeigt werden kann.
/// </summary>
public class EingabeException : Exception
{
    /// <summary>Erzeugt die Ausnahme mit einem Text für den Nutzer.</summary>
    public EingabeException(string meldung) : base(meldung)
    {
    }
}
