# Wie gut entsprechen die simulierten Nester den Laborversuchen?

> Forschungsarchiv · Nummern und Bedienhinweise gelten für den damaligen Stand. Letzter gemeinsamer Code mit Nummernauswahl in Git unter `0f6c298`. [Aktuelles Modell](EXCAVATION_RESTART.md)

Der [anschließende Vergleich mit den Seitenansichten von García Ibarra](IBARRA.md) prüft zusätzlich die gesamte Form über die Tiefe. Die folgenden Resultate beziehen sich auf die ältere Versuchsserie.

**Regel 415 bleibt die beste der drei geprüften Langzeitvarianten im Hauptvergleich.**
Die deutlichste gemeinsame Abweichung erscheint schon früh. Bei gleichem Flächenzuwachs verlängert sich die Außenkontur stärker als in den flachen Versuchen von Toffin. Das spricht dafür, im nächsten Experiment die Verbreiterung der vorhandenen Kammer und den Beginn schmaler Ausläufer getrennt zu beobachten. Auch die Projektion eines 3D-Nests kann den Unterschied beeinflussen.

![Umfang der projizierten Nester und mittlere Kammerdicke](nest-reference/comparison.png)

## Was zählt jetzt?

Die [neue Auswertung](../unity/Tests/nest_reference.py) vergleicht zwei messbare Aspekte von *Lasius niger*. Der erste Abstand beschreibt den Verlauf des Umrisses, der zweite die mittleren räumlichen Dicken. Für beide gilt, dass kleinere Werte näher an der jeweiligen Referenz liegen. Die Werte sind keine Prozentsätze biologischer Realitätsnähe.

Die bisherige [gestalterische Wertung](NEST_RETURN.md) bleibt zur historischen Reproduktion erhalten. Weder eine Mindestanzahl an Kammern, Ausläufern und Gabelungen noch bevorzugte Achsen, Kompaktheit, Passierbarkeit, Aushub oder Überleben geben Punkte. Solche Größen bleiben als Diagnose für Struktur, Funktionsfähigkeit und Risiken wichtig. Es fehlen dafür vergleichbare empirische Zielverteilungen für unseren Aufbau.

Eine Variante ist auf der ersten Pareto-Front, wenn keine andere in beiden Vergleichen mindestens gleich gut und in einem besser ist. Nach Entfernen dieser Gruppe ergibt sich die nächste Front. Innerhalb einer Front gibt es keinen Gesamtsieger. Bei einem Platzlimit nimmt die nächste Experimentstufe abwechselnd von den beiden Enden der nach Umrissabstand sortierten Front auf. 415 bleibt als Kontrolle dabei. Das ist eine Auswahl für weitere Messungen, keine biologische Regel.

## Neuvermessung der archivierten Versuche

Die Stichproben stammen aus [derselben Serie](NEST_RETURN.md). Bereits erfolgte Auswahlentscheidungen für spätere Stufen bleiben bestehen. Die Tabellen belegen deshalb keinen Sieg über alle 256 Varianten nach 150.000 Schritten. Eine neue Serie mit der neuen Auswahl kann andere Finalisten ergeben.

| Archivierte Stufe | Läufe | Gemeinsame Starts | Erste Pareto-Front |
|---|---:|---:|---|
| [30.000 Schritte](nest-reference/s1-30000.csv) | 768 | 3 | 672 |
| [60.000 Schritte](nest-reference/s2-60000.csv) | 160 | 5 | 415, 423, 455 |
| [90.000 Schritte](nest-reference/s3-90000.csv) | 80 | 5 | 415, 425, 432, 464 |
| [150.000 Schritte](nest-reference/s4-150000.csv) | 45 | 6 | 415 |

672 liegt in der ersten Stufe beim Umriss mit 0,2908 nur knapp vor 583 mit 0,2909. Beide treffen alle Dickenbereiche. Für diese beiden Regeln gibt es hier keine Langzeitaussage. Die zusätzliche [Zwischenmessung bei 60.000 Schritten](nest-reference/s4-60000.csv) stammt aus der letzten Stufe. Die vier Stufen haben unterschiedliche Saatwerte und Vergleichsflächen.

