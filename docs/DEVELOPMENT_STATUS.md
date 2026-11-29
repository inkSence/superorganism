# Entwicklungsstand

## Aktuell · Räumlicher Testbau

- Der Standardstart öffnet eine spielbare 3D-Kolonie. Oberer und unterer Gang
  bleiben getrennt, bis Arbeiterinnen nach **Schacht graben** zwei Erdblöcke
  lösen. Der offene Schacht ist begehbar und der Erdaushub wird zur Brutkammer
  getragen. Schnitt, Rotation, Verschieben, Zoom und Pheromonansicht sind
  verfügbar. **Zur 2D-Kolonie** öffnet die bisherige Version.
- Der Testbau hat 20 × 10 × 18 Domänenzellen, in Blöcke mit bis zu 6 Zellen
  Kantenlänge geteilt. Jede Zellfläche erhält in der Darstellung acht
  Dreiecke und begrenztes Relief. Eine Grabung erzeugt nur betroffene
  Block-Meshes neu. Der gesonderte 3D-Spielstand enthält Änderungen und
  fachlichen Zustand. Beim Laden entsteht die Geometrie daraus neu.
- Arbeiterinnen sammeln Nektar, Honigtau und Insektenstücke. Zielreize und
  Kontakte sind lokal. Tests mit den Seeds 17, 42 und 73 beobachteten bei
  1.500 Ticks 87/92/98 gelieferte Einheiten, 21/24/29 direkte Zuckertransfers
  und 2/5/12 neu geschlüpfte Arbeiterinnen. Geprüft sind geschlossene und
  offene Verbindung, Duftdiffusion, Körperfreiheit, Erdebilanz, gemeinsame
  Mesh-Ränder und deterministisches Fortsetzen nach dem Laden.
- 16 Headless-Tests, die strikten Biologieexperimente und der bisherige
  Technikbenchmark bestanden. Der normale 3D-Einstieg lief mit dem
  Linux-Grafiktreiber. Der Webexport lief in Chromium mit Schachtgrabung,
  Zwei-Finger-Zoom sowie Speichern und Laden über IndexedDB.
- Im 3D-Headless-Benchmark auf Linux brauchte ein Tick mit 1.000 Arbeiterinnen
  im 95. Perzentil 10,7 bis 11,2 ms. Der Mesh-Neuaufbau nach einer Grabung
  dauerte je nach Test 4,5 bis 8,1 ms ohne Renderzeit.
- Im dreisekündigen Linux-Grafikvergleich bei 960 × 540 auf Intel UHD 620
  stieg die Rate bei 1.000 Arbeiterinnen mit vereinfachten Modellen in der
  Übersicht von 26,5 auf 85,9 FPS. Im optimierten Lauf lag die Bildzeit im
  95. Perzentil bei 27,6 ms, und alle 60 geplanten Ticks wurden verarbeitet.
  Der dokumentierte Grafikbenchmark wiederholte den optimierten Lauf mit
  88,3 FPS und 25,8 ms im 95. Perzentil.
  Die Nahansicht kleiner Gruppen verwendet weiterhin gegliederte Modelle.
  Die Abnahme auf dem iPhone SE 2020 ist ein eigener Messlauf.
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
