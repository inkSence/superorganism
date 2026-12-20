# Unity · Fünf Schritte zur flüssigeren Simulation

Dieser Plan hält für **Kolonie live** die vereinbarte Reihenfolge und ihre Nachweise fest. Die Nummern folgen der empfohlenen Umsetzungsreihenfolge. Die GPU-Projektion ist eine bedingte fünfte Etappe.

**Wiedereinstieg** · Ausgangsstand `f01fd82` hat die Architektur vorbereitet. Die vier CPU-Schritte sind auf Linux geprüft. Schritt 5 entfällt nach Messung. [Abschlussbericht mit Zielerreichung und Messroutine](UNITY_PERFORMANCE_RESULTS.md) · [Entwicklungsstand](DEVELOPMENT_STATUS.md)

| Nr. | Vorhaben | Stand | Implementierungscommit | Tests und Messwerte vorher → nachher |
|---|---|---|---|---|
| 1 | Partielle Terrainaktualisierung | Verifiziert | `70284ce` | 4× von 13,27 auf 39,86 FPS, 158 Teilaufbauten à 10,18 ms, keine Vollaufbauten. Masken und Konturen geprüft. |
| 2 | Simulationsgeschwindigkeit und Bildrate entkoppeln | Verifiziert | `8ba8fd3` | Unregelmäßige Bildzeiten auf allen fünf Stufen, Stopp am 7. Tick und 32 überzählige Schritte geprüft. 4× von 58,48 auf 79,82 Schritte/s. |
| 3 | Bodeneigenschaften zwischenspeichern | Verifiziert | `391fab7` | Zwei Ebenen bis 2,11 MiB Nutzdaten bei 384 × 120. 2/7 Treffer in der Invalidierungsprüfung, Werte exakt. 4× Textur von 37,43 auf 2,38 ms. |
| 4 | CPU-Projektion des 3D-Schnitts beschleunigen | Verifiziert | `f779965`, `92954be` | Drehung mit Karte von 84,12 auf 18,45 ms Projektion und von 7,27 auf 13,33 FPS. 4× Teilaufbau 3,49 ms. Danach Linux-Berechnung auf bis zu vier Arbeitsbereiche verteilt und die Draufsicht inkrementell aufgebaut. |
| 5 | GPU-Projektion bei weiterem Bedarf | Entfällt | Entscheidung nach `92954be` | Bei Drehung mit Karte bleiben rechnerisch 58,70 ms ohne Projektion. Das Ziel sind 33,33 ms. |

**Fortschritt belegen** · Je Schritt den Stand auf „Implementiert“ und nach erfolgreicher Prüfung auf „Verifiziert“ setzen. Dazu Commit, Testfälle, Messaufbau, Vorher-Nachher-Werte und verbleibende Abweichungen direkt hier oder über einen verlinkten Messbericht festhalten. Die Zielerreichung separat ausweisen. Falls Schritt 5 entfällt, die Entscheidung mit Messwerten begründen.

## Gemeinsame Leitplanken

- Die Simulation behält 12 Materialproben je Millimeter und Achse, die verfeinerte Kontur, die individuelle Biologie und Grabregel 387 als Standard. Die vollständige CPU-Projektion bleibt die Referenz.
- Nach [ADR 0008](adr/0008-unity-observation-section.md) und [ADR 0009](adr/0009-unity-presentation-models.md) besitzt die Domäne die Welt. Die Anwendung liefert Abfragen und steuert die Wiedergabe. Die Präsentation modelliert die Regeln der Darstellung je Beobachter. Services koordinieren die Modelle. Unity-spezifische Verfahren bleiben in Adaptern hinter Ports.
- Jedes Inkrement einzeln gegen den unmittelbar vorherigen Stand prüfen. Bei gleicher Schrittzahl müssen Kolonie, Materialbilanz und Gelände unabhängig von Kamera, Bildrate und Projektion reproduzierbar bleiben.

