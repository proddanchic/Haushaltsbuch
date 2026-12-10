using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using Haushaltsbuch.Core.Logik;
using Haushaltsbuch.Core.Speicherung;
using Haushaltsbuch.Wpf.Dienste;
using Haushaltsbuch.Wpf.ViewModels;

namespace Haushaltsbuch.Wpf;

/// <summary>Startpunkt der Anwendung. Verbindet Speicherung, Logik und Oberfläche.</summary>
public partial class App : Application
{
    /// <summary>Wird beim Start aufgerufen und öffnet das Hauptfenster.</summary>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        VerwendeDeutscheSchreibweise();

        var dialoge = new DialogDienst();
        DispatcherUnhandledException += (_, fehler) =>
        {
            dialoge.ZeigeFehler($"Es ist ein Fehler aufgetreten: {fehler.Exception.Message}");
            fehler.Handled = true;
        };

        var bestand = new Datenbestand(new JsonDatenspeicher(Dateipfad()));

        MainWindow = new MainWindow { DataContext = new HauptViewModel(bestand, dialoge) };
        MainWindow.Show();

        if (bestand.Ladehinweis is not null)
        {
            dialoge.ZeigeWarnung(bestand.Ladehinweis);
        }
    }

    // C:\Users\<Name>\AppData\Local\Haushaltsbuch\haushaltsbuch.json
    private static string Dateipfad()
    {
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Haushaltsbuch",
            "haushaltsbuch.json");
    }

    // Sorgt überall für deutsche Beträge (25,50 €) und deutsche Monatsnamen.
    private static void VerwendeDeutscheSchreibweise()
    {
        CultureInfo deutsch = CultureInfo.GetCultureInfo("de-DE");
        CultureInfo.CurrentCulture = deutsch;
        CultureInfo.CurrentUICulture = deutsch;
        CultureInfo.DefaultThreadCurrentCulture = deutsch;
        CultureInfo.DefaultThreadCurrentUICulture = deutsch;

        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(deutsch.IetfLanguageTag)));
    }
}
