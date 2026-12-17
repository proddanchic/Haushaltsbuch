# Klassendiagramm

Das Klassendiagramm zeigt alle Klassen aus dem Ordner src, also aus Haushaltsbuch.Core und Haushaltsbuch.Wpf. Die Datei klassendiagramm.drawio.svg ist gleichzeitig ein Bild und eine draw.io-Datei. Man kann sie direkt in draw.io öffnen und weiter bearbeiten.

![UML-Klassendiagramm des Haushaltsbuchs](klassendiagramm.drawio.svg)

Zum Vergrößern auf das Bild klicken.

## Aufbau

Die Klassen sind nach ihren Ordnern in Pakete gruppiert:

- Haushaltsbuch.Wpf (Start): die Klasse App, die das Programm startet
- Haushaltsbuch.Wpf.Views: das Hauptfenster, die drei Reiter und das Buchungsformular
- Haushaltsbuch.Wpf.ViewModels: die ViewModels für Hauptfenster, Reiter und Buchungsformular sowie Hilfsklassen wie Befehl
- Haushaltsbuch.Wpf.Dienste: Dialoge wie Fehlermeldungen, Warnungen und Rückfragen
- Haushaltsbuch.Core.Logik: die Services mit der eigentlichen Programmlogik, der Datenbestand und die Eingabeprüfung
- Haushaltsbuch.Core.Speicherung: Laden und Speichern der Daten als JSON-Datei
- Haushaltsbuch.Core.Modelle: die Daten, also Buchungen, Kategorien und die Auswertungen

Grau dargestellte Klassen kommen aus .NET, zum Beispiel Window oder Exception. Von ihnen erben eigene Klassen. Konstruktoren und private Hilfsfelder hinter Eigenschaften sind weggelassen, damit das Diagramm übersichtlich bleibt.

## Wichtigste Ideen

- Alle vier Services arbeiten auf demselben Datenbestand. Er hält die Daten im Arbeitsspeicher und speichert sie über das Interface IDatenspeicher.
- Zu jedem Reiter gehört ein ViewModel. Die ViewModels rufen die Services auf. Wenn sich etwas ändert, aktualisiert das HauptViewModel alle Reiter.
- Die Views sind nur an ihre ViewModels gebunden und kennen keine Services. So bleiben Oberfläche und Logik getrennt.
- Haushaltsdaten besteht aus den Kategorien und Buchungen (Komposition). Ohne Haushaltsdaten gibt es sie nicht.

## Notation

Das Diagramm folgt der UML-Notation aus dem Tutorium. Die Legende steht links im Diagramm. Kurz zusammengefasst:

- Assoziation: einfache Linie
- Aggregation: Linie mit leerer Raute
- Komposition: Linie mit gefüllter Raute
- Vererbung: Linie mit leerem Dreieck
- Realisierung eines Interfaces: gestrichelte Linie mit leerem Dreieck
- Abhängigkeit: gestrichelte Linie mit offener Spitze, zum Beispiel «nutzt» oder «erzeugt»
- Sichtbarkeit: + öffentlich, - privat, # geschützt
- Ein Schrägstrich vor dem Namen heißt berechneter Wert, unterstrichen heißt statisch, kursiv heißt abstrakt.

## Bearbeiten

Die Datei in draw.io öffnen, ändern und mit Strg+S speichern. Das Bild in dieser Datei zeigt danach automatisch den neuen Stand.
