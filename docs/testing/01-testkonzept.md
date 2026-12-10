# Testkonzept

## Teststufen

| Stufe | Was wird getestet? | Wie? | Ort |
|---|---|---|---|
| **Unit-Test** | Eine einzelne Klasse der Logik | automatisch mit xUnit | `tests/Haushaltsbuch.Tests/Unit` |
| **Integrationstest** | Logik und Speicherung mit einer echten Datei | automatisch mit xUnit | `tests/Haushaltsbuch.Tests/Integration` |
| **Systemtest** | Ein ganzer Ablauf über mehrere Services | automatisch mit xUnit | `tests/Haushaltsbuch.Tests/Integration/SystemTests.cs` |
| **Akzeptanztest** | Erfüllt die fertige Anwendung die Akzeptanzkriterien? | von Hand in der Oberfläche | [Akzeptanztests](02-akzeptanztests.md) |

Die Oberfläche wird nur von Hand getestet, weil automatische Oberflächentests für dieses Projekt
zu aufwendig wären.

## IDs

Jeder Testfall hat dieselbe Nummer wie das Akzeptanzkriterium, das er prüft: **TC-05.1 prüft
AK-05.1.** Tests für nichtfunktionale Anforderungen heißen zum Beispiel TC-NFR-01. Automatisierte
Tests tragen die ID im Anzeigenamen und die Anforderung als Merkmal (`Trait`).

## Wie wurden die Testfälle gewählt?

- **Gültige und ungültige Eingaben:** zum Beispiel 25,50 und „abc“ als Betrag
- **Grenzwerte:** Budget genau erreicht (200 von 200 €) oder überschritten, Beschreibung mit 100
  und 101 Zeichen
- **Sonderfälle:** Monat ohne Buchungen, beschädigte Datei, gleicher Monat in einem anderen Jahr

Damit die Unit-Tests schnell und unabhängig sind, ersetzt der `TestSpeicher` die echte Datei.

## Tests ausführen

In Visual Studio: **Test → Alle Tests ausführen**. Oder im Terminal:

```powershell
dotnet test
```

## Wann gilt ein Test als bestanden?

- Alle automatisierten Tests sind grün.
- Alle Akzeptanztests zur Priorität Must sind bestanden.
- Gefundene Fehler sind als GitHub-Issue erfasst.
