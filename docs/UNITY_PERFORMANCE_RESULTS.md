# Unity · Vergleich des beweglichen Nestschnitts

## Messaufbau

Linux, Intel Core i5-8350U, Intel UHD Graphics 620, Unity 6000.7.0f1 mit Mono und OpenGL, VSync 1 bei 60 Hz und 1152 × 720 Pixeln. Gleiche isolierte Projektkopie vor und nach den Änderungen, inklusive der vorgefundenen lokalen Darstellung. Keine gleichzeitigen Builds oder Rechentests während der Player-Messungen. Jede Messreihe beginnt mit Saatwert 42 und Grabregel 387. Jeder Fall verwendet eine eigene Kopie von Tick 36.000 mit 68 Arbeiterinnen. Nach zwölf Aufwärmbildern folgen acht Sekunden bei fester Kamera in der Ansicht Nestbau oder eine Umdrehung in 48 Schritten à 7,5°. Materialbilanz und Überleben der Königin werden je Bild geprüft.

Je Stand und Fall ein Durchlauf. Vorher ist der unmittelbar gemessene Stand `d2485a8`. Die [früheren Lasttests](UNITY_LOAD_TESTS.md) dienen der Einordnung. Die Tabelle zeigt Mittelwerte und das 95. Perzentil der Bildzeiten. Laufzeitstreuung, VSync und die bei höherem Durchsatz tatsächlich weiter entwickelte Kolonie begrenzen die Vergleichbarkeit kleiner Unterschiede.

## Ergebnisse im Player

Die Geländezeit umfasst die Projektion, die Bildung der Kontur und die synchrone Übergabe an Unity, soweit das Bild eine Änderung benötigt. Die Projektionszeit ist darin enthalten. Für die Textur wird die Bodenansicht separat gemessen. Diese Zeiten sind Mittel pro Aufruf, keine GPU-Zeit. Null bei fehlendem Aufruf bedeutet, dass dafür keine Arbeit anfiel.

| Fall | FPS | P95 ms | Bilder über 100 ms / gesamt | Schritte/s | Gelände ms | davon Projektion ms | Bodenansicht ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| Pause | 56,76 → 57,13 | 30,57 → 21,10 | 0/455 → 0/458 | 0,00 → 0,00 | 0,00 → 0,00 | 0,00 → 0,00 | 0,00 → 0,00 |
| 1× | 29,46 → 56,00 | 117,32 → 44,20 | 41/237 → 0/449 | 15,29 → 19,95 | 59,45 → 2,22 | 37,06 → 1,79 | 0,00 → 0,00 |
| 4× | 13,27 → 37,11 | 117,90 → 40,39 | 66/107 → 2/297 | 20,96 → 79,71 | 57,73 → 4,60 | 35,85 → 2,14 | 0,00 → 2,98 |
| 8× | 12,99 → 27,07 | 205,24 → 93,30 | 43/104 → 8/217 | 159,71 → 159,67 | 59,83 → 6,19 | 37,00 → 3,18 | 34,84 → 3,28 |
| 16× | 6,46 → 20,18 | 292,57 → 113,85 | 38/52 → 20/162 | 271,52 → 316,45 | 60,20 → 7,88 | 37,11 → 3,93 | 35,73 → 2,96 |
| 32× | 6,20 → 10,57 | 261,11 → 174,94 | 41/50 → 38/85 | 285,28 → 500,33 | 57,58 → 9,44 | 35,54 → 4,61 | 33,81 → 2,74 |
| Drehen | 6,79 → 14,13 | 182,10 → 79,60 | 46/48 → 0/48 | 0,00 → 0,00 | 98,41 → 42,49 | 78,77 → 11,81 | 37,15 → 10,37 |
| Drehen mit Karte | 6,84 → 14,20 | 174,68 → 78,22 | 46/48 → 0/48 | 0,00 → 0,00 | 97,62 → 42,11 | 78,10 → 11,71 | 37,11 → 10,53 |
| Drehen mit Karte bei 4× | 5,02 → 11,71 | 234,20 → 143,09 | 48/48 → 6/48 | 13,29 → 78,77 | 96,38 → 40,94 | 77,01 → 12,59 | 35,76 → 10,03 |

## Auswertung

Der Endstand ist `92954be`. Bei 1× stieg die Bildrate um 90 %, bei 4× um 180 %. Bei 4× liefen zugleich 638 statt 169 Ticks in rund acht Sekunden. Die Rate von 79,71 Schritten/s entspricht 99,6 % des Solls. Vorher dauerte die Simulation zu kurz für einen Tageswechsel, danach gab es zwei. Deshalb erscheinen bei 4× erst in der zweiten Messung Kosten für die Bodenansicht.

