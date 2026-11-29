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

## Spielstandformat

Der Speicherport übergibt einen typisierten Zustandsabzug mit Ameisen, Brut,
Geländeveränderungen und Pheromonen. Der Dateiadapter schreibt ihn als UTF-8-JSON
in `user://colony-3d.json`. `version` beschreibt das Dateiformat, `colony.layout`
die fachliche Bauvariante. Rasterkoordinaten sind Arrays aus drei Ganzzahlen in
der Reihenfolge X, Y, Z. Pheromonproben stehen in einem geordneten Array, weil
die Diffusion Werte in dieser Reihenfolge aufsummiert. Version 2 ergänzt
für die Koloniegründung das Feld `colony.founding` mit Königin, Stand der
Geländeänderungen, individueller Brut und laufenden Handlungen. Version 1
bleibt für die bisherigen räumlichen Testbauten lesbar. Version 3 ergänzt
`colony.earthworks` für Teilabtrag, geöffnete Zellen, Ablagen, gelöste
Portionen und Handlungszustände. Die geordnete Liste fertig gegrabener Zellen
wird nach der Gründungsgeometrie rekonstruiert. Der Zustand wird nur
übernommen, wenn die Bilanz nach Materialtyp aufgeht. Spielstände aus
Version 2 laden mit ihren bisherigen Geländeänderungen.

Version 4 speichert unter `workers[].ant_id` die fachliche Identität der
Ameise. `id` bleibt der Simulationsslot für die deterministische
Verhaltensvariation. Körpergröße in Tausendsteln und Vorliebe für Eiweiß
stehen im Zustand der einzelnen Arbeiterin. Aktive Grabaufträge und der
Futterkontakt der Königin verweisen auf die fachliche ID. Beim Laden der
Versionen 1 bis 3 übersetzt der Datei-Adapter die früheren Zuordnungen.
Bereits ausgewachsene Arbeiterinnen im alten Testbau übernehmen dabei
ihren Simulationsslot als Identität.

`colony.random` enthält den vorzeichenbehafteten 64-Bit-Zustand des
Zufallsgenerators als Dezimaltext. Gleitkommawerte stehen als 16 hexadezimale
Zeichen in Big-Endian-Reihenfolge für IEEE 754 binary64. Das gilt für
`workers[].progress`, `workers[].travel`, `workers[].energy`,
`nursery.queen` und `trails[].strength`. So bleiben die Werte beim Austausch
mit anderen Laufzeiten exakt. Identische Fortsetzung in einer anderen Engine
setzt auch denselben Zufallsgenerator und dieselben Simulationsregeln voraus.

Der Speicherport meldet fachlich benannte Statuswerte. Der Datei-Adapter
übersetzt Fehler des Dateisystems und der JSON-Prüfung in diese Werte.

Der Dateiadapter prüft Struktur und Datentypen. Die Domäne prüft fachliche
Invarianten, bevor die Sitzung ihren Zustand ersetzt. Die frühere binäre
Datei `user://colony-3d.save` wird nicht migriert.

## Folgen

Speicherformat und UI können sich unabhängig voneinander entwickeln, solange
ihre Verträge mit der Anwendung gelten. Abfragen liefern gezielte Projektionen.
Isolierte Ausgabepuffer oder Kopien schützen den autoritativen Zustand vor
Änderungen durch den Renderer. Für diese Trennung genügen bei Bedarf kleine
Übergabetypen im selben Prozess.
