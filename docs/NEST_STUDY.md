# Nestbau im Unity-Versuch · 108 Grabregeln

> Forschungsarchiv · Nummern und Bedienhinweise gelten für den damaligen Stand. Letzter gemeinsamer Code mit Nummernauswahl in Git unter `0f6c298`. [Aktuelles Modell](EXCAVATION_RESTART.md)

[Formenatlas](nest-study/atlas.png) · [Rangliste](nest-study/ranking.csv) · [Einzelmessungen](nest-study/runs.csv) · [Zusatzvergleich](nest-study/validation.csv) · [Zusatzläufe](nest-study/validation-runs.csv)

Die [zweite Versuchsreihe](PASSAGE_STUDY.md) ergänzt 256 Varianten mit lokaler Reaktion auf Engstellen.

## Im Spiel ausprobieren

**Experiment · Gründung → Nestbau → Vorbereiten** mit Saatwert 42.
Im pausierten Start bei +0 Ticks unten **56** wählen, **Start** drücken und
mit **M** die Draufsicht öffnen. Bis 32× beschleunigen. Für den direkten
Vergleich **Zum Ausgangszustand** drücken. Das stellt Regel **415**
wieder her. **Kontrolle** wählt die ursprüngliche Regel −1.
Über das Zahlenfeld und **Setzen** sind alle IDs von
0 bis 107 erreichbar. Die zusätzlichen IDs 108 bis 363 gehören zur zweiten Reihe.
Die IDs 364 bis 381 testen den [Einfluss von Freiraum](NEST_CLEARANCE.md).
Die IDs 382 bis 411 testen die [Bildung separater Seitenkammern](NEST_CHAMBERS.md).
Lesezeichen merken den Ausgangszustand. Die
Versuchsregel wird danach neu gewählt. Ein Wechsel während des laufenden
Versuchs würde die Aussage über die entstandene Form verfälschen.

![Verlauf der Kontrolle und Versuch 56 mit identischem Anfang](nest-study/comparison.png)

## Was wir vergleichen

