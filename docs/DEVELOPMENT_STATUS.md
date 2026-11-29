# Entwicklungsstand

## Aktuell · Räumlicher Bau im Seitenquerschnitt

- Unter dem 3D-Querschnitt lassen sich die natürliche Ansicht, verstärkte
  Pheromonspuren, farbige Tätigkeitsringe und der Füllstand des Sozialmagens
  auswählen. Der Spurenschalter und die standardmäßig ausgeschalteten
  Futtersymbole lassen sich unabhängig von der Ansicht schalten.
  `nest_3d_game`, `nest_3d`, `colony_view` und `colony_game` sind
  bestanden. Tätigkeitsringe, Sozialmagen und Futtersymbole wurden im
  Linux-Spiel bei 960 × 540 geprüft.
- Die 3D-Seitenleiste übernimmt die Gestaltung von **Kolonieziel**,
  **Verhalten** und **Körperbau** aus der 2D-Kolonie. Der Balken zeigt
  die ausgegrabenen Abschnitte des zweiten Schachts. Die Beschreibungen
  unter den Auswahllisten erklären die aktuell gewählten Einstellungen.
  `nest_3d_game`, `colony_view` und `colony_game` sind bestanden.
  Die Seitenleiste wurde im Linux-Spiel bei 960 × 540 geprüft.
- Über dem 3D-Querschnitt stehen sechs Kacheln für Arbeiterinnen,
  Zuckervorrat, Brut, Eiweißvorrat, Futterweitergaben und geschlüpfte
  Arbeiterinnen. `nest_3d_game` prüft die Werte und die Position aller
  sechs Kacheln. Die Reihe wurde im Linux-Spiel bei 960 × 540 geprüft.
  In der 2D-Kolonie heißt die kumulierte Zuckermenge bei der Rückkehr
  ins Nest **Zucker eingetragen**.
- Nektar, Honigtau, Insekt und Pheromonspur stehen mit Farbmarken unten
  links unter dem 3D-Querschnitt. Der Schalter für die Spur sitzt direkt
  neben ihrem Legendeneintrag. Der Test `nest_3d_game` prüft Position und
  Funktion. Das Ein- und Ausschalten per Klick wurde im Linux-Spiel
  bei 960 × 540 geprüft.
- Der Standardbau hat 40 × 20 × 10 Domänenzellen bei gleicher Ausdehnung.
  Jede Zelle hat die halbe Kantenlänge des früheren Standardrasters. Sechs
  begehbare Tiefenzellen liegen zwischen Vorder- und Rückwand. Die
  orthografische Kamera zeigt schmale Gänge, höhere Kammern und die
  beschatteten Innenkanten der Öffnungen.
  Die Gräser, Blüten und Blattlauspflanzen der bisherigen Ansicht stehen
  wieder an der Oberfläche. Futtervorräte erscheinen am tatsächlichen
  Sammelort an der Pflanze, als farbiger Tropfen oder als Insektenkörper.
  Ziehen verschiebt den Ausschnitt, Mausrad oder Pinch zoomt.
  **Schacht** und **Brut** öffnen Nahansichten.
- Ein durchgehender, im Querschnitt sichtbarer Gang verbindet den
  unteren Startbereich mit der oberen Ebene und der Oberfläche.
  **Schacht graben** öffnet eine zweite Verbindung zwischen den
  Ebenen in vier einzelnen Schritten. Bestehende Wege bleiben auch nach
  dem Aushub begehbar.
  Die Domäne behält Tiefenbewegung, Kollisionen und lokale
  Diffusion. Die Darstellung unterteilt die Zellflächen in feinere
  Dreiecke und aktualisiert nur die betroffenen Gelände-Meshes.
- Die **Pheromonspur** ist im 3D-Querschnitt standardmäßig sichtbar und
  abschaltbar. Benachbarte Konzentrationswerte gehen weich ineinander
  über. Die Anzeige respektiert die Schnitttiefe. Ein Neustart leert
  die Anzeige. Die 3D-Tests prüfen den Schalter, Helligkeitsunterschiede
  und die Darstellung am Tiefenschnitt. Die Anzeige wurde im laufenden
  Linux-Spiel und im Chromium-Webexport ein- und ausgeschaltet.
- Die Arbeiterinnen folgen zwischen den Wegpunkten gekrümmten Bahnen.
  Laufspuren variieren individuell. Auf kurzen Verbindungen verteilen sich
  die Schritte gleichmäßig über die Ticks. An der Schachtkante zeigen die
  tatsächliche Bewegung und die Körperausrichtung schräge Zwischenwinkel.
  Der Regressionstest prüft diese Winkel, den freien Raum im Schacht und
  das Wiederherstellen einer laufenden Bewegung.
