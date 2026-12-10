using System.Windows;
using Haushaltsbuch.Wpf.ViewModels;

namespace Haushaltsbuch.Wpf.Views;

/// <summary>Formularfenster zum Erfassen und Ändern einer Buchung.</summary>
public partial class BuchungFenster : Window
{
    /// <summary>Erzeugt das Fenster für ein Formular.</summary>
    public BuchungFenster(BuchungFormularViewModel formular)
    {
        InitializeComponent();
        DataContext = formular;

        // Das Fenster schließt sich, sobald die Buchung gespeichert ist.
        formular.Gespeichert += Close;
    }
}
