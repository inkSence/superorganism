# Roadmap

Der spielbare Godot-Prototyp ist die Referenz. Als Nächstes sollen die
Bildqualität und die mobile Leistung mit Unity 6 verglichen werden.
Der [Versuchs- und Migrationsplan](UNITY_MIGRATION.md) beschreibt die
Abnahme vor einer möglichen Portierung.

## Räumlicher Bau

Der 3D-Testbau prüft zwei getrennte Gänge, einen zur Laufzeit gegrabenen
Verbindungsschacht, lokale Erdbilanz und den rekonstruierbaren Spielstand.
Danach folgen zusätzliche Grabstellen, weitere Futterplätze und
detailliertere biologische Regeln. Der Entwicklungsstand führt aktuelle
Tests und Messwerte. Der Git-Tag `last-2d` enthält die ursprünglichen
2D-Messungen und Versuche.
[ADR 0007](adr/0007-volumetric-nest.md) · [Entwicklungsstand](DEVELOPMENT_STATUS.md)

## Minimaler technischer Prototyp

Der räumliche Prototyp verbindet einen festen Simulationstakt von 20 Hz,
individuelle Ameisen mit lokalen Regeln, ein Pheromonfeld und getrennte
Lesedaten mit einem Querschnitt, Touch-Gesten und einem Benchmark. Der
lokale Benchmark misst Simulationszeit, Mesh-Aufbau und Bildzeit getrennt.
[Start und Prüfungen](TECHNOLOGY.md#prototyp-starten-und-prüfen)

### Messprotokoll

- Verwende je Laststufe auf Linux und dem iPhone dieselbe Karte, denselben Seed,
  dieselben Einstellungen und die gleiche Feldansicht. Zeige in der
  Standardansicht die gesamte Karte mit allen aktiven Ameisen. Protokolliere
  Geräte- und iOS-Version, Buildstand, Raster, aktive sowie sichtbare Ameisen.
- **Simulation:** Miss die Laufzeit pro Tick headless auf Linux. Erfasse in
  beiden integrierten Builds zusätzlich die Zeit des Simulationsschritts, die
  abgeschlossenen Ticks und ausstehende oder verworfene Schritte.
- **Darstellung:** Miss die Framezeiten bei angehaltener Simulation mit derselben
  Anzahl sichtbarer Ameisen und derselben Feldansicht. Miss anschließend die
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
| Fachliche Regeln | Ein Bewegungstest prüft die Körperfreiheit im begehbaren Volumen. Ein kontrollierter Feldtest weist positiven Eintrag nach und zeigt sinkende Konzentration, wenn am Testpunkt keine weitere Ablagerung stattfindet. |
| Reproduzierbarkeit und Grenzen | Zwei Headless-Läufe desselben Builds mit gleicher Konfiguration erzeugen nach 200 Ticks identische kanonische Ameisen- und Feldwerte. Tests benötigen keine Godot-Szene für die Domänenlogik. Veränderungen an ausgegebenen Lesedaten lassen den Kernzustand unverändert. |
| Start und Bedienung | Die Startkonfigurationen mit 100 und 1.000 Ameisen laufen als Linux-Build und als Godot-Webexport in Safari auf dem iPhone SE 2020. Im Querformat sind Szene und Steuerelemente sichtbar. Verschieben und Zoomen verändern die Ansicht, während die Population weiter simuliert wird. |
| Vorläufiges Leistungsziel | Safari erreicht mit 1.000 gleichzeitig aktiven, sichtbaren und individuell simulierten Ameisen im integrierten Lauf in jedem Messfenster durchschnittlich mindestens 30 FPS. Bei der Arbeitsannahme von 20 Hz liegen die abgeschlossenen Ticks höchstens einen Tick vom Soll des Messfensters entfernt. Es werden keine Schritte verworfen und der Tick-Rückstand wächst über die Messfenster nicht. |
| Auswertung | Für beide Laststufen gibt es Messwerte für Simulation und Darstellung. Wird das Geräteziel verfehlt, dokumentieren wir die erreichte Last und den gemessenen Engpass. Das Ergebnis bleibt Grundlage für die Entscheidung über die nächste Etappe. |

## Erster spielbarer Prototyp

Das spielbare Szenario verbindet Nahrungssuche, Transport, individuellen
Energieverbrauch, Pheromone und Nachwuchs. Der Spieler wählt Verhalten und
Körperbau, beobachtet die Versorgung und kann den aktuellen Zustand lokal
speichern. Der aktuelle Testbau gibt das Öffnen des zweiten Schachts als Ziel
vor. Das Wachstums- und Versorgungsziel gehört zum geplanten spielbaren Szenario. Die Umsetzung konnte parallel zur ausstehenden
physischen iPhone-Abnahme weiterlaufen.
[Spieldesign](GAME_DESIGN.md#erster-spielbarer-prototyp)

## Unverbindliche Perspektiven

Ein visueller Verhaltenseditor, genetische Modelle, dynamisches Graben,
zusätzliche Umweltfelder oder Kolonien, detailliertere Ameisenkörper, größere
Populationen, mehrere Spielstände und ein nativer iOS-Build kommen bei
konkretem Bedarf infrage. Ihr Umfang ergibt sich aus dem Spielerlebnis und
den gemessenen Grenzen. [Offene Fragen](OPEN_QUESTIONS.md)
