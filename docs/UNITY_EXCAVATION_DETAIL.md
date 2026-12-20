# Feiner Boden und räumlicher Gründungsschacht · Unity

## Ziel und Vergleichsbasis

Der Spieler soll einzelne Griffe am Boden verfolgen können. Beim Drehen sollen Verlauf und Wandkrümmung des Schachts erkennbar bleiben. Die räumliche Auflösung soll die fachlichen Größen möglichst wenig beeinflussen. Die Versuchsparameter sind keine biologischen Messwerte.

Ausgangsstand `9b74b48`, Saatwert 42, Standardschnitt 10 mm, Schachtänderungen bis Zeile 379 vor dem Verschluss, ohne Zeitraffer. Von 661 Änderungen veränderten bei 0° nur 97 die Silhouette, bei 45° 361 und bei 90° 225. Bei 0° entstanden 30 exakt 16 × 16 Proben große Quadrate. Die Frontansicht zeigt die Wirkung der Gruppierung besonders deutlich. Eine Änderung der Tiefeninformation zählt separat.

## Arbeitspakete und Abnahme

1. **Mandibelkontakt.** Feste Gruppen von 1,333 bzw. 1 mm durch lokale zusammenhängende Griffe ersetzen. Versuchsgrößen 0,25–0,45 mm für die Königin, 0,12–0,30 mm für Arbeiterinnen, Wegprüfung 0,08–0,12 mm statt 0,222 mm. Körper, Ausrichtung, freiliegende Oberfläche und Boden beeinflussen den Griff. Mehrere Griffe ergeben eine Ladung. Abtrag, Bewegung und Animation zeitlich koppeln. Quadratsprünge und Dauer der Gründung vergleichen.
2. **FoundingShaft.** Eigene räumliche Mittellinie, gerundeter variabler Querschnitt mit lokalem Bodenwiderstand, Wurzelkontakt, Körperfreiheit und gleitendem Kammeranschluss. Verschluss und Öffnung am realen Schacht prüfen. Breiten bei mehreren Blickwinkeln und Saatwerten vergleichen.
3. **Partieller Abtrag.** Restmengen nur für angearbeitete Grenzproben speichern. Volle und leere Zellen kompakt halten. Kontur aus der Füllung ableiten. Kein vorzeitiges Durchqueren. Bilanz über Wand, gelöstes und getragenes Material und Ablage einschließlich Unterbrechung und Kopie prüfen.
4. **Räumlicher Schnitt.** Tatsächliche Tiefe, Rückwände, Seitenkrümmung, Licht und lokale Vertiefungen auch bei unveränderter Silhouette zeigen. Zoomabhängige Details und dünnere Schichten prüfen. Voll- und Teilprojektion sowie pausierte Bilder bei gleichen Kameralagen vergleichen. Präsentation besitzt die visuellen Modelle gemäß ADR 0009.
5. **Auflösungsversuch.** Verhaltensregeln, physische Größe eines Griffs und Raster getrennt einstellen. Detail 2 (12 Proben/mm) gegen 4 (24 Proben/mm) testen. Menge, Zeit und Aufwand bei gleichem Maßstab und verschiedenen Richtungen vergleichen. Speicher, Ticks, Gründung, Teilaktualisierung und Rotation messen. Player bei Zoom und 1× bis 32× prüfen, soweit die Umgebung es erlaubt. Standard anhand der Ergebnisse wählen.

## Fortschritt

Die Vergleichswerte bleiben als Referenz erhalten. Nach jedem Inkrement folgen Messergebnisse, Abweichungen und offene Prüfungen.

### Schritte 1 bis 3 · Physisches Modell

Die festen Gruppen sind entfernt. `MandibleGrip` wächst ab dem Kontakt über Flächennachbarn. Eine zeitlich komprimierte Bewegung verbindet mehrere Kontakte in Reichweite. Ein Tick kann damit eine deutlich größere Fläche ändern als der Durchmesser eines einzelnen Griffs. Die Körperhaltung folgt dem Startkontakt des Ticks. Ein separater Animationsframe je Teilgriff wäre bei der aktuellen Spielzeit unrealistisch teuer.

