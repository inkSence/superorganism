# Nestbau mit zwölf Bodenproben je Millimeter

> Forschungsarchiv · Nummern und Bedienhinweise gelten für den damaligen Stand. Letzter gemeinsamer Code mit Nummernauswahl in Git unter `0f6c298`. [Aktuelles Modell](EXCAVATION_RESTART.md)

**Ausprobieren** · Im Linux-Player unter **Experiment → Nestbau → Vorbereiten** bei +0 Ticks die Nummer in das Feld rechts neben 79 eintragen. **Setzen → Start**, mit **M** die Draufsicht öffnen. **Zum Ausgangszustand** stellt 415 wieder her.

![Regel 387 oben und 415 unten bei Saatwert 42, Dunkelblau zeigt größere Tiefe](nest-fine/comparison.png)

In beiden Läufen arbeiten am Ende 64 Arbeiterinnen. Nach 7.500 Schritten ist der obere Gang bereits lang und schmal, unten wird zuerst nahe am Ausgang gearbeitet. Die Draufsicht stammt aus den gespeicherten Hohlräumen der .NET-Simulation. Die Projektion überlagert verschiedene Tiefen. Unity Mono kann bei gleichem Saatwert anders verlaufen.

## Was haben wir aus den früheren Versuchen übernommen?

