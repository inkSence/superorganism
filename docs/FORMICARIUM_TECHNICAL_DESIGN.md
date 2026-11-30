# Formicarium · Technischer Entwurf

**Status** · Erstes Inkrement umgesetzt. Die Beschreibung unten hält
Zielbild und Kalibrierungswerte fest. [Entwicklungsstand](DEVELOPMENT_STATUS.md)

Der erste Ausbau macht an einer reproduzierbaren Grabung sichtbar, wie aus
einzelnen Handlungen ein Bau entsteht. Die orthografische Seitenansicht
zeigt das bestehende 3D-Volumen. In der Nahansicht sind Erdwand, Mandibeln,
Ladung und Ablage gemeinsam lesbar. Die Analyseansicht erklärt die
beobachtete Tätigkeit und führt später zu vergleichbaren Simulationsversuchen.

## Ausgangslage und Schnittstellen

| Bestehender Einstieg | Daten und Aufgabe im Ausbau |
| --- | --- |
| [SimulationSession](../src/application/simulation/simulation_session.gd) | `read_geometry(after)` liefert Blockänderungen, `read_view()` liefert Position, Pose, Aktivität, Ladung und Brut. `start_earthworks_demo()` startet Seed 42 und sucht bis Tick 7.000 die erste geeignete Grabhandlung. |
| [VolumeTerrain](../src/domain/nest/volume_terrain.gd) und [SpatialView](../src/application/simulation/read_models/spatial_view.gd) | Die Geometrieblöcke enthalten Zellbelegung und Teilabtrag mit einer Nachbarzellenschicht. Der Adapter liest diese Daten für Meshing und Schnittfläche. |
| [NestScene](../src/adapters/inbound/godot/nest_3d/nest_scene.gd) und [AntInstances](../src/adapters/inbound/godot/nest_3d/ant_instances.gd) | Die Szene aktualisiert geänderte Blöcke und führt Kamera, Landschaft und Ameisen zusammen. Die Ameisendarstellung interpoliert Posen und staffelt die Geometrie über vorhandene `MultiMesh`-Instanzen. |
| [NestGame](../src/adapters/inbound/godot/nest_game.gd) und [Earthworks](../src/domain/nest/earthworks.gd) | Die Nestbauansicht zeigt laufende Arbeiten, Hemmnisse und Aushub. Individuelle Entscheidungen sind flüchtig. Die Kamera verfolgt eine aktive Arbeit und kann nach Abschluss auf eine andere springen. |

Die Domäne besitzt Begehbarkeit, Nahrung, Handlungen und Materialbilanz.
Die Anwendung liefert isolierte fachliche Lesedaten mit Zahlen, Koordinatentripeln
und Statuswerten. Projektion, Shader, Meshes, Licht und Gesten liegen im
Godot-Adapter. Das erste Inkrement nutzt das vorhandene [3D-Volumen](adr/0007-volumetric-nest.md)
und den bestehenden [Spielstandvertrag](adr/0005-model-boundaries.md).

## Gelände, Pflanzen und Licht

1. **Zuerst Materialien.** In `soil.gdshader` die periodischen Bänder durch
   wenige unregelmäßige Tiefenübergänge ersetzen. Farbe und Körnung in
   Weltkoordinaten abtasten, damit Texturen an Blockgrenzen zusammenpassen.
   Schnittfläche und Gangwand erhalten getrennte Abstimmungen. Oberflächenstreu
   und Steinchen werden sparsam instanziert. Die sichtbaren Bodenhorizonte sind
   zunächst ein Darstellungsprofil. Die fachliche [Bodenverteilung](../src/domain/nest/soil.gd)
   folgt derzeit einer separaten Regel. Eine spätere Materialanalyse müsste
   die tatsächlich vorhandene Bodenart als Lesedatum erhalten.
2. **Dann bei Bedarf Konturen.** In `terrain_mesh.gd` den vorhandenen
   Flächenmesher weiterverwenden. Eckpunkte und Normalen aus derselben
   Weltposition und denselben Nachbarproben berechnen. Relief in Richtung der
   festen Erde bevorzugen. Die sichtbare Oberfläche an tragenden Flächen
   zusätzlich gegen die Körperfreiheit der kleinsten repräsentativen
   Durchgänge prüfen. Teilabtrag vertieft die Arbeitsfläche. Nur die
   fachliche Öffnung einer Zelle ändert die sichtbare Topologie. Falls
   Meshaufbau messbar dominiert, reine Änderungen des Teilabtrags und
   Öffnungen getrennt profilieren, bevor der Blockvertrag erweitert wird.
