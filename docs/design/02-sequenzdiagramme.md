# Sequenzdiagramme

Die Sequenzdiagramme zeigen für zwei zentrale Use Cases, welche Objekte in welcher Reihenfolge miteinander arbeiten. Beide Dateien sind gleichzeitig ein Bild und eine draw.io-Datei und lassen sich in draw.io weiter bearbeiten.

## UC-01 Buchung erfassen

Enthält auch den Fall, dass eine Eingabe ungültig ist (5a), und die Budgetwarnung (UC-07).

![Sequenzdiagramm UC-01 Buchung erfassen](sequenz-uc01-buchung-erfassen.drawio.svg)

### Teilnehmer im Code

- BuchungenViewModel: src/Haushaltsbuch.Wpf/ViewModels/BuchungenViewModel.cs, die Logik hinter dem Reiter „Buchungen“
- DialogDienst: src/Haushaltsbuch.Wpf/Dienste/DialogDienst.cs, öffnet Fenster und Meldungen
- BuchungFormularViewModel: src/Haushaltsbuch.Wpf/ViewModels/BuchungFormularViewModel.cs, die Logik hinter dem Formular
- BuchungService: src/Haushaltsbuch.Core/Logik/BuchungService.cs, prüft und speichert Buchungen
- Datenbestand: src/Haushaltsbuch.Core/Logik/Datenbestand.cs, hält die Daten und schreibt sie in die Datei
- BudgetService: src/Haushaltsbuch.Core/Logik/BudgetService.cs, prüft das Budget

### Ablauf

1. Formular öffnen: Der Button „Neue Buchung“ in BuchungenView.xaml ist mit NeuBefehl verbunden und startet Neu() im BuchungenViewModel. Neu() erzeugt ein BuchungFormularViewModel und gibt ihm die Methode BuchungService.Erfassen zum Speichern mit. Dann zeigt der DialogDienst das Fenster BuchungFenster an.
2. Eingeben und speichern (loop): Klickt der Nutzer auf „Speichern“, läuft Speichern() im Formular. Es packt die Eingaben in Buchungsangaben und ruft damit BuchungService.Erfassen auf. Der Service prüft zuerst Betrag, Beschreibung und Kategorie.
3. Eingabe ungültig (alt, oberer Fall): Die Prüfung wirft eine EingabeException. Das Formular fängt sie ab und zeigt den Fehlertext im Fenster. Das Fenster bleibt offen und der Nutzer kann die Eingabe korrigieren.
4. Eingabe gültig (alt, unterer Fall): Der Service legt die Buchung an, fügt sie den Daten hinzu und ruft Datenbestand.Speichern() auf. Das schreibt alles in die JSON-Datei. Danach gibt der Service die Buchung zurück und das Fenster schließt sich.
5. Nach dem Schließen (opt): Nur wenn gespeichert wurde, geht es in ZeigeFormular() im BuchungenViewModel weiter. Bei „Abbrechen“ endet der Ablauf hier. Alle Reiter laden ihre Daten neu und der BudgetService prüft mit SummeAusgaben, ob das Budget der Kategorie in diesem Monat überschritten ist. Bei einer Einnahme oder ohne Budget gibt es keine Warnung.
6. Warnung (inneres opt): Ist das Budget überschritten, zeigt der DialogDienst mit ZeigeWarnung eine Meldung an, zum Beispiel dass das Budget für Freizeit um 50 € überschritten ist.

## UC-06 Monatsübersicht ansehen

![Sequenzdiagramm UC-06 Monatsübersicht ansehen](sequenz-uc06-monatsuebersicht.drawio.svg)

## So liest man die Diagramme

- Jede senkrechte gestrichelte Linie ist eine Lebenslinie. Oben steht das Objekt, ganz links der Nutzer.
- Die Zeit läuft von oben nach unten.
- Durchgezogene Linie mit gefüllter Spitze: ein Aufruf, zum Beispiel Erfassen(angaben)
- Gestrichelte Linie mit offener Spitze: eine Antwort oder Rückgabe
- Eine kleine Schleife an derselben Lebenslinie ist ein Aufruf an das Objekt selbst.
- loop: Dieser Teil wird wiederholt, so wie es in den eckigen Klammern steht.
- alt: Es läuft genau einer der Fälle ab. Die Fälle sind durch eine gestrichelte Linie getrennt.
- opt: Dieser Teil läuft nur ab, wenn die Bedingung in den eckigen Klammern gilt.
- Der Rahmen mit sd und dem Namen oben links umfasst das ganze Diagramm.