`FoundingShaft` beschreibt die bei der Platzwahl festgelegte Arbeitsfolge der Königin mit gekrümmter Achse, 16 interpolierten Umfangsrichtungen und lokalem Widerstand. Wurzelgewebe wird ausgespart. Ein vollständig blockierter Standort erfordert künftig eine erneute Platzwahl. Die Kammerform der Gründerin bleibt parametrisch. Die Arbeiterinnen arbeiten weiter mit lokalen Regeln. Die Zwischenprüfung an diagonalen Wegen ist vom Abstand der Verhaltensentscheidungen getrennt. Das erste Experiment mit doppelt so vielen Entscheidungen verlängerte einzelne Ausflüge über 1.200 Ticks.

`SoilBoundary` speichert abgelöste Teile an der Wand bis zur Aufnahme. Die kleinste transportierte Einheit bleibt eine ganze Bodenprobe. Eine angearbeitete Probe bleibt auch nach Abbruch gesperrt. Der Schachtverschluss übernimmt alle Luftintervalle am Hals. Die kompakte Luftmaske bleibt erhalten. Die Arbeitsfläche verwendet während des Grabens eine temporäre lokale Belegung.

| Saat | Verschluss bei Tick | Änderungen | Kontur 0° / 45° / 90° | Nur Tiefengrenzen bei gleicher Kontur | Größte neue Fläche in Proben | Quadrate 16 × 16 |
|---|---:|---:|---|---|---|---:|
| 42 | 4544 | 601 | 301 / 290 / 309 | 218 / 220 / 206 | 181 / 190 / 179 | 0 |
| 17 | 4779 | 619 | 310 / 312 / 316 | 234 / 219 / 231 | 173 / 184 / 205 | 0 |
| 73 | 4502 | 591 | 285 / 291 / 315 | 230 / 212 / 194 | 184 / 188 / 192 | 0 |

Gemessen mit `shaft-study`. Eine Änderung der vorderen oder hinteren Tiefengrenze bedeutet einen messbaren Unterschied im Darstellungsmodell. Sichtbarkeit im fertigen Bild hängt zusätzlich von Zoom, Blickwinkel und Wiedergabegeschwindigkeit ab.

### Schritt 4 · Kontur, Tiefe und Schichtdicke

[SectionSettings](../unity/Assets/Simulation/Application/Config/SectionSettings.cs) erlaubt 0,5 bis 50 mm mit **Bild ↓** und **Bild ↑**. Der Startwert bleibt 10 mm. Für den Vergleich bei pausierter Welt die Kammer fokussieren und mit **←** und **→** drehen. Eine dünne Schicht kann den gekrümmten Schacht teilweise verlassen.

- Die Präsentation speichert in `CavityProfile` je Bildprobe die erste und letzte Öffnung in Sechzehnteln des Probenabstands, betroffene Tiefenbereiche und den höchsten gelösten Anteil. Der Unity-Adapter überträgt Öffnung, komprimierte Rückwandtiefe, Spanne bis ca. 8 mm und Anbruch in vier Texturkanälen.
- Der Shader schätzt aus benachbarten Tiefenwerten die Neigung der Wand. Der Bildmaßstab bestimmt die Filterstufe. Die Geometrieauflösung bleibt konstant. Bei reinem Tiefenwechsel genügt ein Texturupdate, soweit die Tiefenbereiche für das Konturmodell gleich bleiben.
- Die Darstellung umfasst die äußeren Grenzen. Getrennte Hohlräume auf demselben Sichtstrahl können im dicken Schnitt zusammenfallen. In der Simulation bleiben sie getrennt. Für deren Untersuchung die Schicht verschmälern.

Bei Saat 42, Tick 6.500, 14 Winkeln und 360 Höhen beträgt das kleinste Verhältnis der schmalsten zur breitesten Ansicht auf derselben Höhe **91,1 %**. Die engste Stelle misst 38 Proben, etwa 3,17 mm. Alle Ränder stimmen mit einem breiten Referenzschnitt überein. Das ist eine Messung des Schachts außerhalb der Kammer. Der Test verlangt mehr als 75 % als technische Abgrenzung zu einem quadratischen Querschnitt. Voll- und Teilprojektion stimmen auch nach Anbruch, Abbruch, Wiederaufnahme, Verschluss und Öffnung überein. Der Vergleich umfasst die Tiefenwerte und die Konturgeometrie.

