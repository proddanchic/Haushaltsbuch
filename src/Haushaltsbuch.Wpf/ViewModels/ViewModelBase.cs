using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Haushaltsbuch.Wpf.ViewModels;

/// <summary>
/// Basisklasse aller ViewModels. Meldet der Oberfläche, wenn sich ein Wert geändert hat,
/// damit sie sich automatisch aktualisiert.
/// </summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    /// <inheritdoc/>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Meldet die Änderung einer Eigenschaft.</summary>
    protected void Melde([CallerMemberName] string? eigenschaft = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(eigenschaft));
    }

    /// <summary>Setzt ein Feld und meldet die Änderung, falls der Wert neu ist.</summary>
    protected void Setze<T>(ref T feld, T wert, [CallerMemberName] string? eigenschaft = null)
    {
        if (!EqualityComparer<T>.Default.Equals(feld, wert))
        {
            feld = wert;
            Melde(eigenschaft);
        }
    }
}
