using Haushaltsbuch.Core.Modelle;

namespace Haushaltsbuch.Core.Speicherung;

/// <summary>Ergebnis des Ladens.</summary>
/// <param name="Daten">Die geladenen Daten.</param>
/// <param name="Hinweis">Text für den Nutzer bei einem Problem, sonst <c>null</c>.</param>
public record Ladeergebnis(Haushaltsdaten Daten, string? Hinweis);
