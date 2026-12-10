namespace Haushaltsbuch.Core.Modelle;

/// <summary>Beschreibt, welches Budget um wie viel überschritten ist.</summary>
/// <param name="Kategorie">Name der Kategorie.</param>
/// <param name="Budget">Festgelegtes Monatsbudget in Euro.</param>
/// <param name="Ausgaben">Tatsächliche Ausgaben im Monat in Euro.</param>
public record Budgetwarnung(string Kategorie, decimal Budget, decimal Ausgaben)
{
    /// <summary>Betrag, um den das Budget überschritten ist.</summary>
    public decimal Ueberschreitung => Ausgaben - Budget;
}