## 1. Partielle Terrainaktualisierung

**Ausgangslage vor dem Umbau** · Eine neue Bodenrevision löst selbst bei unveränderter Kamera einen vollständigen Neuaufbau aus. Die betroffene Region wird bereits ermittelt.

- [x] `TerrainHistory`, `SectionGeometry` und `SectionUpdatePlan` nutzen, um mehrere Griffe zu bündeln und Änderungen außerhalb des Schnitts ohne Neuaufbau zu übernehmen.
- [x] Nur betroffene Bereiche von Maske, Kontur, Mesh und Öffnungstextur ersetzen. Den Konturrand, überlagerte Hohlräume und die bisherige und neue Reliefkante berücksichtigen.
- [x] Bei Weltwechsel, geänderter Schnittebene oder abgelaufener Historie vollständig neu lesen. Die Revision erst nach erfolgreicher Ausgabe übernehmen.

**Prüfung** · Teil- und Vollprojektion nach Abtrag, Verschluss, Wiederöffnung und mehreren räumlich getrennten Griffen vergleichen. Auch Randfälle an Bereichsgrenzen und schräge Schnitte prüfen. Aktualisierungszeit und Anteil vollständiger Neuaufbauten bei fester Kamera messen.

## 2. Simulationsgeschwindigkeit und Bildrate entkoppeln

**Ausgangslage vor dem Umbau** · Bei 1× und 4× bleibt nach einem Griff höchstens ein Tick Restzeit. Bei 4× erreichte der frühere Player nur 23,41 der gewünschten 80 Schritte pro Sekunde.

- [x] `SimulationSchedule` und `SimulationPlaybackService` so weiterentwickeln, dass langsame Bilder fällige Schritte erhalten. Nachholarbeit begrenzen und Rückstände messbar machen.
- [x] Über `PresentationClock`, `FrameUpdatePlan` und `ObservationPolicy` entscheiden, wann ein Bild nötig ist. Explizite Ereignisstopps, Pause und Einzelschritt exakt erhalten.
- [x] Prüfen, wann mehrere Ticks pro Bild und interpolierte Bewegungen sinnvoll sind. Beobachtung, Zeitraffer und Experiment sind mögliche Modi. Ihre Einführung als Bedienoption bleibt offen.

**Prüfung** · Identische Eingaben mit regelmäßigen und unregelmäßigen Bildzeiten abspielen. Zustand nach gleicher Tickzahl, Stoppzeitpunkt, Rückstand, FPS und tatsächliche Schritte pro Sekunde für alle Zeitstufen vergleichen. Kamerafahrten in Pause dürfen keinen Tick auslösen.

## 3. Bodeneigenschaften zwischenspeichern

**Ausgangslage vor dem Umbau** · Dichte und Körnung sind ortsfest. Feuchtigkeit verändert sich im Simulationsverlauf. Derzeit werden die drei Kanäle gemeinsam abgetastet.

- [x] Über `SoilAppearanceRegion` statische Proben wiederverwenden und Feuchtigkeit passend zur fachlichen Änderung aktualisieren.
- [x] Gültigkeit nach Welt, räumlicher Lage, Abtastung und Änderungsstand festlegen. Speicherbedarf begrenzen. Optische Shaderdetails dürfen die Bodenwerte der Simulation nicht beeinflussen.

**Prüfung** · Gegen direkte Abtastung bei Tageswechsel, Kamerarückkehr, neuer Welt und kopierter Sitzung vergleichen. Zeit für die Bodentextur, Trefferquote und Speicherverbrauch messen.

## 4. CPU-Projektion des 3D-Schnitts beschleunigen

**Ausgangslage vor dem Umbau** · Beim Drehen wechselt die sichtbare Schicht. Die Projektion durchläuft dabei bisher alle Luftintervalle.

