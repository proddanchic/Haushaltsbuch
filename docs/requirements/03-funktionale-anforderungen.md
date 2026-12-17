# Funktionale Anforderungen

Jede Anforderungen folgt der Schablone und das Hilfsverb passt zur Priorität.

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
| REQ-08 | Daten dauerhaft speichern | Must | US-08 | UC-01 bis UC-05, UC-08 |

## Anforderungen im Detail

### REQ-01 Buchung erfassen 

> Das System muss dem Nutzer die Möglichkeit bieten, eine Buchung mit Art (Einnahme oder Ausgabe), Betrag, Datum, Kategorie und
optionaler Beschreibung zu erfassen


Regeln: Der Betrag ist größer als 0, höchtens 1.000.000€ und hat höchtens zwei Nachkommastellen. Dezimaltrennzeichen ist das Komma
(25,50). Datum und Kategorie sind Pflicht. Die Beschreibung hat höchstens 100 Zeichen.

Priorität: Must

Begründung: Ohne Buchungen gibt es keine Daten, die das System auswerten kann. Alle anderen Funktionen bauen darauf auf.

Quelle: SH-01

### REQ-02 Buchung ändern

Das System soll dem Nutzer die Möglichkeit bieten, alle Angaben einer gespeicherte Buchung zu ändern.

Regeln: Es gelten dieselben Regeln wie bei REQ-01. Ist eine Eingabe ungültig, bleibt die Buchung unverändert.

Priorität: Should

Begründung: Tippfehler kommen vor. Zur Not kann der Nutzer die Buchung löschen und neu erfassen, deshalb nicht Must.

Quelle: SH-1

Abhängig von: REQ-01


### REQ-03 Buchung löschen

Das System muss dem Nutzer die Möglichkeit bieten, eine gespeicherte Buchung nach einer Sicherheitsabfrage zu löschen.

Regeln: Ohne Bestätigung wird nichts gelöscht.

Priorität: Must

Begründung: Falsche oder doppelte Buchungen würden sonst alle Auswertungen dauerhaft verfälschen. Die Abfrage schützt vor versehentlichem Löschen.

Quelle: SH-01

Abhängig von: REQ-01


### REQ-04 Budget festlegen

Das System muss dem Nutzer die Möglichkeit bieten, für jede Kategorie ein monatliches Budget in Euro festzulegen, zu ändern und zu entfernen.

Regeln: Für den Betrag gelten dieselben Regeln wie bei REQ-01. Das Budget gilt für jeden Kalendermonat. Ein leeres Feld entfernt das Budget.

Priorität: Must

Begründung: Das Budget ist die Grundlage für die Budgetwarnung (REQ-05), den Kern der Produktvision.

Quelle: SH-01 (Persona Mia: „200 € für Freizeit“)

Akzeptanzkriterien: AK-04.1 bis AK-04.3 (US-04)

### REQ-05 Budgetwarnung

Wenn eine erfasste oder geänderte Ausgabe dazu führt, dass die Ausgaben ihrer Kategorie im Kalendermonat der Buchung das Budget überschreiten,
muss das System den Nutzer warnen.

Regeln: Die Warnung nennt Kategorie, Budget, Ausgaben und den überschrittenen Betrag. Genau erreicht gilt noch nicht als überschritten.
Einnahmen zählen nicht mit. Ohne Budget gibt es keine Warnung. In der Monatsübersicht sind überschrittene Budgets rot markiert.

Priorität: Must

Begründung: Das ist der zentrale Nutzen aus der Produktvision: Der Nutzer soll sofort merken, dass er zu viel ausgibt, und
nicht erst am Monatsende.

Quelle: SH-01

Abhängig von: REQ-01, REQ-04

Akzeptanzkriterien: AK-05.1 bis AK-05.3 (US-05)

### REQ-06 Kategorien verwalten

Das System soll dem Nutzer die Möglichkeit bieten, Kategorien anzulegen, umzubenennen und zu löschen.

Regeln: Ein Name hat 1 bis 30 Zeichen, Leerzeichen am Rand werden entfernt. Jeder Name kommt nur einmal vor,
Groß- und Kleinschreibung spielt dabei keine Rolle. Eine Kategorie mit Buchungen kann nicht gelöscht werden.
Beim Umbenennen bleiben alle Buchungen zugeordnet.

Startwerte: Miete, Lebensmittel, Freizeit, Transport, Gehalt, Sonstiges

Priorität: Should

Begründung: Jeder Haushalt ist anders. Mit den Startwerten ist das System aber schon nutzbar, deshalb nicht Must.

Quelle: SH-01

Akzeptanzkriterien: AK-06.1 bis AK-06.4 (US-06)

### REQ-07 Monatsübersicht

Das System muss dem Nutzer die Möglichkeit bieten, für einen gewählten Kalendermonat die Summe der Einnahmen, die Summe der Ausgaben und den Saldo sowie pro Kategorie die Ausgaben, das Budget und den Rest anzuzeigen.

Regeln: Saldo = Einnahmen − Ausgaben. Rest = Budget − Ausgaben. Ohne Budget wird kein Rest angezeigt. Beim Öffnen ist der aktuelle Monat ausgewählt.

Priorität: Must

Begründung: Der Überblick über die eigenen Finanzen ist der Hauptzweck des Systems.

Quelle: SH-01

Abhängig von: REQ-01, REQ-04

Akzeptanzkriterien: AK-07.1 bis AK-07.3 (US-07)

### REQ-08 Daten dauerhaft speichern

Das System muss alle Buchungen, Kategorien und Budgets nach jeder Änderung automatisch speichern und beim nächsten Start wieder laden.

Regeln: Der Nutzer muss nichts selbst speichern. Beim allerersten Start sind die Startkategorien aus REQ-06 vorhanden.

Priorität: Must

Begründung: Ein Haushaltsbuch, das nach dem Schließen leer ist, hat keinen Nutzen. Automatisches Speichern verhindert, dass der Nutzer es vergisst.

Quelle: SH-01

Akzeptanzkriterien: AK-08.1 und AK-08.2 (US-08)
