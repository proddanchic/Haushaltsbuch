using Haushaltsbuch.Wpf.ViewModels;

namespace Haushaltsbuch.Wpf.Dienste;

/// <summary>
/// Öffnet Fenster und Meldungen. Die ViewModels kennen nur diese Schnittstelle und bleiben
/// dadurch unabhängig von konkreten Fenstern.
/// </summary>
public interface IDialogDienst
{
    /// <summary>Zeigt eine Fehlermeldung.</summary>
    void ZeigeFehler(string text);

    /// <summary>Zeigt eine Warnung.</summary>
    void ZeigeWarnung(string text);

    /// <summary>Stellt eine Ja-Nein-Frage.</summary>
    /// <returns><c>true</c>, wenn der Nutzer „Ja“ wählt.</returns>
    bool Bestaetige(string frage);

    /// <summary>Öffnet das Buchungsformular und wartet, bis es geschlossen wird.</summary>
    void ZeigeBuchungsformular(BuchungFormularViewModel formular);
}
