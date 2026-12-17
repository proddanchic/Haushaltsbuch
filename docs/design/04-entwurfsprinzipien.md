# Entwurfsprinzipien und Entwurfsmuster

## Prinzipien

| Prinzip | Bedeutung | Beispiel in diesem Projekt |
|---|---|---|
| **Hohe Kohäsion** | Jede Klasse hat genau eine Aufgabe. | `BudgetService` kümmert sich nur um Budgets, `JsonDatenspeicher` nur um die Datei. |
| **Lose Kopplung** | Klassen hängen so wenig wie möglich voneinander ab. | Die Logik kennt nur `IDatenspeicher` und weiß nichts von der JSON-Datei. In Tests wird einfach der `TestSpeicher` eingesetzt. |
| **Information Hiding** | Klassen verbergen, wie sie intern arbeiten. | Felder wie `_bestand` sind `private`. Von außen sieht man nur Methoden wie `Erfassen`. |
| **Keine Wiederholung (DRY)** | Jede Regel steht nur an einer Stelle. | Alle Regeln für Beträge stehen in `Eingabepruefung` und gelten für Buchungen und Budgets. |
| **Trennung der Zuständigkeiten** | Verschiedene Themen liegen in verschiedenen Teilen. | Oberfläche, Logik und Speicherung sind getrennte Schichten (ADR-01). |

## Muster

| Muster | Wozu? | Beispiel in diesem Projekt |
|---|---|---|
| **MVVM** | Trennt Aussehen und Verhalten der Oberfläche. | `BuchungenView.xaml` (Aussehen) und `BuchungenViewModel` (Verhalten) |
| **Observer** | Andere Objekte über Änderungen informieren. | `PropertyChanged` in `ViewModelBase`: Die Oberfläche aktualisiert sich von selbst. |
| **Command** | Eine Aktion als Objekt verpacken. | `Befehl`: Ein Button löst eine Methode im ViewModel aus. |
| **Dependency Injection** | Eine Klasse bekommt, was sie braucht, von außen. | `new BuchungService(bestand)`: Der Service erzeugt den Datenbestand nicht selbst. |
