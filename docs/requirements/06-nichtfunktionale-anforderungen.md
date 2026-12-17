# Nichtfunktionale Anforderungen

Jede nichtfunktionale Anforderung (NFR) ist einem Qualitätsmerkmal nach ISO/IEC 25010 zugeordnet und hat einen messbaren Zielwert sowie
ein festgelegtes Prüfverfahren.

# Übersicht

| ID | Qualitätsmerkmal (ISO/IEC 25010) | Kurzfassung | Zielwert | Priorität | Prüfung |
|---|---|---|---|---|---|
| NFR-01 | Leistungseffizienz – Zeitverhalten | Monatsübersicht schnell berechnen | höchstens 1 s bei 1.000 Buchungen | Should | TC-NFR-01, automatisiert |
| NFR-02 | Benutzbarkeit – Erlernbarkeit | erste Buchung ohne Hilfe | höchstens 60 s | Should | TC-NFR-02, manuell |
| NFR-03 | Sicherheit – Vertraulichkeit | Daten bleiben auf dem Rechner | 0 Netzwerkverbindungen | Must | TC-NFR-03, manuell |
| NFR-04 | Zuverlässigkeit – Fehlertoleranz | beschädigte Datei führt nicht zum Absturz | 4 von 4 Testdateien | Must | TC-NFR-04, automatisiert |
| NFR-05 | Wartbarkeit – Testbarkeit | Kernlogik automatisch testbar | mindestens 80 % Zeilenabdeckung | Should | TC-NFR-05, Messung |

## Anforderungen im Detail

### NFR-01 Antwortzeit

> Das System soll die Monatsübersicht bei 1.000 gespeicherten Buchungen in höchstens 1 Sekunde berechnen.

Qualitätsmerkmal: Leistungseffizienz - Zeitverhalten
Messgröße: Zeit vom Wechsel des Monats bis zum fertigen Ergebnos
Zielwert: höchstens 1 Sekunde bei 1000 Buchungen
Prüfung: TC-NFR-01: Ein automatisierter Test erzeugt 1000 Buchungen und misst die Berechnung
Priorität: Should
Begründung: Wartezeiten stören beim schnellen Nachsehen. 1000 Buchungen entsprechen etwa einem Jahr mit knapp drei Buchungen am Tag. 

### NFR-02 Bedienbarkeit

> Eine Person, die die Anwendung nicht kennt, soll ihre erste Buchung ohne Hilfe in höchstens 60 Sekunden erfassen können.

Qualitätsmerkmal: Benutzbarkeit - Erlernbarkeit

Messgröße: Zeit vom geöffneten Hauptfenster bis zur gespeicherten Buchung

Zielwert: höchstens 60 Sekunden, bei beiden Testpersonen

Prüfung: TC-NFR-02: Zwei Personen aus der Zielgruppe erfassen eine vorgegebene Ausgabe, die Zeit wird mit der Stoppuhr gemessen

Priorität: Should

Begründung: Nur wenn das Erfassen schnell geht, wird ein Haushaltsbuch regelmäßig geführt (Erfolgskriterium aus der Vision).


### NFR-03 Datenschutz

> Das System muss alle Daten ausschließlich auf dem Rechner des Nutzers speichern und darf keine Netzwerkverbindung aufbauen.

Qualitätsmerkmal: Sicherheit - Vertraulichkeit

Messgröße: Anzahl der Netzwerkverbindungen der Anwendung

Zielwert: 0

Prüfung: TC-NFR-03: Alle Funktionen im Flugmodus benutzen und im Windows-Ressourcenmonitor unter „Netzwerk“ prüfen, dass die Anwendung keine Verbindung öffnet

Priorität: Must

Begründung: Finanzdaten sind sehr persönlich (SH-01, Persona Mia). Was den Rechner nie verlässt, kann auch nicht abgefangen werden.


### NFR-04 Zuverlässigkeit

> Falls die Speicherdatei kaputt ist, muss das Programm trotzdem normal starten, den Nutzer darüber informieren und die kaputte Datei als Sicherungskopie aufheben.

Qualitätsmerkmal: Zuverlässigkeit - Fehlertoleranz

Messgröße: Bei wie vielen kaputten Testdateien das Programm ohne Absturz startet und die Kopie unverändert aufhebt

Zielwert: 4 von 4 (kein JSON, leere Datei, nur „null“, Kategorienliste fehlt)

Prüfung: TC-NFR-04: Ein automatischer Test probiert vier absichtlich kaputte Dateien aus

Priorität: Must

Begründung: Der Nutzer soll seine Daten nicht verlieren, ohne es zu merken. Mit der Kopie kann er sie noch retten.

### NFR-05 Wartbarkeit

> Die Kernlogik soll sich ohne Oberfläche automatisch testen lassen. Die automatischen Tests sollen
mindestens 80 % der Codezeilen der Kernlogik durchlaufen.

Qualitätsmerkmal: Wartbarkeit - Testbarkeit

Messgröße: Anteil der Codezeilen im Projekt Haushaltsbuch.Core, die von den Tests ausgeführt werden (Zeilenabdeckung)

Zielwert: mindestens 80 %

Prüfung: TC-NFR-05: Die Tests mit dem Befehl dotnet test --collect:"XPlat Code Coverage" ausführen und die Abdeckung ablesen

Priorität: Should

Begründung: Wenn ich später etwas ändere, zum Beispiel für die Änderungsanforderung,
sollen die Tests sofort zeigen, ob dabei aus Versehen etwas anderes kaputtgegangen ist (SH-02).


