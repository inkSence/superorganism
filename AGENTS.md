# AGENTS.md

Diese Hinweise gelten für das gesamte Projekt Superorganism.

## Einstieg und Projektstand

- Lies die [README.md](README.md). Prüfe vor Änderungen mit
  `git status --short` den Arbeitsbaum, sofern Git eingerichtet ist. Erhalte
  vorhandene Änderungen des Benutzers.
- Nutze für Fragen zum aktuellen Spielverhalten den ausführbaren Code und seine
  Tests. Nutze für das beabsichtigte Verhalten die vereinbarten Spielregeln und
  Designentscheidungen. Wenn beides auseinanderläuft, benenne den Unterschied.
- Die Umsetzung des technischen Prototyps und der ersten spielbaren Version
  ist freigegeben. Setze passende Arbeitspakete eigenständig fort und pflege
  [DEVELOPMENT_STATUS.md](docs/DEVELOPMENT_STATUS.md) nach jedem Inkrement.
  Grundlegende Architektur- und Spieldesignentscheidungen brauchen die
  Zustimmung des Benutzers. Halte wesentliche Architekturentscheidungen als
  [ADR](docs/adr/) mit ihrem jeweiligen Status fest.
- Kommuniziere mit dem Benutzer auf Deutsch. Verwende englische Bezeichner,
  Kommentare und Quellcodedokumentation. Die vereinbarte technische Basis ist
  Godot 4 mit typisiertem GDScript auf Linux. Für den eigenständigen
  Unity-6-Versuch unter `unity/` gelten C# und die folgenden Unity-Regeln.

## Entwicklungsablauf

- Zerlege größere Aufgaben in überschaubare Schritte mit prüfbaren
  Akzeptanzkriterien. Bearbeite sie in der laufenden Codex-Sitzung.
- Prüfe die Ergebnisse anhand der Akzeptanzkriterien und der betroffenen
  Spielabläufe. Führe bei größeren oder risikoreichen Änderungen die relevanten
  bestehenden Regressionstests aus. Behebe erkannte Fehler und wiederhole die
  betroffenen Prüfungen.
- Integriere die geprüften Änderungen, aktualisiere den Entwicklungsstand und
  erstelle fokussierte Git-Commits.

## Architektur und Domänenmodell

### Hexagonale Architektur und Ports

- Halte die Quellcodeabhängigkeiten nach innen gerichtet. Eingangsadapter
  nutzen den öffentlichen Anwendungsvertrag. Die Anwendung ruft die Domäne
  auf. Der Kern ruft technische Dienste zur Laufzeit über Ausgangsports auf.
  Im Quellcode hängt der Kern vom Port ab. Der Ausgangsadapter implementiert
  ihn. Verdrahte konkrete technische Implementierungen in der Composition Root.
  Lies vor Änderungen an Architekturgrenzen die zugehörigen ADRs.
  [Architektur](docs/ARCHITECTURE.md) · [ADR 0003](docs/adr/0003-hexagonal-architecture.md)
- Definiere Eingangsports in der Application-Schicht. Godot-UI und
  Headless-Treiber nutzen für denselben Anwendungsfall denselben Vertrag.
  Übersetze Eingaben und Lebenszyklusaufrufe im Adapter in Anwendungsaufrufe.
  Trenne zustandsändernde Kommandos von lesenden Abfragen. Eine öffentliche
  Anwendungsmethode kann als Port dienen. Führe Command- oder Query-Busse nur
  bei konkretem Bedarf ein.
- Definiere Ausgangsports in der inneren Schicht, die den Dienst benötigt.
  Formuliere ihre Operationen nach dem Bedarf des Kerns, etwa einen
  Spielstand lesen und schreiben. Halte Dateipfade, JSON, Formatversionen
  und Dateizugriff beim Speicheradapter. Übergib der Anwendung die für den
  Anwendungsfall relevanten Ergebnisse über den Port.
- Lege sämtliche Konfigurationsdateien des Spiels unter
  `src/application/config/` ab. Die Application-Schicht übergibt die Werte
  der Domäne beim Erzeugen und Wiederherstellen. Werkzeugeigene Dateien wie
  `project.godot`, `export_presets.cfg` und `.gitignore` bleiben an den von den
  jeweiligen Werkzeugen vorgesehenen Orten.
- Halte Godot austauschbar. Verwende für neue Domänen- und Anwendungslogik
  sowie ihre Ports engine-neutrale Ein- und Ausgabetypen, einschließlich
  Fehlern und Statuswerten. Halte Godot-spezifische APIs, Szenen, Ressourcen
  und Engine-Typen in den Adaptern und der Composition Root.
  Übersetze Engine-Typen an der Adaptergrenze in fachliche Werte oder einfache
  Daten. Führe Eingabe, Rendering, Engine-Zeit und Dateizugriff über diese Grenze.
