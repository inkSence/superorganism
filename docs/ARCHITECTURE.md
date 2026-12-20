# Architektur

Verbindlich sind [hexagonale Architektur](adr/0003-hexagonal-architecture.md),
ein [Rich Domain Model mit taktischem DDD](adr/0004-rich-domain-model.md),
[getrennte Modellrepräsentationen](adr/0005-model-boundaries.md) und
[gekapselte datenorientierte Verfahren](adr/0006-simulation-performance.md).
Der modulare Monolith bleibt der Vorschlag für die Auslieferung als einzelner
Prozess. Die [Plattformbasis](adr/0001-godot-and-gdscript.md) bleibt Godot 4 mit
typisiertem GDScript.

## Unity-Versuch

Für **Kolonie live** gelten zusätzlich der [bewegliche Schnitt](adr/0008-unity-observation-section.md)
und die [Darstellungsmodelle und Zeitsteuerung](adr/0009-unity-presentation-models.md).
Der Code unter `unity/Assets/Simulation/` trennt Domain, Application und Presentation
durch eigene Assemblies. Der Weg vom Griff bis zum Bild lässt sich ohne Unity prüfen.
Die Domäne kennt nur die geänderten Bodenproben. Jeder Beobachter leitet daraus
seinen eigenen Schnitt ab. Die Live-Ansicht wird in
[LiveColonyComposition](../unity/Assets/Bootstrap/Unity/LiveColonyComposition.cs) verdrahtet.

## Räumlicher Nestbau

[ADR 0007](adr/0007-volumetric-nest.md) unterscheidet die autoritative
Volumenbelegung von der feineren Darstellung. Der Zugriff auf Geometrie
liefert eine Revision und die seit der letzten gelesenen Revision veränderten
Blöcke. Jeder Block enthält einen Rand von einer Zelle, damit benachbarte
Meshes dieselben Randpunkte rechnen. Die Bewegungsabfrage liest dieselben
Geländeregeln und berechnet nutzbare Nachbarn nach einer Grabung erneut.
Die Ameisenentscheidung erhält nur lokale Optionen, lokale Reize und
individuelles Gedächtnis. Godot-Physics, Kamera, Schnitt und Dreiecksnetz
sind für diese Entscheidungen ohne Bedeutung.

## Zuständigkeiten und Datenfluss

| Bereich | Zuständigkeit |
| --- | --- |
| Domain | Autoritative Weltregeln und Zustand. Entitäten, Value Objects und Aggregate schützen fachliche Invarianten. Fachliche Simulationsschritte verarbeiten Individuen, Raster und Felder. |
| Application | Application Services koordinieren Anwendungsfälle. Die Anwendung steuert die Sitzung, ordnet Eingaben und Schritte zeitlich ein und stellt Abfragen bereit. Laden und Speichern kommen bei Bedarf über Ports hinzu. |
| Eingangsadapter | Godot-Szenen, UI, Renderer, Touch und Engine-Lebenszyklus übersetzen Eingaben in Anwendungsaufrufe oder stellen freigegebene Daten dar. Ein Headless-Treiber kann dieselben Anwendungsfälle aufrufen. |
| Ausgangsadapter | Technische Dienste implementieren bei Bedarf die dafür definierten Ports. Dateiformat, Migration und Plattformzugriffe liegen außerhalb der Domäne. |
| Composition Root | Der Einstieg stellt Domain, Application und konkrete Adapter zusammen, injiziert die Port-Implementierungen und startet den jeweiligen Lauf. |

Quellcodeabhängigkeiten zeigen nach innen. Eingangsadapter rufen die von der
Anwendung angebotenen Anwendungsfälle auf. Ein Ausgangsport gehört in die
innere Schicht, die ihn benötigt. Der Adapter implementiert diesen Vertrag.
Die Composition Root kennt die konkreten Implementierungen und verdrahtet sie
am Rand. Der Simulationskern ist Teil der Domain und bleibt vom Szenenbaum,
seinem Lebenszyklus sowie konkreten technischen Diensten unabhängig.

