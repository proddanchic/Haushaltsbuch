# Use Cases

## Use-Case-Diagramm

![Use-Case-Diagramm des Haushaltsbuchs](use-case-diagramm.svg)

Einziger Akteur ist der **Nutzer**. Die Budgetwarnung (UC-07) startet er nicht selbst. Sie
erweitert (`«extend»`) das Erfassen und Ändern einer Buchung, aber nur, wenn dadurch ein Budget
überschritten ist.

## Templates

### UC-01 Buchung erfassen

| Feld | Inhalt |
|---|---|
| Akteur | Nutzer |
| Anforderungen | REQ-01, REQ-08 |
| Ziel | Eine Einnahme oder Ausgabe ist im Haushaltsbuch gespeichert. |
| Auslöser | Der Nutzer hat Geld eingenommen oder ausgegeben. |
| Vorbedingung | Die Anwendung ist geöffnet, mindestens eine Kategorie ist vorhanden. |
| Nachbedingung | Die Buchung ist gespeichert und steht in der Buchungsliste. |

**Normalablauf**

1. Der Nutzer wählt „Neue Buchung“.
2. Das System zeigt ein Formular mit dem heutigen Datum.
3. Der Nutzer gibt Art, Betrag, Datum, Kategorie und bei Bedarf eine Beschreibung ein.
4. Der Nutzer wählt „Speichern“.
5. Das System prüft die Eingaben.
6. Das System speichert die Buchung und zeigt sie in der Buchungsliste.

**Alternativabläufe**

- **3a. Der Nutzer bricht ab:** Das System schließt das Formular, ohne zu speichern.
- **5a. Eine Eingabe ist ungültig:** Das System zeigt eine Fehlermeldung. Weiter mit Schritt 3.
- **6a. Ein Budget ist jetzt überschritten:** Weiter mit UC-07.

### UC-02 Buchung ändern

| Feld | Inhalt |
|---|---|
| Akteur | Nutzer |
| Anforderungen | REQ-02, REQ-08 |
| Ziel | Eine gespeicherte Buchung ist korrigiert. |
| Auslöser | Der Nutzer bemerkt einen Fehler in einer Buchung. |
| Vorbedingung | Mindestens eine Buchung ist vorhanden. |
| Nachbedingung | Die geänderte Buchung ist gespeichert. |

**Normalablauf**

1. Der Nutzer wählt eine Buchung in der Liste und dann „Ändern“.
2. Das System zeigt das Formular mit den bisherigen Werten.
3. Der Nutzer ändert die Werte und wählt „Speichern“.
4. Das System prüft die Eingaben.
5. Das System speichert die Änderung und aktualisiert die Buchungsliste.

**Alternativabläufe**

- **3a. Der Nutzer bricht ab:** Die Buchung bleibt unverändert.
- **4a. Eine Eingabe ist ungültig:** Das System zeigt eine Fehlermeldung. Weiter mit Schritt 3.
- **5a. Ein Budget ist jetzt überschritten:** Weiter mit UC-07.

### UC-03 Buchung löschen

| Feld | Inhalt |
|---|---|
| Akteur | Nutzer |
| Anforderungen | REQ-03, REQ-08 |
| Ziel | Eine falsche Buchung ist entfernt. |
| Auslöser | Der Nutzer bemerkt eine falsche oder doppelte Buchung. |
| Vorbedingung | Mindestens eine Buchung ist vorhanden. |
| Nachbedingung | Die Buchung ist dauerhaft gelöscht. |

**Normalablauf**

1. Der Nutzer wählt eine Buchung in der Liste und dann „Löschen“.
2. Das System fragt, ob die Buchung wirklich gelöscht werden soll.
3. Der Nutzer bestätigt.
4. Das System löscht die Buchung und aktualisiert die Buchungsliste.

**Alternativablauf**

- **3a. Der Nutzer bricht ab:** Die Buchung bleibt erhalten.

### UC-04 Budget festlegen

