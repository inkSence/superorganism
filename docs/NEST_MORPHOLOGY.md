# Welche simulierten Nester ähneln den Versuchsnestern?

> Forschungsarchiv · Nummern und Bedienhinweise gelten für den damaligen Stand. Letzter gemeinsamer Code mit Nummernauswahl in Git unter `0f6c298`. [Aktuelles Modell](EXCAVATION_RESTART.md)

**Regel 105 mit Saatwert 17** liefert den kleinsten morphologischen Abstand im Einzellauf.
**Regel 79** liegt bei zehn weiteren gemeinsamen Starts im Mittel vorn.
Für den direkten Vergleich im Spiel lohnt sich **Regel 32 mit Saatwert 42**. Ihre Gang- und
Kammerweiten liegen beide innerhalb der veröffentlichten Vergleichsbereiche.

![Draufsichten aus den gespeicherten Hohlräumen](nest-morphology/examples.png)

Im Unity-Versuch **Experiment · Gründung → Nestbau → Vorbereiten** wählen.
Vor dem ersten Schritt die Regelnummer einsetzen, starten und mit **M** die Draufsicht öffnen.
Die Messungen stammen aus dem .NET-Kern. Der Unity-Player kann im Verlauf abweichen.

## Einzelne Nester und wiederholte Starts

| Regel | Saatwert | Kammerweite in mm | Gangweite in mm | Früher → später Exponent | Abstand ↓ |
|---|---|---:|---:|---:|---:|
| 105 | 17 | 4,13 | 2,33 | 0,97 → 1,19 | 0,1805 |
| 32 | 42 | 4,79 | 2,33 | 1,00 → 1,11 | 0,1814 |
| 351 | 42 | 4,33 | 2,33 | 0,94 → 1,06 | 0,1838 |

Die ersten beiden Plätze liegen sehr eng zusammen. Die Gewichtung kann ihre Reihenfolge ändern.
[Alle 1.816 Einzelmessungen](nest-morphology/profiles.csv) umfassen jeweils eine Kombination aus Regel und Saatwert.

- [Drei Starts](nest-morphology/three.csv) mit 17, 42 und 73 decken alle 364 Regeln und die Kontrolle ab. Es führen 59, 351 und 75.
- [Fünf Starts](nest-morphology/five.csv) einschließlich 40 und 41 liegen für 267 Varianten vor. Es führt 351.
- [Zehn weitere Starts](nest-morphology/ten.csv) vergleichen elf ausgewählte Varianten. Die [50 Zusatzläufe](nest-morphology/extra-runs.csv) ergänzen 59, 351, 75, 105 und 32 zu den sechs bereits geprüften Varianten. 79 erreicht 0,2473 gegenüber 0,2726 für die Kontrolle und 0,2732 für 351. Sie schlägt die Kontrolle in acht von zehn Paaren. Separate Seitenkammern finden sich bei 79 in zehn, bei der Kontrolle in neun und bei 59 in fünf Läufen. Das erklärt einen großen Teil der Rangwechsel. Die zehn Starts waren für sechs Varianten bereits bekannt. Die Gegenprobe erlaubt keine Aussage über alle 365 Varianten.

Die [Folgestudie zum Freiraum](NEST_CLEARANCE.md) vergleicht zwölf weitere Regeln direkt mit 79 und prüft zusätzlich die Abnahme der Grabaktivität.

## Wie wir morphologische Ähnlichkeit messen

Der **Formabstand** mittelt vier relative Abweichungen gleichgewichtet. Für Messwert x und nächstgelegenen Referenzwert z gilt |x − z| / max(x, z). Innerhalb eines Referenzintervalls ist der Fehler null. Eine fehlende Seitenkammer ergibt für diese Einzelgröße den Fehler eins. Mittlere Kammerweiten beziehen sich nur auf Läufe mit Kammer. Der Abstand ist ein projektspezifisches Vergleichsmaß. Er lässt sich weder als Wahrscheinlichkeit noch als Prozentwert für Realismus interpretieren. Die frühere Gesamtwertung enthält auch Verzweigungen und Kammerzahlen. Sie fließt hier nicht ein.

