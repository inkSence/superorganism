# Wie nah kommen die Nester an echte *Lasius niger*-Nester?

Seit 23.12.2026 stehen im Experimentmenü drei Grabverhalten zur Wahl.
**Bisher** ist der unveränderte Standard. **Naturnah A** und **Naturnah B**
wurden an CT-Aufnahmen echter Nester angepasst.

![Auswahl des Grabverhaltens](nest-match/selection.png)

## Ergebnis

Zehn neue Starts, die in keiner Suche vorkamen, je 60.000 Ticks nach dem
Beginn des Nestbaus. Der Abstand zählt in natürlichen Streuungen echter
Nester. Kleiner ist besser.

| | Bisher | Naturnah A | Naturnah B | CT, Tag 7 |
|---|---:|---:|---:|---:|
| **Abstand zum Vorbild** | **1,36** | **0,98** | **0,98** | 0,35 ¹ |
| Tiefe in mm | 71 | 119 | 114 | 148 |
| Breite / Höhe | 0,43 | 0,30 | 0,25 | 0,53 |
| Mittlere Breite in mm | 6,4 | 6,7 | 7,0 | 13,4 |
| Kammerebenen | 1,5 | 2,0 | 2,0 | 2,4 |
| Anteil weiter Räume | 0,38 | 0,49 | 0,54 | 0,79 |
| Freie Enden | 4,5 | 5,9 | 5,4 | 6,9 |
| Lebende Arbeiterinnen nach 45.000 Ticks | 75 | 67 | 64 | |
| Lebende Arbeiterinnen nach 60.000 Ticks | 47 | 18 | 19 | |

¹ Erreichbarer Bestwert. So weit liegen zehn zufällig gezogene echte Nester
im Mittel von der Gesamtgruppe entfernt, 95 % liegen unter 0,50.

Die Verbesserung gegenüber dem bisherigen Verhalten beträgt 0,38. Das
95-%-Intervall aus 400 Ziehungen der zehn Starts reicht für A von 0,22 bis 0,51
und für B von 0,26 bis 0,47. A und B unterscheiden sich nicht messbar.

![Seitenansichten der ersten fünf Prüfstarts](nest-match/silhouettes.png)

*Je Start zwei Ansichten im Abstand von 90°. Jeder Rahmen zeigt 180 × 100 mm.*

**Was fehlt noch.** Die neuen Nester sind weiterhin zu flach, etwa halb so
breit wie das Vorbild und haben zu kleine Kammern. Die Breite im Verhältnis
zur Höhe liegt sogar weiter entfernt als bisher. Echten Nestern gleich sind
sie nicht.

**Preis.** Nach 60.000 Ticks leben mit den neuen Regeln deutlich weniger
Arbeiterinnen. Die Ursache ist nicht untersucht. Naheliegend sind der größere
Energieaufwand und die längeren Wege. Deshalb bleibt **Bisher** der Standard.

## Vorbild

