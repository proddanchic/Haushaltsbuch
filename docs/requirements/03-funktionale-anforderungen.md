# Funktionale Anforderungen

## Priorisierung nach MoSCoW

- **Must:** Ohne diese Anforderung ist das System nicht brauchbar.
- **Should:** Wichtig, aber das System funktioniert zur Not auch ohne.
- **Could:** Schön zu haben. In Version 1.0 gibt es keine Anforderung dieser Stufe.
- **Won't:** Bewusst ausgeschlossen, siehe Abgrenzung in der [Produktvision](01-vision.md).

## Übersicht

| ID | Titel | Priorität | User Story | Use Case |
|---|---|---|---|---|
| REQ-01 | Buchung erfassen | Must | US-01 | UC-01 |
| REQ-02 | Buchung ändern | Should | US-02 | UC-02 |
| REQ-03 | Buchung löschen | Must | US-03 | UC-03 |
| REQ-04 | Budget festlegen | Must | US-04 | UC-04 |
| REQ-05 | Budgetwarnung | Must | US-05 | UC-07 |
| REQ-06 | Kategorien verwalten | Should | US-06 | UC-05 |
| REQ-07 | Monatsübersicht | Must | US-07 | UC-06 |
| REQ-08 | Daten dauerhaft speichern | Must | US-08 | UC-01 bis UC-05 |

## Anforderungen im Detail

### REQ-01 Buchung erfassen

Das System muss dem Nutzer ermöglichen, eine Buchung mit Art (Einnahme oder Ausgabe),
Betrag, Datum, Kategorie und einer optionalen Beschreibung zu erfassen.

- **Regeln:** Der Betrag ist größer als 0, höchstens 1.000.000 € und hat höchstens zwei
  Nachkommastellen. Die Beschreibung hat höchstens 100 Zeichen.
- **Priorität:** Must
- **Begründung:** Ohne Buchungen gibt es keine Daten, die das System auswerten kann.

### REQ-02 Buchung ändern

Das System soll dem Nutzer ermöglichen, alle Angaben einer gespeicherten Buchung zu ändern.

- **Regeln:** Es gelten dieselben Regeln wie in REQ-01.
- **Priorität:** Should
- **Begründung:** Tippfehler kommen vor. Zur Not kann der Nutzer die Buchung löschen und neu
  erfassen, deshalb nicht Must.

### REQ-03 Buchung löschen

Das System muss dem Nutzer ermöglichen, eine gespeicherte Buchung nach einer
Sicherheitsabfrage zu löschen.

- **Priorität:** Must
- **Begründung:** Falsche oder doppelte Buchungen würden sonst alle Auswertungen verfälschen.

### REQ-04 Budget festlegen

Das System muss dem Nutzer ermöglichen, für jede Kategorie ein monatliches Budget in Euro
festzulegen, zu ändern und zu entfernen.

- **Regeln:** Für den Betrag gelten dieselben Regeln wie in REQ-01. Das Budget gilt für jeden
  Kalendermonat.
- **Priorität:** Must
- **Begründung:** Das Budget ist die Grundlage für die Budgetwarnung (REQ-05).

### REQ-05 Budgetwarnung

Das System muss den Nutzer warnen, wenn die Ausgaben einer Kategorie in einem Kalendermonat
das Budget dieser Kategorie überschreiten.

- **Regeln:** Genau erreicht gilt noch nicht als überschritten. Einnahmen zählen nicht mit.
- **Priorität:** Must
- **Begründung:** Das ist der zentrale Nutzen aus der Produktvision. Der Nutzer soll sofort
  merken, dass er zu viel ausgibt.

### REQ-06 Kategorien verwalten

Das System soll dem Nutzer ermöglichen, Kategorien anzulegen, umzubenennen und zu löschen.

- **Regeln:** Jeder Name kommt nur einmal vor (Groß- und Kleinschreibung spielt keine Rolle)
  und hat 1 bis 30 Zeichen. Eine Kategorie mit Buchungen kann nicht gelöscht werden.
- **Startwerte:** Miete, Lebensmittel, Freizeit, Transport, Gehalt, Sonstiges
- **Priorität:** Should
- **Begründung:** Jeder Haushalt ist anders. Mit den Startwerten ist das System aber schon
  nutzbar, deshalb nicht Must.

### REQ-07 Monatsübersicht

Das System muss für einen gewählten Kalendermonat die Summe der Einnahmen, die Summe der
Ausgaben und den Saldo anzeigen. Zusätzlich muss es pro Kategorie die Ausgaben, das Budget
und den verbleibenden Betrag anzeigen.

- **Regeln:** Saldo = Einnahmen − Ausgaben
- **Priorität:** Must
- **Begründung:** Der Überblick über die eigenen Finanzen ist der Hauptzweck des Systems.

### REQ-08 Daten dauerhaft speichern

Das System muss alle Buchungen, Kategorien und Budgets nach jeder Änderung automatisch
speichern und beim nächsten Start wieder laden.

- **Priorität:** Must
- **Begründung:** Ein Haushaltsbuch, das nach dem Schließen leer ist, hat keinen Nutzen.