3. **Echte Aushubmenge darstellen.** In `nest_scene.gd` abgelegte Erde je
   Position und Material als Grundform mit einem begrenzten Satz sichtbarer
   Krümel darstellen. Dieselbe Ablage wächst bei jedem Massenzugang. Die
   Grundgröße kann näherungsweise mit der Kubikwurzel der Masse skalieren.
   Gelände und Ablage auf dem Simulationsstand aktualisieren, auf dem die
   Portion gelöst oder abgelegt wurde. Lose, fallengelassene und abgelagerte
   Erde getrennt ausweisen, sobald die Ansicht sie unterschiedlich behandelt.
   Der heutige Vertrag führt fallengelassene Erde im selben `piles`-Array.
4. **Am Boden beginnen.** In `landscape_art.gd` zuerst ein Grasbüschel und
   eine Pflanze als vereinfachte 3D-Geometrie ergänzen. Vegetationsanker werden
   aus Oberfläche und stabiler visueller Streuung bestimmt. Der Nesteingang
   bleibt frei. Wurzeln bleiben im festen Erdreich sichtbar. Für Nektar, Honigtau
   und Insekten die vorhandene Quellenart an den Darstellungsadapter weitergeben.
   Dieser ordnet heute Motive über ihre Listenposition zu. Die Position, die
   eine Ameise tatsächlich erreicht, muss zum sichtbaren Kontaktpunkt passen.
   Eine Blattlaus am Modell oder eine Blüte erzeugt für sich allein keine neue
   Nahrungsquelle. Erreichbare Quellen auf höheren Stängeln brauchen später ein
   fachliches Bewegungs- und Quellenmodell.
5. **Kontrast statt teurer Effekte.** In `nest_scene.gd` gerichtetes Licht und
   Umgebungslicht abstimmen. Unter Tage mit bestehender vertexbasierter
   Abdunklung und kleinen Kontaktflächen arbeiten. Glanzlichter auf Chitin und
   Tropfen bleiben zurückhaltend. Zuerst mit dem vorhandenen Web-Renderer
   prüfen, wie gut Tiere vor hellem und dunklem Boden lesbar bleiben.

