# ADR 0009 – Darstellungsmodelle und Zeitsteuerung im Unity-Versuch

**Status** · Angenommen für „Kolonie live“. Ergänzt [ADR 0003](0003-hexagonal-architecture.md), [ADR 0005](0005-model-boundaries.md) und [ADR 0008](0008-unity-observation-section.md).

## Anlass

Die [Lasttests](../UNITY_LOAD_TESTS.md) zeigen zwei verschiedene Probleme. Ein einzelner Griff kann einen vollständigen Neuaufbau des Schnitts auslösen. Bei niedrigen Geschwindigkeiten wartet zudem die Wiedergabe nach einem Griff auf die Darstellung. Bisher lagen diese Entscheidungen gemeinsam mit der Erzeugung von Mesh und Texturen im Unity-Code. Wir wollen jede davon unabhängig prüfen und später gezielt ändern können.

## Entscheidung

Visuelle Konzepte mit eigenen Regeln erhalten eigene, engine-neutrale Modelle unter `unity/Assets/Simulation/Presentation/`. Die fachliche Grenze ergibt sich aus der Frage, wem der Zustand gehört. Der Boden ändert sich auch ohne Beobachter. Die Projektion dieser Änderung gehört jeweils einem bestimmten Beobachter. Services koordinieren die Zusammenarbeit der Modelle.

| Assembly | Aufgabe | Direkte Abhängigkeit im Projekt |
|---|---|---|
| Domain | Kolonie, Umwelt, Aushub, Gelände und Simulationsuhr | keine |
| Application | Sitzung, Experimente, Abfragen und Wiedergabe | Domain |
| Presentation | Sichtmodell, Projektion, Kontur, Bodenaussehen, Bildplanung und Ports | Application |
| Unity | Eingabe, UI, technische Ausgabe, lokaler Speicher und Verdrahtung | Presentation, Application und bestehende unveränderliche Vertragstypen der Domain |
| Editor | Szenenerstellung und Player-Build | Unity |

Die drei inneren Assemblies schließen Engine-Referenzen über ihre `.asmdef` aus. Nur Application erhält Zugriff auf interne Domänentypen. Die bestehenden öffentlichen Enumerationen und das unveränderliche Pflanzenmodell `BeanCanopy` werden weiter in Abfrageergebnissen verwendet. Die veränderbaren Kolonie- und Nestobjekte bleiben intern. `Bootstrap/Unity/LiveColonyComposition` verbindet die Live-Ansicht mit den Diensten und der konkreten Ausgabe. Der Szeneneinstieg `ExcavationReplay` behält seine Asset-ID.

## Beispiel für eine partielle Terrainaktualisierung

1. `FoundingNest` umfasst alle tatsächlich geänderten Bodenproben eines Abtrags, Verschlusses oder einer Öffnung in einer inklusiven `TerrainRegion`. Es veröffentlicht eine `TerrainChange` mit der neuen Revision.
2. `TerrainHistory.Since` liefert die gemeinsamen Grenzen als `TerrainChangeSet`. Beobachter lesen unabhängig. Die Historie umfasst die letzten 64 Änderungen pro Welt. Eine Kopie erhält ihre eigene Historie. Unbekannte oder zu alte Revisionen erfordern eine vollständige Abfrage.
3. `SectionGeometry` prüft die Lage zur sichtbaren Schicht. `SectionRegion` enthält die projizierten Grenzen mit zwei Proben Rand für die Kontur. Bei einem Wechsel der Welt, Lage, Richtung oder Dicke ist der gesamte Schnitt neu zu lesen. `SectionUpdatePlan` unterscheidet diesen Fall von einer Änderung außerhalb des Ausschnitts und einer reinen Änderung der Bodenansicht beim Tageswechsel.
4. `SectionUpdateService` koordiniert `ISectionProjection`, `SectionMask`, `SectionContour` und `ISectionSurface`. Die CPU-Projektion vereinigt die Luftintervalle. Die Kontur berechnet Wandflächen und Relief. `SoilAppearanceRegion` bestimmt die Probenorte für Feuchtigkeit, Dichte und Körnung. Der Unity-Adapter `LiveNestMesh` schreibt Texturen und trianguliert die Polygone. Er verarbeitet die übergebenen Puffer synchron.
5. Der Dienst übernimmt die Revision erst nach erfolgreicher Ausgabe. Bei identischem Schnitt und unverändertem Boden kann der Beobachter die vorhandene Darstellung weiterverwenden.

Die Bereichsangabe beschreibt betroffene Maskenproben. Bei jeder neuen Bodenrevision durchläuft die Referenzimplementierung weiterhin den vollständigen Schnitt. Für eine spätere Teilaktualisierung müssen auch weggefallene Öffnungen, verschobene Reliefkanten und der bisherige Boden einer Spalte korrekt ersetzt werden. Die Gleichheit zur Vollprojektion ist dafür das Abnahmekriterium.

## Zeit und Beobachtung

`SimulationClock` gehört zur Kolonie. Ein Schritt erhöht ihren Tick genau einmal. Alle 240 Schritte beginnt ein neuer Oberflächentag. `SimulationPlaybackService` koordiniert Einzelschritte und zeitgesteuerte Wiedergabe. `TimeScale` und `SimulationSchedule` besitzen Zeitstufe, Restzeit und das bisherige Budget von höchstens 48 Schritten je Aufruf.

`PresentationClock` plant anhand von dargestelltem Tick und Sichtänderungen einen `FrameUpdatePlan`. Die `ObservationPolicy` fordert bei 1× und 4× nach einer Bodenänderung weiterhin eine Darstellung an. Dann bleibt höchstens ein Schritt Restzeit. Bei einem gewählten Beobachtungsstopp entfällt der Rest. Die UI wählt die Ereignisse aus und setzt den Fokus. Kamera und Bildausgabe können während der Pause ohne Simulationsschritt arbeiten.

## Konsequenzen und Prüfung

Die vorhandene Geschwindigkeit, mögliche Zeitverluste bei langsamen Bildern und die volle Projektionsarbeit bleiben zunächst bestehen. GPU-Verfahren, Caches und eine neue Zeitstrategie sind offene Optimierungen. Für Änderungen sind die [Tests der Modellgrenzen](../../unity/Tests/ArchitectureTests.cs), der Versuch `experiment` und der pausierte Bildvergleich im Linux-Player relevant. Der .NET-Test übersetzt die Quellen gemeinsam. Die getrennten Assembly-Grenzen prüft zusätzlich der Unity-Build.
