# Architektur

## Architekturstil: drei Schichten

Das Haushaltsbuch ist eine Desktop-Anwendung mit **drei Schichten**. Jede Schicht hat genau eine
Aufgabe und nutzt nur die Schicht darunter.

| Schicht | Aufgabe | Ort im Code |
|---|---|---|
| Oberfläche | Fenster anzeigen, Eingaben annehmen | `src/Haushaltsbuch.Wpf` |
| Logik | Eingaben prüfen, rechnen, Regeln einhalten | `src/Haushaltsbuch.Core/Logik` |
| Speicherung | Daten laden und speichern | `src/Haushaltsbuch.Core/Speicherung` |

Die Datenklassen wie `Buchung` und `Kategorie` liegen in `src/Haushaltsbuch.Core/Modelle` und
werden von allen Schichten benutzt.

Einzige Ausnahme ist `App.xaml.cs`: Dort werden beim Start alle drei Schichten miteinander
verbunden.

Innerhalb der Oberfläche trennt das Muster **MVVM** (Model-View-ViewModel) das Aussehen (Views)
vom Verhalten (ViewModels).

### Begründung

- **Testbar:** Die Logik weiß nichts von Fenstern und lässt sich automatisch testen (NFR-05).
- **Änderbar:** Die Speicherung kann ausgetauscht werden, ohne die Logik anzufassen.
- **Verständlich:** Man weiß sofort, wo man suchen muss.

### Betrachtete Alternativen

| Alternative | Warum nicht? |
|---|---|
| Client-Server | Bräuchte einen Server und eine Netzwerkverbindung. Das widerspricht NFR-03 und ist für einen einzelnen Nutzer zu aufwendig. |
| Alles in der Oberfläche (ohne Schichten) | Schneller geschrieben, aber nicht automatisch testbar. Widerspricht NFR-05. |
| MVC | Passt gut zu Webanwendungen. WPF unterstützt mit der Datenbindung von Haus aus MVVM. |

## Komponentendiagramm

![Komponentendiagramm](komponentendiagramm.svg)

| Schnittstelle | Wer bietet sie an? | Wer benutzt sie? | Wozu? |
|---|---|---|---|
| `IDatenspeicher` | `JsonDatenspeicher` | Logik | Daten laden und speichern, ohne die JSON-Datei zu kennen |
| `IDialogDienst` | `DialogDienst` | ViewModels | Meldungen und Fenster öffnen, ohne die Fenster zu kennen |
| Services | Logik | ViewModels | Fachliche Funktionen wie „Buchung erfassen“ |

Ein Verteilungsdiagramm ist nicht nötig: Anwendung und Daten liegen auf demselben Rechner.

## Architekturentscheidungen

| ID | Entscheidung |
|---|---|
| [ADR-01](ADR-01-schichten-und-mvvm.md) | Drei Schichten mit MVVM |
| [ADR-02](ADR-02-json-datei.md) | JSON-Datei statt Datenbank |
| [ADR-03](ADR-03-csharp-und-wpf.md) | Desktop-Anwendung mit C# und WPF |
| [ADR-04](ADR-04-sofort-speichern.md) | Nach jeder Änderung sicher speichern |

## Welche Entscheidung unterstützt welche nichtfunktionale Anforderung?

| | NFR-01 Antwortzeit | NFR-02 Bedienbarkeit | NFR-03 Datenschutz | NFR-04 Zuverlässigkeit | NFR-05 Wartbarkeit |
|---|:---:|:---:|:---:|:---:|:---:|
| ADR-01 Schichten und MVVM | | | | | ✔ |
| ADR-02 JSON-Datei | ✔ | | ✔ | | ✔ |
| ADR-03 C# und WPF | ✔ | ✔ | ✔ | | |
| ADR-04 Sofort speichern | | ✔ | | ✔ | |
