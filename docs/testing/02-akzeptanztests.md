# Akzeptanztests

Diese Tests werden **von Hand** in der fertigen Anwendung durchgeführt. Jeder Testfall gehört zum
[Akzeptanzkriterium](../requirements/04-user-stories.md) mit derselben Nummer.

- **Getestet von:** TODO
- **Datum:** TODO
- **Version:** TODO

In die Spalte „Ergebnis“ kommt **bestanden** oder **Fehler** mit der Nummer des GitHub-Issues.

## Buchungen

| ID | So testen | Erwartetes Ergebnis | Ergebnis |
|---|---|---|---|
| TC-01.1 | „Neue Buchung“, Ausgabe, 25,50, Lebensmittel, Speichern | Die Buchung steht mit −25,50 € in der Liste | TODO |
| TC-01.2 | „Neue Buchung“, nacheinander 0, −5 und abc als Betrag, Speichern | Jedes Mal rote Fehlermeldung, das Fenster bleibt offen | TODO |
| TC-01.3 | „Neue Buchung“, 10 als Betrag, keine Kategorie, Speichern | Rote Fehlermeldung „Bitte wähle eine Kategorie aus.“ | TODO |
| TC-02.1 | Buchung aus TC-01.1 markieren, „Ändern“, Betrag 22,50, Speichern | Die Liste zeigt −22,50 € | TODO |
| TC-02.2 | Dieselbe Buchung ändern, Betrag abc, Speichern, dann Abbrechen | Fehlermeldung, die Liste zeigt weiter −22,50 € | TODO |
| TC-03.2 | Buchung markieren, „Löschen“, „Nein“ | Die Buchung bleibt in der Liste | TODO |
| TC-03.1 | Buchung markieren, „Löschen“, „Ja“ | Die Buchung ist weg | TODO |

## Budgets

| ID | So testen | Erwartetes Ergebnis | Ergebnis |
|---|---|---|---|
| TC-04.1 | Reiter „Kategorien und Budgets“, Freizeit markieren, Budget 200, „Budget speichern“ | Die Monatsübersicht zeigt für Freizeit ein Budget von 200,00 € | TODO |
| TC-04.3 | Freizeit markieren, Budget 0, „Budget speichern“ | Fehlermeldung, das Budget bleibt 200,00 € | TODO |
| TC-05.2 | Ausgabe über 200 € in Freizeit erfassen | Keine Warnung | TODO |
| TC-05.1 | Weitere Ausgabe über 50 € in Freizeit erfassen | Warnung: um 50,00 € überschritten | TODO |
| TC-05.3 | Reiter „Monatsübersicht“ öffnen | Die Zeile Freizeit ist rot | TODO |
| TC-04.2 | Freizeit markieren, Budgetfeld leeren, „Budget speichern“ | Die Monatsübersicht zeigt für Freizeit kein Budget mehr (–) | TODO |

## Kategorien

| ID | So testen | Erwartetes Ergebnis | Ergebnis |
|---|---|---|---|
| TC-06.1 | Name „Haustier“ eingeben, „Als neue Kategorie hinzufügen“, dann „Neue Buchung“ | Haustier ist auswählbar | TODO |
| TC-06.2 | Name „freizeit“ eingeben, „Als neue Kategorie hinzufügen“ | Fehlermeldung, dass der Name vergeben ist | TODO |
| TC-06.3 | Freizeit markieren, „Löschen“ | Hinweis, dass es noch Buchungen gibt, Freizeit bleibt | TODO |
| TC-06.4 | Freizeit markieren, Name „Hobby“, „Umbenennen“ | Die Buchungsliste zeigt Hobby statt Freizeit | TODO |

## Monatsübersicht und Speichern

Vorher alle Buchungen löschen.

| ID | So testen | Erwartetes Ergebnis | Ergebnis |
|---|---|---|---|
| TC-07.1 | Einnahme 1.200 € (als 1200 eingeben) und Ausgabe 850 € erfassen, Übersicht öffnen | Saldo 350,00 € | TODO |
| TC-07.2 | Hobby: Budget 200 € festlegen, Ausgabe 80 € erfassen, Übersicht öffnen | Rest bei Hobby 120,00 € | TODO |
| TC-07.3 | In der Übersicht zu einem Monat ohne Buchungen wechseln | Überall 0,00 €, keine Fehlermeldung | TODO |
| TC-08.1 | Anwendung schließen und neu starten | Alle Buchungen sind noch da | TODO |
| TC-08.2 | Nach dem Neustart den Reiter „Kategorien und Budgets“ öffnen | Haustier ist noch da, Hobby hat noch 200,00 € Budget | TODO |

## Nichtfunktionale Anforderungen

| ID | So testen | Erwartetes Ergebnis | Ergebnis |
|---|---|---|---|
| TC-NFR-01 | Automatisierter Test | Höchstens 1 Sekunde bei 1.000 Buchungen | TODO |
| TC-NFR-02 | Zwei Personen erfassen ohne Hilfe ihre erste Buchung, Zeit stoppen | Beide brauchen höchstens 60 Sekunden | TODO |
| TC-NFR-03 | Flugmodus einschalten und alle Reiter benutzen, dazu im Ressourcenmonitor unter „Netzwerk“ nachsehen | Alles funktioniert, keine Verbindung von `Haushaltsbuch.Wpf.exe` | TODO |
| TC-NFR-04 | Automatisierter Test | Kein Absturz, Sicherungskopie ist vorhanden | TODO |
| TC-NFR-05 | Testabdeckung messen, siehe [Testbericht](03-testbericht.md) | Mindestens 80 % in `Haushaltsbuch.Core` | TODO |
