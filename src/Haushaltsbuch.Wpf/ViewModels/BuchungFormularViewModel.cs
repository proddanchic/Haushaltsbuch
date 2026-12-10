using System.Windows.Input;
using Haushaltsbuch.Core.Logik;
using Haushaltsbuch.Core.Modelle;

namespace Haushaltsbuch.Wpf.ViewModels;

/// <summary>Formular zum Erfassen (UC-01) und Ändern (UC-02) einer Buchung.</summary>
public class BuchungFormularViewModel : ViewModelBase
{
    private readonly Func<Buchungsangaben, Buchung> _speichern;
    private bool _istAusgabe = true;
    private string _fehler = "";

    /// <summary>Erzeugt ein leeres Formular mit dem heutigen Datum.</summary>
    /// <param name="titel">Überschrift des Fensters.</param>
    /// <param name="kategorien">Auswählbare Kategorien.</param>
    /// <param name="speichern">Methode, die beim Speichern aufgerufen wird.</param>
    public BuchungFormularViewModel(
        string titel,
        IReadOnlyList<Kategorie> kategorien,
        Func<Buchungsangaben, Buchung> speichern)
    {
        Titel = titel;
        Kategorien = kategorien;
        _speichern = speichern;
        SpeichernBefehl = new Befehl(Speichern);
    }

    /// <summary>Wird ausgelöst, wenn die Buchung gespeichert ist. Das Fenster schließt sich dann.</summary>
    public event Action? Gespeichert;

    /// <summary>Überschrift des Fensters.</summary>
    public string Titel { get; }

    /// <summary>Auswählbare Kategorien.</summary>
    public IReadOnlyList<Kategorie> Kategorien { get; }

    /// <summary>Auswahl „Ausgabe“.</summary>
    public bool IstAusgabe
    {
        get => _istAusgabe;
        set
        {
            Setze(ref _istAusgabe, value);
            Melde(nameof(IstEinnahme));
        }
    }

    /// <summary>Auswahl „Einnahme“, immer das Gegenteil von <see cref="IstAusgabe"/>.</summary>
    public bool IstEinnahme
    {
        get => !IstAusgabe;
        set => IstAusgabe = !value;
    }

    /// <summary>Eingegebener Betrag als Text.</summary>
    public string BetragText { get; set; } = "";

    /// <summary>Gewähltes Datum.</summary>
    public DateTime? Datum { get; set; } = DateTime.Today;

    /// <summary>Gewählte Kategorie.</summary>
    public Kategorie? Kategorie { get; set; }

    /// <summary>Optionaler Text.</summary>
    public string Beschreibung { get; set; } = "";

    /// <summary>Fehlermeldung oder leer.</summary>
    public string Fehler
    {
        get => _fehler;
        private set => Setze(ref _fehler, value);
    }

    /// <summary>Die gespeicherte Buchung, vorher <c>null</c>.</summary>
    public Buchung? Ergebnis { get; private set; }

    /// <summary>Befehl des Buttons „Speichern“.</summary>
    public ICommand SpeichernBefehl { get; }

    /// <summary>Füllt das Formular mit den Werten einer vorhandenen Buchung.</summary>
    public void Fuelle(Buchung buchung)
    {
        IstAusgabe = buchung.Art == Buchungsart.Ausgabe;
        BetragText = buchung.Betrag.ToString("0.00");
        Datum = buchung.Datum.ToDateTime(TimeOnly.MinValue);
        Kategorie = Kategorien.Single(k => k.Id == buchung.KategorieId);
        Beschreibung = buchung.Beschreibung;
    }

    private void Speichern()
    {
        try
        {
            if (Datum is null)
            {
                throw new EingabeException("Bitte wähle ein Datum aus.");
            }

            Ergebnis = _speichern(new Buchungsangaben(
                IstAusgabe ? Buchungsart.Ausgabe : Buchungsart.Einnahme,
                Eingabepruefung.LeseBetrag(BetragText),
                DateOnly.FromDateTime(Datum.Value),
                Kategorie?.Id,
                Beschreibung.Trim()));
            Gespeichert?.Invoke();
        }
        catch (EingabeException fehler)
        {
            Fehler = fehler.Message;
        }
    }
}
