# Lasttests zum kontinuierlichen Boden · bcab63c

Die [neue Vergleichsmessung](UNITY_PERFORMANCE_RESULTS.md) zeigt den Stand nach der Umsetzung des Fünf-Schritte-Plans. Die folgenden Werte beschreiben den früheren Stand.

## Simulation ohne Grafik

- **Umgebung** · Linux, Intel Core i5-8350U, 15 GiB RAM, Intel UHD Graphics 620. Stand der lokalen Unity-Spielversion mit Grabregel 387 und 12 Materialproben je Millimeter. Separate Messkopien, unveränderte Spielregeln. Die Laufzeiten hängen von Hardware und Kolonie ab.
- **Kern** · .NET 10 Release, dreimal `dotnet run -c Release --project unity/Tests -- soil-benchmark`. Jeweils 30.000 Schritte ab Nestbau für 17, 42 und 73. Ohne Vorlauf dauerte ein Durchgang 22,92 / 23,09 / 21,48 Sekunden. Über alle 270.000 Schritte im Mittel 0,250 ms je Schritt. Höchster RSS je Prozess einschließlich Vorlauf 198 / 203 / 199 MiB. Durchgehend lebende Königin, vorhandene Arbeiterinnen und ausgeglichene Materialbilanz. Alle Wiederholungen endeten mit 64 / 64 / 40 Arbeiterinnen, 325 / 336 / 215 Ladungen und 1.025,0 / 1.104,7 / 732,3 mm³ Abtrag.
- **Dauerlauf** · Saatwert 42 mit unverändertem Klima und natürlicher Gründung, bis Tick 76.000 ohne Bilanzfehler oder Tod der Königin. An den Messpunkten ab Tick 36.000 im Abstand von 10.000 Schritten waren 66 → 79 → 47 → 28 → 46 Arbeiterinnen vorhanden. Die mittlere Schrittzeit je Abschnitt betrug 0,246 / 0,354 / 0,333 / 0,197 ms. Kein Schritt dieser Abschnitte dauerte über 50 ms.
- **Überfüllung ohne Grafik** · Je eine Kopie bei Tick 36.000. Für die zusätzlichen Arbeiterinnen wurden Positionen und Körpergrößen der bestehenden Arbeiterinnen reihum verwendet, mit eigener ID und voller Energie. Keine zusätzliche Nestfläche oder Nahrung. Nach 60 Schritten zum Einlaufen je 600 Einzelschritte mit Bilanz- und Überlebensprüfung gemessen. Die Tabelle gibt Millisekunden je Schritt an. Die Überfüllung ist ein synthetischer Belastungstest. Für natürlich gewachsene Großkolonien und deren Bildrate fehlt noch ein Nachweis.

| Arbeiterinnen Start → Ende | Mittel | P95 | P99 | Maximum |
|---|---:|---:|---:|---:|
| 66 → 65 | 0,50 | 1,30 | 1,86 | 2,62 |
| 100 → 99 | 0,62 | 1,30 | 2,15 | 2,61 |
| 250 → 250 | 1,30 | 2,33 | 3,36 | 4,36 |
| 500 → 499 | 2,05 | 3,36 | 4,04 | 4,79 |
| 1.000 → 999 | 6,50 | 9,26 | 10,32 | 11,06 |

## Bildrate im Linux-Player

Unity 6000.7.0f1 mit Mono, OpenGL, VSync 1 bei 60 Hz und 1152 × 720 Pixeln. Ein instrumentierter Testbuild verwendete für jeden Fall eine eigene Kopie desselben Zustands bei Tick 36.000, Saatwert 42, mit 68 Arbeiterinnen. Die Anzahl weicht vom .NET-Lauf ab. Nach zwölf Bildern zum Einlaufen folgten je acht Sekunden bei fester Blickrichtung in der Ansicht Nestbau oder eine volle Umdrehung in 48 Schritten von je 7,5°. Bei den ersten sieben Messungen war die Draufsicht aus. Je Fall ein Durchlauf. Maximaler RSS des Players rund 348 MiB einschließlich Vorbereitung und Kopien.

