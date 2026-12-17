# Anforderungen – Übersicht

Dieser Ordner beschreibt was das Haushaltsbuch können muss und warum. 

## Inhalt
01-vision.md: Problem, Zielgruppe, Nutzen, Erfolgskriterien und was nicht dazugehört
02-stakeholder.md: Stakeholder, Nutzerrolle und Persona
03-funktionale-anforderungen.md: funktionale Anforderungen REQ-01 bis REQ-08
04-user-stories.md: User Stories US-01 bis US-08 mit Akzeptanzkriterien
05-use-cases.md: Use-Case-Diagramm und Templates UC-01 bis UC-08
06-nichtfunktionale-anforderungen.md: nichtfunktionale Anforderungen NFR-01 bis NFR-05 und Randbedingungen RB-01 bis RB-04
07-priorisierung.md: Priorisierung nach MoSCoW und bewusst weggelassene Wünsche
08-glossar.md: Fachbegriffe


## Eindeutige IDs

| Präfix | Bedeutung | Beispiel |
SH: Stakeholder, z.B SH-01
REQ: funktionale Anforderung, z.B  REQ-05
US: User Story, hat dieselbe Nummer wie ihre Anforderung, z.B. US-05
AK: Akzeptanzkriterium, erst die Nummer der Story, dann fortlaufend, z.B. AK-05.1
UC: Use Case, z.B. UC-07
NFR: nichtfunktionale Anforderung, z.B. NFR-03
RB: Randbedingung, z.B. RB-01
W: bewusst weggelassener Wunsch (Won't), z.B. W-02
TC: Testfall, hat dieselbe Nummer wie sein Akzeptanzkriterium, z.B. TC-05.1

## Wie die Artefakte zusammenhängen // hier einmal mehr angucken 

```
Vision ──► REQ (was?) ──► US mit AK (woran erkennt man es?) ──► TC (Test)
              │
              └──► UC (wie läuft es ab?)
```

Die vollständige Zuordnung bis zum Code steht in der [Traceability-Matrix](../traceability.md).

## Verbindliche Formulierungen


Jede Anforderung ist als Satz nach einer festen Schablone geschrieben, zum Beisiel:

>Das System muss dem Nutzer die Möglichkeit bieten, eine Buchung zu erfassen

Das Hilfsverb zeigt, wie verbindlich die Anforderung ist. Es passt immer zum MoSwoW-Priorität ( 07.priorisierung.md)

muss (must): Ohne die Anforderung kann man das Programm nicht sinnvoll benutzen.
soll (should): Wichtig, aber zur Not kommt man auch ohen aus.
kann (Could): Wäre schon, wenn am Ende noch Zeit bleibt
wird nicht (won´t): Lasse ich in dieser Version bewusst weg 