[García Ibarra (2024), Dissertation](https://www.dictionnaire-amoureux-des-fourmis.fr/Noms%20propres/G/Garcia%20Ibara/GARCIA_IBARRA_2024_these.pdf#page=94)
und [Artikel](https://doi.org/10.1111/1365-2656.14040). 17 Kolonien gruben in
Bodensäulen von 20 cm Durchmesser und 24 cm Höhe. Die Abbildungen S2 bis S4
zeigen jedes Nest an Tag 7 und Tag 88. Die Kolonien begannen mit 106 ± 27
Arbeiterinnen. Die simulierten Kolonien erreichen etwa 60 bis 80 Tiere. Tag 7
ist deshalb das Hauptziel, Tag 88 die Gegenprobe.

| Größe aus der Dissertation | Wert |
|---|---|
| Größte Tiefe je nach Klima | 137 ± 35, 172 ± 32, 193 ± 22 mm |
| Zeitlicher Verlauf der Tiefe | nach Tag 7 keine gesicherte Änderung |
| Dicke der Gänge | 1,7 bis 3,7 mm |
| Dicke der Kammern | 4,4 bis 7,6 mm |
| Wieder verfüllt | etwa 2 % |

Weitere Arbeiten zum Zusammenhang von Koloniegröße und Nestvolumen haben wir
nur über ihre Kurzfassungen berücksichtigt, etwa
[Rasse und Deneubourg (2001)](https://doi.org/10.1023/A:1011163804217).
Sie gehen in keine Kennzahl ein.

## Kennzahlen

Gemessen wird die senkrechte Silhouette auf einem Raster von 2 mm. Das
entspricht der Auflösung der veröffentlichten Bilder. Simulation und Vorlage
durchlaufen dieselbe Schwelle und denselben Code.

| Kennzahl | Bedeutung |
|---|---|
| depth | Höhe der Silhouette in mm |
| aspect | größte Breite geteilt durch Höhe |
| centroid | Schwerpunkt der Fläche, 0 oben bis 1 unten |
| breadth | mittlere offene Breite je Zeile in mm |
| unevenness | Streuung der Zeilenbreite geteilt durch ihren Mittelwert |
| levels | Abschnitte ab 4 mm Höhe, die mindestens doppelt so breit sind wie ein typischer Gang |
| bulk | Flächenanteil, in den ein Quadrat von 6 mm passt. Gänge sind schmaler, größere Kammern passen |
| tips | freie Enden des Skeletts |

Die Kennzahlen decken Größe, Proportion, Verteilung in der Tiefe, Kammern und
Verzweigung ab. Das Volumen je Arbeiterin bleibt außen vor, weil die Vorlage es
an Tag 7 nur aus einem Diagramm ablesen lässt.

## Vergleichsmaß

Je Kennzahl berechnen wir die Wasserstein-Distanz zwischen allen simulierten
und allen echten Werten und teilen sie durch die Standardabweichung der echten
Nester. Der Abstand ist der Mittelwert der acht Zahlen.

- Das Maß vergleicht Verteilungen. Lauter gleiche Nester mit passendem
  Mittelwert werden deshalb auch bestraft.
- Die Einheit ist biologisch. 1 bedeutet eine natürliche Streuung daneben.
- Jede Kennzahl zählt gleich. Die Gewichtung ist eine Festlegung.

Das Ergebnis hängt wenig davon ab, wo die Grenze zwischen Nest und Papier liegt.

| Vergleich | Grauschwelle | Bisher | Naturnah A | Naturnah B |
|---|---:|---:|---:|---:|
| Tag 7 | 195 | 1,40 | 1,07 | 1,04 |
| Tag 7 | 215 | 1,36 | 0,98 | 0,98 |
| Tag 7 | 230 | 1,43 | 1,07 | 1,00 |
| Tag 88 | 195 | 1,86 | 1,78 ² | 1,64 |
| Tag 88 | 215 | 2,56 | 2,24 | 2,11 |
| Tag 88 | 230 | 2,60 | 2,33 | 2,14 |

² Nicht gesichert, das Intervall der Differenz schließt null ein. In allen
anderen Fällen liegt es vollständig auf der Seite der neuen Regeln.

## Neue Regeln

Jede Arbeiterin entscheidet weiterhin nur nach dem, was sie vor Ort spürt.
Kein Tier kennt eine Zieltiefe oder ein Zielvolumen.

1. **Nischen.** Nach einer langen engen Strecke beginnt eine Arbeiterin
   gelegentlich eine Nische in der Seitenwand. Vorhandene Nischen ziehen weitere
   Arbeit an, bis der Raum weit genug ist.
2. **Rückweg.** Wer an der Grabfront keine Arbeit fand, prüft auf dem Heimweg
   ohne Last die Wände. So wächst zuerst der Schacht und danach die Kammer.
3. **Gemeinsame Richtung.** Arbeit in derselben Tiefe weitet eine Kammer
   bevorzugt in dieselbe Richtung. Das streckt sie.
4. **Gabelungen.** Ein Teil der Tiere nimmt den tiefsten Ausgang.
   Die zusätzliche Grabarbeit an Gabelungen entfällt.
5. **Bereitschaft.** Etwas weniger Gedränge genügt, um zu graben. Die Suche
   reicht auch ohne Gedränge weit.

Alle fünf Regeln sind Modellannahmen. Die CT-Bilder zeigen das Ergebnis des
Grabens, nicht die Entscheidungen der Tiere.

| Parameter | Bisher | Naturnah A | Naturnah B |
|---|---:|---:|---:|
| initiation, Nischenbeginn je Schritt | – | 0,0365 | 0,039 |
| growth, Anziehung vorhandener Nischen | – | 0,71 | 0,91 |
| interval, enge Strecke in Schritten | – | 9 | 5 |
| span, Obergrenze der Raumweite in mm | – | 27,7 | 29,2 |
| pitch, größte Neigung in rad | – | 0,51 | 0,83 |
| elongation, Anteil gemeinsamer Richtung | – | 0,98 | 0,61 |
| crowding, Anteil abhängig von Begegnungen | – | 0,36 | 0,05 |
| outbound, Anteil auf dem Hinweg | – | 0,088 | 0,014 |
| roomCost, Abbruch der Suche in weiten Räumen | 3 | 0 | 0 |
| siteFidelity | 0,12 | 0,18 | 0,15 |
| gravityPitch in rad | 1,16 | 1,27 | 1,35 |
| stepsPerContact | 17 | 191 | 216 |
| explorationTendency | 0,009 | 0,0048 | 0,0072 |
| forkWork | 0,45 | 0 | 0 |
| descent | 0 | 0,55 | 0,77 |
| reluctance, nötige Nachbarinnen | 2 | 1 | 1 |

Beide Sätze stehen in der [Artkonfiguration](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs).
Verkehrsempfindlichkeit (0,08) und Anlaufstrecke (36) sind unverändert. Alle
übrigen Werte des Grabverhaltens blieben ebenfalls unverändert. Ernährung, Brut
und Lebensdauer waren nicht Teil der Anpassung.

## Suche und Prüfung

1. In sechs Runden wurden Regeln ergänzt und insgesamt 256 gleichmäßig
   verteilte Parametersätze sowie 16 von Hand gewählte auf je drei Starts verglichen.
2. Davon entfielen je 48 Sätze auf die letzten beiden Runden mit den endgültigen Regeln
   ([Runde 1](nest-match/search-1.csv), [Runde 2](nest-match/search-2.csv)).
3. Je vier Beste liefen auf sechs weiteren Starts
   ([Finalisten](nest-match/finalists.csv)). Die drei besten Abstände hatten
   11, 13 und 12. Statt 12 kam 17 wegen der größten Tiefe in die Prüfung.
4. 11, 13 und 17 liefen mit den alten Versuchen 4 und 5 auf zehn unbenutzten
   Starts. 13 verlor dort eine Kolonie und schied aus. 11 heißt im Spiel
   Naturnah A, 17 Naturnah B.

Daten der Prüfung · [Nester](nest-match/validation-runs.csv) ·
[Kolonien](nest-match/validation-colonies.csv) ·
[Zusammenfassung](nest-match/validation-summary.csv) ·
[Vorlage](nest-match/reference.csv)

## Grenzen

- Die Maßstäbe der Abbildungen weichen bis zu 30 % von den Tiefen im Text ab.
  Wir haben jede Tafel auf die mittlere Tiefe im Text skaliert. Unterschiede
  zwischen den Klimagruppen stecken damit in der Streuung der Vorlage.
- Bilder zeigen Projektionen. Die 3D-Daten der CT-Aufnahmen lagen nicht vor.
- Die Versuchskolonien wurden eingesetzt. Die simulierten beginnen mit einer
  Königin, ihr Gründungsschacht ist 37 mm tief.
- Angepasst wurde an eine Studie. Ob die Werte andere Böden treffen, ist offen.
- .NET und Unity können bei gleichem Saatwert verschiedene Nester erzeugen.

## Wiederholen

```bash
dotnet build unity/Tests -c Release -o build/nest-tests
dotnet build/nest-tests/Section.dll return-study build/match 1103,1201,1301,1409,1511,1601,1709,1801,1901,2003 4,5,11,17 60000
python unity/Tests/nest_match.py build/match --out build/match/result
```

`--day 88` und `--cutoff 195` oder `230` rechnen die Gegenproben. `--pdf DATEI`
vermisst die Dissertation neu. Python braucht `numpy`, `scipy` und
`scikit-image`, für die Dissertation zusätzlich `pypdfium2`. Kennungen ab 1000
erzeugen die Parametersätze der letzten Suchrunde (1101 bis 1148).
Frühere Runden nutzten andere Wertebereiche und lassen sich mit dem
aktuellen Code nicht erneut erzeugen.
