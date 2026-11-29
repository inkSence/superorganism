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
  Godot 4 mit typisiertem GDScript auf Linux.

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

- Befolge die [hexagonale Architektur](docs/ARCHITECTURE.md). Abhängigkeiten
  zeigen von Adaptern zur Anwendung und von der Anwendung zur Domäne. Die Domäne
  kennt weder Anwendung noch UI, Rendering, Persistenz, konkrete Adapter oder den
  Godot-Szenenbaum. Invertiere technische Abhängigkeiten an den relevanten Grenzen
  über Ports. Definiere Ausgangsports in der inneren Schicht, die sie benötigt.
  Verdrahte Implementierungen in der expliziten Composition Root. Lies vor
  Änderungen an Architekturgrenzen die zugehörigen [ADRs](docs/adr/).
- Lege sämtliche Konfigurationsdateien des Spiels unter
  `src/application/config/` ab. Die Application-Schicht übergibt die Werte
  der Domäne beim Erzeugen und Wiederherstellen. Werkzeugeigene Dateien wie
  `project.godot`, `export_presets.cfg` und `.gitignore` bleiben an den von den
  jeweiligen Werkzeugen vorgesehenen Orten.
- Halte Godot austauschbar. Verwende für neue Domänen- und Anwendungslogik
  sowie ihre Ports engine-neutrale Verträge und Datentypen. Halte
  Godot-spezifische APIs, Szenen, Ressourcen und Engine-Typen in den Adaptern
  und der Composition Root. Übersetze Engine-Typen an der Adaptergrenze in
  fachliche Werte oder einfache Daten. Führe Eingabe, Rendering, Engine-Zeit
  und Dateizugriff über diese Grenze.
- Baue bereits vorhandene Godot-spezifische Typen und APIs im Kern bei
  fachlich passenden Änderungen schrittweise ab. Halte die Spielregeln und
  ihre Tests so, dass sie sich beim Wechsel der Engine übernehmen lassen.
  [ADR 0003](docs/adr/0003-hexagonal-architecture.md)
- Lege biologische Regeln und Invarianten in die zuständigen Entities,
  Value Objects oder Aggregates. Bevorzuge fachliche Operationen nach Tell, Don't
  Ask und Komposition gegenüber Vererbung. Vermeide rein datenhaltende Entitäten
  und überflüssige Getter und Setter. Nutze Domain Services nur für fachliche
  Regeln ohne passenden Besitzer. Application Services koordinieren Anwendungsfälle.
- Nutze taktische DDD-Pattern gezielt, einschließlich Domain Events, Factories
  und Repositories, wenn sie konkrete Modellierungsaufgaben lösen. Trenne
  Domain Models, Persistence Models, Read Models und Presentation Models. Mappe
  bei Bedarf an der zuständigen Grenze und halte Persistenzlogik aus der Domäne.
- Der Simulationskern besitzt den autoritativen Zustand. Liefere an UI und
  Renderer gezielte Lesedaten ohne veränderbare Referenzen auf den Kernzustand.
  Leite Änderungswünsche als Kommandos an die Anwendung weiter. Führe fachliche
  Änderungen über das zuständige Domänenobjekt aus.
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
  an Anwendungsgrenzen den betroffenen Anwendungsfall mit geeigneten Testadaptern.
- Mache automatisierte Simulationstests reproduzierbar. Vergleiche vor und nach
  einer Optimierung Laufzeiten und fachliche Referenzwerte unter vergleichbaren
  Bedingungen. Prüfe mobile Annahmen früh auf dem Referenzgerät.
- Prüfe Änderungen an Steuerung, Feedback oder Darstellung nach Möglichkeit
  im laufenden Spiel über den gewöhnlichen Startweg. Berichte, was du geprüft
  hast und welche Prüfungen an der Umgebung scheiterten.
- Aktualisiere die Dokumentation, wenn sich Einrichtung, Start, Steuerung oder
  vereinbarte Spielregeln ändern. Halte Build-Ausgaben, lokale Spielstände,
  Zugangsdaten und maschinenspezifische Einstellungen aus der Versionsverwaltung.