Gestaltungsreferenzen für eigene Modelle sind AntWeb und das deutsche
Gartenbodenprofil. Für Texturproben und vereinfachte Vegetation kommen die
genannten CC0-Assets infrage. Übernommene Dateien werden mit Herkunft,
Lizenz und Bearbeitung im Repository dokumentiert.
[AntWeb](https://www.antweb.org/description.do?genus=lasius&rank=species&species=niger) ·
[Gartenbodenprofil](https://boden-des-jahres.de/wp-content/uploads/2017/01/Action-Soil-of-the-Year_2017.pdf) ·
[Forest Ground 04](https://polyhaven.com/a/forest_ground_04) ·
[Weed Plant 02](https://polyhaven.com/a/weed_plant_02)

## Ameisen und Beobachtung

- **Pose und Gang.** In `ant_instances.gd` Beine in zwei alternierende
  Dreiergruppen einteilen. Die Phase aus der bereits in Welteinheiten
  akkumulierten Wegstrecke und der körpergrößenabhängigen Schrittlänge
  berechnen. Das Standbein gleicht die Bewegung des Körpers relativ zur
  Stützebene aus. Nahe Füße werden am fachlich vorgegebenen Stützraum
  ausgerichtet. Kopfbewegung und Beinanimation nutzen beim Wechsel einer
  Handlung ausschließlich deren eigenen Fortschritt.
- **Grabung und Übergabe.** `inspect`, `brace`, `cut`, `load`, `haul` und
  `unload` steuern definierte Posen. Bei festem Transport teilen Ladung und
  Mandibeln denselben Ansatzpunkt im Modell. Lose Erde erscheint bei der
  Grabfront, getragene am Kopf und abgelagerte am Ziel. Der Wechsel dieser
  Zustände folgt dem Simulationsstand. Flüssigkeit wird bei der Aufnahme
  sichtbar und kann auf dem Rückweg über die bereits optionale
  Sozialmagen- oder Symbolansicht verfolgt werden. Für kurze Grabphasen im
  Demo eine Einzel-Tick-Funktion anbieten. Die fachliche
  `EARTHWORK_SPEED` bleibt dafür unverändert.
- **Stabile Detailstufen.** Die projizierte Größe entscheidet über den
  Detailgrad. Getrennte Schwellen beim Rein- und Rauszoomen verhindern
  flackernde Wechsel. Ein Budget begrenzt die Zahl detaillierter Tiere.
  Die ausgewählte sichtbare Ameise hat bei der Vergabe Vorrang. Bewegung,
  Fracht und Färbung bleiben in der Übersicht erkennbar.
- **Ameise auswählen.** `nest_scene.gd` projiziert dieselbe interpolierte
  Pose wie die Darstellung und berücksichtigt Kameraschnitt und sichtbare
  Verdeckung. Bei Überlappung gewinnt unter gleich gut passenden Treffern
  die nähere sichtbare Ameise. Einen Tap erst beim Loslassen auslösen und
  nach Ziehen oder Pinch verwerfen. `nest_game.gd` hält die fachliche ID beim
  Wechsel der Tätigkeit fest. Neustart und Laden setzen die Auswahl zurück.
- **Gezielte Abfrage.** `simulation_session.gd` erhält eine lesende Methode
  `read_ant_observation(ant_id)` mit einem kleinen Read Model unter
  `read_models/`. Beginn mit aktueller Handlung, Energie, Ladung und
  vorhandener individueller Grabentscheidung. Für die Historie nur das
  ausgewählte Tier pro Tick beobachten und Handlungswechsel und tatsächlich
  erfasste Entscheidungen mit Tick in einem begrenzten Anwendungspuffer
  halten. Grabfreigabe, Unterbrechung und Ablage später bei Bedarf an der
  fachlichen Entscheidung erfassen, wo heute teilweise nur globale Zähler
  vorliegen. Fehlende Gründe zeigen einen fehlenden Messwert. Bei
  Mehrfachticks bleibt die Historie vollständig für die beobachteten
  Übergänge. Die normale Kolonieabfrage wächst dadurch nicht pro Ameise.

## Einstellbare Parameter

Vorgeschlagene Startwerte dienen zum Vergleich in der Demo. Neue
Darstellungsvorgaben stehen in `src/application/config/formicarium_settings.gd`
und werden von der Composition Root an den Adapter übergeben. Dort stehen
engine-neutrale Zahlen, Farbangaben und Bezeichner. Godot-Materialien, Meshes
und Texturen bleiben im Adapter. Fachliche Grabparameter bleiben in
[construction_settings.gd](../src/application/config/construction_settings.gd).
Szenariowerte und Messdauer gehören zur jeweiligen Demo oder Testkonfiguration.

| Parameter | Startwert oder erste Variante | Woran wir die Änderung beurteilen |
| --- | --- | --- |
| `soil_horizon_depths`, `soil_blend_width`, `soil_grain_scale` | Übergänge aus der gewählten Referenz als relative Tiefen, weiche Übergänge über etwa 0,5–1 Zelle, zwei Körnungsskalen | Unregelmäßige erkennbare Schichten ohne sichtbare Wiederholung oder Blocknähte |
| `soil_relief_limit`, `excavation_recess` | Mit bestehender Größenordnung von etwa 0,15 bzw. 0,37 Zellkanten starten, Richtung und begrenzten Freiraum prüfen | Arbeitsfortschritt erkennbar, enge Passagen lesbar, Grenzpunkte benachbarter Blöcke identisch |
| `ambient_energy`, `key_light_energy`, `gallery_contact_strength` | Licht zunächst wie im Bestand bei 0,75 bzw. 0,9, Kontaktstärke separat abstimmen | Beine und Ladung auf hellem und dunklem Grund erkennbar |
| `vegetation_density`, `entrance_clearance_cells` | Ein kleines Pflanzenset für die Demo, mindestens eine Zelle Abstand zur Mündung | Oberfläche belebt, Eingang und Nahrung erreichbar und sichtbar |
| `stride_length_body_ratio`, `foot_lift_body_ratio` | Startversuch 0,65 bzw. 0,12 Körperlängen | Standfuß rutscht wenig, Lauf bei verschiedenen Größen und Tempi glaubwürdig |
| `detail_enter_px`, `detail_exit_px`, `max_detailed_ants` | Startversuch 28 bzw. 22 projizierte Pixel und 120 detaillierte Tiere | Kein Wechsel bei kleinen Zoomschwankungen, realer Aufwand in Überblick und Nahansicht |
| `pile_clod_limit`, `pile_size_per_mass` | Bis vier sichtbare Krümel um eine wachsende Grundform, Größe aus Masse ableiten | Wiederholte Ablagen bleiben sichtbar und Meshaufwand bleibt begrenzt |
| `tap_slop_px`, `observation_history_size` | 8 logische Pixel Bewegungstoleranz, bis 32 Einträge für das ausgewählte Tier | Die Auswahl reagiert zuverlässig auf Tap, Drag und Pinch. Alte Gründe sind als solche erkennbar. |
| `demo_seed`, `demo_focus_height`, `demo_start_tick_limit` | Seed 42, anfänglich etwa 2,2 Welteinheiten Kamerahöhe, maximal 7.000 Ticks Vorlauf | Dieselbe fachliche Ausgangsszene beginnt zuverlässig. Ein fehlender Starttreffer ist diagnostizierbar. |

Je Vergleich nur einen Parameter oder eine zusammengehörige Parametergruppe
ändern. Startzustand, Kameraposition, Anzeigegröße, Gerät, Buildstand und
Parameter protokollieren. Für Vorher-nachher-Vergleiche dieselbe Kamera zu
festen Ticks bei Grabfront, Ladung und Ablage aufnehmen. Den Ablauf zusätzlich
in Echtzeit ansehen, um rutschende Beine oder sprunghafte Übergänge zu erkennen.
Die Darstellungswerte sind Kalibrierungsannahmen.

## Inkremente und Abnahme

| Schritt | Änderung | Nachweis |
| --- | --- | --- |
| **1 · Reproduzierbare Grabdemo** | `start_earthworks_demo()` liefert ein explizites Ergebnis mit Starttick und fachlicher Ameisen-ID. Beim Verfolgen bleibt diese ID bis zum Ende der Arbeit stabil. `nest_game.gd` erhält Pause und Einzel-Tick in der Demo. Den Starter auch im Web über den vorhandenen Spieladapter zugänglich machen, sobald dort die Demo geprüft wird. | Unter Linux startet derselbe Seed am selben Tick zur selben Arbeit. Die Ameise lässt sich von der Grabfront bis zur Ablage verfolgen. |
| **2 · Sichtbarer Materialfluss** | Bodenshader, dezente Nahbeleuchtung, Grabposen, Mandibel-Anker und Aushubhaufen verbessern. Das erste Pflanzenmodell und sichtbare Quellenarten am Demoausschnitt anbinden. | In der Nahansicht sind Abtragen, Laden, Transport und Ablage ohne Marker unterscheidbar. Mesh-Tests prüfen Blocknähte, schmale Öffnungen und Teilabtrag ohne Öffnung. Der fachliche Endzustand ist bei verschiedenen Darstellungsprofilen identisch. |
| **3 · Individuelle Analyse** | Tippen, Auswahl, aktueller Zustandsauszug und kurze Historie ergänzen. Die bestehenden Ansichten für Pheromon, Sozialmagen und Nestbau weiterverwenden. | Eingabe- und Anwendungstests prüfen Auswahl, Reset und isolierte Ausgabedaten. In einer aufgezeichneten Grabung stimmen Phase, Ladung und Grund mit dem tatsächlich erfassten Vorgang überein. |
| **4 · Vergleichbare Versuche** | Die bestehenden Grabungsexperimente und Benchmarks um einen schlanken Headless-Treiber über die Anwendung ergänzen. Zuerst enger und großzügiger Bau sowie `SITE_FIDELITY` mit und ohne Verstärkung. Nahrungsausfall folgt, sobald es eine kontrollierte fachliche Änderung am Futterangebot gibt. | Je Versuchsvariante gleiche Laufdauer und gepaarte Seeds 17, 42 und 73. Ausgabe je Lauf mit Buildstand, Szenario, Seed, Anfangsparametern, Aushub pro Fenster, geöffneten Zellen, Reichweite und Unterbrechungen. Gleich konfigurierte Wiederholungen desselben Builds liefern dieselben fachlichen Werte. |

Die [Roadmap](ROADMAP.md#messprotokoll) definiert die Geräteabnahme. Der
[Benchmark](../tests/benchmarks/nest_3d_benchmark.gd) misst schon
Simulation, Geländenetze und Rendering. Für den Ausbau zusätzlich
Blockaufbau und Schnittaufbau, sichtbare Detailinstanzen, Framezeit p95
und Tick-Rückstand in Übersicht und Nahansicht festhalten. Unter Safari auf
dem iPhone SE 2020 denselben Demoabschnitt und die Standardlasten am
physischen Gerät prüfen. Das vorhandene Ziel bleibt im integrierten
1.000-Ameisen-Lauf durchschnittlich mindestens 30 FPS je Messfenster bei
stabilem Simulationstakt. Ein interner Desktopwert für den Meshaufbau gilt
als Vergleichswert für dieselbe Szene.

Voxel Tools wird erst interessant, wenn nach diesen Messungen das Meshing
bei größeren Bauten den Zielbereich begrenzt. Ein Vergleich würde dieselben
Blockdaten und Ansichten auf Linux und im Web verwenden. Änderungen an der
biologischen Grabgeschwindigkeit oder am Volumen wären eigene Versuche.