- Baue bereits vorhandene Godot-spezifische Typen und APIs im Kern bei
  fachlich passenden Änderungen schrittweise ab. Halte die Spielregeln und
  ihre Tests so, dass sie sich beim Wechsel der Engine übernehmen lassen.
  [ADR 0003](docs/adr/0003-hexagonal-architecture.md)

### Quellstruktur

Nutze diese Zielstruktur für neue Dateien. Ordne Bestandscode bei fachlich
passenden Änderungen schrittweise ein. Lege Unterordner an, sobald es passende
Dateien dafür gibt.

```text
src/
├── domain/
│   ├── colony/                  # Ameisen, Körperbau, Königin und Brut
│   ├── foraging/                # Futterquellen, Vorräte und getragene Nahrung
│   ├── nest/                    # Gelände, Bewegung und Materialbilanz
│   └── simulation/              # Gemeinsame Weltregeln und fachlicher Zustandsabzug
├── application/
│   ├── config/                  # Spielkonfiguration
│   └── simulation/              # Anwendungsfälle und der öffentliche Eingangsvertrag
│       ├── ports/outbound/       # Technische Verträge, die die Simulation benötigt
│       └── read_models/          # Lesedaten für Kolonie, Geometrie und Pheromone
├── adapters/
│   ├── inbound/godot/            # Spielansicht, Darstellung, Eingabe und Kamera
│   └── outbound/save_file/       # Datei- und Formatlogik für Spielstände
└── bootstrap/godot/              # Einstieg und Composition Root
tests/
├── domain/
├── application/
├── integration/
└── benchmarks/
```

- Ordne Domänencode nach Zuständigkeit. Halte Entities, Value Objects,
  Factories und Domain Events bei dem fachlichen Paket, dem sie dienen.
  Nutze für paketübergreifende Änderungen die fachlichen Operationen des
  zuständigen Pakets und vermeide zyklische Abhängigkeiten. Domänenregeln,
  die die Fachpakete verbinden, liegen in `domain/simulation/`.
- Halte Eingangsverträge bei ihren Anwendungsfällen. Lege eigene Port-Typen
  bei Bedarf unter `ports/inbound/` des jeweiligen Anwendungsbereichs ab.
  Lege Ausgangsports beim anfordernden Bereich der inneren Schicht ab.
  Halte Darstellungsmodelle beim Eingangsadapter und das versionierte
  Speicherformat beim Ausgangsadapter.
- Beschränke die Composition Root auf Start und Verdrahtung. Lege
  UI-Verhalten, Kamera und Godot-Lebenszyklus des Spiels im Eingangsadapter ab.
- Ordne Tests nach der geprüften Grenze ein. Prüfe Fachregeln unter
  `tests/domain/`, Anwendungsfälle über ihre Eingangsports unter
  `tests/application/` und das Zusammenspiel konkreter Adapter mit dem Kern
  unter `tests/integration/`.

### Unity-Versuch

- Beachte [ADR 0008](docs/adr/0008-unity-observation-section.md) und
  [ADR 0009](docs/adr/0009-unity-presentation-models.md). Lege die
  Spielkonfiguration hier unter `unity/Assets/Simulation/Application/Config/` ab.
- Halte die drei Assemblies unter `unity/Assets/Simulation/` frei von
  Engine-Referenzen. Domain besitzt die Simulationsregeln. Application nutzt
  Domain und liefert die Abfragen. Presentation nutzt Application. Halte
  Unity-Objekte in `Adapters/Unity/` und verdrahte die Live-Ansicht in
  `Bootstrap/Unity/`. Editor-Code gehört unter `Editor/`.
- Gib jedem eigenständigen visuellen Konzept mit eigenen Regeln ein explizites
  Darstellungsmodell. Die Domäne beschreibt etwa den veränderten Boden,
  die Präsentation den betroffenen Bereich je Schnitt. Services koordinieren
  die Modelle. Technische Adapter setzen die Ausgabe über Ports um.
- Trenne Simulationszeit, Wiedergabe und Bildplanung. Prüfe neue Regeln
  ohne Engine unter `unity/Tests/` und die Assembly-Grenzen im Unity-Build.
  Vergleiche bei Änderungen am Schnitt auch Bilder einer pausierten Welt.

### Fachliches Verhalten und Zustandsbesitz

- Application Services koordinieren Anwendungsfälle und delegieren
  Fachregeln an die Domäne. Die Domäne bleibt unabhängig von Anwendung, UI,
  Rendering, Speicherformaten, konkreten Adaptern und Godot-Szenenbaum.
  Der Darstellungsadapter übersetzt Abfragedaten in Anzeige und Animation.
- Lege biologische Regeln und Invarianten in die zuständigen Entities,
  Value Objects oder Aggregates. Bevorzuge fachliche Operationen nach Tell, Don't
  Ask und Komposition gegenüber Vererbung. Vermeide rein datenhaltende Entitäten
  und überflüssige Getter und Setter. Nutze Domain Services nur für fachliche
  Regeln ohne passenden Besitzer.