| Ziel | Ergebnis |
|---|---|
| 60 FPS in Pause und bei 1× | Knapp verfehlt mit 57,13 und 56,00 FPS |
| Mindestens 30 FPS bei 4× | Im Mittel erreicht, P95 mit 40,39 ms weiter über dem Bildbudget |
| 95 % der Sollschritte bis 16× | Alle vier Stufen erreicht. Bei 32× bleiben 500,33 von 640 Schritten/s |
| Teilaufbau unter 5 ms | Bei 1× und 4× im Mittel erreicht. 35 bzw. 149 Aufrufe, keine Vollabfragen. Ab 8× blieb der Mittelwert der Geländezeit darüber |
| Drehung mit Karte in Pause bei mindestens 30 FPS | Verfehlt mit 14,20 FPS. Alle 48 Bilder blieben unter 100 ms |

Der maximale residente Speicher des gesamten Players einschließlich Vorlauf und Weltkopien stieg von rund 354 auf 370 MiB. Zwei Ebenen der Bodenansicht mit je 384 × 120 Proben aus drei 64-Bit-Werten belegen zusammen 2,11 MiB zuzüglich Spaltenpuffern und Verwaltungsdaten. Der Test für Cachegültigkeit hat zwei Treffer unter sieben Abfragen. Bei unveränderter Ebene sind alle Tageswechsel Treffer für die statischen Werte. Während einer durchgehenden Umdrehung mit 48 verschiedenen Ebenen kann der Cache keine dieser Ebenen erneut verwenden. Der Intervallcache für die Projektion hat höchstens 16.384 Einträge. Der Zeilenindex wächst mit dem abgetasteten Nest.

### Wirkung der Inkremente

| Stand | Vergleich mit dem vorherigen Stand |
|---|---|
| `70284ce` | Teilaktualisierung und Kameragrenzen brachten bei 4× 39,86 statt 13,27 FPS. Der Zeitverlust blieb mit 58,48 von 80 Schritten/s sichtbar. |
| `8ba8fd3` | Der Zeitplan erreichte bei 4× 79,82 Schritte/s und 34,42 FPS. Die Simulation bearbeitete dadurch mehr Griffe. |
| `391fab7` | Ein Tageswechsel bei 4× kostete für die Bodenansicht 2,38 statt 37,43 ms. Bei Drehung mit Karte sank die Zeit für neue Ebenen von 37,55 auf 21,13 ms. |
| `f779965` | Die Projektion beim Drehen mit Karte sank von 84,12 auf 18,45 ms. Die Bildrate stieg von 7,27 auf 13,33 FPS. |
| `92954be` | Die Linux-Ausführung mit maximal vier Arbeitsbereichen, Wiederverwendung identischer Streifen und inkrementeller Karte brachte die Projektion auf 11,71 ms und die Bodenansicht auf 10,53 ms. Bei Drehung mit Karte und laufender Simulation stieg die Bildrate von 6,76 auf 11,71 FPS. |

Ein zusätzlicher Zwischenlauf vor der letzten Bereinigung ergab 44,47 FPS bei 4× und 17,20 FPS beim Drehen mit Karte in Pause. Das zeigt die Schwankung der Einzelmessungen. Die Haupttabelle verwendet den Abschlusslauf.

### Entscheidung zur GPU

Bei Drehung mit Karte in Pause brauchte ein Bild im Mittel 70,41 ms. Davon entfielen 11,71 ms auf die Projektion, rund 30,40 ms auf den übrigen Geländeaufbau und 10,53 ms auf die Bodenansicht. Die verbleibende Zeit enthält weitere Arbeit und Wartezeiten des Players. Selbst ohne Projektionskosten blieben bei unveränderten übrigen Zeiten rund 58,70 ms gegenüber dem Ziel von 33,33 ms. Deshalb entfällt der bedingte Compute-Shader-Versuch. Es gibt keinen gemessenen GPU-Vergleich. Auch für Unity Jobs und Burst fehlt ein Nachweis, dass sie hier einen zusätzlichen Vorteil gegenüber der getesteten C#-Ausführung bringen.

Der nächste messbare Ansatz ist eine getrennte Zeitmessung von Konturerzeugung, Triangulierung, Normalenberechnung und Texturübertragung. Die Öffnungstextur ändert nur abweichende Pixel und überspringt reine Reliefänderungen. Bei geänderten Öffnungen erzeugt Unity weiterhin die Mipmaps der Textur mit `Apply`. Eine räumlich begrenzte GPU-Übertragung wurde nicht nachgewiesen.

### Separater .NET-Vergleich

