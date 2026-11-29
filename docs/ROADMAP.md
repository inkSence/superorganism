# Roadmap

1. Die Konzeption abschließen und die Umsetzung des technischen Prototyps freigeben.
2. Architektur, Browser-Kompatibilität und Performance am technischen Prototyp prüfen.
3. Auf Basis der Ergebnisse den ersten spielbaren Prototyp ausarbeiten.

## Wechsel auf den räumlichen Bau

Der 3D-Testbau prüft zwei getrennte Gänge, einen zur Laufzeit gegrabenen
Verbindungsschacht, lokale Erdbilanz und den rekonstruierbaren Spielstand.
Danach folgen zusätzliche Grabstellen und Futterplätze an einer Oberfläche
sowie die schrittweise Übertragung der detaillierten 2D-Regeln. Die
ursprünglichen Messungen unten beziehen sich auf 2D. In 3D werden
Simulationszeit, Mesh-Neuaufbau und integrierte Bildzeit getrennt gemessen.
Die Abnahme auf dem iPhone SE 2020 bleibt ein eigener Meilenstein.
[ADR 0007](adr/0007-volumetric-nest.md) · [Entwicklungsstand](DEVELOPMENT_STATUS.md)


## Entwicklungsstand

Der fortlaufende Stand der ersten spielbaren Version, ihre Tests und offene
Prüfungen stehen in [DEVELOPMENT_STATUS.md](DEVELOPMENT_STATUS.md).

- Die Umsetzung ist freigegeben. Domänenkern, fester Takt, getrennte Lesedaten,
  Godot-Ansicht, Touch-Gesten und Messprotokoll sind implementiert. Das
  unabhängige Review ist nach Behebung der blockierenden Befunde abgeschlossen.
- Unter Godot 4.7.2 sind die Headless-Tests für Simulation, Takt und Ansicht
  bestanden. Linux- und Web-Release wurden gebaut. Der Linux-Release ist mit dem
  Compatibility-Renderer grafisch gestartet. Der Web-Release startete auf einem
  lokalen Testserver in Chromium. Die Geräteabnahme erfolgt separat in Safari.
- Der isolierte Linux-Benchmark für 1.000 Ameisen mit Seed 42 und 128 × 128 Zellen
  ergab über drei Fenster 3,50–3,55 ms mittlere Tickzeit und 3,92–4,22 ms am
  95. Perzentil. Das ist die Messung des Kerns ohne Rendering.
- Ein grafischer Linux-Kurztest über je vier Sekunden prüfte 100 und 1.000
  sichtbare Ameisen in beiden Modi. Bei 1.000 Ameisen erreichte der integrierte
  Lauf 59,2 FPS im Mittel bei 80 Ticks und ohne Rückstand. Die isolierte
  Darstellung erreichte 60,0 FPS. Das 95. Perzentil der Framezeit betrug
  22,5 ms beziehungsweise 17,5 ms.