- [Erste Serie](NEST_STUDY.md) und [Begegnungsräume](PASSAGE_STUDY.md) vergaben Punkte für den projizierten Umriss, Arme und Verzweigungen sowie für Breite und Anzahl der Kammern. Mehr Arme helfen diesem Punktwert auch dann, wenn sie zu früh entstehen.
- Der [morphologische Abstand](NEST_MORPHOLOGY.md) gewichtet vier relative Fehler gleich. Die beiden Exponenten für Umfang gegenüber Fläche stammen aus der Draufsicht bei 0, 7.500, 15.000 und 30.000 Schritten, getrennt bei 60 % der Endfläche. Die beiden Weiten stammen aus dem 3D-Volumen. Fehlende Seitenkammern ergeben den maximalen Kammerfehler. Kleinere Abstände sind günstiger. Die Wertung blieb unverändert.
- [Toffin et al. 2009, Tabelle 1](https://doi.org/10.1073/pnas.0902685106) fanden für 12 von 20 flachen Versuchen mit 50 Tieren einen Anstieg der mittleren Exponenten von 0,56 auf 1,55. Diese Teilgruppe dient als Vorbild für den zeitlichen Übergang. [Toffin et al. 2010](https://pmc.ncbi.nlm.nih.gov/articles/PMC2982035/) unterscheiden kompakte Erweiterung, Ausbuchtungen und verlängerte Seitengänge. Hier starten wenige Arbeiterinnen mit einem bereits dreidimensionalen Nest und die Population wächst. Wir können aus dem Vergleich keine Zielzahl für Gänge ableiten.
- [García Ibarra et al. 2024, Abschnitt 2.4](https://doi.org/10.1111/1365-2656.14040) berichten aus CT-Daten mittlere Dicken von 1,68–3,67 mm für Gänge und 4,41–7,61 mm für Kammern. Unsere getrennten Kammerkerne beginnen bei 3 mm lokaler Weite und müssen mindestens einmal 3,8 mm erreichen. Die mittlere Maximalweite dieser Kerne und der Median schmalerer Gangstellen sind Näherungen. Unsere Gangauswahl schließt große Weiten schon methodisch aus. Die Messung kann einen breiten Übergang als Teil der Gründungskammer werten.
- [Raumregulation](NEST_CLEARANCE.md) wird separat geprüft. 180 frische Arbeiterinnen besuchen nacheinander dieselbe veränderliche Grabfront mit vier vorgegebenen Nachbarinnen. Gezählt werden Ablagen in den ersten und letzten 60 Besuchen, zusätzlich alle 180 ohne Kontakte. Dies isoliert das verfügbare Gelände bei gleichbleibendem Reiz. Weniger Ablagen können auch durch längere Wege entstehen.

## Lokale Regeln

Ausgangspunkt ist [387](NEST_CHAMBERS.md) mit zwei zusätzlichen Schritten bis zur Wendung und ±0,45 Radiant Streuung an hohen Öffnungen. Die [Konfiguration](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs) kombiniert vorhandene Reaktionen der [Arbeiterin](../unity/Assets/Simulation/Domain/Excavation/NestExpansion.cs). Die Griffe, Körperfreiheit, zufälligen Bodenfelder und Schrittweiten bleiben gleich. Alle Wahrscheinlichkeiten und Schwellen sind Versuchsparameter.

| Reaktion | Ohne schrägen Versuch | Mit schrägem Versuch |
|---|---:|---:|
| Ausgangspaar | 387 | 410 |
| Seltener im engen Gang verzweigen | 412 | 413 |
| Suche in weitem Raum verkürzen | 414 | 415 |
| Suche an Gabelungen verkürzen | 416 | 417 |
| Beide Verkürzungen | 418 | 419 |

- **Schräger Versuch** · Einmal pro Ausflug am ersten niedrigen Rand auf ein Hindernis voraus prüfen. Bei Blockade mit 75 % Wahrscheinlichkeit bis zu zwei ursprüngliche Wegschritte schräg an der Wand arbeiten. Vier ursprüngliche Schritte Vorausschau entsprechen nominell 2,67 mm. Der Test folgt der zuletzt gerundeten Bewegungsrichtung.
- **Seltener verzweigen** · Nach anhaltender Enge sinkt die Chance pro Teilweg von 0,018/3 auf 0,006/3. Die erste Richtungswahl in der Brutkammer bleibt gleich.
- **Weiter Raum** · Nach niedriger Passage bei mehr als rund 3,17 mm Höhe und mindestens 3,67 mm Breite je Teilweg drei weitere Suchschritte verbrauchen. Jede Nachbarin über vier beim Aufbruch vermindert den Zusatzverbrauch um eins bis auf null.
- **Gabelung** · Pro weiterem bekanntem Ausgang am aktuellen Wegpunkt neun Teilwege vom Suchbudget abziehen. Das entspricht ungefähr 2 mm. Bei der feineren Unterteilung zählt eine einzelne Gabelung einmal, die Breitenreaktion dagegen wirkt entlang des Weges.

## Befunde


**Vorauswahl** · 13 Regeln mit 17, 42 und 73, je 30.000 Schritte ab Nestbau. 410 lag beim Formabstand mit 0,2681 vor 387 mit 0,2757 und 415 mit 0,2782. Beim alten Punktwert führte 415 mit 82,62 vor 387 mit 80,21 und 410 mit 79,96. 415 verringerte die Ablagen in allen drei Kontaktversuchen. Die starke kombinierte Hemmung in 418 und 419 bremste ebenfalls, aber nur ein bzw. zwei Nester entwickelten abgesetzte Kammern. Die fünf historischen Regeln sind 79, 372, 387, 394 und 410.

**Gegenprobe** · Zehn andere gemeinsame Starts je Kandidat, gleiche Dauer. Die Startwerte sind aus früheren Untersuchungen bekannt. Der Vergleich ist explorativ. Alle 69 Zeitreihen bestanden die Prüfung auf Materialbilanz, lebende Königin und vorhandene Arbeiterinnen in jedem Schritt. Die Stichproben der Volumenzunahme stimmten mit der Arbeitsbilanz überein. Alle 69 Kontaktkontrollen ohne Nachbarinnen blieben ohne Ablagen.

| Regel | Nester mit Seitenkammer | Kammer / Gang in mm | Gabelungen je Nest | Exponenten früh → spät | Formabstand ↓ | Kontaktversuche mit Rückgang |
|---|---:|---:|---:|---:|---:|---:|
| 387 | 8/10 | 4,13 / 2,25 | 0,6 | 1,19 → 0,66 | 0,3394 | 6/10 |
| 410 | 3/10 | 3,95 / 2,22 | 0,9 | 1,15 → 0,85 | 0,4230 | 8/10 |
| 415 | 5/10 | 4,03 / 2,25 | 1,0 | 1,17 → 0,79 | 0,3887 | 9/10 |

**415 ist jetzt Standard.** 387 bleibt zum Vergleich wählbar und erzielte hier den geringsten mittleren Formabstand. 415 hatte in fünf der zehn direkten Paarungen den kleineren Formabstand. Bei den erkannten Kammern ließ die mittlere Weite je Lauf in allen drei Gruppen noch Spielraum bis zum CT-Vergleichsbereich. Nur bei 372 mit Saatwert 42 stieg der späte Exponent unter allen 69 Läufen über den frühen, dort fehlte eine getrennte Kammer. Der bisherige feste Flächenschnitt kann einen späteren Übergang übersehen.

**Empfindlichkeit der Messung** · Für alle 39 Läufe der drei Kandidaten wurde das gespeicherte Volumen zusätzlich mit sechs statt drei Messpunkten je Millimeter und Achse vermessen. Der Simulationsboden blieb bei zwölf. In der Zehnergruppe ergeben sich für 387 / 410 / 415 jetzt 8 / 5 / 6 Nester mit Seitenkammer und Formabstände von 0,3353 / 0,3781 / 0,3662. Die Reihenfolge blieb erhalten. Besonders grenzwertige Kammerzahlen hängen vom Messraster ab.

## Folgerung für die nächste Versuchsreihe

Der seitliche Versuch in 415 verändert die erste Arbeitsverteilung stark. In der Zehnergruppe entfielen nach 7.500 Schritten im Laufmittel 45,9 % des Aushubs auf Wandarbeit gegenüber 9,1 % bei 387. Die Zählung umfasst auch Boden, Decke und Wurzelumgehungen. Der frühe Umriss wurde bei 415 kompakter, gleichzeitig stieg das mittlere Volumen zu diesem Zeitpunkt von 80 auf 95 mm³. Weniger frühe Verzweigungen allein halfen kaum. 412 lag beim Formabstand hinter 387, 413 hinter 410.

**Nächste Hypothese** · Nach kurzer Enge den schmalen Hals schonen. Erst wenn die Arbeiterin hinter dem Engpass eine neue seitliche Öffnung ertastet, für einige Griffe in der Nähe dieser Stelle bleiben. Bei viel freiem Platz weniger neue Fronten suchen. Seitlich weiten und weiter vorstoßen dabei getrennt entscheiden. Die aktuelle Höhenprüfung in `TurnsAside` übersieht eine breite, flache Ausbuchtung. Seitliche Abfragen gibt es bereits in `SideSpace`. Die Arbeiterin braucht dafür weder Nestalter noch Sollform.

Zunächst den Abstand bis zur ersten seitlichen Arbeit, die Zahl aufeinanderfolgender Griffe an derselben Stelle und die Reaktion auf seitlichen Freiraum unabhängig variieren. Dieselben Starts und den gleichen Aushub vergleichen. Zusätzlich zur bisherigen Wertung den Verlauf in kürzeren Zeitabständen messen und prüfen, wie lange eine Engstelle zwischen zwei Erweiterungen bestehen bleibt. Eine einzelne Draufsicht kann diese Frage nicht beantworten.

## Daten und Wiederholung

[Einzelläufe](nest-fine/runs.csv) · [Formprofile](nest-fine/profiles.csv) · [Zeitreihen](nest-fine/history.csv) · [Kontaktversuche](nest-fine/fronts.csv) · [Nachmessungen](nest-fine/runs-6permm.csv)

.NET 10 Release, NumPy und SciPy, für die Abbildung zusätzlich Matplotlib. Für neue Rohdaten jeweils leere Verzeichnisse verwenden. Die Kommandos gruppieren die separat gerechneten Varianten nach ihren gemeinsamen Starts. `three.csv` und `ten.csv` enthalten die jeweiligen Ranglisten. `all.csv` im ersten Aufruf vergleicht nur Varianten mit allen Startwerten.

```sh
python3 unity/Tests/nest_morphology.py build/fine-review --profiles docs/nest-fine/profiles.csv
dotnet build unity/Tests -c Release -o build/fine-exe
dll=build/fine-exe/Section.dll
dotnet "$dll" excavation-trials
dotnet "$dll" chamber-study build/fine-pilot 17,42,73 79,372,387,394,410,412,413,414,415,416,417,418,419
seeds=101,211,307,419,523,631,743,857,967,1061
dotnet "$dll" chamber-study build/fine-check "$seeds" 387,410,415
dotnet "$dll" front-study "$seeds" 387,410,415
for d in build/fine-pilot build/fine-check
do
    python3 unity/Tests/nest_study.py "$d" --jobs 2
    python3 unity/Tests/nest_morphology.py "$d" "$d" --tables "$d/runs.csv"
done
python3 unity/Tests/nest_study.py build/fine-pilot --compare 415 42 --baseline 387
python3 unity/Tests/nest_study.py build/fine-check --resurvey 6 --jobs 2
python3 unity/Tests/nest_morphology.py build/fine-dense build/fine-check --tables build/fine-check/runs-6permm.csv
```
