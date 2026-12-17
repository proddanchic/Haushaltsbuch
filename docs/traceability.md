# Traceability-Matrix

Jede Zeile verfolgt eine Anforderung von links nach rechts: von der Anforderung über Architektur
und Entwurf bis zum Code und zum Test.

## Funktionale Anforderungen

| Anforderung | Use Case und Story | Architektur | Entwurf (Klassen) | Code | Testfälle |
|---|---|---|---|---|---|
| **REQ-01** Buchung erfassen | UC-01, US-01 | Logik, ADR-01 | `BuchungService.Erfassen`, `Eingabepruefung` | `Logik/BuchungService.cs`, `Logik/Eingabepruefung.cs`, `Views/BuchungFenster.xaml` | TC-01.1, TC-01.2, TC-01.3 |
| **REQ-02** Buchung ändern | UC-02, US-02 | Logik, ADR-01 | `BuchungService.Aendern` | `Logik/BuchungService.cs`, `Views/BuchungFenster.xaml` | TC-02.1, TC-02.2 |
| **REQ-03** Buchung löschen | UC-03, US-03 | Logik, ADR-01 | `BuchungService.Loeschen`, `IDialogDienst` | `Logik/BuchungService.cs`, `ViewModels/BuchungenViewModel.cs` | TC-03.1, TC-03.2 |
| **REQ-04** Budget festlegen | UC-04, US-04 | Logik, ADR-01 | `BudgetService.Festlegen`, `BudgetService.Entfernen` | `Logik/BudgetService.cs`, `Views/KategorienView.xaml` | TC-04.1, TC-04.2, TC-04.3 |
| **REQ-05** Budgetwarnung | UC-07, US-05 | Logik, ADR-01 | `BudgetService.Pruefe`, `Budgetwarnung`, Sequenzdiagramm UC-01 | `Logik/BudgetService.cs`, `ViewModels/BuchungenViewModel.cs` | TC-05.1, TC-05.2, TC-05.3 |
| **REQ-06** Kategorien verwalten | UC-05, US-06 | Logik, ADR-01 | `KategorieService` | `Logik/KategorieService.cs`, `Views/KategorienView.xaml` | TC-06.1, TC-06.2, TC-06.3, TC-06.4 |
| **REQ-07** Monatsübersicht | UC-06, US-07 | Logik, ADR-01 | `UebersichtService`, `Monatsuebersicht`, Sequenzdiagramm UC-06 | `Logik/UebersichtService.cs`, `Views/UebersichtView.xaml` | TC-07.1, TC-07.2, TC-07.3 |
| **REQ-08** Daten speichern | UC-01 bis UC-05, UC-08, US-08 | Speicherung, ADR-02, ADR-04 | `IDatenspeicher`, `JsonDatenspeicher`, Datenmodell | `Speicherung/JsonDatenspeicher.cs`, `Logik/Datenbestand.cs` | TC-08.1, TC-08.2 |

## Nichtfunktionale Anforderungen

| Anforderung | Architektur | Entwurf und Code | Testfälle |
|---|---|---|---|
| **NFR-01** Antwortzeit | ADR-02, ADR-03 | Daten liegen im Arbeitsspeicher (`Datenbestand`) | TC-NFR-01 |
| **NFR-02** Bedienbarkeit | ADR-03, ADR-04 | `Views/BuchungFenster.xaml` | TC-NFR-02 |
| **NFR-03** Datenschutz | ADR-02, ADR-03 | `JsonDatenspeicher`, kein Netzwerkcode | TC-NFR-03 |
| **NFR-04** Zuverlässigkeit (UC-08) | ADR-04 | `JsonDatenspeicher.Laden`, `JsonDatenspeicher.Speichern` | TC-NFR-04 |
| **NFR-05** Wartbarkeit | ADR-01, ADR-02 | Trennung in `Haushaltsbuch.Core` und `Haushaltsbuch.Wpf` | TC-NFR-05 |

Die Ordner `Logik` und `Speicherung` liegen in `src/Haushaltsbuch.Core`, die Ordner `Views` und
`ViewModels` in `src/Haushaltsbuch.Wpf`.
