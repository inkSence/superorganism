# Entwicklungsstand

## Aktuell

Die erste spielbare Version startet in der Kolonieansicht. **Techniktest**
öffnet den bisherigen Lastaufbau mit 100 oder 1.000 individuellen Ameisen
und kehrt zur laufenden Kolonie zurück. Godot 4.7.2 und die passenden
Exportvorlagen erzeugen Linux- und Web-Builds. [Startbefehle](TECHNOLOGY.md#prototyp-starten-und-prüfen)

## Erreichte Meilensteine

- Der technische Prototyp unterstützt lokale Wahrnehmung, Pheromonfeld,
  Touch-Kamera und getrennte Messungen von Simulation und Darstellung.
- Die spielbare Kolonie verbindet Nahrungstransport, Energie, Pheromone und
  individuelle Aufzucht. Die drei Verhaltensoptionen wirken sofort. Der Körperbau
  gilt ab neu begonnener Brut und verändert Traglast, Tempo und Aufwand.
- Das erste Ziel verlangt 18 Arbeiterinnen und einen Vorrat von 22 über sechs
  Simulationssekunden. Seed 42 erreicht mit den Standardeinstellungen das Ziel
  bei Tick 647 (etwa 32 Sekunden), mit 32 Arbeiterinnen, Vorrat 34 und 126
  gelieferten Einheiten. Die Kolonie läuft danach weiter.
- Ein versionierter lokaler Spielstand erhält einschließlich Zufallszustand
  die vollständige Kolonie. Version, Datenlänge und Domänenzustand werden vor
  dem Laden geprüft.

## Tatsächlich ausgeführte Tests und Benchmarks

- Sechs Headless-Suiten mit Godot 4.7.2 bestanden. Sie prüfen den technischen
  Prototyp, die Koloniedomäne, beide Ansichten einschließlich simuliertem Touch,
  die Integration der Hauptszene sowie Speichern, Laden und deterministische
  Fortsetzung. Der unabhängige Reviewer prüfte zusätzlich Eingabeaktionen im
  Viewport und den Erhalt eines gültigen Spielstands bei erzwungenem Schreibabbruch.
- Linux-Release grafisch gestartet. Web-Release in lokalem Chromium gestartet.
  Der Start in einem simuliert ausgeblendeten Tab und der Wechsel in den
  Hintergrund halten den Spielzustand an. Die Rückkehr setzt ihn fort. Ein
  über die Oberfläche gespeicherter Spielstand blieb nach dem Seitenreload in
  IndexedDB, ließ sich laden und lief bis zum sichtbaren Kolonieziel weiter.
- Der technische Linux-Benchmark mit 1.000 Ameisen war bereits vor dem Ausbau
  grafisch bei 59,2 FPS im Kurzlauf und ohne Tick-Rückstand geprüft. Der aktuelle
  isolierte Kurzbenchmark der technischen Szene lieferte erneut 200 Messticks
  für beide Laststufen. Bei 1.000 Ameisen lag er im Mittel bei 3,72 ms und
  am 95. Perzentil bei 4,30 ms. [Messprotokoll](ROADMAP.md#messprotokoll)

## Offene Aufgaben, Fehler und Risiken

- Auf dem physischen iPhone SE 2020 fehlen Safari-Start, Touch, Hintergrundwechsel,
  lokale Web-Persistenz und das vorläufige Ziel von 30 FPS mit 1.000 Ameisen.
  Das Gerät war aus dieser Sitzung nicht erreichbar. Chromium und Linux-Werte
  erlauben keine Aussage über die Geräteleistung.
- Die erste Version umfasst einen lokalen Speicherplatz und ein Szenario mit
  erneuerbaren Futterquellen. Das Standardverhalten kann von allein zum Ziel
  führen. Ob Verhalten und Körperbau im Spiel genügend Anreiz zum Eingreifen
  geben, bleibt im Spieltest zu bewerten.

## Nächster Schritt

Den vorhandenen Webexport auf dem iPhone SE 2020 prüfen und dabei Spielszene
und Techniktest getrennt abnehmen. Anschließend die Messergebnisse und
Rückmeldungen zur Bedienung hier festhalten.