- Nutze taktische DDD-Pattern gezielt, einschließlich Domain Events, Factories
  und Repositories, wenn sie konkrete Modellierungsaufgaben lösen. Trenne
  Domain Models, Persistence Models, Read Models und Presentation Models. Mappe
  bei Bedarf an der zuständigen Grenze. Der Speicheradapter prüft Struktur und
  Format, die Domäne prüft die fachliche Gültigkeit des wiederhergestellten
  Zustands. [ADR 0005](docs/adr/0005-model-boundaries.md)
- Gib jedem fachlichen Zustand einen eindeutigen Besitzer. Führe Änderungen
  über dessen fachliche Operationen aus. Halte etwa den individuellen
  Energiehaushalt bei der Ameise und die Bilanz für Erdmaterial beim Nestbau.
  Liefere UI und Renderer gezielte Lesedaten über den Eingangsport ohne
  veränderbare Referenzen auf den Simulationszustand.
- Modelliere biologische Zustände und Entwicklung pro Individuum.
  Das Rich Domain Model hat zunächst Vorrang vor einem generischen ECS. Nutze
  datenorientierte Verfahren, wo sie fachlich passen oder reproduzierbare
  Benchmarks ihren Nutzen zeigen. Kapsle optimierte Datenlayouts hinter den
  fachlichen Operationen.

## Spielentwicklung

- Lies für Spielregeln und Umfang die [Vision](docs/VISION.md), die
  [Anforderungen](docs/REQUIREMENTS.md) und den [Prototypplan](docs/ROADMAP.md).
- Entwirf Ameisen mit individuellem Zustand und lokalen Entscheidungen aus
  Wahrnehmung und Gedächtnis. Die Kolonie organisiert sich über die Regeln
  ihrer Individuen. Verknüpfe Körperbau, Physiologie und Verhalten so, dass
  ihre Auswirkungen und Kosten für den Spieler nachvollziehbar werden.
- Entwickle neue Mechaniken in kleinen, spielbaren Schritten. Prüfe früh, ob
  Eingabe, Spielregel und Rückmeldung im Spiel zusammen funktionieren.
- Bevorzuge einfache, inkrementelle Lösungen und nutze YAGNI, KISS, DRY und
  SOLID, wo sie Wartbarkeit und Erweiterbarkeit verbessern. Führe Frameworks,
  Abhängigkeiten und Abstraktionen bei konkretem Bedarf ein. Behandle Ideen aus
  den unverbindlichen Perspektiven als mögliche Erweiterungen.
- Wenn eine Mechanik Zufall oder Zeit verwendet, ermögliche reproduzierbare
  Tests für die betroffenen Regeln, etwa mit einem festen Zufallsstartwert
  oder kontrollierten Zeitschritten.
- Wenn gespeicherte Spielstände existieren, berücksichtige beim Ändern ihres
  Formats auch die Spielstände bereits veröffentlichter Versionen.
- Verwende eigene oder zur Nutzung freigegebene Assets und dokumentiere bei
  Drittmaterial Herkunft, Lizenz und erforderliche Namensnennung.

## Änderungen und Verifikation

- Halte Änderungen auf die Aufgabe fokussiert und berücksichtige bestehende
  Schnittstellen und Spielabläufe. Kläre Entscheidungen mit dauerhaften Folgen
  für Spielkonzept oder Technik, wenn der Auftrag sie offenlässt.
- Führe die relevanten vorhandenen Prüfungen aus. Ergänze gezielte Tests, wenn
  eine geänderte Spielregel oder ein konkreter Fehler durch die vorhandenen
  Tests nicht abgedeckt ist.
- Prüfe Fachregeln und Invarianten ohne Godot-Szenenbaum. Prüfe bei Änderungen
  an Architekturgrenzen die Abhängigkeitsrichtung und die Engine-Neutralität
  der Vertragsdaten, etwa anhand von `preload`, `load`, `extends` und
  Typreferenzen. Rufe den betroffenen Anwendungsfall im Test über seinen
  Eingangsport auf und ersetze externe Dienste bei Bedarf durch Testadapter.
- Mache automatisierte Simulationstests reproduzierbar. Vergleiche vor und nach
  einer Optimierung Laufzeiten und fachliche Referenzwerte unter vergleichbaren
  Bedingungen. Prüfe mobile Annahmen früh auf dem Referenzgerät.
- Prüfe Änderungen an Steuerung, Feedback oder Darstellung nach Möglichkeit
  im laufenden Spiel über den gewöhnlichen Startweg. Berichte, was du geprüft
  hast und welche Prüfungen an der Umgebung scheiterten.
- Aktualisiere die Dokumentation, wenn sich Einrichtung, Start, Steuerung oder
  vereinbarte Spielregeln ändern. Halte Build-Ausgaben, lokale Spielstände,
  Zugangsdaten und maschinenspezifische Einstellungen aus der Versionsverwaltung.
