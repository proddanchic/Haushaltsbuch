using System.Collections.ObjectModel;
using System.Windows.Input;
using Haushaltsbuch.Core.Logik;
using Haushaltsbuch.Core.Modelle;
using Haushaltsbuch.Wpf.Dienste;

namespace Haushaltsbuch.Wpf.ViewModels;

/// <summary>Reiter „Buchungen“: Liste, Erfassen, Ändern und Löschen (UC-01, UC-02, UC-03).</summary>
public class BuchungenViewModel : ViewModelBase
{
    private readonly BuchungService _buchungService;
    private readonly KategorieService _kategorieService;
    private readonly BudgetService _budgetService;
    private readonly IDialogDienst _dialoge;
    private BuchungZeile? _auswahl;

    /// <summary>Erzeugt das ViewModel und lädt die Liste.</summary>
    public BuchungenViewModel(
        BuchungService buchungService,
        KategorieService kategorieService,
        BudgetService budgetService,
        IDialogDienst dialoge)
    {
        _buchungService = buchungService;
        _kategorieService = kategorieService;
        _budgetService = budgetService;
        _dialoge = dialoge;

        NeuBefehl = new Befehl(Neu);
        AendernBefehl = new Befehl(Aendern);
        LoeschenBefehl = new Befehl(Loeschen);
        Aktualisiere();
    }

    /// <summary>Wird ausgelöst, wenn sich Daten geändert haben.</summary>
    public event Action? Geaendert;

    /// <summary>Alle Buchungen, die neueste zuerst.</summary>
    public ObservableCollection<BuchungZeile> Buchungen { get; } = [];

    /// <summary>In der Liste markierte Buchung.</summary>
    public BuchungZeile? Auswahl
    {
        get => _auswahl;
        set
        {
            Setze(ref _auswahl, value);
            Melde(nameof(HatAuswahl));
        }
    }

    /// <summary>Gibt an, ob „Ändern“ und „Löschen“ klickbar sind.</summary>
    public bool HatAuswahl => Auswahl is not null;

    /// <summary>Befehl des Buttons „Neue Buchung“.</summary>
    public ICommand NeuBefehl { get; }

    /// <summary>Befehl des Buttons „Ändern“.</summary>
    public ICommand AendernBefehl { get; }

    /// <summary>Befehl des Buttons „Löschen“.</summary>
    public ICommand LoeschenBefehl { get; }

    /// <summary>Lädt die Liste neu.</summary>
    public void Aktualisiere()
    {
        Dictionary<Guid, string> namen = _kategorieService.Alle().ToDictionary(k => k.Id, k => k.Name);

        Buchungen.Clear();
        foreach (Buchung buchung in _buchungService.Alle())
        {
            string kategorie = namen.GetValueOrDefault(buchung.KategorieId, "Unbekannt");
            Buchungen.Add(new BuchungZeile(buchung, kategorie));
        }
    }

    private void Neu()
    {
        ZeigeFormular(new BuchungFormularViewModel(
            "Neue Buchung", _kategorieService.Alle(), _buchungService.Erfassen));
    }

    private void Aendern()
    {
        if (Auswahl is null)
        {
            return;
        }

        Buchung buchung = Auswahl.Buchung;
        var formular = new BuchungFormularViewModel(
            "Buchung ändern",
            _kategorieService.Alle(),
            angaben => _buchungService.Aendern(buchung.Id, angaben));
        formular.Fuelle(buchung);
        ZeigeFormular(formular);
    }

    private void Loeschen()
    {
        if (Auswahl is null)
        {
            return;
        }

        if (_dialoge.Bestaetige("Möchtest du diese Buchung wirklich löschen?"))
        {
            _buchungService.Loeschen(Auswahl.Buchung.Id);
            Geaendert?.Invoke();
        }
    }

    private void ZeigeFormular(BuchungFormularViewModel formular)
    {
        _dialoge.ZeigeBuchungsformular(formular);

        if (formular.Ergebnis is null)
        {
            return;
        }

        Geaendert?.Invoke();

        Budgetwarnung? warnung = _budgetService.Pruefe(formular.Ergebnis);
        if (warnung is not null)
        {
            _dialoge.ZeigeWarnung(
                $"Das Budget für „{warnung.Kategorie}“ ist um {warnung.Ueberschreitung:C} überschritten.\n\n" +
                $"Budget: {warnung.Budget:C}\n" +
                $"Ausgaben: {warnung.Ausgaben:C}");
        }
    }
}
