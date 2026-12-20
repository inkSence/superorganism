# Superorganism

Superorganism ist ein biologisch inspiriertes Simulations- und Strategiespiel
über Ameisenkolonien. Der Spieler beobachtet seine Kolonie, erkennt Probleme
und verändert Körpermerkmale oder Verhaltensregeln. Die Ameisen handeln
selbstständig. [Spielvision](docs/VISION.md)

**Projektstand** · Ein neues Spiel beginnt mit einer einzelnen begatteten
Königin der Schwarzen Wegameise. Sie sucht an der Oberfläche einen Platz,
trägt Stück für Stück Erde ab und verschließt ihre erste Kammer. Aus ihren
Reserven zieht sie die erste Brut auf. Die ersten Arbeiterinnen öffnen den
Eingang wieder, pflegen Brut und bringen Futter zur Königin.
Mit **Königin**, **Brut** und **Bau** wechselst du die Kameraperspektive.
Ziehen verschiebt die Ansicht, Mausrad oder Pinch zoomt. Der Zeitraffer
schaltet bei Schlupf, Nestöffnung und erster Futterübergabe auf Normaltempo.
[Koloniegründung](docs/COLONY_FOUNDING.md)

Der ursprüngliche vorgegrabene Bau mit 22 Arbeiterinnen bleibt als
Testszenario verfügbar. Aufruf unter Linux mit
`godot --path . -- --test-nest`. Dort öffnet **Schacht graben** eine zweite
Verbindung zwischen den Ebenen. Im normalen Spiel reagieren Arbeiterinnen
nach der Nestöffnung auf lokale Enge und Kontakte. Sie tragen Erdportionen
zur Oberfläche und können zu erfolgreichen Grabstellen zurückkehren.
So wachsen Gänge durch individuelle Arbeit. **Nestbau** verfolgt die Arbeit in Nahansicht.
Mit `godot --path . -- --earthworks-demo` springst du zur ersten geeigneten
Grabung in Seitenansicht. **Grabdemo** öffnet dieselbe Szene auch im
Webexport. **Einzeltick** pausiert und führt genau einen Simulationsschritt
aus. Ein Klick oder Tap auf eine Arbeiterin öffnet ihre Beobachtungsdaten.
**Zur Kolonie** kehrt aus der Demo zum vorherigen Lauf zurück.
[Nestbau und Versuche](docs/NEST_CONSTRUCTION.md)
Grabtempo und Grabtiefe stehen in [construction_settings.gd](src/application/config/construction_settings.gd).
Rechts zeigt **Kolonieziel** den Stand der Gründung oder den Grabungsfortschritt.
Unter **Verhalten** und **Körperbau** stehen die Einstellungen mit kurzen
Beschreibungen. Änderungen am Körperbau gelten für neue Brut.
Nach der Gründungsphase stehen über dem Querschnitt **Arbeiterinnen**, **Zuckervorrat**, **Brut**,
**Eiweißvorrat**, **Futterweitergaben** und **Geschlüpft** in einer Reihe.
Die Vorräte zeigen die aktuell im Nest gelagerten Einheiten.
Die Farblegende für Nektar, Honigtau, Insekt und Pheromonspur steht unten
links unter dem Querschnitt. Der Schalter neben **Pheromonspur** blendet
die mintfarbene Duftspur ein oder aus. Daneben bietet die Ansichtenauswahl
**Natur**, **Pheromonspuren**, **Aktivitäten**, **Sozialmagen** und **Nestbau**.
**Futtersymbole** markiert bei Bedarf Arbeiterinnen auf dem Rückweg
mit Nektar, Honigtau oder Insektennahrung.
**Speichern** und **Laden** verwenden einen lokalen JSON-Spielstand.
Frühere binäre 3D-Spielstände werden nicht übernommen.
**Neustart** startet eine neue Gründung.
2D-Spielstände lassen sich weiterhin mit dem Git-Stand `last-2d` öffnen.
[Entwicklungsstand](docs/DEVELOPMENT_STATUS.md)

