using Haushaltsbuch.Core.Logik;
using Haushaltsbuch.Wpf.Dienste;

namespace Haushaltsbuch.Wpf.ViewModels;

/// <summary>
/// ViewModel des Hauptfensters. Baut die drei Reiter auf und aktualisiert alle, sobald sich
/// in einem davon Daten geändert haben.
/// </summary>
public class HauptViewModel
{
    /// <summary>Erzeugt die Services und die ViewModels der drei Reiter.</summary>
    public HauptViewModel(Datenbestand bestand, IDialogDienst dialoge)
    {
        var kategorieService = new KategorieService(bestand);
        var budgetService = new BudgetService(bestand);

        Buchungen = new BuchungenViewModel(
            new BuchungService(bestand), kategorieService, budgetService, dialoge);
        Uebersicht = new UebersichtViewModel(new UebersichtService(bestand));
        Kategorien = new KategorienViewModel(kategorieService, budgetService, dialoge);

        Buchungen.Geaendert += AktualisiereAlles;
        Kategorien.Geaendert += AktualisiereAlles;
    }

    /// <summary>Reiter „Buchungen“.</summary>
    public BuchungenViewModel Buchungen { get; }

    /// <summary>Reiter „Monatsübersicht“.</summary>
    public UebersichtViewModel Uebersicht { get; }

    /// <summary>Reiter „Kategorien und Budgets“.</summary>
    public KategorienViewModel Kategorien { get; }

    private void AktualisiereAlles()
    {
        Buchungen.Aktualisiere();
        Uebersicht.Aktualisiere();
        Kategorien.Aktualisiere();
    }
}
