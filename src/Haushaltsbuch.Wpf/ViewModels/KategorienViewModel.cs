using System.Collections.ObjectModel;
using System.Windows.Input;
using Haushaltsbuch.Core.Logik;
using Haushaltsbuch.Core.Modelle;
using Haushaltsbuch.Wpf.Dienste;

namespace Haushaltsbuch.Wpf.ViewModels;

/// <summary>Reiter „Kategorien und Budgets“ (UC-04, UC-05).</summary>
public class KategorienViewModel : ViewModelBase
{
    private readonly KategorieService _kategorieService;
    private readonly BudgetService _budgetService;
    private readonly IDialogDienst _dialoge;
    private Kategorie? _auswahl;
    private string _nameText = "";
    private string _budgetText = "";

    /// <summary>Erzeugt das ViewModel und lädt die Liste.</summary>
    public KategorienViewModel(
        KategorieService kategorieService,
        BudgetService budgetService,
        IDialogDienst dialoge)
    {
        _kategorieService = kategorieService;
        _budgetService = budgetService;
        _dialoge = dialoge;

        HinzufuegenBefehl = new Befehl(() => Versuche(Hinzufuegen));
        UmbenennenBefehl = new Befehl(() => Versuche(Umbenennen));
        LoeschenBefehl = new Befehl(() => Versuche(Loeschen));
        BudgetSpeichernBefehl = new Befehl(() => Versuche(SpeichereBudget));
        Aktualisiere();
    }

    /// <summary>Wird ausgelöst, wenn sich Daten geändert haben.</summary>
    public event Action? Geaendert;

    /// <summary>Alle Kategorien.</summary>
    public ObservableCollection<Kategorie> Kategorien { get; } = [];

    /// <summary>In der Liste markierte Kategorie. Füllt die Eingabefelder.</summary>
    public Kategorie? Auswahl
    {
        get => _auswahl;
        set
        {
            Setze(ref _auswahl, value);
            Melde(nameof(HatAuswahl));
            NameText = value?.Name ?? "";
            BudgetText = value?.Monatsbudget?.ToString("0.00") ?? "";
        }
    }

    /// <summary>Gibt an, ob eine Kategorie markiert ist.</summary>
    public bool HatAuswahl => Auswahl is not null;

    /// <summary>Eingegebener Name.</summary>
    public string NameText
    {
        get => _nameText;
        set => Setze(ref _nameText, value);
    }

    /// <summary>Eingegebenes Budget als Text. Leer bedeutet: kein Budget.</summary>
    public string BudgetText
    {
        get => _budgetText;
        set => Setze(ref _budgetText, value);
    }

    /// <summary>Befehl des Buttons „Als neue Kategorie hinzufügen“.</summary>
    public ICommand HinzufuegenBefehl { get; }

    /// <summary>Befehl des Buttons „Umbenennen“.</summary>
    public ICommand UmbenennenBefehl { get; }

    /// <summary>Befehl des Buttons „Löschen“.</summary>
    public ICommand LoeschenBefehl { get; }

    /// <summary>Befehl des Buttons „Budget speichern“.</summary>
    public ICommand BudgetSpeichernBefehl { get; }

    /// <summary>Lädt die Liste neu und behält die Auswahl bei.</summary>
    public void Aktualisiere()
    {
        Guid? bisher = Auswahl?.Id;

        Kategorien.Clear();
        foreach (Kategorie kategorie in _kategorieService.Alle())
        {
            Kategorien.Add(kategorie);
        }

        Auswahl = Kategorien.FirstOrDefault(k => k.Id == bisher);
    }

    private void Hinzufuegen()
    {
        _kategorieService.Anlegen(NameText);
    }

    private void Umbenennen()
    {
        if (Auswahl is not null)
        {
            _kategorieService.Umbenennen(Auswahl.Id, NameText);
        }
    }

    private void Loeschen()
    {
        if (Auswahl is not null)
        {
            _kategorieService.Loeschen(Auswahl.Id);
        }
    }

    private void SpeichereBudget()
    {
        if (Auswahl is null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(BudgetText))
        {
            _budgetService.Entfernen(Auswahl.Id);
        }
        else
        {
            _budgetService.Festlegen(Auswahl.Id, Eingabepruefung.LeseBetrag(BudgetText));
        }
    }

    // Führt eine Aktion aus und zeigt ungültige Eingaben als Fehlermeldung an.
    private void Versuche(Action aktion)
    {
        try
        {
            aktion();
            Geaendert?.Invoke();
        }
        catch (EingabeException fehler)
        {
            _dialoge.ZeigeFehler(fehler.Message);
        }
    }
}
