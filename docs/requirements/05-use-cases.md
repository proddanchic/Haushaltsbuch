# Use Cases

## Use-Case-Diagramm


- Einziger Akteur ist der **Nutzer**. Er startet die Use Cases UC-01 bis UC-06 und UC-08.
- **UC-07 Budgetwarnung** startet der Nutzer nicht selbst. Der Use Case erweitert (`«extend»`)
  UC-01 und UC-02 am Erweiterungspunkt **Budgetprüfung**, aber nur, wenn die Bedingung
  „Budget überschritten“ erfüllt ist. Der Pfeil zeigt deshalb von UC-07 auf die erweiterten
  Use Cases.

## Templates

### UC-01 Buchung erfassen

Primärakteur: Nutzer

Ziel: Eine Einnahme oder Ausgabe ist im Haushaltsbuch gespeichert.

Anforderungen: REQ-01, REQ-08, User Story US-01

Priorität: Must, wird mehrmals pro Woche genutzt

Auslöser: Der Nutzer hat Geld eingenommen oder ausgegeben.

Vorbedingung: Das Haushaltsbuch ist geöffnet (UC-08) und es gibt mindestens eine Kategorie.

Nachbedingung bei Erfolg: Die Buchung ist gespeichert und steht in der Buchungsliste.

Nachbedingung bei Abbruch: Die gespeicherten Daten sind unverändert.

Erweiterungspunkt: Budgetprüfung nach Schritt 6, siehe UC-07

Qualität: Eine Buchung lässt sich in höchstens 60 Sekunden ohne Hilfe erfassen (NFR-02).

Normalablauf:

1. Der Nutzer klickt im Reiter „Buchungen“ auf „Neue Buchung“.
2. Das System öffnet das Formular. Das heutige Datum und die Art „Ausgabe“ sind schon ausgewählt.
3. Der Nutzer gibt Betrag und Kategorie ein, bei Bedarf auch Datum, Art und Beschreibung.
4. Der Nutzer klickt auf „Speichern“.
5. Das System prüft die Eingaben.
6. Das System speichert die Buchung, schließt das Formular und zeigt die Buchung in der Liste.

Alternativabläufe:

- 3a. Der Nutzer klickt auf „Abbrechen“: Das System schließt das Formular, ohne zu speichern.
- 5a. Eine Eingabe ist ungültig: Das System zeigt im Formular eine Fehlermeldung, zum Beispiel „Der Betrag muss größer als 0 sein.“ Danach geht es mit Schritt 3 weiter.



### UC-02 Buchung ändern

Primärakteur: Nutzer

Ziel: Eine gespeicherte Buchung ist korrigiert.

Anforderungen: REQ-02, REQ-08, User Story US-02

Priorität: Should, wird gelegentlich genutzt

Auslöser: Der Nutzer bemerkt einen Fehler in einer Buchung.

Vorbedingung: Es gibt mindestens eine Buchung.

Nachbedingung bei Erfolg: Die geänderte Buchung ist gespeichert. Liste und Monatsübersicht sind aktualisiert.

Nachbedingung bei Abbruch: Die Buchung ist unverändert.

Erweiterungspunkt: Budgetprüfung nach Schritt 5, siehe UC-07

Normalablauf:

1. Der Nutzer markiert eine Buchung in der Liste und klickt auf „Ändern“.
2. Das System öffnet das Formular mit den bisherigen Werten.
3. Der Nutzer ändert die Werte und klickt auf „Speichern“.
4. Das System prüft die Eingaben.
5. Das System speichert die Änderung, schließt das Formular und aktualisiert die Liste.

Alternativabläufe:

- 1a. Keine Buchung markiert: „Ändern“ lässt sich nicht anklicken.
- 3a. Der Nutzer klickt auf „Abbrechen“: Die Buchung bleibt unverändert.
- 4a. Eine Eingabe ist ungültig: Das System zeigt eine Fehlermeldung. Danach geht es mit Schritt 3 weiter.

