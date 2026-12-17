# Coding-Standard

Der Code folgt den üblichen C#-Konventionen von Microsoft. Die wichtigsten Regeln stehen in der
Datei `.editorconfig` und werden **bei jedem Build automatisch geprüft**. Verstöße erscheinen in
Visual Studio als Warnung.

| Regel | Beispiel |
|---|---|
| Klassen, Methoden und Eigenschaften groß | `BuchungService`, `Erfassen` |
| Interfaces beginnen mit `I` | `IDatenspeicher` |
| Private Felder beginnen mit `_` | `_bestand` |
| Parameter und lokale Variablen klein | `kategorieId` |
| Fachbegriffe auf Deutsch, Umlaute ausgeschrieben | `Aendern`, `Ueberschreitung` |
| Geschweifte Klammern auch bei einer Zeile | `if (x) { … }` |
| Eine Klasse pro Datei, Dateiname gleich Klassenname | `Buchung.cs` |
| XML-Kommentar (`///`) an jeder Klasse und öffentlichen Methode in `src/` | `/// <summary>…` |

Testmethoden heißen nach dem Muster `Methode_Situation_ErwartetesErgebnis`, zum Beispiel
`Erfassen_OhneKategorie_SpeichertNichts`.

Formatierung automatisch korrigieren:

```powershell
dotnet format
```
