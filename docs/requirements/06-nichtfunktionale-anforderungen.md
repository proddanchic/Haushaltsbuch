# Nichtfunktionale Anforderungen

Jede Anforderung ist so formuliert, dass man sie messen kann.

## Übersicht

| ID | Qualitätsmerkmal | Priorität |
|---|---|---|
| NFR-01 | Antwortzeit | Should |
| NFR-02 | Bedienbarkeit | Should |
| NFR-03 | Datenschutz | Must |
| NFR-04 | Zuverlässigkeit | Must |
| NFR-05 | Wartbarkeit | Should |

## Anforderungen im Detail

### NFR-01 Antwortzeit

Das System muss die Monatsübersicht bei 1.000 gespeicherten Buchungen in höchstens **1 Sekunde**
berechnen.

- **Messung:** automatisierter Test mit 1.000 Buchungen
- **Begründung:** Wartezeiten stören. 1.000 Buchungen entsprechen etwa einem Jahr mit knapp drei
  Buchungen pro Tag.

### NFR-02 Bedienbarkeit

Eine Person, die die Anwendung nicht kennt, muss ihre erste Buchung ohne Hilfe in höchstens
**60 Sekunden** erfassen können.

- **Messung:** Test mit zwei Personen, Zeit mit der Stoppuhr
- **Begründung:** Nur wenn das Erfassen schnell geht, wird ein Haushaltsbuch regelmäßig geführt.

### NFR-03 Datenschutz

Das System muss alle Daten ausschließlich auf dem Rechner des Nutzers speichern und darf
**keine Netzwerkverbindung** aufbauen.

- **Messung:** Alle Funktionen laufen ohne Internet. Der Windows-Ressourcenmonitor zeigt für die
  Anwendung null Verbindungen.
- **Begründung:** Finanzdaten sind sehr persönlich (Interesse von SH-01).

### NFR-04 Zuverlässigkeit

Ist die Datendatei beschädigt, muss das System trotzdem **ohne Absturz** starten, den Nutzer
informieren und die beschädigte Datei als **Sicherungskopie** behalten.

- **Messung:** automatisierter Test mit einer absichtlich beschädigten Datei
- **Begründung:** Der Nutzer darf seine Daten nicht unbemerkt verlieren.

### NFR-05 Wartbarkeit

Die Kernlogik muss unabhängig von der Oberfläche testbar sein. Die automatisierten Tests müssen
mindestens **80 %** der Codezeilen der Kernlogik abdecken.

- **Messung:** Testabdeckung (Code Coverage) des Projekts `Haushaltsbuch.Core`
- **Begründung:** Eine Änderung soll sich umsetzen lassen, ohne dass unbemerkt etwas anderes
  kaputtgeht.
