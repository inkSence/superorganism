# ADR 0007 – Räumlicher Bau mit separater Geländeoberfläche

**Status** · Akzeptiert

## Kontext

Im bisherigen Querschnitt teilen Ameisen, Erdreich und Pheromone eine
zweidimensionale Welt. Zwei Gänge, die sich in der Draufsicht kreuzen, müssen
in 3D unterschiedliche Höhen und unabhängige Verbindungen haben können.
Arbeiterinnen sollen diese Verbindungen durch Grabungen verändern.

## Entscheidung

Der Bau liegt in einem autoritativen 3D-Volumen aus Erd- und Luftzellen.
Positionen der Ameisen sind kontinuierlich. Die Domäne leitet erlaubte
Strecken aus freien Zellen und tragenden Flächen ab. Horizontale Diagonalen
verlangen zusätzliche Körperfreiheit an den beiden Eckzellen. Im Versuch
können Ameisen mit seitlichem Halt einen senkrechten Schacht durchlaufen.
Zwischen den Wegpunkten bewegen sich Arbeiterinnen auf kubischen Kurven.
Die Abweichung bleibt innerhalb der geprüften Körperfreiheit. Die Ausrichtung
folgt der Kurve und wechselt stufenlos zwischen tragenden Flächen. Gedächtnis
und Wegfindung verwenden weiterhin die begehbaren Zellverbindungen.
Sicht und Diffusion berücksichtigen die räumliche Trennung durch Erde.

Ein Lesezugriff gibt Belegung und Revisionen in begrenzten Blöcken aus. Der
Godot-Adapter erzeugt daraus feinere Dreiecksnetze mit gemeinsam
berechneten Randpunkten. Die sichtbare Fläche nutzt im ersten Inkrement
zwei Unterteilungen je Achse einer Zellfläche und begrenztes Relief.
Eine feste orthografische Seitenkamera legt den Innenraum über einen
vorderen Schnitt frei. Verschieben und Zoom verändern den Ausschnitt.
Ein Geländeumbau aktualisiert
die betroffenen Blöcke einschließlich der beim Meshing gelesenen Nachbarn.
Der Spielstand enthält fachliche Geländeänderungen und Simulationszustände.
Der Adapter kann die Oberfläche daraus erneut erzeugen.

## Folgen

Diese Entscheidung ersetzt die frühere 2D- und 2.5D-Festlegung für die
Weiterentwicklung der Spielwelt. Der räumliche Bau ist der einzige
Spielmodus. Der Git-Tag `last-2d` markiert die letzte Fassung mit beiden
Modi und den zugehörigen Tests. Der räumliche Bau verwendet den
[JSON-Spielstand](0005-model-boundaries.md#spielstandformat).
Frühere 2D-Spielstände in `user://colony.save`
bleiben mit dem archivierten Stand nutzbar.

Der Standardbau verwendet 40 × 20 × 10 Zellen mit halber Kantenlänge
bei konstanter Kartengröße. Zwischen Vorder- und Rückwand liegen maximal
sechs begehbare Tiefenzellen. Der markierbare Schacht öffnet sich in vier
Zellschritten. Wegpunkte, Aushub und Pheromone verwenden das feinere Raster.
Die Geländeabfrage gibt die Zellgröße mit. Der Adapter nutzt diese für
die Position der Ameisen, die Darstellung der Pheromone und den
Geländeschnitt, während Figuren und Kamera in derselben Weltgröße bleiben.
Das gesicherte Layout bestimmt Raster und Topologie beim Laden. Das erste,
tiefere Layout hat weiterhin einen Schnittregler. Zellgröße, Blockgröße und
Körperabstände sind Arbeitswerte des Prototyps. Weitere
Grabstellen und Erdmaterialtypen können die räumlichen
Regeln ausbauen. Webexport und das Geräteziel werden für 3D neu überprüft.

Im Gründungsbau kann der Eingang wieder mit Erde gefüllt und später geöffnet
werden. Die Geländerevision steigt für beide Änderungen. Im regulären Spiel lösen Arbeiterinnen nach der Öffnung kleinere Portionen
an erreichbaren Erdflächen im unteren Nestniveau. Die Belegung ändert sich
nach vollständigem Abtrag. Teilabtrag verändert bereits das Relief im
Darstellungsadapter. Der bewegliche seitliche Schnitt zeigt die Tiefe der
jeweiligen Arbeit. [Koloniegründung](../COLONY_FOUNDING.md) ·
[Nestbau](../NEST_CONSTRUCTION.md)
