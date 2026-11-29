# Anforderungen

## Verbindliche Vorgaben

| ID | Anforderung |
| --- | --- |
| R1 | Das Projekt heißt Superorganism. Technischer Prototyp und erste spielbare Version sind freigegeben. Entscheidungen mit grundlegenden Folgen für Produkt oder verbindliche Architektur bedürfen der Zustimmung des Benutzers. |
| R2 | Entwicklung auf Linux mit Godot 4 und typisiertem GDScript. Das iPhone SE der zweiten Generation dient als Referenz für Kompatibilitäts- und Leistungstests. |
| R3 | Simulation und Darstellung sind strikt getrennt. Die Domain besitzt den autoritativen Simulationszustand und ist unabhängig vom Godot-Szenenbaum. |
| R4 | Entwicklung erfolgt inkrementell. YAGNI, KISS, DRY und SOLID dienen der Wartbarkeit. Zusätzliche Abhängigkeiten brauchen konkreten Nutzen. |
| R5 | Tests sollen automatisiert und reproduzierbar sein. Optimierungen werden anhand gemessener Engpässe bewertet. |
| R6 | Kommunikation mit dem Benutzer auf Deutsch. Bezeichner, Kommentare und Quellcodedokumentation auf Englisch. Projektdokumentation in Markdown, wesentliche Architekturentscheidungen als ADR. |
| R7 | Hexagonale Architektur trennt Domain, Application und technische Adapter. Abhängigkeiten zeigen nach innen, Ports invertieren technische Abhängigkeiten an den relevanten Grenzen und eine explizite Composition Root verdrahtet die Implementierungen. |
| R8 | Ein Rich Domain Model kapselt biologische Regeln und Invarianten. Taktische DDD-Pattern werden gezielt eingesetzt. Application Services koordinieren Anwendungsfälle. |
| R9 | Domain Models, Persistence Models, Presentation Models und Read Models bleiben getrennt. Persistenzlogik liegt außerhalb der Domäne. |
| R10 | Der Simulationskern ermöglicht individuelle biologische Zustände und Entwicklung. Das Rich Domain Model hat zunächst Vorrang gegenüber einem generischen ECS. Datenorientierte Verfahren müssen zur Fachlichkeit passen oder durch reproduzierbare Messungen begründet sein und die Kapselung erhalten. |

| R11 | Der Spieler beobachtet die Kolonie, erkennt Probleme, ändert Körpermerkmale oder Verhaltensregeln und sieht deren Folgen. Einzelne Ameisen handeln grundsätzlich selbstständig. Entscheidungen beruhen auf eigener lokaler Wahrnehmung, Zustand und individuellem Gedächtnis. |
| R12 | Räumliche Simulation eines erweiterbaren Baus. Gerader Seitenquerschnitt eines flachen Baus mit gut sichtbaren Ameisen. Feinere Oberfläche als das Domänenraster. Primäre Touch-Bedienung auf dem iPhone im Querformat. |
| R13 | Der Spieler kann Körpermerkmale und Verhaltensregeln gestalten. Anatomie und Physiologie beeinflussen tatsächliche Fähigkeiten, Bedürfnisse und verfügbare Sensoren und Aktionen. Biologische Fähigkeiten haben Kosten und Einschränkungen. |
| R14 | Spielfreude hat Vorrang vor biologischem Realismus. Wo sie erhalten bleibt, wird Realismus im Rahmen des vertretbaren Entwicklungsaufwands angestrebt. |

## Anforderungen an die Prototypen

| Etappe | Umfang |
| --- | --- |
| Technischer Prototyp | Einfacher räumlicher Testbau, individuelle Ameisen, Bewegung mit lokalen Regeln, ein Pheromonfeld, rudimentäre Grafik, Touch zum Verschieben und Zoomen und konfigurierbare Population. Simulation und Rendering messen. Ausführung unter Linux und als Godot-Webexport auf dem iPhone SE 2020. |
| Erste spielbare Version | Nahrungssuche und Transport, individuelle Energie, Pheromonkommunikation, Fortpflanzung und individuelle Entwicklung. Einfache Änderungen an Körpermerkmalen und Verhaltensregeln. Ein lokaler Spielstand. Ziel ist Wachstum bei nachhaltig gesicherter Versorgung. |

Das vorläufige Leistungsziel des technischen Prototyps sind 1.000 individuell
simulierte Ameisen bei mindestens 30 FPS auf dem iPhone SE 2020. Takt, Rastergröße,
kleine Vergleichslast und Messfenster sind Arbeitsannahmen für die
[Abnahme](ROADMAP.md#minimaler-technischer-prototyp). Weitere Möglichkeiten
stehen als [unverbindliche Perspektiven](ROADMAP.md#unverbindliche-perspektiven)
in der Roadmap. Die Sprache, Repräsentation und Ausführung von
Verhaltensprogrammen bleiben [offen](OPEN_QUESTIONS.md#weitere-spielentscheidungen).