| Schritte im unabhängigen Abschlusstest | Regel | Umrissabstand | Abstand der Dicken in mm | Kammer / Gang in mm | Beide im Referenzbereich |
|---:|---:|---:|---:|---:|---:|
| 60.000 | 415 | 0,4370 | 0,0000 | 4,65 / 2,12 | 15/15 |
| 60.000 | 425 | 0,4828 | 0,0000 | 4,65 / 2,08 | 15/15 |
| 60.000 | 464 | 0,4575 | 0,0029 | 4,59 / 2,11 | 13/15 |
| 150.000 | 415 | 0,5360 | 0,0096 | 4,46 / 2,05 | 4/6 |
| 150.000 | 425 | 0,5782 | 0,0396 | 4,37 / 1,97 | 2/6 |
| 150.000 | 464 | 0,5568 | 0,0605 | 4,30 / 1,99 | 1/6 |

Je Regel bleiben zehn von 15 Kolonien bis zum Ende lebensfähig. Nur die sechs gemeinsamen Saatwerte 2309, 2801, 3203, 3301, 3407 und 3607 gehen in die letzte Gegenüberstellung ein. Für jeden Zeitpunkt vergleichen wir nur gemeinsame Starts mit vollständigen Messungen und Flächenwachstum. Ein Ausfall erzeugt weder einen morphologischen Strafpunkt noch ein erfundenes Nest. Die Auswahl der Überlebenden kann den Vergleich verzerren. Für die Schlussstufe zeigen wir deshalb auch die Auswertung vor dem ersten Verlust. Beim [Weglassen jeweils eines gemeinsamen Starts](nest-reference/leave-one-out.csv) bleibt 415 in beiden Zeitfenstern allein auf der ersten Front.

## Toffin et al. · Verlauf des Umrisses

