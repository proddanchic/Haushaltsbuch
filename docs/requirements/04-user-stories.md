# User Stories mit Akzeptanzkriterien

Zu jeder funktionalen Anforderung gibt es genau eine User Story mit derselben Nummer.
US-01 gehört also zu REQ-01. Alle User Stories sind gleich aufgebaut:

Als [Rolle] möchte ich [Ziel], damit [Nutzen].

Unter jeder User Story stehen die Akzeptanzkriterien (AK). Sie sind nach dem Muster Angenommen, Wenn, Dann geschrieben.
Aus jedem AK habe ich einen Testfall mit derselben Nummer gemacht,
aus AK-05.1 wird also TC-05.1. Die Testfälle stehen in docs/testing/02-akzeptanztests.md.


---

## US-01 Buchung erfassen

> Als Nutzer möchte ich Einnahmen und Ausgaben erfassen, damit ich weiß, wohin mein Geld fließt.

Anforderung: REQ.01 Use Case: UC-01 Priorität: Must

| AK | Angenommen | Wenn | Dann
|
| AK-01.1 | die Anwendung ist geöffnet, | ich eine Ausgabe über 25,50 € in der Kategorie „Lebensmittel“ speichere, | steht sie mit −25,50 € in der Buchungsliste. |
| AK-01.2 | ich erfasse eine Buchung, | ich als Betrag 0, eine negative Zahl oder Text eingebe, | erscheint eine Fehlermeldung und nichts wird gespeichert. |
| AK-01.3 | ich erfasse eine Buchung, | ich keine Kategorie wähle, | erscheint eine Fehlermeldung und nichts wird gespeichert. |

## US-02 Buchung ändern

> Als Nutzer möchte ich eine Buchung ändern, damit ich Tippfehler korrigieren kann.

**Anforderung:** REQ-02 · **Use Case:** UC-02 · **Priorität:** Should

Anforderung: REQ-02 | Use Case: UC-02 | Priorität: Should


| AK | Angenommen … | Wenn … | Dann … |
|---|---|---|---|
| AK-02.1 | es gibt eine Ausgabe über 25,50 €, | ich den Betrag auf 22,50 € ändere und speichere, | zeigt die Buchungsliste −22,50 €. |
| AK-02.2 | ich ändere eine Buchung, | ich einen ungültigen Betrag eingebe, | erscheint eine Fehlermeldung und der alte Wert bleibt erhalten. |

## US-03 Buchung löschen

> Als Nutzer möchte ich eine Buchung löschen, damit falsche Einträge meine Übersicht nicht
> verfälschen.

Anforderung: REQ.02 | Use Case: UC-03 | Priorität: Must 

| AK | Angenommen … | Wenn … | Dann … |
|---|---|---|---|
| AK-03.1 | es gibt eine Buchung, | ich sie lösche und die Abfrage bestätige, | steht sie nicht mehr in der Buchungsliste. |
| AK-03.2 | es gibt eine Buchung, | ich sie lösche und die Abfrage abbreche, | bleibt sie erhalten. |

## US-04 Budget festlegen

> Als Nutzer möchte ich für eine Kategorie ein monatliches Budget festlegen, damit ich meine
> Ausgaben begrenzen kann.

Anforderung: REQ-04| Use Case: UC-04| Priorität: Must 

| AK | Angenommen … | Wenn … | Dann … |
|---|---|---|---|
| AK-04.1 | „Freizeit“ hat kein Budget, | ich 200 € festlege, | zeigt die Monatsübersicht für „Freizeit“ ein Budget von 200,00 €. |
| AK-04.2 | „Freizeit“ hat ein Budget, | ich es entferne, | zeigt die Monatsübersicht für „Freizeit“ kein Budget mehr. |
| AK-04.3 | ich lege ein Budget fest, | ich 0 oder eine negative Zahl eingebe, | erscheint eine Fehlermeldung und nichts wird gespeichert. |

## US-05 Budgetwarnung

> Als Nutzer möchte ich gewarnt werden, wenn ich ein Budget überschreite, damit ich rechtzeitig
> weniger ausgeben kann.

Anforderung: REQ-05| Use Case: UC-05| Priorität: Must 

| AK | Angenommen … | Wenn … | Dann … |
|---|---|---|---|
| AK-05.1 | „Freizeit“ hat ein Budget von 200 €, | die Ausgaben im Monat durch eine neue Buchung auf 250 € steigen, | erscheint eine Warnung mit der Kategorie und der Überschreitung von 50 €. |
| AK-05.2 | „Freizeit“ hat ein Budget von 200 €, | die Ausgaben genau 200 € erreichen, | erscheint keine Warnung. |
| AK-05.3 | ein Budget ist überschritten, | ich die Monatsübersicht öffne, | ist die Kategorie dort rot markiert. |

## US-06 Kategorien verwalten

> Als Nutzer möchte ich eigene Kategorien verwalten, damit das Haushaltsbuch zu meinem Alltag
> passt.

Anforderung: REQ-06| Use Case: UC-05| Priorität: Should 

| AK | Angenommen … | Wenn … | Dann … |
|---|---|---|---|
| AK-06.1 | es gibt keine Kategorie „Haustier“, | ich sie anlege, | kann ich sie bei einer neuen Buchung auswählen. |
| AK-06.2 | es gibt die Kategorie „Freizeit“, | ich „freizeit“ anlege, | erscheint eine Fehlermeldung, weil der Name schon vergeben ist. |
| AK-06.3 | eine Kategorie hat Buchungen, | ich sie löschen will, | erscheint ein Hinweis und die Kategorie bleibt erhalten. |
| AK-06.4 | eine Kategorie hat Buchungen, | ich sie umbenenne, | zeigen alle zugehörigen Buchungen den neuen Namen. |

## US-07 Monatsübersicht

> Als Nutzer möchte ich meine Finanzen pro Monat sehen, damit ich erkenne, ob mein Geld reicht.

Anforderung: REQ-06| Use Case: UC-05| Priorität: Should 

| AK | Angenommen … | Wenn … | Dann … |
|---|---|---|---|
| AK-07.1 | im Dezember gibt es 1.200 € Einnahmen und 850 € Ausgaben, | ich den Dezember auswähle, | sehe ich einen Saldo von 350,00 €. |
| AK-07.2 | „Freizeit“ hat 200 € Budget und 80 € Ausgaben, | ich die Übersicht öffne, | sehe ich für „Freizeit“ einen Rest von 120,00 €. |
| AK-07.3 | ein Monat hat keine Buchungen, | ich ihn auswähle, | sehe ich überall 0,00 € und keine Fehlermeldung. |

## US-08 Daten dauerhaft speichern

> Als Nutzer möchte ich, dass meine Daten erhalten bleiben, damit ich nicht jedes Mal von vorne
> anfangen muss.

Anforderung: REQ-08 Use Cases: UC-01 bis UC-05, UC-08 Priorität: Must 

| AK | Angenommen … | Wenn … | Dann … |
|---|---|---|---|
| AK-08.1 | ich habe eine Buchung erfasst, | ich die Anwendung schließe und neu starte, | ist die Buchung noch da. |
| AK-08.2 | ich habe eine Kategorie mit Budget angelegt, | ich die Anwendung schließe und neu starte, | sind Kategorie und Budget noch da. |
