using System.Windows.Input;
using Haushaltsbuch.Core.Logik;
using Haushaltsbuch.Core.Modelle;

namespace Haushaltsbuch.Wpf.ViewModels;

/// <summary>Reiter „Monatsübersicht“ (UC-06).</summary>
public class UebersichtViewModel : ViewModelBase
{
    private readonly UebersichtService _uebersichtService;
    private DateTime _monat = DateTime.Today;
    private Monatsuebersicht _uebersicht;

    /// <summary>Erzeugt das ViewModel und zeigt den aktuellen Monat.</summary>
    public UebersichtViewModel(UebersichtService uebersichtService)
    {
        _uebersichtService = uebersichtService;
        _uebersicht = Berechne();

        VorherigerMonatBefehl = new Befehl(() => Wechsle(-1));
        NaechsterMonatBefehl = new Befehl(() => Wechsle(1));
    }

    /// <summary>Angezeigter Monat, zum Beispiel „Dezember 2026“.</summary>
    public string MonatText => _monat.ToString("MMMM yyyy");

    /// <summary>Auswertung des angezeigten Monats.</summary>
    public Monatsuebersicht Uebersicht
    {
        get => _uebersicht;
        private set => Setze(ref _uebersicht, value);
    }

    /// <summary>Befehl des Buttons „einen Monat zurück“.</summary>
    public ICommand VorherigerMonatBefehl { get; }

    /// <summary>Befehl des Buttons „einen Monat vor“.</summary>
    public ICommand NaechsterMonatBefehl { get; }

    /// <summary>Berechnet die Übersicht neu.</summary>
    public void Aktualisiere()
    {
        Uebersicht = Berechne();
    }

    private void Wechsle(int monate)
    {
        _monat = _monat.AddMonths(monate);
        Melde(nameof(MonatText));
        Aktualisiere();
    }

    private Monatsuebersicht Berechne()
    {
        return _uebersichtService.Erstelle(_monat.Year, _monat.Month);
    }
}
