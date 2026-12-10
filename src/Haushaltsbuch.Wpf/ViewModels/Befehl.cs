using System.Windows.Input;

namespace Haushaltsbuch.Wpf.ViewModels;

/// <summary>Verbindet einen Button in der Oberfläche mit einer Methode im ViewModel.</summary>
public class Befehl : ICommand
{
    private readonly Action _aktion;

    /// <summary>Erzeugt einen Befehl, der die angegebene Methode ausführt.</summary>
    public Befehl(Action aktion)
    {
        _aktion = aktion;
    }

    /// <summary>Wird nicht benutzt, weil Buttons über IsEnabled gesperrt werden.</summary>
    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    /// <inheritdoc/>
    public bool CanExecute(object? parameter) => true;

    /// <inheritdoc/>
    public void Execute(object? parameter) => _aktion();
}