[Toffin et al. (2009), Tabelle 1 und Begleittext](https://pmc.ncbi.nlm.nih.gov/articles/PMC2773997/) beobachteten in einer horizontalen Sandschicht von 2 mm bei je 50 Arbeiterinnen zwei Verläufe. In zwölf von zwanzig Versuchen stieg der Exponent im Zusammenhang zwischen Umfang und Fläche von im Mittel 0,56 auf 1,55. In acht Versuchen blieb das Nest rund mit einem Exponenten von 0,61. Die Übergangsfläche der ersten Gruppe betrug im Mittel 12,60 ± 6,35 cm². Diese Streuung ist erheblich.

Unser Vergleich konstruiert aus den Mittelwerten zwei Referenzkurven. Er verwendet die vollständige horizontale Projektion und den Crofton-Umfang der gespeicherten Hohlräume. Für jede Regel und jeden Saatwert beginnen beide Referenzen bei der tatsächlichen Startfläche und dem Startumfang. Das isoliert die Weiterentwicklung ab dem Einstieg Nestbau. Der erste Verlauf folgt einer Potenzfunktion mit Exponent 0,61. Der zweite folgt bis 1.260 mm² dem Exponenten 0,56 und anschließend stetig dem Exponenten 1,55. Dieser Knick gehört zur Referenz. Er wird den simulierten Nestern weder angepasst noch als beobachteter Übergang zugeschrieben.

Der Abstand ist die mittlere absolute Differenz der natürlichen Logarithmen der Umfänge über die logarithmierte Fläche. Zwischen Aufnahmen interpolieren wir linear in diesen Koordinaten. Pro Saatwert reicht der Vergleich bis zur kleinsten gemeinsam erreichten Fläche. So bringt ein längerer Lauf keinen Bonus. Die Kosten der beiden Kurven werden über alle gemeinsamen Starts so zugeordnet, dass die mittleren Kosten bei 40 % rundem und 60 % wechselndem Profil minimal sind. Ein Grenzfall kann anteilig zählen. Diese Zuordnung misst keine Häufigkeit beobachteter Formwechsel. Die Spalten `smooth` und `change` zeigen beide Extreme, `pivot_low` und `pivot_high` verschieben den Knick um eine publizierte Standardabweichung.

Nur vier der 30 überlebenden Endstände erreichen 1.260 mm². Bei keinem Saatwert erreichen alle drei Varianten gemeinsam diese Fläche. Die Auswertung trennt daher vor allem frühe Wachstumsformen. Der späte Ast bleibt im gemeinsamen Hauptvergleich ungeprüft. Größere Beobachtungsfenster und ein eigener Versuch mit konstanter Gruppengröße und flachem Substrat könnten die Vergleichbarkeit verbessern. Eine Projektion überlagert übereinanderliegende Gänge. Die Tiere im Spiel beginnen in einer fertigen Kammer und ihre Zahl verändert sich.

## García Ibarra et al. · Räumliche Dicke

[García Ibarra et al. (2024), Abschnitt 2.4](https://doi.org/10.1111/1365-2656.14040) berichten für die mittleren Dicken der Gänge 1,68–3,67 mm und für Kammern 4,41–7,61 mm. Diese Spannen verschiedener Mittelwerte sind weder Konfidenzintervalle noch Grenzwerte einzelner Gänge. Die [Originaldaten](https://doi.org/10.23708/ZJTSDI) werden laut Publikation auf Anfrage bereitgestellt. Wir vergleichen mit den publizierten Spannen. Ein direkter Abgleich mit den CT-Masken steht aus.

Wir schneiden wie bisher den oberen Schacht bis 20 mm Tiefe ab. Auf dem Messraster mit drei Punkten je Millimeter erkennen wir verbundene Kammerkerne ab 3 mm mit mindestens 3,8 mm maximaler Weite, diesmal einschließlich der Gründungskammer. Ihre einbeschriebenen Kugeln erweitern die Kerne bis zur Wand. Als Gänge gilt der verbleibende Hohlraum. In jeder der beiden getrennten Masken erhält jeder Raumpunkt den Durchmesser der größten vollständig enthaltenen Kugel, die ihn überdeckt. Den Abstand zum nächsten Hintergrundzentrum korrigieren wir um eine halbe Zellweite je Radius. Wir mitteln über alle Raumpunkte einer Klasse. Große Kammern beeinflussen den Wert daher stärker als kleine.

Für jedes Nest berechnen wir je Klasse den Abstand zum nächsten Rand der Referenzspanne in mm, innerhalb der Spanne null. Der Mittelwert über beide Klassen und gemeinsame Starts ergibt `ibarra_mm`. So hebt eine zu breite Kammer eine zu schmale eines anderen Nests nicht auf. Die Aufteilung in Klassen bleibt eine Näherung gegenüber der CT-Segmentierung. Sie beeinflusst selbst die Dicken. Abweichungen im Hundertstelmillimeterbereich liegen deutlich unter der Rasterweite und verdienen besondere Vorsicht.

[36 Kontrollmessungen](nest-reference/resolution.csv) variieren jeweils eine Annahme der 18 gemeinsam vergleichbaren Endstände. Bei vier Messpunkten je Millimeter erreicht 415 einen mittleren Dickenabstand von 0,0148 mm, 425 von 0,0377 und 464 von 0,0579. Wenn wir stattdessen die Kammererkennung bei drei Messpunkten je Millimeter auf 4,2 mm anheben, sinken die Abstände auf 0,0060 / 0,0120 / 0,0086 mm. 415 bleibt vorn, die Reihenfolge der beiden anderen wechselt. Ein Beleg für eine biologisch überlegene Grabregel lässt sich daraus nicht ableiten.

## Wiederholen

Die [Messprofile und Ergebnistabellen](nest-reference/) enthalten je Kombination die Projektionswerte in mm² und mm sowie die mittleren Dicken je Klasse in mm. Für die Neuberechnung ohne Rohvolumina die Profil- und Dickentabellen sowie `sensitivity.csv` in ein leeres Verzeichnis kopieren. Für die Grafik wird Matplotlib benötigt.

```sh
mkdir -p build/reference-check
cp docs/nest-reference/*-profiles.csv docs/nest-reference/*-widths.csv docs/nest-reference/sensitivity.csv build/reference-check/
python3 unity/Tests/nest_reference.py build/reference-check
python3 unity/Tests/nest_reference_plot.py build/reference-check
python3 -m unittest discover -s unity/Tests -p 'test_*.py'
```

Die vollständige Neuvermessung aus lokalen Rohvolumina verwendet NumPy und SciPy. Für neue Versuchsreihen ist die Referenzauswahl Standard. Der separate Ausgabeordner verhindert ein Vermischen mit der früheren Auslese. Die [historische Auswahl](NEST_RETURN.md) ist über `--legacy-design` reproduzierbar.

```sh
python3 unity/Tests/nest_reference.py build/reference-raw --raw build/return --sensitivity
dotnet build unity/Tests -c Release -o build/reference-study
python3 unity/Tests/return_study.py build/new-reference build/reference-study/Section.dll
```