| Feld | Inhalt |
|---|---|
| Akteur | Nutzer |
| Anforderungen | REQ-04, REQ-08 |
| Ziel | Für eine Kategorie gilt ein monatliches Budget. |
| Auslöser | Der Nutzer möchte seine Ausgaben begrenzen. |
| Vorbedingung | Mindestens eine Kategorie ist vorhanden. |
| Nachbedingung | Das Budget ist gespeichert und erscheint in der Monatsübersicht. |

**Normalablauf**

1. Der Nutzer wählt eine Kategorie aus.
2. Der Nutzer gibt einen Betrag als Budget ein und wählt „Budget speichern“.
3. Das System prüft den Betrag.
4. Das System speichert das Budget.

**Alternativabläufe**

- **2a. Der Nutzer lässt das Feld leer:** Das System entfernt das Budget der Kategorie.
- **3a. Der Betrag ist ungültig:** Das System zeigt eine Fehlermeldung. Weiter mit Schritt 2.

### UC-05 Kategorien verwalten

| Feld | Inhalt |
|---|---|
| Akteur | Nutzer |
| Anforderungen | REQ-06, REQ-08 |
| Ziel | Die Kategorien passen zum Haushalt des Nutzers. |
| Auslöser | Eine Kategorie fehlt, ist falsch benannt oder wird nicht mehr gebraucht. |
| Vorbedingung | Die Anwendung ist geöffnet. |
| Nachbedingung | Die geänderte Kategorienliste ist gespeichert. |

**Normalablauf (anlegen)**

1. Der Nutzer öffnet die Kategorienverwaltung.
2. Das System zeigt alle Kategorien.
3. Der Nutzer gibt einen neuen Namen ein und wählt „Als neue Kategorie hinzufügen“.
4. Das System prüft, ob der Name gültig und noch frei ist.
5. Das System speichert die Kategorie und zeigt sie in der Liste.

**Alternativabläufe**

- **3a. Der Nutzer benennt eine Kategorie um:** Er wählt sie aus, gibt den neuen Namen ein und
  wählt „Umbenennen“. Weiter mit Schritt 4.
- **3b. Der Nutzer löscht eine Kategorie ohne Buchungen:** Das System entfernt sie.
- **3c. Der Nutzer löscht eine Kategorie mit Buchungen:** Das System zeigt einen Hinweis und
  behält die Kategorie.
- **4a. Der Name ist ungültig oder schon vergeben:** Das System zeigt eine Fehlermeldung. Weiter
  mit Schritt 3.

### UC-06 Monatsübersicht ansehen

| Feld | Inhalt |
|---|---|
| Akteur | Nutzer |
| Anforderungen | REQ-07, REQ-05 |
| Ziel | Der Nutzer kennt seine Finanzen in einem bestimmten Monat. |
| Auslöser | Der Nutzer möchte einen Überblick. |
| Vorbedingung | Die Anwendung ist geöffnet. |
| Nachbedingung | Die Übersicht wird angezeigt, die Daten sind unverändert. |

**Normalablauf**

1. Der Nutzer öffnet die Monatsübersicht.
2. Das System zeigt den aktuellen Monat mit Einnahmen, Ausgaben und Saldo.
3. Das System zeigt pro Kategorie Ausgaben, Budget und Rest. Kategorien mit überschrittenem
   Budget sind rot markiert.

**Alternativabläufe**

- **2a. Der Nutzer wählt einen anderen Monat:** Das System berechnet die Übersicht neu.
- **2b. Der Monat hat keine Buchungen:** Das System zeigt überall 0,00 €.

### UC-07 Budgetwarnung anzeigen

| Feld | Inhalt |
|---|---|
| Akteur | Nutzer (sieht die Warnung) |
| Anforderungen | REQ-05 |
| Ziel | Der Nutzer weiß, dass er ein Budget überschritten hat. |
| Auslöser | Eine Buchung wurde erfasst (UC-01) oder geändert (UC-02). |
| Vorbedingung | Die Kategorie hat ein Budget, und die Ausgaben im Monat der Buchung liegen darüber. |
| Nachbedingung | Der Nutzer hat die Warnung bestätigt, die Buchung bleibt gespeichert. |

**Normalablauf**

1. Das System zeigt eine Warnung mit Kategorie, Budget, Ausgaben und Überschreitung.
2. Der Nutzer bestätigt die Warnung.