Die Anwendung startet im technischen Prototyp das Szenario und stößt feste
Simulationsschritte an. Spielverändernde Eingaben können bei Bedarf später in
stabiler Reihenfolge einem Tick zugeordnet werden. Nach einem abgeschlossenen
Schritt liefert die Anwendung die benötigten Positionen und Feldwerte über
einen Lesezugriff. Der Darstellungsadapter formt diese Daten für die Ansicht.
GDScript übergibt gepackte Arrays per Referenz. Gibt eine Abfrage
ein Array aus, braucht sie daher einen isolierten Puffer oder eine Kopie, sofern
ein Aufrufer damit den Kernzustand ändern könnte. Kopierkosten sind zu messen.
[Godot: PackedFloat32Array](https://docs.godotengine.org/en/stable/classes/class_packedfloat32array.html)

Ein einfacher Schreib- und Lesepfad genügt für Commands und Queries. Ereignisse
eignen sich für fachlich relevante Änderungen und zusammengefasste UI-Signale.
Strategy und State Machines können konkrete Varianten und Zustände abbilden.
Ein Event-Bus, vollständiges CQRS und generische Frameworks bringen für den
Prototyp zusätzliche Kopplung und Aufwand. Ein einzelner Prozess genügt. Statisches
Hosting für Safari liefert lediglich Exportdateien aus.

## Fachliches Modell und Modellgrenzen

- Eine **Entity** hat eine stabile Identität und fachliche Operationen. Ein
  **Value Object** beschreibt einen Wert und prüft bei der Erzeugung dessen
  Gültigkeit. Fachliche Methoden bringen die Absicht des Aufrufers zum Ausdruck,
  etwa einen Lebensstadienwechsel auslösen. Prüfungen auf erlaubte Übergänge
  und abhängige Zustandsänderungen liegen beim fachlichen Besitzer.
- Ein **Aggregate** schützt gemeinsame Invarianten über seine Wurzel.
  Grenzen ergeben sich aus den Regeln, die gemeinsam gültig bleiben müssen.
  Ein **Domain Service** ist nur für Regeln ohne passenden fachlichen Besitzer
  vorgesehen. Eine **Factory** bündelt bei Bedarf komplexe, gültige Erzeugung.
  **Domain Events** beschreiben eingetretene fachliche Änderungen.
  Ein **Repository** abstrahiert bei Bedarf den Zugriff auf Aggregate. Seine
  konkrete Speicherung und etwaige Formate liegen in Ausgangsadaptern.
- Das **Domain Model** trägt Verhalten und autoritativen Zustand. Das
  **Persistence Model** bildet das versionierte Speicherformat ab. Der Adapter
  übersetzt zwischen Repräsentationen, während der fachliche Wiederaufbau die
  Invarianten prüft. Ein **Read Model** projiziert gezielt Daten für Abfragen.
  Das **Presentation Model** gehört zur Darstellung und enthält etwa
  interpolierte Positionen oder formatierte Anzeigewerte. Die Trennung kann
  über kleine Übergabetypen ausgedrückt werden, wenn sie gebraucht werden.

`Ant` trägt die stabile Identität, biologische Rolle, Lebensstadium und
den individuellen Körper. Beim Heranwachsen übergibt das Brutmodell
dieselbe Entität an das Arbeiterinnenmodell. Das Königinnenmodell
verwendet dieselbe Identitäts- und Körperstruktur. Spezialisierte Regeln
für Entwicklung, Stoffwechsel und Bewegung liegen in den jeweils
zuständigen Modellen. Der separat gespeicherte Simulationsslot erhält
die bisherige deterministische Verhaltensvariation.

| Domänenmodell | Zuständigkeit |
| --- | --- |
| `AntBody` und `BodyDesign` | Individuell erreichte Körpergröße, Körperentwurf und daraus abgeleitete Grab- und Tragfähigkeit. |
| `FoodSource` und `FoodStock` | Ort, Futterart, Vorrat, Entnahme und Regeneration einer Quelle. |
| `CarriedFood` | Futterart, Tragkapazität und noch mitgeführte Menge. Flüssige Ladung bildet den Sozialmagen ab. |
| `BehaviorProfile` | Gewichtung von Duftspur und erlerntem Weg für die drei wählbaren Verhaltensprofile. |
| `DiggingStimulus` | Gemessene lokale Enge und Grabaktivität als Reiz für die Arbeiterin. |
| `ExcavationFace` und `SoilPortion` | Teilabtrag und lose Masse an der Grabfront. Die getragene Portion verbindet Bewegung, Materialbilanz und Darstellung. |

Die spielbare Kolonie sichert über einen Ausgangsport einen fachlichen
Zustandsabzug. Der Datei-Adapter verpackt ihn in ein versioniertes
Speicherformat und ersetzt den vorhandenen Spielstand erst nach vollständigem
Schreiben und Lesen der temporären Datei. Beim Laden prüft die Domäne die
Invarianten und stellt die Sitzung einschließlich Zufallszustand wieder her.

## Zustand, Zeit und Verhalten

- **Individuen.** Jeder Organismus kann einen eigenen biologischen Zustand und
  Entwicklungsverlauf haben. Stabile fachliche IDs sind unabhängig von einem
  Speicherindex. Kompakte Felder eignen sich für räumliche Daten wie Pheromone.
  Stapelverarbeitung oder Spalten für häufig verarbeitete Individualdaten sind
  Kandidaten, wenn ein Benchmark den Bedarf zeigt. Änderungen laufen dabei
  weiterhin über den fachlich zuständigen Besitzer und seine Regeln.
- **Simulationsschritte.** Für den technischen Prototyp ist ein gemeinsamer
  fester Takt von 20 Hz vorgesehen. Alle Ameisen nehmen den zu Tickbeginn
  vorliegenden Feldzustand wahr. Die Feldänderungen folgen danach. Weitere
  Intervalle kommen bei fachlichem oder gemessenem Bedarf hinzu.
- **Zeitsteuerung.** Die Anwendung lässt pro Darstellungsframe nur begrenzt viele
  Schritte nachholen und misst den Tick-Rückstand. Eine dauerhaft zu hohe Last
  oder ein längerer Browser-Hintergrundaufenthalt braucht eine ausdrückliche
  Fortsetzungsregel. Unter Last sind tatsächliche Tickrate und Framezeiten
  gemeinsam auszuwerten. Eine gute Bildrate kann sonst Simulationsverzug verdecken.
- **Verhalten.** Eine feste Testregel entscheidet anhand lokaler Messwerte
  und individuellen Zustands. Sie soll den Zugriff auf die Umgebung bewusst
  begrenzen, auch wenn die Domain die gesamte Welt hält. Bei programmierbaren
  Regeln bestimmen die Fähigkeiten des Individuums, welche Sensoren und
  Aktionen es nutzen kann. Sprache, Repräsentation und Ausführung bleiben offen.
- **Reproduzierbarkeit.** Version, Szenario, Seed, Tick-Indizes, Eingabereihenfolge
  und Systemreihenfolge explizit erfassen. Gleichstand, Entitätsiteration und
  Zufallsaufrufe müssen stabil sein. Headless-Läufe vergleichen kanonische
  Zustandswerte an definierten Ticks. Plattformspezifische Fließkomma- oder
  Runtime-Unterschiede getrennt prüfen. Plattformübergreifende Bitgleichheit ist offen.

## Korrekturen gegenüber der ersten Konzeption

| Früherer Vorschlag | Konsequenz der Entscheidung |
| --- | --- |
| ECS-artige Komponenten als Ausgangspunkt für Individuen und Systeme als Besitzer der Regeln | Entitäten und Aggregate sind Ausgangspunkt. Ein Array kann die interne Speicherung verbessern. Generische Systeme mit freiem Zugriff auf veränderbare Komponenten würden die Invarianten umgehen. |
| Game Rules in der Anwendung und biologische Prozesse in einem separaten Simulationskern | Biologische Fachlogik gehört vollständig in die Domain. Application Services orchestrieren ihre Aufrufe und koordinieren Ein- und Ausgabe. |
| Darstellung liest den Weltzustand unmittelbar | Darstellung erhält gezielte Abfragedaten. Persistenz verwendet ihre eigene Repräsentation. Die unterschiedlichen Zwecke bestimmen das Mapping. |
| Vorab festgelegte Systemfrequenzen und mehrere Feldprozesse | Der technische Prototyp beginnt mit einem gemeinsamen Takt, lokaler Bewegung, Ablagerung und Abbau. Diffusion und getrennte Frequenzen können bei Bedarf folgen. |
| Visuelle DSL, Utility AI und Behavior Trees als konkrete technische Richtung | Sprache, Repräsentation und Ausführung bleiben offen. Der technische Prototyp verwendet eine feste lokale Regel. Der visuelle Editor ist eine spätere Perspektive. |
| Körpergestaltung, Versorgung und Entwicklung auf mehrere spätere Etappen verteilt | Der erste spielbare Prototyp verknüpft diese Elemente in einem kleinen Szenario. Der technische Prototyp liefert dafür die Messgrundlage. |
| 60 FPS, 10.000 oder 100.000 Individuen, Speicherprüfung und nativer Export als Planungsziele | Der technische Leistungsnachweis bezieht sich auf 1.000 Ameisen und mindestens 30 FPS im Webexport auf dem Referenzgerät. Höhere Last, Speicherstände und native Builds sind Perspektiven. |

## Quellstruktur

`domain/colony/` enthält Individuen, Fortpflanzung und Brut.
`domain/foraging/` enthält Futterquellen, Vorräte und Ladungen.
`domain/nest/` besitzt Gelände, räumliche Bewegung, Duftfeld und Erdbilanz.
`domain/simulation/` verbindet diese Fachpakete zum Simulationsschritt und
enthält den fachlichen Wiederaufbau des Weltzustands.

Die öffentlichen Methoden der Sitzung in `application/simulation/` bilden
den Eingangsport. Dort liegen auch die Lesemodelle und der Ausgangsport für
Spielstände. Die Abfragen liefern abgelöste Daten mit Koordinatentripeln,
Duftproben und Geländepuffern. Der Godot-Adapter baut daraus Vektoren und
Meshes. Der Datei-Adapter übersetzt den Zustandsabzug in JSON und technische
Fehler in Statuswerte des Speicherports. Die Spielkonfiguration liegt unter
`application/config/`.

`bootstrap/godot/` verdrahtet Sitzung, Datei-Adapter und Godot-Ansicht. Die
Ansicht verantwortet Eingabe, Lebenszyklus und Darstellung. Die Tests liegen
bei der geprüften Grenze. [Ordner und Regeln](../AGENTS.md#quellstruktur) ·
[Testbefehle](TECHNOLOGY.md#prototyp-starten-und-prüfen)

## Risiken und Verbesserungsmöglichkeiten

| Risiko oder Zielkonflikt | Prüfung und mögliche Reaktion |
| --- | --- |
| Individuelle Schritte, Feldpflege, Lesedaten und Rendering konkurrieren im vorgeschlagenen Single-Thread-Webexport um Zeit. | Simulation und Darstellung isoliert und gemeinsam messen. Tickzeit, Umfang der Lesedaten und Framezeit unterscheiden. Zuerst den gemessenen Engpass optimieren. |
| Aktive Individuen und Lebensstadien werden in Populationszielen vermischt. | Aktive, gesamte und sichtbare Individuen getrennt ausweisen. Ein Ei verursacht andere Last als eine Nahrung suchende Arbeiterin. |
| Ein sequenziell verändertes Feld kann Entscheidungen von der Ameisen-Reihenfolge abhängig machen. | Wahrnehmung und Feldänderung phasenweise trennen. Stabile Reihenfolge und Seed verwenden. Lokale Reize und reproduzierbare Zustände testen. |
| Ein hoher FPS-Wert kann fehlende Simulationsschritte verdecken. | Abgeschlossene, offene und verworfene Ticks gemeinsam mit den Framezeiten erfassen. |
| iPhone-Touch, Safari-Viewport und Browser-Lebenszyklus können sich vom Desktop unterscheiden. | Webexport früh auf dem Referenzgerät starten. Touch und Hintergrundwechsel separat am Gerät prüfen. |
| Marker und ein Feld erlauben nur eine begrenzte Aussage über spätere Spielsysteme. | Das Ergebnis mit Szenario und Lastprofil dokumentieren. Energie, Entwicklung und aufwendigere Grafik nach ihrer Einführung einzeln messen. |

Messung und Abnahmekriterien stehen in der [Roadmap](ROADMAP.md#minimaler-technischer-prototyp).