**Verlauf des Umrisses.** [Toffin et al. (2009), Tabelle 1](https://pmc.ncbi.nlm.nih.gov/articles/PMC2773997/) beschreiben für zwölf der zwanzig Versuche mit 50 Tieren einen Formwechsel. Der Exponent der Beziehung zwischen Umfang und Fläche steigt dabei im Mittel von 0,56 auf 1,55. Acht Versuche blieben annähernd rund. Wir suchen gezielt die Ähnlichkeit zur ersten Gruppe. Wir rekonstruieren den Umfang der horizontalen Projektion aus dem relativen Crofton-Umfang und der Fläche bei 0, 7.500, 15.000 und 30.000 Ticks. Als Näherung teilen wir bei 60 % der zuletzt beobachteten Fläche, interpolieren logarithmisch und berechnen zwei Sekantensteigungen im doppelt logarithmischen Diagramm. Diese Trennstelle orientiert sich am Verhältnis der publizierten mittleren Übergangs- und Endflächen. Sie ist kein gemessener Wechselpunkt des einzelnen Nests.

**Weiten im 3D-Volumen.** [García Ibarra et al. (2024), Abschnitt 2.4](https://doi.org/10.1111/1365-2656.14040) berichten mittlere Dicken von 1,68–3,67 mm für Gänge und 4,41–7,61 mm für Kammern. Diese Spannen dienen als Orientierung. Unsere [Volumenmessung](../unity/Tests/nest_study.py) verwendet den Median lokaler Gangweiten sowie das Mittel der maximalen Innenkugeldurchmesser separater Seitenkammern ohne Gründungskammer. Sie erkennt Kammerkerne ab 3 mm mit mindestens 3,8 mm maximaler Weite. Diese Auswahl begrenzt die erfassten Gangweiten bereits. Die Methode weicht von der CT-Auswertung ab. Originalmasken für einen direkten Bildvergleich lagen uns nicht vor.

**Größte Abweichung.** Nur 95 von 1.816 Läufen zeigen in diesem Messfenster einen höheren späten Exponenten. Die Mediane liegen bei 1,11 und 0,90. Viele simulierte Nester bilden schon früh Ausläufer. Die Gegenüberstellung ist durch die vorbestehende Gründungskammer, die wachsende Kolonie, Überlagerungen in der Draufsicht und vier Messpunkte gegenüber einem flachen Laborversuch eingeschränkt. 30.000 Ticks sind ein Beobachtungsende. Als nächster Test bieten sich häufigere Messungen vor 7.500 Ticks und eine frei geschätzte Übergangsfläche an, bevor Grabregeln verändert werden.

## Wiederholen

Mit Python, NumPy und SciPy lassen sich die vier Ergebnistabellen aus den gespeicherten Profilen neu berechnen. Die Auswertung liest die Messgrößen und berechnet die Exponenten, Abstände und Rangfolgen erneut.

```sh
python3 unity/Tests/nest_morphology.py build/morphology-check --profiles docs/nest-morphology/profiles.csv
(cd unity/Tests && python3 -m unittest test_nest_study test_passage_study test_nest_morphology)
```

Die Rohvolumina stammen aus [Nestbau](NEST_STUDY.md) und [Begegnungsräume](PASSAGE_STUDY.md). Die zusätzlichen Läufe lassen sich wie folgt erzeugen.

```sh
dotnet run -c Release --project unity/Tests -- nest-study build/morphology-extra 101,211,307,419,523,631,743,857,967,1061 59,351,75,105,32
python3 unity/Tests/nest_study.py build/morphology-extra --jobs 4
```

Für eine vollständige Neumessung die Rohverzeichnisse aller Serien als Argumente hinter dem Ausgabeordner angeben, danach `--tables` und die CSV-Dateien mit den Einzelmessungen. Doppelte Paare zählen einmal. Für die Abbildung mit Matplotlib die gleichen Verzeichnisse und anstelle der Tabellen `--examples` angeben. Die Rohvolumina sind lokale Build-Ergebnisse.