- [x] Räumlich eingrenzen, welche Bodenbereiche die endliche Schnittschicht treffen können. Auch dünne Schichten, Randberührungen und beinahe parallele Blickrichtungen berücksichtigen.
- [x] Die optimierte Projektion hinter `ISectionProjection` mit der Referenz vergleichen. Parallelisierung unabhängiger Bereiche über Unity Jobs und Burst nur bei messbarem Zusatznutzen prüfen.

**Prüfung** · Masken, Relief und Konturen über eine volle Drehung sowie bei Vor- und Rückfahrt vergleichen. Projektionszeit, gesamte Bildzeit und Kosten der Indexpflege bei wachsendem Nest getrennt messen.

## 5. GPU-Projektion bei weiterem Bedarf

**Entscheidung** · Der übrige Geländeaufbau kostet bei Drehung mit Karte rund 30,40 ms pro Bild, die Projektion 11,71 ms. Die beiden folgenden Versuche bleiben zurückgestellt, bis der übrige Aufwand klein genug ist, um durch eine schnellere Projektion das Bildbudget zu erreichen.

- Bei nachgewiesenem Bedarf einen Compute Shader als Unity-Adapter erproben. CPU-Referenz und Rückfall auf unterstützten CPU-Betrieb erhalten.
- Gesamtkosten einschließlich Datenübertragung, Synchronisation, eventuellem Rücklesen und Grafikspeicher gegen die optimierte CPU-Version messen.

**Prüfung** · Identische Kamerafahrten, Belegungsmasken und sichtbare Öffnungen vergleichen. Nur bei belegtem Vorteil und korrekter Darstellung übernehmen. Plattformunterstützung und offene Gerätetests festhalten.

## Messprotokoll und vorläufige Ziele

Die [Lasttests zu bcab63c](UNITY_LOAD_TESTS.md) sind historische Vergleichswerte. Die Drehprobe beim Architekturumbau lief teilweise unter zusätzlicher Last. Die [frische Ausgangsmessung und der Abschlusslauf](UNITY_PERFORMANCE_RESULTS.md) liefen auf demselben Rechner ohne konkurrierende Tests.

| Messgröße im Linux-Player | Historischer Wert | Angestrebter Wert |
|---|---:|---:|
| Pause, feste Kamera | 58,76 FPS | 60 FPS |
| Normaltempo | 31,68 FPS | 60 FPS |
| Vierfaches Tempo | 15,32 FPS | mindestens 30 FPS |
| Drehung in Pause mit Draufsicht | 7,46 FPS | mindestens 30 FPS |
| Tatsächliche Schritte pro Sekunde bei 1× / 4× / 8× / 16× | 16,84 / 23,41 / 159,71 / 303,34 | mindestens 19 / 76 / 152 / 304, jeweils 95 % des Solls |
| Partielle Geländeaktualisierung | bisher nur Vollaufbau gemessen | unter 5 ms |

Für den Vergleich Saatwert 42, Tick 36.000, 1152 × 720, OpenGL und dieselbe VSync-Einstellung verwenden. Nach zwölf Aufwärmbildern je acht Sekunden bei Pause, 1×, 4×, 8×, 16× und 32× messen. Für eine volle Drehung 48 Schritte à 7,5° mit und ohne Draufsicht verwenden. Wiederholungen, Hardware, Build und Koloniegröße festhalten. Mittelwerte, P95 der Bildzeiten, Bilder über 100 ms und tatsächlichen Simulationsfortschritt ausweisen.

Die [Architekturtests](../unity/Tests/ArchitectureTests.cs) und `dotnet run -c Release --project unity/Tests -- experiment` prüfen die Modelle. Der Unity-Build prüft die Assembly-Grenzen. Für den Bildvergleich den jeweiligen Linux-Player mit `--capture-section` und separatem Ausgabeordner starten. Die darin enthaltene Drehprobe erfasst CPU-Zeit ohne vollständige Bildausgabe. FPS im laufenden Player separat messen. Aussagen zum iPhone SE 2020 benötigen eigene Gerätetests.