[Toffin et al. 2009, Abb. 2](https://pubmed.ncbi.nlm.nih.gov/19846774/#&gid=article-figures&pid=figure-2)
beschreiben in einer flachen Versuchsanordnung einen anfangs kompakten
Hohlraum. Kleine Ansätze erscheinen am Rand. Einige entwickeln sich zu
Seitengängen. Wir vergleichen die Veränderung des Umrisses und prüfen
zusätzlich die Trennung von Armen im Volumen. Die Projektion allein kann
Kreuzungen vortäuschen. Die Gründungskammer ist zu Versuchsbeginn bereits
vorhanden.

[García Ibarra et al. 2024, Abb. 1 und Abschnitt 2.4](https://doi.org/10.1111/1365-2656.14040)
unterscheiden in den CT-Aufnahmen junger Kolonien röhrenförmige Gänge und
bauchige Kammern. Ihre mittleren Dicken lagen bei 1,68–3,67 und 4,41–7,61 mm.
Diese Größen geben eine Orientierung für den Kontrast. Die Abbildungstexte
und publizierten Messungen bilden die Referenz. Wir hatten keine
segmentierten Originalvolumina für einen direkten Bildabgleich.

Beide Versuche betreffen *Lasius niger*. Der Formvergleich untersucht weder
die Temperaturgruppen und das Wiederverfüllen noch die Zeitkonstanten der
Publikationen. Die kleine simulierte Kolonie wächst während des Versuchs.
Das Nest ist nach unten auf gut 53 mm begrenzt. Ein Tick entspricht keinem
festen Bruchteil eines Labortages.

## Versuchsaufbau

Der .NET-Treiber benutzt den Unity-Simulationskern und den Menüstart
**Experiment · Gründung → Nestbau → Vorbereiten**. Wechselwetter, gemäßigte
Temperatur, keine Blattlausjagd. Die erste Arbeiterin ist zum Ausbau
aufgebrochen, der Eingang ist offen, die Wand noch unverändert.
Jeder Regelsatz beginnt mit einer eigenen Kopie desselben Zustands pro
Saatwert samt Zufallsfolgen. Die Gründung und die erste Aufgabenwahl sind
damit identisch. Spätere Zufallsziehungen können sich unterscheiden.

| Saatwert | Starttick | Arbeiterinnen |
| ---: | ---: | ---: |
| 17 | 5.737 | 4 |
| 42 | 6.593 | 6 |
| 73 | 6.182 | 5 |

Für die ersten 64 Regeln ergibt sich die ID aus der Summe der Gewichte der jeweils rechten Option.
Alle 64 Kombinationen und die bisherige Regel (−1) laufen für jeden
Startwert über 30.000 weitere Schritte. Die Simulation prüft bei jedem
Schritt Erdbilanz, Überleben der Königin und Anwesenheit von Arbeiterinnen.
Die Luftintervalle der 3D-Welt werden am Start und nach 7.500, 15.000 und
30.000 Schritten erfasst. Kein Messwert steuert das Graben.

| Gewicht | Individuelle Regel | Links | Rechts |
| ---: | --- | ---: | ---: |
| 1 | Exponent für die Abnahme neuer Aufbrüche bei mehreren bekannten Ausgängen | 2 | 4 |
| 2 | Chance auf einen seitlichen Versuch je geeignetem Schritt | 0,8 % | 3,2 % |
| 4 | Maximaler Höhenversatz eines neuen Vorstoßes in Bodenproben | 2 | 4 |
| 8 | Suchschritte pro naher Arbeiterin und ein Grundanteil, insgesamt höchstens 56 | 5 | 7 |
| 16 | Reaktion auf einen möglichen Wandwechsel | 70 % | 96 % |
| 32 | Mittlerer Höhenversatz beim ersten schrägen Griff | 3 | 5 |

Im Vorversuch wirkten unterschiedliche Obergrenzen der Suchweite und
der Zahl seitlicher Schritte oft gar nicht. Wir ersetzten diese Faktoren
durch den Einfluss einzelner Kontakte und den ersten Griff. Den Vorversuch haben wir aus der Rangliste ausgeschlossen. Für jeden der drei Startwerte hatten
die 64 Varianten unterschiedliche Kombinationen aus Endvolumen und
Arbeiterinnenzahl.

### Weitere 44 Varianten

Die drei Folgereihen verändern jeweils nur einen Teil der Parameter.
Die genauen Kombinationen stehen in
[ExcavationSettings.cs](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs).
Sie nutzen maximal zwei Höhenproben und 96 % Reaktion auf einen möglichen Wandwechsel.

- **64–79** kombinieren Exponent 2 oder 4, 1,2 oder 1,8 % seitliche
  Versuche, sechs oder sieben Suchschritte pro Kontakt und vier oder fünf
  Proben für den ersten schrägen Griff.
- **80–83** untersuchen seltenere Ansätze mit 0,4 bis 0,8 %. Im Vorversuch
  an wiederholt besuchten Grabstellen ging bei diesen Kombinationen die
  Zahl der Griffe in allen drei Testnestern zurück.
- **84–107** verkürzen die Suche an jeder Gabelung pro zusätzlichem
  lokal bekanntem Abgang. Die Abzüge betragen in aufeinanderfolgenden
  Vierergruppen 3, 6, 9, 12, 4 und 5 Schritte. Jeweils kombinieren wir
  Exponent 2 oder 4 und 1,8 oder 0,8 % seitliche Versuche bei sieben
  Schritten pro Kontakt und vier Proben beim ersten schrägen Griff.
  Zu starke Hemmung kann die Bildung von Seitenkammern verhindern.

## Bewertungsverfahren

Beide Teilwerte zählen zur Hälfte. Die Skala von 0 bis 100 ist eine
Entscheidungshilfe des Projekts. Ihre Gewichte und Sättigungsgrenzen sind
Spielannahmen. Ein Wert von 90 entspricht keiner gemessenen Übereinstimmung
von 90 Prozent mit der Natur.

- **Toffin** · Wir bestimmen den Umfang der Draufsicht mit vier
  Crofton-Richtungen und teilen durch den Umfang eines flächengleichen
  Kreises. Ein Kreis liegt nahe 1. Die Zunahme bis zum Ende bringt ab 1,5
  Einheiten 30 Punkte und der Zuwachs seit Schritt 7.500 ab 0,8 weitere
  20 Punkte. Bis zu vier getrennte Arme bringen je 7,5 Punkte, mindestens
  eine Aufspaltung weitere 20. Zwischenwerte werden linear gewertet und
  nach unten bei null begrenzt.
- **Räumliche Arme** · Außerhalb von Zylindern mit 7, 10, 13, 16 und
  19 mm Radius um den Schacht zählen zusammenhängende Lufträume, die noch
  mindestens 3 mm weiter reichen. Die höchste Zahl ist der Armwert.
  Mehrere solche Teile mit demselben Vorgänger zählen als Aufspaltung.
  Auch gekrümmte Rückläufe können so erfasst werden.
- **García Ibarra** · Für Gangdicke gibt es bis zu 25 Punkte, für
  Kammerdicke 35 und für bis zu drei getrennte Seitenkammern insgesamt
  40 Punkte. Innerhalb des jeweiligen Literaturbereichs gilt die volle
  Punktzahl, außerhalb fällt sie über eine Intervallbreite linear auf null.
  Fehlende Kammern bringen keine Dickenpunkte. Die mittlere Kammerweite in
  der Rangliste bezieht sich auf Läufe mit erkanntem Kern.
- **Dickenmessung** · Unterhalb von 20 mm Tiefe betrachten wir jede zweite
  Bodenprobe in X, Y und Z. Aus der euklidischen Entfernung zum nächsten
  festen Punkt schätzen wir den freien Durchmesser als doppelte Entfernung
  abzüglich eines Rasterabstands. Zusammenhängende Kerne ab 3 mm mit
  einem Maximum ab 3,8 mm zählen als Kammern. Den mit der Gründung
  verbundenen Kern schließen wir aus. Wir mitteln die Maxima der übrigen
  Kerne. Die Gangweite schätzen wir am Median lokaler Maxima ab 1 mm
  außerhalb der Kerne und ab 7 mm Schachtabstand. Diese Messung
  approximiert das CT-Verfahren. Sie kann schräge oder über eine breite
  Öffnung verbundene Kammern anders einordnen als die Anzeige im Spiel
  und der genauere Kugeltest im vollständigen Raster.

## Ergebnisse und Entscheidung

327 Läufe für die Matrix mit Kontrolle und 99 weitere für zehn ausgewählte
Regeln mit Kontrolle. Die neun zusätzlichen Saatwerte 40, 41 und 43–49
wurden zum Vergleichen der Kandidaten herangezogen. Mehrfach berechnete
Kontrollen zählen je Saatwert nur einmal. Die Tabellen enthalten zusammen
426 verschiedene Paare aus Regel und Startwert. Angegeben sind Mittelwerte.

| Regel | Toffin · 3 | García Ibarra · 3 | Gesamt · 3 | Gesamt · 9 weitere | Arme · 9 | Aufspaltungen · 9 | Seitenkammern · 9 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Kontrolle | 82,33 | 60,47 | 71,40 | 73,27 | 3,00 | 0,56 | 1,11 |
| 25 | 98,88 | 96,83 | 97,86 | 74,75 | 3,56 | 1,56 | 1,33 |
| 56 | 100,00 | 87,67 | 93,84 | 84,39 | 4,33 | 1,44 | 1,67 |
| 79 | 93,05 | 75,94 | 84,49 | 85,78 | 4,11 | 2,33 | 1,56 |

**56** übertraf die Kontrolle in elf der zwölf paarweisen Vergleiche.
Bei 42 entstanden nach 30.000 Schritten sieben räumlich getrennte Arme
und fünf Aufspaltungen. Der Abtrag stieg von 1.048 auf 1.671 mm³.
Die stärkere Verzweigung ist also teilweise mit mehr Arbeit verbunden.

**79** erzielte im Zusatzvergleich den höchsten Mittelwert. Bei 42 und
17 lag diese Variante allerdings unter der Kontrolle. **25** war bei
den ersten drei Saatwerten vorn, fiel aber bei 47 auf 38,97 Punkte.
Die Ergebnisse der kleinen Stichprobe sind explorativ.

**Offene Schwäche** · Die Kammern bleiben oft zu klein. Bei 56 betrug
die mittlere Weite in den neun Zusatzläufen rund 4,18 mm gegenüber
2,37 mm im Gang. Der Kammerwert liegt unter der Untergrenze der
berichteten CT-Mittelwerte. Der Vergleich benutzt unterschiedliche
Messverfahren. Auch mit gleichem Saatwert können Unity Mono und .NET
über lange Zeit auseinanderlaufen.

**Stand der ursprünglichen Versuchsreihe** · Für die
bestbewerteten Varianten stehen noch biologische oder technische
Gegenbefunde im Weg. Im vollständigen Raster fand der Kugeltest bei 25
und Saatwert 17 an Tick 36.000 keine ausreichend abgesetzte Kammer.
Bei 56 lagen die Durchmesser bei 25, 27 und 25 Rasterproben.
Bei 79 erreichte der Median unter Mono nur 25. Die Regression fordert
mindestens 27. Bei 24 und 57 fehlten in einzelnen Läufen Entscheidungen
an einer Duftspur. Bei 70 und 71 nahm die Zahl der Grabhandlungen bei
festem Kontaktangebot nicht durchgängig ab. Bei 101 fehlte in einem
Transporttest der erwartete Bruttransport. Diese Prüfungen wurden nicht
gelockert. Die Regeln bleiben im Experiment zugänglich. Die Rangliste
bewertet die Form und ersetzt keine vollständige Kolonieprüfung.

Nach dem [morphologischen Vergleich](NEST_MORPHOLOGY.md) wurde 79 als
Standard gewählt. Die historischen Kontrollmessungen beziehen sich
weiterhin auf −1. Die offenen Prüfbefunde stehen im
[Entwicklungsstand](DEVELOPMENT_STATUS.md).

### Gegenprobe bei gleichem Aushub

In [36 weiteren Läufen](nest-study/volume-700.csv) hielten wir beim ersten
Überschreiten von 700 mm³ an. Alle zwölf Startwerte erreichten diese Menge
mit der Kontrolle und den zwei besten Regeln aus dem Zusatzvergleich.
Die größte Überschreitung betrug 0,81 mm³. Gemessen wurde wieder im
3D-Raster. Die Zahl der Nester mit Seitenkammer bezieht sich auf mindestens
einen separaten Kern gemäß der oben beschriebenen Methode.

| Regel | Schritte bis 700 mm³ | Arbeiterinnen | Arme | Aufspaltungen | Seitenkammern | Nester mit Seitenkammer |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Kontrolle | 24.086 | 42,2 | 3,00 | 0,58 | 0,67 | 6/12 |
| 56 | 21.128 | 35,0 | 3,92 | 0,58 | 0,50 | 5/12 |
| 79 | 21.818 | 39,0 | 2,92 | 0,50 | 1,17 | 10/12 |

Bei gleichem Aushub erzeugt 56 mehr lange Arme, aber bis zu diesem
Messpunkt gleich viele Aufspaltungen wie die Kontrolle. 79 weitet früher
einzelne Bereiche zu Seitenkammern. Für die Beobachtung von Gangbildung
empfehlen wir daher 56, für Kammerbildung 79. Unterschiedliche Tierzahlen
und Entwicklungszeiten bleiben mögliche Einflussgrößen. Für die nächste
Iteration sollten wir die Übergänge an mehreren Volumenstufen verfolgen.

## Nachvollziehen

Ab Projektwurzel mit .NET 10 und Python 3. NumPy und SciPy werden nur
für die Auswertung gebraucht, Matplotlib nur für die Bilder. Je Reihe ein
leeres Ausgabeverzeichnis wählen. Die komprimierten Luftintervalle bleiben
lokal. Alle Einzelmessungen und Ranglisten sind oben verlinkt.

```bash
dotnet run -c Release --project unity/Tests -- nest-study /tmp/nest-main
python3 -B unity/Tests/nest_study.py /tmp/nest-main
python3 -B unity/Tests/nest_study.py /tmp/nest-main --atlas 42
python3 -B unity/Tests/nest_study.py /tmp/nest-main --compare 56 42
dotnet run -c Release --project unity/Tests -- nest-study /tmp/nest-validation-extra 40,41,43,44,45,46,47,48,49 -1,24,25,29,56,57,70,71,79,101,105
python3 -B unity/Tests/nest_study.py /tmp/nest-validation-extra
dotnet run -c Release --project unity/Tests -- nest-study /tmp/nest-volume 17,42,73,40,41,43,44,45,46,47,48,49 -1,56,79 700
python3 -B unity/Tests/nest_study.py /tmp/nest-volume --volume 700
dotnet run -c Release --project unity/Tests -- colony experiment
(cd unity/Tests && python3 -B -m unittest test_nest_study)
```

Der kurze Vergleich für einen einzigen Ausgangszustand nutzt
`nest-study /tmp/nest-short 42 -1,25,56,79`. Die separat protokollierte
Kugelprüfung an absolutem Tick 36.000 kann dafür über den letzten
Messpunkt hinauslaufen. Das verändert die gespeicherten Volumina nicht.
