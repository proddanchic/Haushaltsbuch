# Haushaltsbuch

Eine Windows-Anwendung, mit der du Einnahmen und Ausgaben erfasst, Monatsbudgets festlegst und
gewarnt wirst, sobald du ein Budget überschreitest. Alle Daten bleiben auf deinem Rechner.

## Voraussetzungen

- Windows 10 oder 11
- [.NET 11 SDK](https://dotnet.microsoft.com/download) oder Visual Studio 2026 mit dem Workload
  „.NET-Desktopentwicklung“

## Starten

```powershell
git clone https://github.com/proddanchic/Haushaltsbuch.git
cd Haushaltsbuch
dotnet run --project src/Haushaltsbuch.Wpf
```

In Visual Studio: `Haushaltsbuch.slnx` öffnen, `Haushaltsbuch.Wpf` als Startprojekt festlegen und
**F5** drücken.

## Bedienung

1. **Buchungen:** Klicke auf „Neue Buchung“, um eine Einnahme oder Ausgabe zu erfassen. Zum Ändern
   oder Löschen vorher eine Zeile markieren.
2. **Monatsübersicht:** Zeigt Einnahmen, Ausgaben und Saldo. Überschrittene Budgets sind rot. Mit
   den Pfeilen wechselst du den Monat.
3. **Kategorien und Budgets:** Markiere eine Kategorie, um sie umzubenennen, zu löschen oder ihr ein
   Budget zu geben.

Gespeichert wird automatisch in `%LOCALAPPDATA%\Haushaltsbuch\haushaltsbuch.json`.

## Tests ausführen

```powershell
dotnet test
```

## Dokumentation

| Thema | Ort |
|---|---|
| Anforderungen | [docs/requirements](docs/requirements) |
| Architektur | [docs/architecture](docs/architecture) |
| Entwurf | [docs/design](docs/design) |
| Tests | [docs/testing](docs/testing) |
| Traceability-Matrix | [docs/traceability.md](docs/traceability.md) |
| Änderungsanforderung | [docs/change-request.md](docs/change-request.md) |
| Coding-Standard | [docs/coding-standard.md](docs/coding-standard.md) |
| KI-Nutzung | [docs/ki-nutzung.md](docs/ki-nutzung.md) |
| Reflexion | [docs/reflexion.md](docs/reflexion.md) |