### UC-03 Buchung löschen

Primärakteur: Nutzer

Ziel: Eine falsche Buchung ist entfernt.

Anforderungen: REQ-03, REQ-08, User Story US-03

Priorität: Must, wird selten genutzt

Auslöser: Der Nutzer bemerkt eine falsche oder doppelte Buchung.

Vorbedingung: Es gibt mindestens eine Buchung.

Nachbedingung bei Erfolg: Die Buchung ist dauerhaft gelöscht.

Nachbedingung bei Abbruch: Die Buchung ist unverändert vorhanden.

Normalablauf:

1. Der Nutzer markiert eine Buchung in der Liste und klickt auf „Löschen“.
2. Das System fragt: „Möchtest du diese Buchung wirklich löschen?“
3. Der Nutzer bestätigt mit „Ja“.
4. Das System löscht die Buchung und aktualisiert Liste und Monatsübersicht.

Alternativabläufe:

- 1a. Keine Buchung markiert: „Löschen“ lässt sich nicht anklicken.
- 3a. Der Nutzer klickt auf „Nein“: Die Buchung bleibt erhalten.

### UC-04 Budget festlegen

Primärakteur: Nutzer

Ziel: Für eine Kategorie gilt ein monatliches Budget.

Anforderungen: REQ-04, REQ-08, User Story US-04

Priorität: Must, wird selten genutzt, meist zu Monatsbeginn

Auslöser: Der Nutzer möchte seine Ausgaben in einer Kategorie begrenzen.

Vorbedingung: Es gibt mindestens eine Kategorie.

Nachbedingung bei Erfolg: Das Budget ist gespeichert und erscheint in der Monatsübersicht.

Nachbedingung bei Fehler: Das bisherige Budget ist unverändert.

Normalablauf:

1. Der Nutzer öffnet den Reiter „Kategorien und Budgets“ und markiert eine Kategorie.
2. Das System zeigt den Namen und das aktuelle Budget der Kategorie in den Eingabefeldern.
3. Der Nutzer gibt einen Betrag ein und klickt auf „Budget speichern“.
4. Das System prüft den Betrag.
5. Das System speichert das Budget und zeigt es in der Tabelle.

Alternativabläufe:

- 3a. Der Nutzer lässt das Feld leer: Das System entfernt das Budget der Kategorie.
- 4a. Der Betrag ist ungültig: Das System zeigt eine Fehlermeldung. Danach geht es mit Schritt 3 weiter.

### UC-05 Kategorien verwalten

Primärakteur: Nutzer

Ziel: Die Kategorien passen zum Haushalt des Nutzers.

Anforderungen: REQ-06, REQ-08, User Story US-06

Priorität: Should, wird selten genutzt

Auslöser: Eine Kategorie fehlt, ist falsch benannt oder wird nicht mehr gebraucht.

Vorbedingung: Das Haushaltsbuch ist geöffnet.

Nachbedingung bei Erfolg: Die geänderte Kategorienliste ist gespeichert.

Nachbedingung bei Fehler: Die Kategorienliste ist unverändert.

Normalablauf (Kategorie anlegen):

1. Der Nutzer öffnet den Reiter „Kategorien und Budgets“.
2. Das System zeigt alle Kategorien mit ihrem Budget.
3. Der Nutzer gibt einen Namen ein und klickt auf „Als neue Kategorie hinzufügen“.
4. Das System prüft, ob der Name gültig und noch frei ist.
5. Das System speichert die Kategorie und zeigt sie in der Liste.

Alternativabläufe:

