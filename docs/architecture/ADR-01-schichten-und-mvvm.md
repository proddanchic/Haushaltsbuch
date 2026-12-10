# ADR-01: Drei Schichten mit MVVM

- **Status:** angenommen
- **Datum:** 10.12.2026

## Kontext

Die Anwendung braucht Fenster, Regeln (zum Beispiel für Budgets) und eine Speicherung. Die Regeln
sollen automatisch testbar sein (NFR-05). Fenster lassen sich aber nur schwer automatisch testen.

## Entscheidung

Die Anwendung wird in drei Schichten aufgeteilt: Oberfläche, Logik und Speicherung. Oberfläche und
Logik liegen in getrennten Projekten. Innerhalb der Oberfläche wird MVVM verwendet.

## Konsequenzen

- **Vorteil:** Die Logik lässt sich ohne Fenster testen.
- **Vorteil:** Der Compiler verhindert, dass die Logik auf die Oberfläche zugreift.
- **Nachteil:** Es gibt mehr Klassen und Dateien als bei einer einfachen Lösung.

**Unterstützt:** NFR-05 (Wartbarkeit)
