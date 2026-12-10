# Datenmodell

## ER-Diagramm

```mermaid
erDiagram
    KATEGORIE ||--o{ BUCHUNG : "hat"
    KATEGORIE {
        guid Id PK
        string Name "1 bis 30 Zeichen, eindeutig"
        decimal Monatsbudget "optional, größer als 0"
    }
    BUCHUNG {
        guid Id PK
        string Art "Einnahme oder Ausgabe"
        decimal Betrag "größer als 0"
        date Datum
        guid KategorieId FK
        string Beschreibung "optional, höchstens 100 Zeichen"
    }
```

Jede Buchung gehört zu **genau einer** Kategorie. Eine Kategorie hat **beliebig viele** Buchungen.

- Die Buchung merkt sich die **Id** der Kategorie und nicht den Namen. Deshalb muss beim Umbenennen
  einer Kategorie keine Buchung geändert werden (AK-06.4).
- Beträge haben den Typ **decimal**. Bei `double` gäbe es Rundungsfehler: 0,1 + 0,2 ergibt dort
  nicht genau 0,3.
- Summen und Saldo werden **nicht gespeichert**, sondern immer neu berechnet. So können sie nie von
  den Buchungen abweichen.

## Speicherformat

Die Daten liegen in `%LOCALAPPDATA%\Haushaltsbuch\haushaltsbuch.json`:

```json
{
  "Kategorien": [
    {
      "Id": "3f0c1a52-6f0e-4b7a-9a53-0d6f2f1f7c11",
      "Name": "Lebensmittel",
      "Monatsbudget": 250
    }
  ],
  "Buchungen": [
    {
      "Id": "b1a7c1de-2f43-4f0b-8f0c-6f6d1c5a9e02",
      "Art": "Ausgabe",
      "Betrag": 25.50,
      "Datum": "2026-12-10",
      "KategorieId": "3f0c1a52-6f0e-4b7a-9a53-0d6f2f1f7c11",
      "Beschreibung": "Wocheneinkauf"
    }
  ]
}
```