### Schritt 5 · Getrennte Parameter und Rasterversuch

[ExcavationSettings.Geometry](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs) legt die beiden Griffbereiche, die Reichweiten einer Bewegung (1,60 und 1,15 mm) und den maximalen Abstand vor Rundung bei der Wegprüfung (0,1112 mm) fest. Die Wahl der Verhaltensregel bleibt davon getrennt. Standard ist [415](NEST_FINE.md). Die Einstellung `SOIL_DETAIL_4` ist ein Kompilierschalter für das physische Raster. In Unity kann man ihn bei den Scripting Define Symbols für das Bauziel ergänzen und nach dem Versuch wieder entfernen. Der Player verwendet weiterhin Detail 2. Die Größen eines Griffs sind Modellparameter, die realisierte Menge hängt auch von der Kontaktfläche und der Diskretisierung ab.

| Saat | Verschluss 2 / 4 in Ticks | Freies Volumen 2 / 4 in mm³ | Reserve 2 / 4 in Modelleinheiten |
|---|---:|---:|---:|
| 42 | 4544 / 4686 | 661,59 / 658,32 | 3,273 / 3,103 |
| 17 | 4779 / 4898 | 678,77 / 675,55 | 2,985 / 2,842 |
| 73 | 4502 / 4663 | 669,67 / 666,02 | 3,324 / 3,130 |

Das feinere Raster verdoppelt die Zahl der Proben je Achse von 12 auf 24 je mm. Das Gründungsvolumen weicht bei allen drei Saatwerten um weniger als 0,6 % ab. Die Königin verbraucht bei Detail 4 etwas mehr Reserven. Die Versuche prüfen das Verhalten im Modell. Es gibt keine biologische Kalibrierung der Tickdauer.

Reproduktion aus dem Projektverzeichnis mit .NET 10 im Suchpfad. Separate Ausgaben erlauben den Vergleich ohne Umschreiben der Spielregeln.

```bash
dotnet build unity/Tests -c Release -o build/detail/d2
dotnet build unity/Tests -c Release -p:DefineConstants=SOIL_DETAIL_4 -o build/detail/d4
for level in d2 d4; do
    runner="build/detail/$level/Section.dll"
    dotnet "$runner"
    dotnet "$runner" shaft-study
    dotnet "$runner" section-benchmark 3000
    dotnet "$runner" soil-benchmark
    dotnet "$runner" section-benchmark
done
dotnet build/detail/d2/Section.dll experiment
```

### Visuelle Prüfung und Aufwand

Im Linux-Player bei 1152 × 720, Saat 42, Tick 36.000 und 59 Arbeiterinnen wurden zwölf Bilder mit `--capture-section` aufgenommen. Die Aufnahme der Front und die Rückkehr zur selben Kameralage unterscheiden sich an drei Pixeln um eine Rotstufe. Bei `--capture-colony` zeigt `shaft.png` die Gründerin bei Tick 642 mit einer Portion am unteren Ende des Schachts. An einigen Seitengängen sind in der Nahaufnahme noch gerade Kanten zu erkennen. Einzelne Gliedmaßen verschwinden beim Blick durch die vordere Wand. Die Kamera kann mehrere Individuen aufeinander projizieren.

Die Werte sind lokale Einzelmessungen. Während der Messungen liefen weitere Lasttests und teilweise der Compiler. Vorher und nachher verliefen auch die Kolonien unterschiedlich. Für einen isolierten Leistungsvergleich dieselben Versuche nacheinander wiederholen.

| Messung mit .NET 10 Release | Detail 2 | Detail 4 |
|---|---:|---:|
| Kleinste relative Breite im Drehversuch | 91,1 % | 92,7 % |
| Schmalste Stelle | 38 Proben, 3,17 mm | 75 Proben, 3,13 mm |
| Drehung bei Tick 3.000, 48 Ansichten, indiziert | 8,91 ms | 37,54 ms |
| Dünner Schnitt, 12 Ansichten, indiziert | 0,90 ms | 3,98 ms |
| Wachstum ab Tick 3.000, 31 Ansichten inkl. erster Vollprojektion | 1,40 ms | 5,94 ms |
| Maximaler Prozessspeicher im Schnittversuch bei Tick 3.000 | 211 MiB | 633 MiB |