- Frühere 3D-Spielstände laden ihr ursprüngliches Raster samt Geometrie.
  Das tiefe Layout hat weiterhin einen Tiefenregler. **Neustart** öffnet den neuen
  Bau mit schmalen Gängen und Kammern. **Zur 2D-Kolonie** führt zur
  bisherigen 2D-Version.
- Im neuen Startbau erreichten Arbeiterinnen für die Seeds 17, 42 und 73
  ohne Grabung in Tick 196/63/131 zum ersten Mal die Oberfläche. Honigtau
  erreichte den unteren Gang in Tick 255/108/220. Die Tests prüfen den
  Rückweg, Körperfreiheit, das Öffnen einzelner Zellen, die Erdbilanz
  und ältere Spielstände.
- Alle 16 Headless-Tests bestanden. Der feinere
  Querschnitt und der ausgegrabene Schacht wurden im laufenden Linux-Spiel
  geprüft. Der Linux-Export startet. In Chromium bestanden Webstart, Grabung,
  Zwei-Finger-Zoom sowie Speichern und Laden.
- Im Headless-Benchmark über 360 Ticks lag p95 bei 8,3 ms für 100 und
  31,4 ms für 1.000 Arbeiterinnen. Der höchste Einzelwert bei 1.000
  Arbeiterinnen lag bei 73,6 ms gegen ein Tickbudget von 50 ms. Mit dem
  vorherigen Raster lag p95 bei 19,0–19,1 ms. Die Simulation verwendet
  Sichtlinien, begehbare Kanten und Nachbarn für die Diffusion bis zur
  nächsten Geländeänderung wieder. Lokale Bewegungsreize werden pro
  Zelle und Tick einmal berechnet.
