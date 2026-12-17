# ADR-04: Nach jeder Änderung sicher speichern

- **Status:** angenommen
- **Datum:** 10.12.2026

## Kontext

Der Nutzer darf seine Daten nicht verlieren (NFR-04). Das kann passieren, wenn er das Speichern
vergisst oder wenn der Rechner mitten im Speichern abstürzt.

## Entscheidung

Das System speichert automatisch nach jeder Änderung. Es schreibt zuerst in eine temporäre Datei
und ersetzt dann die alte. Eine beschädigte Datei wird beim Start als Sicherungskopie behalten.

## Betrachtete Alternative

- **Button „Speichern“:** Einfacher, aber der Nutzer kann ihn vergessen.

## Konsequenzen

- **Vorteil:** Der Nutzer muss nicht ans Speichern denken (NFR-02).
- **Vorteil:** Bei einem Absturz bleibt immer ein vollständiger Stand erhalten (NFR-04).
- **Nachteil:** Es wird öfter auf die Festplatte geschrieben als nötig.

**Unterstützt:** NFR-02 (Bedienbarkeit), NFR-04 (Zuverlässigkeit)