Seit dem Ausgangsstand stieg der Aufwand der indizierten Projektion bei Tick 36.000 im Standardraster von 3,68 auf 14,80 ms pro Drehansicht und im Wachstum von 0,109 auf 0,422 ms. Der aktuelle Schnitt enthält mehr Arbeit für die Tiefeninformation. Sowohl im Schachttest als auch in der späteren Welt stimmen die indizierten Ergebnisse mit der vollständigen Projektion überein.

Der [Player-Lasttest](UNITY_PERFORMANCE_RESULTS.md) mit Detail 2 in einer separat instrumentierten Kopie ergab beim zweiten Durchlauf in Pause 49,55 FPS, bei 1× 44,15 FPS, bei 4× 24,02 FPS, bei 8× 20,12 FPS, bei 16× 6,61 FPS und bei 32× 6,70 FPS. Bei 4× schaffte er 79,52 der angeforderten 80 Schritte/s und bei 32× 316,36 von 640. Die Drehung in Pause erreichte 9,17 FPS, mit Karte 6,92 FPS. Die Bildraten schwankten unter Last deutlich. Bei 1× enthielt der erste Messlauf zwei Stillstände über zwei Sekunden. Die zusätzliche Zoomfahrt (60 Bilder pro Richtung, Faktor 0,97 bzw. Kehrwert) erreichte im dritten Lauf 47,04 FPS über 377 Bilder. Dabei gab es keinen Neuaufbau des Terrains und keine Änderung des Simulationszustands. Der iPhone-Test fehlt. Der normale Player enthält keine Messinstrumentierung.

### Nestbau mit Arbeiterinnen

Für diese Messreihe lief `soil-benchmark` ab dem Einstieg **Nestbau** mit Regel 387 für 30.000 weitere Schritte. Der Vergleich entstand vor der unten dokumentierten Korrektur der Wegerinnerung. Die Initialisierung ist aus den Laufzeiten herausgerechnet. Das Experiment prüft bei jedem Schritt die Materialbilanz, das Überleben der Königin und das Vorhandensein von Arbeiterinnen.

| Saat | Zeit vorher, s | Zeit 2 / 4, s | Aushub 2 / 4, mm³ | Arbeiterinnen 2 / 4 | Ladungen 2 / 4 |
|---|---:|---:|---:|---:|---:|
| 17 | 9,56 | 10,58 / 337,61 | 930,2 / 841,1 | 45 / 49 | 257 / 233 |
| 42 | 7,09 | 13,04 / 380,85 | 1333,6 / 1179,9 | 62 / 57 | 362 / 311 |
| 73 | 8,12 | 12,26 / 351,86 | 1062,1 / 869,7 | 53 / 55 | 281 / 231 |

Der Spitzenwert des residenten Prozessspeichers betrug 132 bzw. 655 MiB im Lasttest über alle drei Saatwerte. Die im Laufe eines Einzelversuchs kumulierten Allokationen lagen bei 228–306 bzw. 1528–1979 MiB. Bei verdoppelter linearer Auflösung kosten diese Verläufe etwa das 29- bis 32-Fache. **Detail 2 bleibt Standard**. Die kleine Verbesserung der relativen Schachtbreite rechtfertigt diese Mehrkosten im Live-Spiel derzeit nicht. Die geänderte Körnung kann das spätere Verhalten verändern. Insbesondere gelten frühere Rangfolgen der Grabregeln nur für den jeweils vermessenen Stand.

### Folgeprüfung · Wegerinnerung beim Ausbauen

Mit dem geänderten Boden und der bisherigen Abzweigwahl blieb `colony` vor der Prüfung eines zweiten unterbrochenen Puppentransports stehen. Bei Saat 49 trugen die Arbeiterinnen bis Tick 60.000 dreizehn unterschiedliche Puppen, nur eine davon weiter als 0,58 Welteinheiten horizontal vom Kammermittelpunkt. Beim Ausgangsstand vor der Bodenänderung gelang der zweite Transport bei Tick 32.339.

