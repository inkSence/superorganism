# ADR 0005 – Getrennte Modellrepräsentationen

**Status** · Akzeptiert

## Kontext

Eine fachlich gültige Welt, ein versionierter Spielstand, eine gezielte Abfrage
und ein interpolierter Darstellungsframe benötigen unterschiedliche Daten.

## Entscheidung

Domain Models besitzen Regeln und den autoritativen fachlichen Zustand.
Persistence Models repräsentieren Speicherformate. Read Models stellen Daten
für Abfragen bereit. Presentation Models sind auf die Darstellung zugeschnitten.
Die Repräsentationen werden an den jeweiligen Grenzen bei Bedarf gemappt.
Persistenzlogik bleibt außerhalb der Domänenentitäten. Beim Laden werden
Persistenzdaten in einen fachlich gültigen Zustand überführt.

## Folgen

Speicherformat und UI können sich unabhängig voneinander entwickeln, solange
ihre Verträge mit der Anwendung gelten. Abfragen liefern gezielte Projektionen.
Isolierte Ausgabepuffer oder Kopien schützen den autoritativen Zustand vor
Änderungen durch den Renderer. Für diese Trennung genügen bei Bedarf kleine
Übergabetypen im selben Prozess.