- Die physische iPhone-Abnahme für Touch, Safari-Lebenszyklus und das
  Leistungsziel ist offen. Der Workflow für den Nachweis steht im
  [Messprotokoll](#messprotokoll).

## Minimaler technischer Prototyp

Der Prototyp prüft die technische Tragfähigkeit. Die folgenden Arbeitsannahmen
dienen einem reproduzierbaren Messaufbau und legen keine Spielregeln für das
Produkt fest.

### Implementierungsplan nach Freigabe

| Schritt | Konkretes Ergebnis |
| --- | --- |
| 1. Toolchain prüfen | Godot-4-Patchversion und passende Exportvorlagen festlegen. Eine leere Compatibility-Szene unter Linux starten und als Webexport im Querformat auf dem iPhone SE 2020 laden. Der Single-Thread-Export ist die vorgeschlagene Startkonfiguration. |
| 2. Kleinen Domänenkern bauen | Eine feste 2D-Testfläche mit einem Pheromonraster von 128 × 128 Zellen als Messvorschlag. Jede Ameise hat eine stabile ID, eine Position und eine eigene Bewegungsrichtung als minimalen Zustand. Sie tastet ihre aktuelle Rasterzelle und deren unmittelbare Nachbarn ab und bevorzugt eine stärkere Spur in ihrer Nähe. Ohne stärkere Spur bewegt sie sich nach einer einfachen, mit Seed reproduzierbaren Regel weiter. Am Kartenrand ändert sie ihre Richtung innerhalb der Karte. |
| 3. Feld und Zeitschritte ergänzen | Pro Tick nehmen alle Ameisen den Feldzustand zu Beginn des Schritts wahr. Nach der Bewegung baut das Feld einen festgelegten Anteil seiner bisherigen Konzentration ab und nimmt die neuen Spuren auf. Derselbe Takt läuft zunächst mit 20 Schritten pro Sekunde. Diffusion bleibt eine spätere Option. |
| 4. Architektur durchgängig prüfen | Ein Application Service startet das Szenario mit Seed und Population, steuert den Takt und liefert Lesedaten. Eine explizite Composition Root verdrahtet Headless-Treiber und Godot-Adapter für den jeweiligen Lauf. Prüfe lokale Wahrnehmung, Bewegung am Kartenrand, Pheromonabbau, Reproduzierbarkeit und Isolation der Lesedaten automatisiert. |
| 5. Minimale Anzeige anschließen | Zeige Weltbegrenzung, Ameisenmarker und eine einfache Feldansicht. Die Kamera lässt sich per Touch verschieben und mit einer Zwei-Finger-Geste zoomen. Seed und Populationsgröße sind vor dem Lauf konfigurierbar. Dieselbe Anzeige dient dem Linux- und dem Webexport. |
| 6. Messen und auswerten | Miss die isolierte Simulation, die Darstellung und den integrierten Release-Build. Ein Lauf mit 100 Ameisen prüft den Grundbetrieb. Für 1.000 Ameisen gilt das vorläufige Geräteziel unten. Halte Ergebnisse und Engpässe fest, bevor du optimierst. |

Zum folgenden spielbaren Prototyp gehören Versorgung, Entwicklung,
Fortpflanzung und vom Spieler veränderbare Regeln und Körpermerkmale.
Ein Verhaltenseditor und eine native iOS-App sind
[unverbindliche Perspektiven](#unverbindliche-perspektiven).

### Messprotokoll

- Verwende je Laststufe auf Linux und dem iPhone dieselbe Karte, denselben Seed,
  dieselben Einstellungen und die gleiche Feldansicht. Zeige in der
  Standardansicht die gesamte Karte mit allen aktiven Ameisen. Protokolliere
  Geräte- und iOS-Version, Buildstand, Raster, aktive sowie sichtbare Ameisen.
- **Simulation:** Miss die Laufzeit pro Tick headless auf Linux. Erfasse in
  beiden integrierten Builds zusätzlich die Zeit des Simulationsschritts, die
  abgeschlossenen Ticks und ausstehende oder verworfene Schritte.
- **Darstellung:** Miss die Framezeiten bei angehaltener Simulation mit derselben
  Anzahl sichtbarer Marker und derselben Feldansicht. Miss anschließend die
  Framezeiten des integrierten Laufs. Die Differenz ist ein Vergleichswert und
  keine direkte Messung der GPU-Zeit.
- **Wiederholung:** Nach 30 Sekunden Aufwärmen drei Messfenster zu je 60 Sekunden
  im Vordergrund erfassen. Mittlere FPS aus Framezahl und Laufzeit berechnen
  und das 95. Perzentil der Frame- und Tickzeiten berichten. Touch und Rückkehr
  aus dem Hintergrund separat prüfen, damit Pausen die Vergleichswerte nicht
  verfälschen.

### Akzeptanzkriterien

| Kriterium | Nachweis |
| --- | --- |
| Individuelle Simulation | Zwei Ameisen mit verschiedenen Anfangszuständen liefern unabhängige Positions- und Richtungswerte. Ein Reiz in einer benachbarten Zelle beeinflusst die Richtung. Ein Reiz außerhalb des Wahrnehmungsbereichs ändert die nächste Entscheidung bei gleichem Zustand nicht. |
| Fachliche Regeln | Ein Test am Kartenrand hält die Position innerhalb der Fläche. Ein kontrollierter Feldtest weist positiven Eintrag nach und zeigt sinkende Konzentration, wenn am Testpunkt keine weitere Ablagerung stattfindet. |
| Reproduzierbarkeit und Grenzen | Zwei Headless-Läufe desselben Builds mit gleicher Konfiguration erzeugen nach 200 Ticks identische kanonische Ameisen- und Feldwerte. Tests benötigen keine Godot-Szene für die Domänenlogik. Veränderungen an ausgegebenen Lesedaten lassen den Kernzustand unverändert. |
| Start und Bedienung | Die Startkonfigurationen mit 100 und 1.000 Ameisen laufen als Linux-Build und als Godot-Webexport in Safari auf dem iPhone SE 2020. Im Querformat sind Szene und Steuerelemente sichtbar. Verschieben und Zoomen verändern die Ansicht, während die Population weiter simuliert wird. |
| Vorläufiges Leistungsziel | Safari erreicht mit 1.000 gleichzeitig aktiven, sichtbaren und individuell simulierten Ameisen im integrierten Lauf in jedem Messfenster durchschnittlich mindestens 30 FPS. Bei der Arbeitsannahme von 20 Hz liegen die abgeschlossenen Ticks höchstens einen Tick vom Soll des Messfensters entfernt. Es werden keine Schritte verworfen und der Tick-Rückstand wächst über die Messfenster nicht. |
| Auswertung | Für beide Laststufen gibt es Messwerte für Simulation und Darstellung. Wird das Geräteziel verfehlt, dokumentieren wir die erreichte Last und den gemessenen Engpass. Das Ergebnis bleibt Grundlage für die Entscheidung über die nächste Etappe. |

## Erster spielbarer Prototyp

Das spielbare Szenario verbindet Nahrungssuche, Transport, individuellen
Energieverbrauch, Pheromone und Nachwuchs. Der Spieler wählt Verhalten und
Körperbau, beobachtet das Wachstums- und Versorgungsziel und kann den aktuellen
Zustand lokal speichern. Die Umsetzung konnte parallel zur ausstehenden
physischen iPhone-Abnahme weiterlaufen.
[Spieldesign](GAME_DESIGN.md#erster-spielbarer-prototyp)

## Unverbindliche Perspektiven

Ein visueller Verhaltenseditor, genetische Modelle, dynamisches Graben,
zusätzliche Umweltfelder oder Kolonien, detaillierte 2.5D-Körper, größere
Populationen, mehrere Spielstände und ein nativer iOS-Build kommen bei
konkretem Bedarf infrage. Ihr Umfang ergibt sich aus dem Spielerlebnis und
den gemessenen Grenzen. [Offene Fragen](OPEN_QUESTIONS.md)
