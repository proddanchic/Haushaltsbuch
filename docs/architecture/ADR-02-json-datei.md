# ADR-02: JSON-Datei statt Datenbank

- **Status:** angenommen
- **Datum:** 10.12.2026

## Kontext

Buchungen, Kategorien und Budgets müssen dauerhaft gespeichert werden (REQ-08). Es gibt nur einen
Nutzer und etwa 1.000 Buchungen im Jahr. Die Daten dürfen den Rechner nicht verlassen (NFR-03).

## Entscheidung

Alle Daten liegen in einer JSON-Datei im Benutzerordner. Die Logik greift nur über die
Schnittstelle `IDatenspeicher` darauf zu.

## Betrachtete Alternativen

- **SQLite-Datenbank:** Sinnvoll bei sehr vielen Daten, hier aber unnötig. Sie bräuchte
  zusätzliche Pakete und SQL-Abfragen.
- **Online-Datenbank:** Widerspricht dem Datenschutz (NFR-03).

## Konsequenzen

- **Vorteil:** Keine Installation, keine zusätzlichen Pakete, die Datei ist lesbar.
- **Vorteil:** Alle Daten liegen im Arbeitsspeicher, Auswertungen sind dadurch schnell (NFR-01).
- **Vorteil:** Dank `IDatenspeicher` lässt sich später eine Datenbank einbauen, ohne die Logik zu
  ändern (NFR-05).
- **Nachteil:** Bei jeder Änderung wird die ganze Datei neu geschrieben. Bei sehr vielen Buchungen
  würde das langsam.
- **Nachteil:** Die Datei ist nicht verschlüsselt.

**Unterstützt:** NFR-01 (Antwortzeit), NFR-03 (Datenschutz), NFR-05 (Wartbarkeit)