- 3a. Umbenennen: Der Nutzer markiert eine Kategorie, ändert den Namen und klickt auf „Umbenennen“. Danach geht es mit Schritt 4 weiter. Alle Buchungen bleiben der Kategorie zugeordnet.
- 3b. Löschen ohne Buchungen: Der Nutzer markiert eine Kategorie ohne Buchungen und klickt auf „Löschen“. Das System entfernt sie.
- 3c. Löschen mit Buchungen: Das System zeigt einen Hinweis und behält die Kategorie.
- 4a. Der Name ist ungültig oder schon vergeben: Das System zeigt eine Fehlermeldung. Danach geht es mit Schritt 3 weiter.


### UC-06 Monatsübersicht ansehen

Primärakteur: Nutzer

Ziel: Der Nutzer kennt seine Finanzen in einem bestimmten Monat.

Anforderungen: REQ-07, REQ-05, User Story US-07

Priorität: Must, wird mehrmals pro Woche genutzt

Auslöser: Der Nutzer möchte wissen, ob sein Geld reicht.

Vorbedingung: Das Haushaltsbuch ist geöffnet.

Nachbedingung: Die Übersicht wird angezeigt, die Daten sind unverändert.

Qualität: Die Übersicht ist bei 1.000 Buchungen in höchstens 1 Sekunde berechnet (NFR-01).

Normalablauf:

1. Der Nutzer öffnet den Reiter „Monatsübersicht“.
2. Das System zeigt den aktuellen Monat mit Einnahmen, Ausgaben und Saldo.
3. Das System zeigt pro Kategorie Ausgaben, Budget und Rest. Kategorien mit überschrittenem Budget sind rot markiert.

Alternativabläufe:

- 2a. Der Nutzer wechselt mit den Pfeil-Schaltflächen zu einem anderen Monat: Das System berechnet die Übersicht für diesen Monat neu.
- 2b. Der Monat hat keine Buchungen: Das System zeigt überall 0,00 €



# UC-07 Budgetwarnung anzeigen

Primärakteur: Nutzer (bekommt die Warnung)

Ziel: Der Nutzer weiß sofort, dass er ein Budget überschritten hat.

Anforderungen: REQ-05, User Story US-05

Priorität: Must

Erweitert: UC-01 und UC-02 am Erweiterungspunkt „Budgetprüfung“

Bedingung: Die gespeicherte Buchung ist eine Ausgabe, ihre Kategorie hat ein Budget und die Ausgaben der Kategorie im Monat der Buchung liegen darüber.

Nachbedingung: Der Nutzer hat die Warnung bestätigt, die Buchung bleibt gespeichert.

Normalablauf:

1. Das System zeigt eine Warnung mit Kategorie, überschrittenem Betrag, Budget und Ausgaben.
2. Der Nutzer bestätigt mit „OK“.
3. Danach geht es im erweiterten Use Case (UC-01 oder UC-02) normal weiter.

### UC-08 Haushaltsbuch öffnen

Primärakteur: Nutzer

Ziel: Der Nutzer sieht seine gespeicherten Daten.

Anforderungen: REQ-08, REQ-06 (Startkategorien), NFR-04, User Story US-08

Priorität: Must, wird bei jeder Nutzung gebraucht

Auslöser: Der Nutzer startet die Anwendung.

Vorbedingung: keine

Nachbedingung bei Erfolg: Das Hauptfenster zeigt alle gespeicherten Buchungen.

Nachbedingung bei Fehler: Die Anwendung läuft, die beschädigte Datei bleibt als Sicherungskopie erhalten.

Normalablauf:

1. Der Nutzer startet die Anwendung.
2. Das System lädt die gespeicherten Daten aus der Datei im Benutzerordner.
3. Das System zeigt das Hauptfenster mit dem Reiter „Buchungen“.

Alternativabläufe:

- 2a. Erster Start, es gibt noch keine Datei: Das System legt die sechs Startkategorien an und zeigt eine leere Buchungsliste.
- 2b. Die Datei ist beschädigt: Das System benennt die Datei als Sicherungskopie um,
- startet mit den Startkategorien und zeigt einen Hinweis, wo die Kopie liegt (NFR-04).
