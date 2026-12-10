# Sequenzdiagramme

## UC-01 Buchung erfassen

Enthält auch den Fall, dass eine Eingabe ungültig ist (5a), und die Budgetwarnung (UC-07).

```mermaid
sequenceDiagram
    actor N as Nutzer
    participant VM as BuchungenViewModel
    participant D as DialogDienst
    participant F as BuchungFormularViewModel
    participant BS as BuchungService
    participant DB as Datenbestand
    participant BU as BudgetService

    N->>VM: Klick auf „Neue Buchung“
    VM->>F: erzeugen
    VM->>D: ZeigeBuchungsformular(formular)
    D-->>N: Formular anzeigen

    loop bis gespeichert oder abgebrochen
        N->>F: Daten eingeben, Klick auf „Speichern“
        F->>BS: Erfassen(angaben)
        BS->>BS: Pruefe(angaben)
        alt Eingabe ungültig
            BS-->>F: EingabeException
            F-->>N: Fehlermeldung anzeigen
        else Eingabe gültig
            BS->>DB: Buchung hinzufügen
            BS->>DB: Speichern()
            BS-->>F: buchung
            F-->>D: Gespeichert (Fenster schließt sich)
        end
    end

    D-->>VM: Formular geschlossen
    opt Buchung wurde gespeichert
        VM->>VM: Liste aktualisieren
        VM->>BU: Pruefe(buchung)
        BU->>DB: SummeAusgaben(kategorie, jahr, monat)
        BU-->>VM: Budgetwarnung oder null
        opt Budget überschritten
            VM->>D: ZeigeWarnung(text)
            D-->>N: Warnung anzeigen
        end
    end
```

## UC-06 Monatsübersicht ansehen

```mermaid
sequenceDiagram
    actor N as Nutzer
    participant V as UebersichtView
    participant VM as UebersichtViewModel
    participant S as UebersichtService
    participant DB as Datenbestand

    N->>V: Klick auf „Nächster Monat“
    V->>VM: NaechsterMonatBefehl
    VM->>VM: Monat um 1 erhöhen
    VM->>S: Erstelle(jahr, monat)
    S->>DB: BuchungenImMonat(jahr, monat)
    DB-->>S: buchungen
    S->>S: Einnahmen und Ausgaben addieren
    loop für jede Kategorie
        S->>DB: SummeAusgaben(kategorie, jahr, monat)
        DB-->>S: summe
    end
    S-->>VM: Monatsuebersicht
    VM-->>V: PropertyChanged
    V-->>N: neue Werte, überschrittene Budgets rot
```
