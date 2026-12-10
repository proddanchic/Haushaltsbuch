# ADR-03: Desktop-Anwendung mit C# und WPF

- **Status:** angenommen
- **Datum:** 10.12.2026

## Kontext

Das Projekt wird von einer Person in kurzer Zeit umgesetzt. Die Anwendung soll ohne Anleitung
bedienbar sein (NFR-02) und ohne Internet laufen (NFR-03).

## Entscheidung

Das Haushaltsbuch wird eine Windows-Anwendung mit C#, .NET und WPF.

## Betrachtete Alternativen

- **Webanwendung:** Läuft überall, braucht aber einen Server.
- **Python:** Weniger Code, aber der Entwickler hat mit C# und WPF schon ein Projekt umgesetzt.
- **Konsolenanwendung:** Am schnellsten gebaut, aber unbequem zu bedienen.

## Konsequenzen

- **Vorteil:** Vorhandene Erfahrung, die Einarbeitung entfällt.
- **Vorteil:** Gewohnte Windows-Bedienung mit Formularen und Tabellen (NFR-02).
- **Vorteil:** Läuft lokal und schnell (NFR-01, NFR-03).
- **Nachteil:** Läuft nur unter Windows.

**Unterstützt:** NFR-01 (Antwortzeit), NFR-02 (Bedienbarkeit), NFR-03 (Datenschutz)
