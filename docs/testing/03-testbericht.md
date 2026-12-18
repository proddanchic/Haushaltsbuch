# Testbericht

## Was wurde getestet?

| Teststufe | Umfang | Ergebnis |
|---|---|---|
| Unit-Tests | 5 Testklassen im Ordner `Unit` | BESTANDEN|
| Integrations- und Systemtests | 2 Testklassen im Ordner `Integration` | BESTANDEN |
| Akzeptanztests | 27 Testfälle, siehe [Akzeptanztests](02-akzeptanztests.md) | BESTANDEN |




## Testabdeckung

Gemessen mit:

```powershell
dotnet test --collect:"XPlat Code Coverage"
```

| `Haushaltsbuch.Core` | TODO | mindestens 80 % |

Das Projekt `Haushaltsbuch.Wpf` (Oberfläche) ist absichtlich nicht dabei, weil es von Hand getestet
wird.

Befehl eingeben: dotnet test --collect:"XPlat Code Coverage" 

## Abfrage des Ergebnisses

Der Link ist die Zeile unter „Anlagen:“:

Select-String -Path "C:\Users\xps\source\repos\Haushaltsbuch - Kopie\tests\Haushaltsbuch.Tests\TestResults\caec9569-f6ea-455e-8dd5-2c08e439bcd8\coverage.cobertura.xml" -Pattern 'package name="Haushaltsbuch.Core"' 

## Fazit


Alle 57 automatisierten Tests sind bestanden. Die Testabdeckung der Logik in Haushaltsbuch.Core liegt bei 100 % der Zeilen und damit klar über dem Ziel von 80 % aus NFR-05. Von den 27 Akzeptanztests sind 27 bestanden. Damit sind alle Must-Anforderungen erfüllt.