Die Zeiten zwischen aufeinanderfolgenden Unity-Frames wurden mit einer Stoppuhr erfasst. P95 gibt an, wie lange 95 % der Frames höchstens dauerten. Das Ziel von 30 FPS entspricht 33,3 ms pro Bild. Die Schritte pro Sekunde ergeben sich aus dem tatsächlichen Fortschritt der Simulation.

| Ansicht | FPS | P95 in ms | Bilder über 100 ms / gesamt | Schritte/s Ist | Schritte/s Soll |
|---|---:|---:|---:|---:|---:|
| Pause | 58,76 | 21,19 | 0 / 471 | 0,00 | 0 |
| 1× | 31,68 | 96,71 | 8 / 254 | 16,84 | 20 |
| 4× | 15,32 | 97,82 | 5 / 123 | 23,41 | 80 |
| 8× | 16,73 | 142,72 | 49 / 134 | 159,71 | 160 |
| 16× | 9,37 | 224,06 | 47 / 76 | 303,34 | 320 |
| 32× | 6,98 | 235,88 | 48 / 56 | 319,68 | 640 |
| Drehen, Pause | 7,74 | 156,41 | 45 / 48 | 0,00 | 0 |
| Drehen mit Karte, Pause | 7,46 | 160,07 | 44 / 48 | 0,00 | 0 |
| Drehen mit Karte, 4× | 5,56 | 214,52 | 48 / 48 | 14,47 | 80 |

## Wo die Zeit bleibt

Die Zahlen gelten für den damaligen Stand. Seit [ADR 0009](adr/0009-unity-presentation-models.md)
koordiniert [SectionUpdateService](../unity/Assets/Simulation/Presentation/Services/SectionUpdateService.cs)
den Aufbau und [LiveNestMesh](../unity/Assets/Adapters/Unity/Rendering/LiveNestMesh.cs) übernimmt die Unity-Ausgabe.

- Bei 1× kostete ein Neuaufbau des Schnitts im Mittel 47,74 ms, davon 32,51 ms für die Projektion. Bei 4× gab es 76 Neuaufbauten in 123 Bildern. [LiveColonyView.Update](../unity/Assets/Adapters/Unity/UI/LiveColonyView.cs) beendet bei 1× und 4× die Schrittfolge nach einer Bodenänderung und begrenzt den Rest auf einen Schritt, damit Griffe erkennbar bleiben. Dadurch geht bei langsamen Bildern Simulationszeit verloren. Ab 8× entfällt diese Begrenzung. Die Obergrenze von 48 Schritten je Bild gilt weiterhin. Bei knapp 7 FPS sind damit selbst im Idealfall nur rund 335 Schritte/s möglich.
- Bei der Drehung mit Karte und pausierter Simulation benötigte der damalige Aufruf `LiveNestMesh.Rebuild` im Mittel 89,58 ms. Davon entfielen 74,44 ms auf [SectionProjection.Project](../unity/Assets/Simulation/Presentation/Projection/SectionProjection.cs) einschließlich Durchlaufen der Hohlräume. Die Aktualisierung der Bodentextur mit Feuchtigkeit, Dichte und Körnung kostete zusätzlich 33,60 ms. Diese Zeiten messen die Aufrufe auf dem Hauptthread. Die übrige Bildzeit lässt sich daraus keiner einzelnen Ursache zuordnen.
- **Folgerung** · Die Auflösung der Simulation zunächst erhalten. Bei festem Schnitt nur veränderte Bereiche projizieren, bei Bewegung die Projektion und Textur separat beschleunigen. Danach dieselben Kamerafahrten und Zeitstufen wiederholen. Die Messung belegt weder 30 FPS bei 1.000 Arbeiterinnen noch die Leistung auf dem iPhone.
