# Entwicklungsstand

## Aktuell

Neue Kolonien starten mit dem Versorgungsszenario **Versiegende Quelle**.
Eine nahe Futterquelle versiegt, eine weiter entfernte wächst nach. **Techniktest**
öffnet den Lastaufbau mit 100 oder 1.000 Ameisen. Godot 4.7.2 erzeugt mit den
passenden Vorlagen Linux- und Web-Builds. [Startbefehle](TECHNOLOGY.md#prototyp-starten-und-prüfen)

## Erreichte Meilensteine

- Der technische Prototyp unterstützt lokale Wahrnehmung, Pheromonfeld,
  Touch-Kamera und getrennte Messungen von Simulation und Darstellung.
- Die spielbare Kolonie verbindet Nahrungstransport, Energie, Pheromone und
  individuelle Aufzucht. Die drei Verhaltensoptionen wirken sofort. Der Körperbau
  gilt ab neu begonnener Brut und verändert Traglast, Tempo und Aufwand.
- Die Spielansicht zeigt eine erschöpfte Quelle mit Kreuz und Text. Blaue Ringe
  kennzeichnen leer zurückkehrende Ameisen. Die Vorratsbilanz zählt Zufluss,
  Verbrauch und abgeschlossene Leerrückwege für die letzten sechs
  Simulationssekunden. Das Kolonieziel zählt nach dem Versiegen der nahen
  Quelle, bei gedecktem Verbrauch und erneut mindestens 18 Arbeiterinnen und
  22 Futtereinheiten im Bestand.
- Ein versionierter lokaler Spielstand erhält einschließlich Zufallszustand
  die vollständige Kolonie. Spielstände aus dem vorherigen Szenario behalten
  bei der Fortsetzung ihre beiden erneuerbaren Quellen und ihr bisheriges Ziel.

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
  IndexedDB, ließ sich laden und lief im neuen Versorgungsszenario bis zum
  sichtbaren Kolonieziel weiter. Unter Linux waren im selben Szenario gleichzeitig
  Quelle, leere Rückkehrer und negativer Saldo sichtbar.
- Mit Seed 42 versiegt die nahe Quelle bei Tick 140. Vier Sekunden **Erkunden**
  ab diesem Zeitpunkt und anschließend **Ausgewogen** erreichen das Ziel bei
  Tick 567. Durchgehend **Ausgewogen** erreicht es bei Tick 618. Der Vergleich
  beschreibt einen reproduzierbaren Testlauf. Ein echter Altspielstand setzte
  seinen bisherigen Simulationsverlauf über 120 weitere Ticks identisch fort.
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
- Das Standardverhalten kann die Krise selbstständig überwinden. Der Spieltest
  soll klären, ob Vorratsbilanz und Leerrückwege früh genug verständlich machen,
  wann sich ein Eingriff lohnt.

## Nächster Schritt

Den vorhandenen Webexport auf dem iPhone SE 2020 prüfen und dabei Spielszene
und Techniktest getrennt abnehmen. Anschließend die Messergebnisse und
Rückmeldungen zur Bedienung hier festhalten.