Ohne gleichzeitigen Build oder Player, Saatwert 42, .NET 10 Release. Zeiten in ms pro Abfrage. Der Referenzweg berechnet das gesamte Bild aus den Intervallen neu. Der indizierte Weg liest bei Bewegung ebenfalls die ganze Ebene, bei Wachstum nur die erforderlichen Änderungen. Der Aufwand für Indexaufbau bzw. -pflege ist getrennt ausgewiesen. Der Kaltstart enthält auch einmalige Laufzeitkosten.

| Abfragen | Referenz | Indizierte Projektion | Index |
|---|---:|---:|---:|
| Erstes Bild | 70,313 | 33,974 | 69,822 |
| 48 Blickwinkel | 37,618 | 3,500 | 0,057 |
| 12 Fahrpositionen im dünnen Schnitt | 15,045 | 1,256 | 0,053 |
| Ebenenwechsel und 30 Gruppen à 8 Ticks | 33,165 | 0,099 | 0,005 |

## Verifizierter Stand

Die Grundtests, der Schnittvergleich, `experiment` und der reguläre Unity-Linux-Build bestanden. Das Experiment umfasst 256 Parameterkombinationen und fünf Einstiege für 17, 42 und 73. Saatwert 42 endete nach 30.000 Ticks ab Nestbau weiterhin mit 64 Arbeiterinnen, 1.104,7 mm³ Abtrag und fünf geschätzten Kammern. Die gesonderte Prüfung `colony` mit der bekannten offenen Seitenkammerprüfung bei 17 wurde nicht wiederholt.

Die zwölf Aufnahmen des regulären Players bei Tick 36.000 wurden mit dem Stand nach dem Architekturumbau verglichen. Zehn Bilder sind RGB-pixelgleich. In `roots.png` weichen sieben Pixel ab, in `oblique-roots.png` elf. Die größte Abweichung beträgt 13 von 255 je Farbkanal. Während dieser Bildprüfung liefen auch die Kolonieexperimente. Die Bildprüfung geht in keine FPS-Angabe ein. Die lokalen Aufnahmen liegen in `build/perf/screens/`, die Referenzen in `build/architecture/screens/`.

## Funktionsprüfung und Wiederholung

- Mit `dotnet run -c Release --project unity/Tests` die Tests für Zeit, Änderungsverlauf, Ausgabefehler, Griffe, Verschluss, Wiederöffnung und Bodenwerte ausführen. Die Wiedergabe vergleicht alle Zeitstufen bei gleichmäßigen und ungleichmäßigen Zeitabständen. Eine gewählte Beobachtung stoppt genau am Ereignis. Einzelticks verwenden denselben Simulationsschritt.
- Mit `dotnet run -c Release --project unity/Tests -- section-benchmark` den vollständigen CPU-Pfad und die indizierte Projektion vergleichen. Die beiden Wege teilen die geometrischen Regeln zum Schneiden eines Intervalls. Verglichen werden jede Zeilengrenze, Belegung der drei Tiefenlagen, Reliefkante, Polygone, Kameraausschnitt und die Karte. Die Karte wird zusätzlich gegen die direkte Vereinigung aller Intervalle geprüft. Der Kaltstart enthält die erstmalige Indexierung, bei Drehung und Wachstum wird die Indexpflege separat gemessen.
- Mit `dotnet run -c Release --project unity/Tests -- experiment` die Kolonieexperimente prüfen. Laufzeiten aus .NET und dem Mono-Player getrennt auswerten.
- Für den Player-Test eine frische Kopie von `unity/{Assets,Packages,ProjectSettings}` unter `build/measurement/unity/` anlegen. Nur in dieser Kopie mit `git apply --directory=build/measurement/unity unity/Tests/measure-load.patch` aus dem Repository die [Messroutine](../unity/Tests/measure-load.patch) einfügen. Sie ist für den hier geprüften Quellstand bestimmt. Die normalen Builds enthalten diese Instrumentierung nicht.

```bash
"$UNITY" -batchmode -nographics -quit -projectPath "$PWD/build/measurement/unity" \
  -buildTarget Linux64 -executeMethod ComparisonBuild.Linux -logFile "$PWD/build/measurement/build.log"
build/measurement/build/unity/linux/Superorganism.x86_64 -force-glcore \
  -screen-fullscreen 0 -screen-width 1152 -screen-height 720 \
  -logFile "$PWD/build/measurement/player.log" --measure-load
grep '^BENCH' build/measurement/player.log
```

Für den pausierten Vergleich den regulären Player mit denselben Grafikparametern und `--capture-section "$PWD/build/measurement/screens"` starten. Eingaben während der Messungen vermeiden. Die CPU-Drehprobe dieses Aufrufs enthält keine vollständige Bildausgabe. Sie ist kein FPS-Test. Die Ergebnisse erlauben keine Aussage über iPhone, Web oder 1.000 Arbeiterinnen.
