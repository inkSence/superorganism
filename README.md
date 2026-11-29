# Superorganism

Superorganism ist ein biologisch inspiriertes Simulations- und Strategiespiel
über Ameisenkolonien. Der Spieler beobachtet seine Kolonie, erkennt Probleme
und verändert Körpermerkmale oder Verhaltensregeln. Die Ameisen handeln
selbstständig. [Spielvision](docs/VISION.md)

**Projektstand** · Das Spiel startet mit einem geraden Seitenquerschnitt
durch den räumlichen Testbau. Das Gelände nutzt 40 × 20 × 10 Zellen
bei gleicher Kartengröße. Schmale Gänge verbinden größere Kammern,
über dem Bau wachsen Gräser und Blüten. Ein begehbarer Gang führt vom
unteren Startbereich bis zur Honigtaupflanze an der Oberfläche.
Mit **Schacht graben** lässt du Arbeiterinnen eine zweite Verbindung
zwischen den Ebenen in vier kleinen Grabungsschritten öffnen. **Bau**, **Schacht** und **Brut**
setzen die Kamera. Ziehen verschiebt die Ansicht, Mausrad oder Pinch zoomt.
Rechts zeigt **Kolonieziel** den Fortschritt beim Öffnen des zweiten Schachts.
Unter **Verhalten** und **Körperbau** stehen die Einstellungen mit kurzen
Beschreibungen. Änderungen am Körperbau gelten für neue Brut.
Oberhalb des Querschnitts stehen **Arbeiterinnen**, **Zuckervorrat**, **Brut**,
**Eiweißvorrat**, **Futterweitergaben** und **Geschlüpft** in einer Reihe.
Die Vorräte zeigen die aktuell im Nest gelagerten Einheiten.
Die Farblegende für Nektar, Honigtau, Insekt und Pheromonspur steht unten
links unter dem Querschnitt. Der Schalter neben **Pheromonspur** blendet
die mintfarbene Duftspur ein oder aus. Daneben bietet die Ansichtenauswahl
**Natur**, **Pheromonspuren**, **Aktivitäten** und **Sozialmagen**.
**Futtersymbole** markiert bei Bedarf Arbeiterinnen auf dem Rückweg
mit Nektar, Honigtau oder Insektennahrung.
**Speichern** und **Laden** verwenden einen lokalen JSON-Spielstand.
Frühere binäre 3D-Spielstände werden nicht übernommen.
**Neustart** öffnet einen neuen Bau.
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
| [Biologie](docs/BIOLOGY.md) | Abstraktion von Körper, Entwicklung und Umwelt |
| [Technologie](docs/TECHNOLOGY.md) | Plattformen, Toolchain und lokale Umgebungsprüfung |
| [Anforderungen](docs/REQUIREMENTS.md) | Verbindliche Vorgaben, Zielwerte und Abnahmegrundlagen |
| [Roadmap](docs/ROADMAP.md) | Entwicklungsschritte und minimaler technischer Prototyp |
| [Entwicklungsstand](docs/DEVELOPMENT_STATUS.md) | Verifizierte Funktionen, offene Prüfungen und nächster Schritt |
| [Offene Fragen](docs/OPEN_QUESTIONS.md) | Freigaben und offene Architektur- und Designentscheidungen |
| [ADR](docs/adr/) | Wesentliche Architekturentscheidungen und ihre Begründung |

Die [AGENTS.md](AGENTS.md) enthält die Arbeitsregeln für Codex. Projektstart,
Build und Tests sind unter [Prototyp starten und prüfen](docs/TECHNOLOGY.md#prototyp-starten-und-prüfen)
beschrieben.
