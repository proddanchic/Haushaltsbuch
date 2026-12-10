# Klassendiagramm

Zur besseren Lesbarkeit ist das Diagramm in zwei Teile aufgeteilt. Kleine Hilfsklassen fehlen.

## Teil 1: Logik, Speicherung und Modelle

```mermaid
classDiagram
    class BuchungService {
        +Alle() Buchung[]
        +Erfassen(angaben) Buchung
        +Aendern(id, angaben) Buchung
        +Loeschen(id)
    }
    class KategorieService {
        +Alle() Kategorie[]
        +Anlegen(name) Kategorie
        +Umbenennen(id, neuerName)
        +Loeschen(id)
    }
    class BudgetService {
        +Festlegen(kategorieId, betrag)
        +Entfernen(kategorieId)
        +Pruefe(buchung) Budgetwarnung
    }
    class UebersichtService {
        +Erstelle(jahr, monat) Monatsuebersicht
    }
    class Datenbestand {
        +Daten Haushaltsdaten
        +Ladehinweis string
        +Speichern()
    }
    class IDatenspeicher {
        <<interface>>
        +Laden() Ladeergebnis
        +Speichern(daten)
    }
    class JsonDatenspeicher {
        -pfad string
    }
    class Haushaltsdaten {
        +BuchungenImMonat(jahr, monat) Buchung[]
        +SummeAusgaben(kategorieId, jahr, monat) decimal
    }
    class Buchung {
        +Id Guid
        +Art Buchungsart
        +Betrag decimal
        +Datum DateOnly
        +KategorieId Guid
        +Beschreibung string
    }
    class Kategorie {
        +Id Guid
        +Name string
        +Monatsbudget decimal
    }
    class Buchungsart {
        <<enumeration>>
        Einnahme
        Ausgabe
    }

    BuchungService --> Datenbestand
    KategorieService --> Datenbestand
    BudgetService --> Datenbestand
    UebersichtService --> Datenbestand
    Datenbestand --> IDatenspeicher
    Datenbestand --> "1" Haushaltsdaten
    JsonDatenspeicher ..|> IDatenspeicher
    Haushaltsdaten *-- "0..*" Buchung
    Haushaltsdaten *-- "0..*" Kategorie
    Buchung "0..*" --> "1" Kategorie
    Buchung --> Buchungsart
```

**Wichtigste Idee:** Alle vier Services arbeiten auf demselben `Datenbestand`. Er hält die Daten im
Arbeitsspeicher und speichert sie über `IDatenspeicher`.

## Teil 2: Oberfläche

```mermaid
classDiagram
    class HauptViewModel {
        +Buchungen BuchungenViewModel
        +Uebersicht UebersichtViewModel
        +Kategorien KategorienViewModel
    }
    class BuchungenViewModel {
        +Buchungen BuchungZeile[]
        +Auswahl BuchungZeile
        +NeuBefehl ICommand
        +AendernBefehl ICommand
        +LoeschenBefehl ICommand
        +Aktualisiere()
    }
    class UebersichtViewModel {
        +MonatText string
        +Uebersicht Monatsuebersicht
        +VorherigerMonatBefehl ICommand
        +NaechsterMonatBefehl ICommand
        +Aktualisiere()
    }
    class KategorienViewModel {
        +Kategorien Kategorie[]
        +Auswahl Kategorie
        +HinzufuegenBefehl ICommand
        +UmbenennenBefehl ICommand
        +LoeschenBefehl ICommand
        +BudgetSpeichernBefehl ICommand
        +Aktualisiere()
    }
    class BuchungFormularViewModel {
        +BetragText string
        +Datum DateTime
        +Kategorie Kategorie
        +Fehler string
        +SpeichernBefehl ICommand
    }
    class ViewModelBase {
        <<abstract>>
        +PropertyChanged event
    }
    class IDialogDienst {
        <<interface>>
        +ZeigeFehler(text)
        +ZeigeWarnung(text)
        +Bestaetige(frage) bool
        +ZeigeBuchungsformular(formular)
    }
    class DialogDienst

    HauptViewModel *-- BuchungenViewModel
    HauptViewModel *-- UebersichtViewModel
    HauptViewModel *-- KategorienViewModel
    ViewModelBase <|-- BuchungenViewModel
    ViewModelBase <|-- UebersichtViewModel
    ViewModelBase <|-- KategorienViewModel
    ViewModelBase <|-- BuchungFormularViewModel
    BuchungenViewModel ..> BuchungFormularViewModel : erzeugt
    BuchungenViewModel --> IDialogDienst
    KategorienViewModel --> IDialogDienst
    DialogDienst ..|> IDialogDienst
```

**Wichtigste Idee:** Zu jedem Reiter gehört ein ViewModel. Die ViewModels rufen die Services aus
Teil 1 auf. Wenn sich etwas ändert, aktualisiert das `HauptViewModel` alle Reiter.