Im Kontrollversuch änderte eine neue Abzweigung zweimal die Auswahl gleich am ersten Wegpunkt. Die Trägerin erinnert sich jetzt an den tatsächlich begangenen Weg zu einer geeigneten Nische. Die Prüfung des Durchlasses einschließlich Ladung bleibt bei jedem Schritt aktiv. Die Reichweite des Gedächtnisses ist durch die Länge des Besuchs begrenzt. Bei Saat 49 kam die zweite Puppe bei Tick 51.678 in den Gang. Der gezielte Test `dotnet run -c Release --project unity/Tests -- gallery-transport 49` unterbricht genau diesen zweiten Transport. Die Trägerin fiel aus und die Puppe wurde geborgen. Die bisherige Distanz, das Zeitfenster und die Anforderungen an den Verbleib der Puppe sind gleich geblieben.

Nach der Korrektur ergeben sich auf Detail 2 bei `soil-benchmark` folgende Werte. Die Laufzeiten der beiden Raster oben beziehen sich auf den vorherigen Paarvergleich. Im Vergleich mit der Ausgangsversion sind die zusätzlichen Kosten und der geänderte Verlauf zu berücksichtigen.

| Saat | Arbeiterinnen | Aushub in mm³ | Ladungen |
|---|---:|---:|---:|
| 17 | 44 | 964,9 | 261 |
| 42 | 64 | 1207,1 | 339 |
| 73 | 57 | 1086,4 | 287 |

Im zusätzlichen Schnittversuch bei Tick 36.000 mit Detail 4 vor der Wegkorrektur stimmten Referenz und indizierter Schnitt ebenfalls überein. Das früh gestartete Messprogramm verwendete noch die erste Zusammenführung der Tiefenwerte. Die indizierte Projektion brauchte bei Drehung 95,88 ms, im dünnen Schnitt 7,27 ms und im Wachstum 72,33 ms je Ansicht. Nach der Wegkorrektur und Optimierung des Tiefenprofils lag der Kontrolllauf mit Detail 2 bei 18,67 / 3,51 / 7,09 ms. Geometrie, Hintergrundlast und Änderungsumfang unterscheiden sich. Für den direkten Rastervergleich dient der oben ausgewiesene Versuch bei Tick 3.000.

Der reguläre Player in `build/unity/linux/` wurde danach neu gebaut. Im abschließenden Lauf mit `--capture-section` bei Tick 36.000 ab Gründung hatte die Kolonie 54 Arbeiterinnen. Die Rückkehr zur Front weicht an zwei Pixeln um höchstens eine Farbstufe ab. Lokale Aufnahmen in `build/detail/memory-screens/`, Nahaufnahme der ersten Gründungsarbeiten in `build/detail/colony-screens/shaft.png`. Der Linux-Player nutzt Mono. Dessen Verläufe und die .NET-Versuche ab dem Einstieg Nestbau sind getrennt zu bewerten.

### Regressionen und offene Punkte

- Nach der Wegkorrektur bestanden das Bauen der fünf Assemblies und des Linux-Players, `experiment` mit fünf Einstiegen und drei Saatwerten, `section-benchmark`, `soil-benchmark` und `gallery-transport 49`. Bei Saat 42 zählte der Nestbauversuch zwei geschätzte Seitenkammern nach 30.000 Schritten. Der Schachttest setzt bei der Gründerin an. Der Einstieg **Nestbau** setzt nach der Gründung an. Die Verläufe sind getrennt zu vergleichen.
- Im vollständigen Test `colony` bestanden nach der Korrektur beide Unterbrechungen für zwölf Saatwerte. Danach brach der Test bei `Space and contact feedback` ab. Spätere Prüfungen dieses Durchlaufs bleiben damit offen.
- `front-study 17,42,73 387` reproduziert diesen Befund bereits mit dem Ausgangsstand. Bei vier vorgegebenen Kontakten betrugen die Ablagen bei den ersten und letzten 60 von 180 Besuchen vor der Änderung 47 → 54, 50 → 48 und 48 → 49. Jetzt sind es 48 → 51, 49 → 35 und 45 → 54. Ohne Kontakte entstanden in allen Fällen null Ablagen. Bei 17 und 73 erfüllt die Regel das Rückgangskriterium in beiden Ständen nicht. Insbesondere bei 73 wird die Abweichung größer. Ein separater Verhaltensversuch sollte tatsächliche lokale Begegnungen und freien Raum am Arbeitsort über die Zeit vergleichen. Die Bewertungsschwelle bleibt unverändert.