Entwickelt wird auf Linux mit Godot 4 und typisiertem GDScript. Der technische
Prototyp soll auf Linux und als Webexport in Safari auf dem iPhone SE 2020
laufen. Der 3D-Benchmark ist über den Editor aufrufbar. Das vorläufige
Leistungsziel sind 1.000 individuell simulierte Ameisen bei
mindestens 30 FPS. [Roadmap und Abnahme](docs/ROADMAP.md)

Mit Godot 4.7.2 startest du im Projektverzeichnis mit `godot --path .`.
Im Linux-Export liegt der Einstieg unter `build/linux/superorganism.x86_64`.
[Builds und Tests](docs/TECHNOLOGY.md#prototyp-starten-und-prüfen)

Der Branch `experiment/unity-6` enthält eine laufende Koloniegründung in
Unity und die aufgezeichnete Grabdemo zum Vergleich. Start, Versuche und
Godot-Referenzbilder sind in der
[Anleitung für den Vergleich](unity/README.md) beschrieben.

## Architektur im Überblick

- **Hexagonale Architektur.** Abhängigkeiten zeigen von den technischen
  Adaptern über die Anwendung zur Domäne. Die Composition Root verdrahtet
  die konkreten Adapter über Ports. [ADR 0003](docs/adr/0003-hexagonal-architecture.md)
- **Rich Domain Model.** Domänenobjekte führen biologische Regeln aus und
  schützen ihre Invarianten unabhängig vom Godot-Szenenbaum. Application
  Services koordinieren die Anwendungsfälle. [ADR 0004](docs/adr/0004-rich-domain-model.md)
- **Modelltrennung.** Die Domäne besitzt den Simulationszustand. Speicherstände,
  Abfragen und Darstellung haben eigene Repräsentationen. [ADR 0005](docs/adr/0005-model-boundaries.md)
- **Simulation und Performance.** Das Domänenmodell ermöglicht individuelle
  Entwicklung und hat zunächst Vorrang vor einem generischen ECS. Datenorientierte
  Optimierungen werden mit reproduzierbaren Benchmarks geprüft. [ADR 0006](docs/adr/0006-simulation-performance.md)

## Projektdokumentation

| Dokument | Inhalt |
| --- | --- |
| [Vision](docs/VISION.md) | Spielerlebnis, Alleinstellungsmerkmal und Designprioritäten |
| [Spieldesign](docs/GAME_DESIGN.md) | Spielschleife, Verhaltensregeln, Körpergestaltung und Bedienung |
| [Architektur](docs/ARCHITECTURE.md) | Schichten, Zustandsbesitz, Datenmodell und technische Risiken |
| [Nestbau](docs/NEST_CONSTRUCTION.md) | Lokale Grabregeln, Materialfluss und Darstellung |
| [Formicarium · Technischer Entwurf](docs/FORMICARIUM_TECHNICAL_DESIGN.md) | Erdreich, Animation, Beobachtung, Parameter und Abnahme |
| [Biologie](docs/BIOLOGY.md) | Abstraktion von Körper, Entwicklung und Umwelt |
| [Technologie](docs/TECHNOLOGY.md) | Plattformen, Toolchain und lokale Umgebungsprüfung |
| [Anforderungen](docs/REQUIREMENTS.md) | Verbindliche Vorgaben, Zielwerte und Abnahmegrundlagen |
| [Roadmap](docs/ROADMAP.md) | Entwicklungsschritte und minimaler technischer Prototyp |
| [Unity-Vergleich](docs/UNITY_MIGRATION.md) | Grafikversuch, Geräteprüfung und mögliche Migration |
| [Unity-Performanceplan](docs/UNITY_PERFORMANCE_PLAN.md) | Fünf Schritte, Abnahmekriterien, Messziele und Umsetzungsstand |
| [Entwicklungsstand](docs/DEVELOPMENT_STATUS.md) | Verifizierte Funktionen, offene Prüfungen und nächster Schritt |
| [Offene Fragen](docs/OPEN_QUESTIONS.md) | Freigaben und offene Architektur- und Designentscheidungen |
| [ADR](docs/adr/) | Wesentliche Architekturentscheidungen und ihre Begründung |

Die [AGENTS.md](AGENTS.md) enthält die Arbeitsregeln für Codex. Projektstart,
Build und Tests sind unter [Prototyp starten und prüfen](docs/TECHNOLOGY.md#prototyp-starten-und-prüfen)
beschrieben.
