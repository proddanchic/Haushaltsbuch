# Priorisierung nach MoSCoW

## Vorgehen

Jede Anforderung gehört zu einer von vier Stufen:

- Must: Ohne diese Anforderung kann man das Programm nicht sinnvoll benutzen.
- Should: Wichtig, aber zur Not kommt man auch ohne aus.
- Could: Wäre schön, wenn am Ende noch Zeit bleibt.
- Won't: Lasse ich in dieser Version bewusst weg.

Für die Einteilung habe ich drei Fragen gestellt:

1. Hilft die Anforderung bei dem, worum es in der Vision geht, also beim Überblick, bei der frühen Warnung oder beim Datenschutz?
2. Bauen andere Anforderungen darauf auf? Dann muss sie mindestens genauso wichtig sein wie diese. Zum Beispiel braucht REQ-05 die Anforderungen REQ-01 und REQ-04.
3. Schaffe ich sie sicher im Zeitrahmen (RB-04)? Wenn nicht, ist sie höchstens Should.


## Ergebnis

- REQ-01 Buchung erfassen, Must: Darauf bauen alle anderen Funktionen auf.
- REQ-02 Buchung ändern, Should: Zur Not kann man die Buchung löschen und neu erfassen.
- REQ-03 Buchung löschen, Must: Falsche Buchungen würden sonst alle Auswertungen dauerhaft verfälschen.
- REQ-04 Budget festlegen, Must: Ohne Budget gibt es keine Budgetwarnung.
- REQ-05 Budgetwarnung, Must: Die frühe Warnung ist der Kern der Vision.
- REQ-06 Kategorien verwalten, Should: Die Startkategorien reichen für den Anfang.
- REQ-07 Monatsübersicht, Must: Der Überblick ist der Kern der Vision.
- REQ-08 Daten dauerhaft speichern, Must: Ohne Speichern ist nach dem Schließen alles weg.
- NFR-01 Antwortzeit, Should: Bei so wenigen Daten ist das sowieso kein Problem.
- NFR-02 Bedienbarkeit, Should: Wichtig, damit man das Programm regelmäßig nutzt, aber kein Ausschlussgrund.
- NFR-03 Datenschutz, Must: Dass die Daten privat bleiben, ist der Kern der Vision.
- NFR-04 Zuverlässigkeit, Must: Wenn Daten verloren gehen, vertraut niemand mehr dem Programm.
- NFR-05 Wartbarkeit, Should: Macht Änderungen leichter, aber der Nutzer merkt davon nichts direkt.



## Verteilung

- Must (8): REQ-01, REQ-03, REQ-04, REQ-05, REQ-07, REQ-08, NFR-03, NFR-04
- Should (5): REQ-02, REQ-06, NFR-01, NFR-02, NFR-05
- Could (0): Solche Wünsche für diese Version als Won't eingeordnet.
- Won't (6): W-01 bis W-06
- 

## Bewusst ausgeschlossen (Won't)

Diese Wünsche kenne ich, baue sie in dieser Version aber nicht ein:

- W-01 Anbindung an Bankkonten: Widerspricht dem Datenschutz (NFR-03), wäre viel Aufwand und ein Sicherheitsrisiko.
- W-02 Mehrere Benutzer mit Anmeldung: Jeder in der Zielgruppe führt sein Haushaltsbuch allein (RB-02).
- W-03 Version fürs Handy oder als Website: Dafür bräuchte man einen Server oder eine zweite Oberfläche (RB-01, RB-04).
- W-04 Andere Währungen: Die Zielgruppe zahlt in Euro (RB-03).
- W-05 Export als CSV- oder Excel-Datei: Für Überblick und Warnung nicht nötig. Kommt vielleicht in einer späteren Version.
- W-06 Wiederkehrende Buchungen, zum Beispiel die Miete jeden Monat: Kommt vielleicht in einer späteren Version.
- Bis dahin trägt man die Buchung jeden Monat neu ein.
