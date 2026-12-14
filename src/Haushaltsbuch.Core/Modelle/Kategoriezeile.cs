namespace Haushaltsbuch.Core.Modelle;

/// <summary>Auswertung einer Kategorie in der <see cref="Monatsuebersicht"/>.</summary>
/// <param name="Kategorie">Name der Kategorie.</param>
/// <param name="Ausgaben">Ausgaben im Monat in Euro.</param>
/// <param name="Budget">Monatsbudget oder <c>null</c>, wenn es keins gibt.</param>
public record Kategoriezeile(string Kategorie, decimal Ausgaben, decimal? Budget) //record Kurzschreibweise, was in Klammern steht, wird zur Eigenschaft (readonly)
{
    /// <summary>Verbleibender Betrag oder <c>null</c>, wenn es kein Budget gibt.</summary>
    public decimal? Rest => Budget - Ausgaben;

    /// <summary>Gibt an, ob die Ausgaben über dem Budget liegen.</summary>
    public bool IstUeberschritten => Ausgaben > Budget;
}
