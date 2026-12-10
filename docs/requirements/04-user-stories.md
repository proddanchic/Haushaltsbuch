# User Stories mit Akzeptanzkriterien

Jede User Story gehört zu genau einer [funktionalen Anforderung](03-funktionale-anforderungen.md).
Die Akzeptanzkriterien (AK) folgen dem Muster **Angenommen – Wenn – Dann**. Aus ihnen werden
später die Akzeptanztests abgeleitet.

## US-01 Buchung erfassen (REQ-01)

> Als Nutzer möchte ich Einnahmen und Ausgaben erfassen, damit ich weiß, wohin mein Geld fließt.

- **AK-01.1** Angenommen, die Anwendung ist geöffnet. Wenn ich eine Ausgabe über 25,50 € in
  der Kategorie „Lebensmittel“ speichere, dann steht sie in der Buchungsliste.
- **AK-01.2** Angenommen, ich erfasse eine Buchung. Wenn ich als Betrag 0, eine negative Zahl
  oder Text eingebe, dann erscheint eine Fehlermeldung und nichts wird gespeichert.
- **AK-01.3** Angenommen, ich erfasse eine Buchung. Wenn ich keine Kategorie wähle, dann
  erscheint eine Fehlermeldung und nichts wird gespeichert.

## US-02 Buchung ändern (REQ-02)

> Als Nutzer möchte ich eine Buchung ändern, damit ich Tippfehler korrigieren kann.

- **AK-02.1** Angenommen, es gibt eine Buchung über 25,50 €. Wenn ich den Betrag auf 22,50 €
  ändere und speichere, dann zeigt die Buchungsliste 22,50 €.
- **AK-02.2** Angenommen, ich ändere eine Buchung. Wenn ich einen ungültigen Betrag eingebe,
  dann erscheint eine Fehlermeldung und der alte Wert bleibt erhalten.

## US-03 Buchung löschen (REQ-03)

> Als Nutzer möchte ich eine Buchung löschen, damit falsche Einträge meine Übersicht nicht
> verfälschen.

- **AK-03.1** Angenommen, es gibt eine Buchung. Wenn ich sie lösche und die Abfrage bestätige,
  dann steht sie nicht mehr in der Buchungsliste.
- **AK-03.2** Angenommen, es gibt eine Buchung. Wenn ich sie lösche und die Abfrage abbreche,
  dann bleibt sie erhalten.

## US-04 Budget festlegen (REQ-04)

> Als Nutzer möchte ich für eine Kategorie ein monatliches Budget festlegen, damit ich meine
> Ausgaben begrenzen kann.

- **AK-04.1** Angenommen, „Freizeit“ hat kein Budget. Wenn ich 200 € festlege, dann zeigt die
  Monatsübersicht für „Freizeit“ ein Budget von 200 €.
- **AK-04.2** Angenommen, „Freizeit“ hat ein Budget. Wenn ich es entferne, dann zeigt die
  Monatsübersicht für „Freizeit“ kein Budget mehr.
- **AK-04.3** Angenommen, ich lege ein Budget fest. Wenn ich 0 oder eine negative Zahl eingebe,
  dann erscheint eine Fehlermeldung und nichts wird gespeichert.

## US-05 Budgetwarnung (REQ-05)

> Als Nutzer möchte ich gewarnt werden, wenn ich ein Budget überschreite, damit ich rechtzeitig
> weniger ausgeben kann.

- **AK-05.1** Angenommen, „Freizeit“ hat ein Budget von 200 €. Wenn die Ausgaben im Monat durch
  eine neue Buchung auf 250 € steigen, dann erscheint eine Warnung mit der Kategorie und der
  Überschreitung von 50 €.
- **AK-05.2** Angenommen, „Freizeit“ hat ein Budget von 200 €. Wenn die Ausgaben genau 200 €
  erreichen, dann erscheint keine Warnung.
- **AK-05.3** Angenommen, ein Budget ist überschritten. Wenn ich die Monatsübersicht öffne,
  dann ist die Kategorie dort rot markiert.

## US-06 Kategorien verwalten (REQ-06)

> Als Nutzer möchte ich eigene Kategorien verwalten, damit das Haushaltsbuch zu meinem Alltag
> passt.

- **AK-06.1** Angenommen, es gibt keine Kategorie „Haustier“. Wenn ich sie anlege, dann kann ich
  sie bei einer neuen Buchung auswählen.
- **AK-06.2** Angenommen, es gibt die Kategorie „Freizeit“. Wenn ich „freizeit“ anlege, dann
  erscheint eine Fehlermeldung, weil der Name schon vergeben ist.
- **AK-06.3** Angenommen, eine Kategorie hat Buchungen. Wenn ich sie löschen will, dann erscheint
  ein Hinweis und die Kategorie bleibt erhalten.
- **AK-06.4** Angenommen, eine Kategorie hat Buchungen. Wenn ich sie umbenenne, dann zeigen alle
  zugehörigen Buchungen den neuen Namen.

## US-07 Monatsübersicht (REQ-07)

> Als Nutzer möchte ich meine Finanzen pro Monat sehen, damit ich erkenne, ob mein Geld reicht.

- **AK-07.1** Angenommen, im Dezember gibt es 1.200 € Einnahmen und 850 € Ausgaben. Wenn ich den
  Dezember auswähle, dann sehe ich einen Saldo von 350 €.
- **AK-07.2** Angenommen, „Freizeit“ hat 200 € Budget und 80 € Ausgaben. Wenn ich die Übersicht
  öffne, dann sehe ich für „Freizeit“ einen Rest von 120 €.
- **AK-07.3** Angenommen, ein Monat hat keine Buchungen. Wenn ich ihn auswähle, dann sehe ich
  überall 0,00 € und keine Fehlermeldung.

## US-08 Daten dauerhaft speichern (REQ-08)

> Als Nutzer möchte ich, dass meine Daten erhalten bleiben, damit ich nicht jedes Mal von vorne
> anfangen muss.

- **AK-08.1** Angenommen, ich habe eine Buchung erfasst. Wenn ich die Anwendung schließe und neu
  starte, dann ist die Buchung noch da.
- **AK-08.2** Angenommen, ich habe eine Kategorie mit Budget angelegt. Wenn ich die Anwendung
  schließe und neu starte, dann sind Kategorie und Budget noch da.
