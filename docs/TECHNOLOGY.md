# Technologie und Entwicklungsumgebung

## Plattformpfad

Godot 4 mit typisiertem GDScript ist die Basis für den Linux-Build und den
vereinbarten iPhone-Test per Webexport. Die vorgeschlagene Startkonfiguration
verwendet einen Export ohne Threads und den Compatibility-Renderer. Godot
dokumentiert Single-Thread-Webexport ab 4.3. Der
Webexport benötigt WebAssembly und WebGL 2.0. Die dokumentierten WebGL-Abweichungen
in Safari machen den Test am Referenzgerät erforderlich. Ein Desktop-Browser dient
als zusätzlicher Vergleich. [Godot: Webexport](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_web.html)

Für Safari ist eine direkt aufrufbare statische HTTPS-Testadresse vorgesehen.
Ein Hintergrundwechsel kann den Webexport pausieren. Der Messlauf findet im
Vordergrund statt. Rückkehr und Touch werden separat geprüft. [Godot: Webexport](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_web.html#limitations)

Das iPhone SE (2. Generation) ist das Referenzgerät mit A13 Bionic und einem
4,7-Zoll-Display. Für das Touch-Layout zählt der tatsächlich verfügbare
Safari-Viewport im Querformat. Native iOS-Exporte erfordern laut Godot macOS,
Xcode und passende Exportvorlagen. Der native Build ist eine mögliche spätere
Etappe. [Apple: iPhone SE](https://www.apple.com/de/newsroom/2020/04/iphone-se-a-powerful-new-smartphone-in-a-popular-design/) · [Godot: iOS-Export](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_ios.html)

## Prüfung im Workspace

Die folgende Bestandsaufnahme stammt vom 28. November 2026 vor der lokalen
Einrichtung. Mittlerweile gibt es ein Git-Repository und einen für die Builds
bereitgestellten Godot-Editor. Aktuelle Prüfergebnisse stehen im
[Entwicklungsstand](DEVELOPMENT_STATUS.md).

| Bereich | Befund | Bedeutung |
| --- | --- | --- |
| Host | Ubuntu 26.04.1 LTS, x86-64, Core i5-8350U, 8 logische CPUs, 14 GiB RAM sichtbar | Linux-Entwicklung und Vergleichsmessungen |
| Godot | `godot` und `godot4` fehlen im `PATH`. Im Standardpfad wurden keine Exportvorlagen gefunden. | Vor dem Prototyp Godot-Patchversion festlegen, Editor und exakt passende Vorlagen bereitstellen. |
| Git | Git 2.53.0 läuft. `.git` erscheint leer und schreibgeschützt, `git status` erkennt kein Repository. | Repository beziehungsweise Einbindung klären. GitHub-Remote und GitHub Actions konnten hier nicht validiert werden. |
| Browser | Launcher für Chromium und Firefox sind sichtbar. Chromium scheitert in der Sandbox an schreibgeschützten Snap-Pfaden, Firefox an Snap-Konfinierung. | Desktop-Webtest in einer geeigneten Sitzung erneut prüfen. |
| iPhone | `idevice_id` ist vorhanden. In der Shell wurde kein Gerät aufgelistet. | Für den Webtest genügt ein iPhone, das die Testadresse erreicht. iOS-Version und Safari-Lauf sind vor Ort zu erfassen. |
| Native iOS-Toolchain | `xcodebuild` und `xcrun` fehlen auf dem Linux-Host. | macOS-Zugang für einen nativen Build ist später zu klären. |
| Weitere Werkzeuge | Python 3.14.4 und Docker-CLI 29.8.2 laufen. Node.js, npm und Playwright fehlen im `PATH`. | Sie sind für den beschriebenen Godot-Prototyp keine Voraussetzung. |

## Prototyp starten und prüfen

Verifiziert mit Godot 4.7.2 und den passenden Exportvorlagen. `godot` steht hier
für den lokalen Pfad zum Editor. Vom Projektverzeichnis aus starten und prüfen.

```bash
godot --path .
godot --headless --path . --script res://tests/simulation_test.gd
godot --headless --path . --script res://tests/view_test.gd
godot --headless --path . --script res://tests/colony_domain_test.gd
godot --headless --path . --script res://tests/colony_view_test.gd
godot --headless --path . --script res://tests/colony_save_test.gd
godot --headless --path . --script res://tests/colony_game_test.gd
godot --headless --path . --script res://tests/natural_worker_test.gd
godot --headless --path . --script res://tests/p1_individuals_test.gd
godot --headless --path . --script res://tests/excavation_test.gd
godot --headless --path . --script res://tests/nest_life_test.gd
godot --headless --path . --script res://tests/terrain_fine_test.gd
godot --headless --path . --script res://tests/nutrition_test.gd
godot --headless --path . --script res://tests/fine_colony_test.gd
godot --headless --path . --script res://tests/micro_colony_test.gd
godot --headless --path . --script res://tests/nest_3d_test.gd
godot --headless --path . --script res://tests/nest_3d_game_test.gd
godot --headless --path . --script res://tests/nest_3d_benchmark.gd
godot --path . --script res://tests/nest_3d_benchmark.gd -- --render
godot --headless --path . --script res://tests/biological_experiments.gd -- --ticks=2400 --strict
godot --headless --path . --script res://tests/simulation_benchmark.gd
```

Der Offline-Benchmark misst für 100 und 1.000 Ameisen jeweils drei Fenster
zu 1.200 Ticks und verarbeitet sie ohne Echtzeitdrossel. `-- --smoke` führt
stattdessen einen kurzen Lauf zu je 200 Messticks aus.

```bash
mkdir -p build/linux build/web
godot --headless --path . --editor --import
godot --headless --path . --export-release Linux build/linux/superorganism.x86_64
godot --headless --path . --export-release Web build/web/index.html
```

Der gesamte Ordner `build/web/` wird statisch ausgeliefert. Für das iPhone
eine dort erreichbare HTTPS-Adresse verwenden und die Seite in Safari im
Querformat öffnen. Im Spiel führt **Techniktest** zur Messansicht. Sie misst
nach ihrem Start automatisch. Für die Vergleichsmessung einmal normal und
einmal mit **Nur Darstellung** starten.
Kameraänderungen und Hintergrundwechsel unterbrechen die Messung. Ein neuer
Start stellt die Gesamtansicht wieder her. [Messprotokoll](ROADMAP.md#messprotokoll)

Für einen Desktop-Browsertest lokal ausführen und `http://127.0.0.1:8000/`
öffnen.

```bash
python3 -m http.server 8000 --bind 127.0.0.1 --directory build/web
```

Die spielbare Kolonie nutzt einen lokalen Speicherplatz. Der Webexport bindet
ihn an die Browseradresse und ihre Browserspeicher-Einstellungen. [Godot: Webexport und Persistenz](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_web.html#using-cookies-for-data-persistence)