- Das Linux-Grafikergebnis von 61,5 FPS mit 1.000 Arbeiterinnen auf
  Intel UHD 620 gilt für das vorherige Raster bei 960 × 540. Die Abnahme
  des feineren Baus in Safari auf dem iPhone SE 2020 steht aus.
  [Messaufrufe](TECHNOLOGY.md#prototyp-starten-und-prüfen)

## Bisheriger Querschnitt · 2D

Neue Kolonien starten mit 384 × 192 Geländezellen bei gleicher
Kartengröße. Arbeiterinnen lenken frei durch die Tunnel und können auf
bekannten Wegen Wegpunkte überspringen. Die Simulation prüft den gesamten
Bewegungsabschnitt auf Körperfreiheit. Direkte Kontakte wie Trinken und
Futterweitergabe berücksichtigen Reichweite und trennendes Erdreich.
Grabungen lösen schmale Streifen. Pheromone nutzen ein separates Feld
mit 96 × 48 Zellen.
Nektar und Honigtau liefern Zucker.
Die Naturansicht zeichnet auch schwache Pheromonspuren sichtbar in Mint.
Arbeiterinnen tragen Insektenstücke getrennt vom Zucker im Sozialmagen.
Larven wachsen nach lokaler Eiweißfütterung weiter. Ältere Spielstände
behalten ihre Karte. Arbeiterinnen auf der Mikrozellenkarte beenden beim
Laden den begonnenen Wegabschnitt und wechseln dann zur freien Bewegung.
[Spielregeln](GAME_DESIGN.md) · [Biologiemodell](BIOLOGY.md)

In der Naturansicht sind die Futterquellen als Blüten, Pflanzen mit
Blattläusen und tote Fluginsekten erkennbar. Die Ameisen haben eine
gegliederte Silhouette mit animierten Beinen und Fühlern. Exakte Vorräte
zeigt das Spiel in den Analyseansichten und beim Heranzoomen.

Das Erdprofil zeigt einen durchwurzelten Humushorizont, einen erdig-braunen
Unterboden und verwittertes Gesteinsmaterial. Eine unregelmäßige Bodentextur
und schattierte Gangränder geben dem Querschnitt Tiefe. Die sichtbaren
Öffnungen folgen der Simulationsmaske.

Wenn eine Arbeiterin Honigtau aufnimmt, richtet die Darstellung ihre
Mundpartie zum Tropfen aus. Die Quelle leuchtet kurz auf. Beim
Spielstandwechsel werden frühere Markierungen zurückgesetzt.

Die Darstellung ordnet Brutstadien und Erdlast ihrer tatsächlichen
Trägerin zu. Brut, Erdkrümel und Insektenstücke bleiben beim Laufen
vor den Mandibeln sichtbar und drehen sich mit der Arbeiterin.

Ein kleiner Tropfen an den Mandibeln zeigt flüssiges Futter auf dem
Rückweg. Die großen Übersichtssymbole sind in der Spielszene konfigurierbar
und standardmäßig ausgeschaltet.
Nektar und Honigtau verwenden die Farbtöne der Legende. Der Integrationstest
prüft die Zuordnung zur Sammelquelle bei beiden Arten und nach dem Laden.
Beide Farben wurden im Linux-Spiel in der Nahansicht geprüft.

## Verifikation

- Die Seeds 17, 42 und 73 erreichten mit freier Bewegung das Versorgungsziel,
  fütterten Larven und erweiterten das Nest. In den ersten 600 Ticks lagen
  je Seed 4.383 bis 4.457 Bewegungsabschnitte zwischen den früheren
  Rasterrichtungen. Die Tests prüfen Körperfreiheit entlang jedes
  Schritts, Übereinstimmung von Blick- und Bewegungsrichtung, Futterkontakt
  aus der Nachbarzelle und Fortsetzung nach dem Laden. Die 14 Headless-Suiten,
  die strikten Biologieexperimente und der separate Technikbenchmark liefen
  durch. Der Linux-Export startete, die Nahansicht lief im Linux-Spiel,
  und der Webexport bestand den Chromium-Test mit Zwei-Finger-Zoom.
- Im direkten Linux-Headless-Vergleich der Mikrozellenkolonie über die
  ersten 1.000 Ticks lagen die drei Seed-Mittel bei 1,94–2,08 ms pro Tick.
  Die Vorversion lag bei 2,36–2,56 ms. Die Werte umfassen die Simulation
  der spielbaren Startkolonie. iPhone-Leistung und Safari-Kompatibilität
  stehen weiterhin zur Prüfung auf dem Gerät aus.
- Das Mikroraster wurde im laufenden Linux-Spiel und über Zwei-Finger-Zoom
  im Chromium-Webexport geprüft. Die Seeds 17, 42 und 73 erreichten das
  Versorgungsziel, fütterten Larven und bestanden den Speichertest nach
  einer Wandgrabung. Im Standardlauf lag die erste Futteraufnahme bei
  Tick 165 statt 161 und die erste Heimkehr mit Futter bei 348 statt 315.
  Über die ersten 1.000 Ticks dauerte ein Simulationsschritt im Linux-
  Headless-Kurzlauf im Mittel 2,49 ms gegenüber 1,60 ms auf der alten
  Karte. Die Leistung in Safari auf dem iPhone steht aus.
- Im Linux-Spielfenster wurden beide Rückwegmarkierungen bei Tick 939
  der Standardkolonie gleichzeitig in der Gesamtansicht geprüft.
  Arbeiterinnen- und Ansichtstest prüfen Aufnahme, Rückweg, Unterbrechung
  und Ankunft. Spielablauf, Spielstände und die feine Kolonie bestanden.
- Im Linux-Spielfenster wurden echte Transporte von Ei, Erdkrümel und
  Insektenstück in der Gesamtansicht und im Nahzoom geprüft. Ansichts-
  und Grabungstests prüfen die Zuordnung der Last und ihren Wechsel beim
  Ablegen. Der Spielstandtest prüft die wiederaufgenommene Simulation.
- In den Seeds 17, 42 und 73 wurde Honigtau erstmals bei Tick 155, 384 und
  149 aufgenommen. Die erste Rückkehr mit Honigtau im Sozialmagen folgte
  bei Tick 336, 661 und 316. Der Linux-Renderer zeigte die Trinkpose in
  der Standardkolonie bei Tick 387. Sechs Headless-Suiten zu Arbeiterinnen,
  Ansicht, Spielablauf, Spielständen, Ernährung und feiner Kolonie bestanden.
- Der Kamera- und Ansichtstest prüft die Verankerung des Erdprofils und die
  Wiederverwendung der Gangmaske beim Zoomen und Verschieben. Die Tests für
  Spielintegration, feines Gelände, Grabung und Kolonie bestanden. Die
  neue Bodendarstellung lief im Linux-Export und im Webexport in Chromium
  mit Zwei-Finger-Zoom.
- Die Ameisen und Futterquellen wurden in der Chromium-Übersicht und nach
  Zwei-Finger-Zoom an der Oberfläche und in der Nestkammer geprüft.
  Der Linux-Export startete mit dem Compatibility-Renderer. Ansichts- und
  Spielintegrationstests sowie die Tests der feinen Kolonie und der Ernährung
  liefen erfolgreich.
- Dreizehn Headless-Suiten unter Godot 4.7.2 prüfen Simulation, Ansichten, lokale
  Biologie, Geometrie, Spielstand und Hauptszene. Der Integrationstest prüft
  die Erdbilanz je Tick und speichert während Bruttransport, Graben und
  Erdtransport. Nach dem Laden läuft der Zustand wie im Original weiter.
- In der feinen Kolonie erreichten die Seeds 17, 42 und 73 das Ziel bei
  Tick 3.903, 2.919 und 3.748. Nach dem Versiegen des Nektars sank der
  Honigtauvorrat an 57, 71 und 55 Ticks. Bis Tick 4.200 erhielten Larven
  5, 10 und 5 Eiweißeinheiten. Speichern während des Insektentransports
  bewahrte Karte, Futterbestand und Simulationsverlauf.
- Die geglätteten Gangkonturen werden nach Geländeänderungen neu berechnet.
  Der Headless-Kurzlauf maß etwa 17 ms pro Neuberechnung. Der Ansichtstest
  prüft, dass geschlossene Zellen auch nach dem Glätten sichtbar geschlossen bleiben.
- Strenge biologische Experimente des vorherigen Szenarios über 2.400 Ticks
  mit den Seeds 17, 42 und 73 bestanden. Erste Futteraufnahme bei Tick 78, 75
  und 75. Nach Erschöpfung
  der nahen Quelle wurde an der entfernten Quelle an 106, 97 und 79 Ticks ein
  Bestandsrückgang gemessen. Die Läufe zählten 122, 107 und 96
  Futterübergaben und erreichten das Versorgungsziel.
- Im Kontrollversuch brauchten erfahrene Tiere fünf Ticks für den richtigen
  Abzweig. Unerfahrene erreichten ihn im Fenster von 80 Ticks nicht. Volle
  Sozialmägen lösten im direkten Vergleich keinen Abmarsch aus, leere drei.
- In den 2.000-Tick-Läufen der drei Seeds schlüpften 14, 11 und 9
  Arbeiterinnen. Die Kolonien öffneten je zwei Zellen und legten ebenso
  viele Erdteilchen ab. Der unabhängige Review verglich außerdem 1.994
  Zwischenstände aus sechs Seeds mit dem fortlaufenden Spiel und prüfte die
  Migration eines Spielstands aus der vorherigen Naturversion. Ein
  Altspielstand aus der Zeit vor der Versorgungskrise lieferte nach
  120 weiteren Ticks die unveränderten Vergleichswerte.
- Neue Naturspielstände kennzeichnen ihre Nestdaten mit einer internen
  Version. Fehlende Nestdaten bei Grabung, Pflege oder Transport werden
  abgewiesen. Für die Migration wurde ein echter Spielstand aus der
  Naturversion vor Königin und Nestbau erneut geladen. Die Larve behielt
  Identität und Alter.
- Die feine Karte wurde im Linux-Release und in Chromium geöffnet. Im
  lokalen Webexport wurden Zwei-Finger-Zoom, simulierte Hintergrundwechsel,
  IndexedDB-Speicherung und Laden nach dem Neuladen der Seite geprüft.
  Der ursprüngliche Linux-Techniktest erreichte 59,2 FPS bei 1.000 Ameisen
  im Kurzlauf.
  [Benchmark-Protokoll](ROADMAP.md#messprotokoll)

## Vergleich der Spielereingriffe

Auf der früheren Karte erhöhte ein Wechsel von **Ausgewogen** zu
**Spur folgen** direkt nach dem Versiegen bei Tick 2.400 die Zahl der Arbeiterinnen von
30/26/21 auf 31/28/24. **Heimgebracht** stieg von 121/106/91 auf
129/113/100 (Seeds 17, 42 und 73). Ein dauerhafter Wechsel zu
**Erkunden** oder ein Wechsel zur **Trägerin** zum selben Zeitpunkt
verbesserte in diesen Läufen die Zahl der Arbeiterinnen nicht. Der
Vergleich prüft drei feste Seeds mit denselben Startbedingungen je
Intervention. Ob Spielende die Signale intuitiv deuten, bleibt offen.

## Offene Prüfungen

- Safari-Start des 3D-Webexports, Touch, Hintergrundwechsel, lokale
  Persistenz und das Bildratenziel von 1.000 Ameisen bei mindestens 30 FPS
  stehen auf dem physischen iPhone SE 2020 zur Abnahme aus.
- Der räumliche Testbau besitzt eine vorgegebene Grabstelle und vereinfachte
  Bewegungs- und Ernährungsregeln. Der Ausbau um weitere Grabstellen und
  die Übertragung der detaillierten 2D-Regeln stehen noch aus.

## Nächster Schritt

Den 3D-Bau in Safari auf dem Referenzgerät prüfen. Unabhängig davon den
Ausbau auf weitere Grabstellen und die Wege zu Futter an der Oberfläche
vorbereiten. [3D-Entscheidung](adr/0007-volumetric-nest.md)
