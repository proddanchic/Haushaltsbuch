using System.Windows;
using Haushaltsbuch.Wpf.ViewModels;
using Haushaltsbuch.Wpf.Views;

namespace Haushaltsbuch.Wpf.Dienste;

/// <summary>Zeigt Dialoge als echte Windows-Fenster an.</summary>
public class DialogDienst : IDialogDienst
{
    private const string Titel = "Haushaltsbuch";

    /// <inheritdoc/>
    public void ZeigeFehler(string text)
    {
        MessageBox.Show(text, Titel, MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <inheritdoc/>
    public void ZeigeWarnung(string text)
    {
        MessageBox.Show(text, Titel, MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    /// <inheritdoc/>
    public bool Bestaetige(string frage)
    {
        return MessageBox.Show(frage, Titel, MessageBoxButton.YesNo, MessageBoxImage.Question)
            == MessageBoxResult.Yes;
    }

    /// <inheritdoc/>
    public void ZeigeBuchungsformular(BuchungFormularViewModel formular)
    {
        var fenster = new BuchungFenster(formular) { Owner = Application.Current.MainWindow };
        fenster.ShowDialog();
    }
}
