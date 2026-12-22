# Wie sehen die Nester bei García Ibarra aus?

> Forschungsarchiv · Nummern und Bedienhinweise gelten für den damaligen Stand. Letzter gemeinsamer Code mit Nummernauswahl in Git unter `0f6c298`. [Aktuelles Modell](EXCAVATION_RESTART.md)

## Die Vorlage

In den [Seitenansichten S2–S4 der Dissertation, PDF-Seiten 94–96](https://www.dictionnaire-amoureux-des-fourmis.fr/Noms%20propres/G/Garcia%20Ibara/GARCIA_IBARRA_2024_these.pdf#page=94)
fallen lange, unregelmäßig absteigende Gänge auf. Dazwischen sitzen kurze, oft
seitlich ausladende Erweiterungen. B3 hat zum Beispiel schon am siebten Tag
einen langen Seitenast und baut dessen fernes Ende aus. B5 teilt sich früher.
B6 entwickelt unten mehrere übereinander liegende Erweiterungen. Manche Nester
bleiben schmal. Deshalb vergleichen wir die ganze Gruppe einschließlich
ungewöhnlicher Formen. Die Orientierung einer einzelnen Seitenansicht kann
Verzweigungen verbergen.

[García Ibarra et al. (2024), Methoden und Abschnitt 3.1](https://doi.org/10.1111/1365-2656.14040)
untersuchten junge *Lasius niger* mit Königin, Brut und anfangs 106 ± 27
Arbeiterinnen. Die Bodensäulen enthielten 24 cm Erde. Die CT-Aufnahmen
erfolgten an Tag 7, 14, 28 und 88. Die maximale Tiefe änderte sich über die
Zeit nicht signifikant (p > 0,05). Das lässt individuelle Verlängerungen zu.
Die Lage der Hohlräume ist mindestens so wichtig wie das tiefste Gangende.

| Temperaturbehandlung | Mittlere maximale Tiefe | Maximum des mittleren Porositätsprofils an Tag 88 |
|---|---:|---:|
| Mild | 137 ± 35 mm | etwa 76 mm |
| Mittel | 172 ± 32 mm | etwa 131 mm |
| Hoch | 193 ± 22 mm | etwa 169 mm |

[Abb. 3 und S2–S4](https://www.dictionnaire-amoureux-des-fourmis.fr/Noms%20propres/G/Garcia%20Ibara/GARCIA_IBARRA_2024_these.pdf#page=83)
zeigen die Veränderungen. Obere Teile wurden teils wieder verfüllt. Für
die Windung der Gänge und die Zahl der Anschlüsse je Knoten fand sich
kein entsprechend gesicherter Temperaturunterschied. Eine hohe Zahl an
Gabelungen gibt daher keine Extrapunkte.

## Was die bisherigen Regeln verfehlen

Die [bisherige Wertung](NEST_REFERENCE.md) prüft für diesen Versuch die
Dicken von Gängen und Kammern. Auch ein flacher Bau mit nur einer großen
Gründungskammer kann beide Mittelwerte treffen. Dazu kamen eine Untergrenze
des Bodens bei 53,3 mm und eine kurze Suchstrecke ab der Kinderstube.
Das bloße Verschieben der Grenze auf 240 mm (Regel 675) ließ in allen
sieben gepaarten Vergleichen die Luftintervalle von 415 exakt unverändert.
Verglichen wurden die drei Starts nach 30.000 und die vier weiteren nach
60.000 Schritten mit den archivierten 415-Läufen aus s1 und s2.

## Lokale Regeln im Experiment Nestbau

[Konfiguration](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs) ·
[Neigung und Ansprechverhalten](../unity/Assets/Simulation/Domain/Excavation/ExcavationRules.cs) ·
[Entscheidung am Gang](../unity/Assets/Simulation/Domain/Excavation/NestExpansion.cs)

| Regeln | Veränderung |
|---|---|
| 675 | Verhalten von 415 mit 240 mm Boden als Kontrolle |
| 676–683 | Längere Suchwege, Neigung relativ zur Schwerkraft, unterschiedliche Abzweigwahrscheinlichkeit beim Aufbruch und Dauer seitlicher Arbeit |
| 684–691 | Engerer Vortrieb, seitliche Prüfung von Platz und Bodenwiderstand nach mehreren Schritten in einem engen Gang |
| 692–695 | Auf flachen Wegstücken bleibt der Vorstoß eher waagerecht. Steile Wegstücke begünstigen weiteres Absteigen |
| 696–697 | Wie 693 mit zunehmender Bereitschaft zu Seitenarbeit im Verlauf des Hinwegs. Halbe Wirkung nach 80 bzw. 160 Schrittlängen à 0,67 mm |
| 698–701 | Kurze, in unterschiedliche Richtungen geführte Griffe an Verzweigungen. Begrenzter Umweg an Wurzeln. Probierwahrscheinlichkeit 0,35 bzw. 0,80, bei 699 und 701 zusätzlich mit dem Hinweg gewichtet |

Das Modell nutzt für die Richtung den zuletzt durchlaufenen Weg. Es berücksichtigt
in steilen Abschnitten den seitlichen Abstand der Wände, weil die obere Wand
weit entfernt sein kann. Die individuelle Suchweite bleibt durch den Anlass
zum Aufbruch und die Zahl der Schritte begrenzt. Arbeiterinnen bewegen sich
auch auf dem Rückweg mit ihrer Ladung. Jeder neue Hohlraum entsteht durch
die bestehenden Materialoperationen. Kein Tier kennt die Zieltiefe der Studie,
die Messwerte oder einen Bauplan. Alle Verhaltensparameter sind Hypothesen.

## Messung

- Die [34 Seitenansichten](ibarra/panels.csv) sind eigene Messungen an den
  Abbildungen von 17 Kolonien, je einmal an Tag 7 und 88. A1–A6, B1–B6 und
  C2–C6 gehen mit gleichem Gewicht ein. Der Grauwertgrenzwert 215 erfasst
  auch dunkle, blau markierte Verfüllungen. 180 und 240 prüfen die Empfindlichkeit
  gegen die Bildauswahl. Es liegen keine ursprünglichen CT-Masken vor.
- Wir messen Breite geteilt durch Höhe und teilen die Fläche der Silhouette
  auf zehn gleich hohe Abschnitte auf. An Tag 7 ergibt sich im Mittel ein
  Verhältnis von **0,526** mit **53,3 %** der Fläche in der unteren Hälfte,
  an Tag 88 **0,635** mit **63,4 %**. Das sind Schätzungen aus den Bildern.
  Sie hängen von Blickrichtung, Bildauflösung und Verdeckungen ab.
- Die Simulation liefert zwei senkrecht zueinander stehende Seitenansichten
  aller Luftintervalle einschließlich Schacht und Gründungskammer. Jede
  Kolonie hat dasselbe Gewicht. Die zwei Ansichten eines Baus bilden eine
  gemeinsame Beobachtungseinheit.
- **Breitenfehler** ist der Wasserstein-Abstand der Verteilungen von Breite
  geteilt durch Höhe. **Profilfehler** ist die Summe der absoluten
  Differenzen der kumulierten mittleren Flächenanteile an den neun
  Abschnittsgrenzen, geteilt durch zehn. Kleinere Werte liegen näher an
  der Referenz. Beide Maße sind dimensionslos. Eine auf halbe Größe
  verkleinerte Kopie hätte dieselben Werte. Die absolute Tiefe steht deshalb
  daneben. `peak` ist die Tiefe der größten horizontalen Luftfläche je Nest.
  Das Mittel dieser Tiefen ist nicht das Maximum eines Gruppenprofils.
- Die ergänzende [3D-Messung](../unity/Tests/nest_reference.py) prüft mit
  drei Proben je mm zusammenhängende Kerne ab 3 mm Innendurchmesser mit
  mindestens einem Wert ab 3,8 mm und erweitert sie mit einbeschriebenen
  Kugeln bis an die Wände. Orange zeigt so erkannte Kammern. `below45`
  misst ihr Volumen in mm³ unterhalb von 45 mm, um die Gründungskammer
  bei etwa 37 mm auszuklammern. Diese Grenze ist eine Diagnose im Spiel.
  Sie dient weder als biologische Vorgabe noch als Teil der Grabregeln.

## Ergebnisse

Die [Vorauswahl](ibarra/screen-comparison.csv) umfasst 21 Regeln mit
den Saatwerten 17, 42 und 73. Nach 30.000 Schritten ist 681 beim Profil
an Tag 88 am nächsten (0,0121), dabei mit einem Breitenverhältnis von
0,233 viel zu schmal. 687 kommt im Mittel am tiefsten (95,2 mm).
Wir haben fünf Varianten mit unterschiedlichen Breiten, Tiefen und
Profilen zusammen mit der Kontrolle länger untersucht. Eine automatische
Rangfolge nach nur einer dieser Zahlen wäre irreführend.

### Vier andere Starts

Die [Vergleiche](ibarra/validation-comparison.csv) verwenden die Saatwerte
101, 211, 307 und 419. Hier stehen die Mittelwerte nach 60.000 Schritten
und die Fehler gegenüber den Bildern an Tag 88. Beide Beobachtungstage
werden für jeden Messzeitpunkt getrennt ausgewertet. Es gibt keine
kalibrierte Umrechnung von Schritten in Labortage.

| Regel | Tiefe mm | Breite/Höhe | Fläche unten | Breitenfehler | Profilfehler |
|---|---:|---:|---:|---:|---:|
| 675 | 46,0 | 0,751 | 80,7 % | 0,1543 | 0,1236 |
| 686 | 87,0 | 0,410 | 65,9 % | 0,2312 | 0,0367 |
| 691 | 90,2 | 0,271 | 65,6 % | 0,3637 | 0,0160 |
| 692 | 91,6 | 0,472 | 56,8 % | 0,1630 | 0,0711 |
| 693 | 80,5 | 0,513 | 69,0 % | 0,1350 | 0,0654 |
| 694 | 91,2 | 0,448 | 48,9 % | 0,1864 | 0,0838 |

![Sechs Varianten der vier unabhängigen Starts](ibarra/validation-elevations.png)

**693** verbessert in dieser Gruppe beide Abstände gegenüber 675 bei
allen drei Grauwertgrenzen. Gegenüber Tag 7 hat 694 den kleinsten
Breitenfehler nach 60.000 Schritten. Bei
[gleichem Aushub von 1.000 mm³](ibarra/validation-matched-comparison.csv)
erreichen 693 und 675 bereits 75,4 und 45,6 mm. Dann liegt 693 beim
Profil vorn (0,0391 gegen 0,0976) und bei der Breite zurück (0,2694
gegen 0,0985). Die später größere Breite hängt also auch mit der
abgetragenen Menge zusammen.

Unterhalb von 45 mm erkennt die [Segmentierung](ibarra/validation-volumes.csv)
bei keiner der fünf neuen Varianten eine Kammer. Viele scheinbare
Verdickungen sind überlagerte Gänge. In den Versuchen kommen auch lange
senkrechte Ausweichwege an Wurzeln vor. Daraufhin entstanden die
nachstehenden Varianten mit veränderter Seitenarbeit.

### Nachversuch mit Arbeit an Gabelungen

![Sechs Folgeregeln, gleiche Größenverhältnisse innerhalb der Tafel](ibarra/follow-elevations.png)

Die [Nachversuche](ibarra/follow-comparison.csv) nutzen noch einmal dieselben
vier Starts. Die Regeln entstanden nach Sichtung der vorigen Serie. Sie
sind damit explorativ. Ein positiver Wert in der letzten Spalte bedeutet
[segmentiertes Kammervolumen](ibarra/follow-volumes.csv) unterhalb der
Gründung, auch wenn dieses nur ein Teil einer Kammer ist.

| Regel | Tiefe mm | Breite/Höhe | Fläche unten | Breitenfehler | Profilfehler | Starts mit Kammeranteil unter 45 mm Tiefe |
|---|---:|---:|---:|---:|---:|---:|
| 696 | 93,8 | 0,489 | 55,8 % | 0,1483 | 0,0513 | 0/4 |
| 697 | 103,6 | 0,396 | 50,2 % | 0,2389 | 0,0683 | 0/4 |
| 698 | 73,3 | 0,530 | 75,1 % | 0,1215 | 0,0565 | 3/4 |
| 699 | 99,0 | 0,440 | 61,1 % | 0,2000 | 0,0445 | 1/4 |
| 700 | 67,1 | 0,431 | 73,4 % | 0,2050 | 0,0391 | 4/4 |
| 701 | 94,1 | 0,474 | 60,2 % | 0,1613 | 0,0370 | 0/4 |

**698 ist die erste Empfehlung zum Ansehen**, zum Beispiel mit Saatwert
211. Die mittlere Dicke beträgt 2,03 mm in Gängen und 4,76 mm in Kammern.
Bei allen drei Bildschwellen verbessert sich sowohl die Breitenverteilung
als auch das Profil der späten Seitenansichten gegenüber 675. Der Bau
bleibt zu klein und konzentriert sich noch zu stark um die Kinderstube.
[Bei gleichem Aushub](ibarra/follow-matched-comparison.csv) von 1.000 mm³
ist der Profilfehler mit 0,0334 gegenüber 0,0976 bereits geringer.
Der Breitenfehler von 0,2324 ist dann größer als 0,0985 bei der Kontrolle.
Bei 700 bilden sich besonders häufig weitere Kammern, aber auf Kosten der
Tiefe. Die vier Volumina unterhalb der 45-mm-Marke betragen rund 196, 101,
231 und nur 7 mm³.

**699 zeigt den tieferen Verlauf**, besonders gut bei Saatwert 419 im
.NET-Versuch. Die größte horizontale Luftfläche je Nest liegt im Mittel
bei 61,7 mm. Nur in einem der vier Fälle bildet sich in der Tiefe eine
erkennbare Kammer. Die geringe Arbeiterinnenzahl am Ende (im Mittel
19,75 gegenüber 45,5 bei der Kontrolle) verdient eine eigene Prüfung.
Die neuen Regeln lassen weder die Labortemperatur noch die Startpopulation
der Veröffentlichung konstant nachspielen. Der auffallend gerade
Eingangsschacht und die erste Kammer sind bereits im gewählten
Versuchseinstieg vorhanden.

**Nächster Versuch.** Mit frischen Starts die Verbreiterung an einer
Gabelung davon abhängig machen, ob dort wiederholt beladene und
unbeladene Tiere aufeinandertreffen. Gegen 698 und 699 bei gleicher
Erdmenge prüfen, ob auch tiefe Abzweige zu Kammern werden. Dabei
Versorgung, Überleben und den zeitlichen Übergang von frühem
Tiefengewinn zu späterem seitlichen Ausbau mitmessen. Regel 415 bleibt
bis zu einer Entscheidung über den Standard unverändert.

## Selbst ansehen

Starte `./build/unity/linux/Superorganism.x86_64`. Wähle **Experiment → Nestbau → Vorbereiten**.
Wähle beim Stand +0 direkt **698 · Gabelungen**, **699 · Tiefe Gänge**
oder **700 · Kammern** und drücke **Start**. Mit **Standard** wählst du
415. Für andere Regeln gib die Nummer ein und drücke **Setzen**.
Die Kamerataste **Nestbau** richtet den Blick auf die Gänge aus.
Mit **Bild ↑** wächst die Schicht bis 50 mm. **← / →** drehen den Ausschnitt,
**↑ / ↓** verschieben ihn. Der Player zeigt nur die gewählte Schicht. Die
Messbilder projizieren die ganze Bodensäule. **Zum Ausgangszustand** stellt
415 wieder her. Unity Mono und .NET können bei gleichem Saatwert abweichen.

Zwei pausierte Aufnahmen bei 0° und 90° erzeugt zum Beispiel
`./build/unity/linux/Superorganism.x86_64 --capture-column build/ibarra/screens 101 699 45000`.
Der Player beendet sich anschließend.

## Reproduktion

.NET 10 und Python mit NumPy, SciPy und Matplotlib genügen für die
Simulation und Bilder. Die Digitalisierung der Dissertation braucht zusätzlich
Pillow und `pdftoppm`. Die Tabellen enthalten die Einzelmessungen. Die
komprimierten Raumdaten liegen lokal unter `build/ibarra/`. Die CSV-Spalte
`ticks=-1000` bezeichnet den ersten Schritt ab 1.000 mm³ neuem Aushub,
`elapsed` gibt den tatsächlichen Zeitpunkt an. `x0` und `z0` enthalten die
Breitenverhältnisse, `x1` bis `x10` und `z1` bis `z10` die Flächenanteile
von oben nach unten. Die Tabellen lassen sich auch ohne die Rohvolumina
mit dem jeweiligen `--label` und ohne `--raw` neu bewerten.

```bash
dotnet build unity/Tests -c Release -o build/ibarra/bin
study() { dotnet build/ibarra/bin/Section.dll return-study "build/ibarra/$1" "$2" "$3" "$4"; }
study a 17,42,73 675,676,677,678,679,680,681,682,683 30000
study b 17,42,73 684,685,686,687,688,689,690,691 30000
study c 17,42,73 692,693,694,695 30000
study d 101,211,307,419 675,686,691,693 60000
study e 101,211,307,419 692,694 60000
study f 101,211,307,419 696,697 60000
study g 101,211,307,419 698,699,700,701 60000
python3 unity/Tests/ibarra_study.py docs/ibarra --label screen --raw build/ibarra/{a,b,c}
python3 unity/Tests/ibarra_study.py docs/ibarra --label validation --raw build/ibarra/{d,e} --amount 1000 --volumes
python3 unity/Tests/ibarra_study.py docs/ibarra --label follow --raw build/ibarra/{f,g} --amount 1000 --volumes
```

Zum erneuten Vermessen der [Dissertation](https://www.dictionnaire-amoureux-des-fourmis.fr/Noms%20propres/G/Garcia%20Ibara/GARCIA_IBARRA_2024_these.pdf)
bei der Auswertung von `screen` zusätzlich `--pdf build/ibarra/thesis.pdf`
übergeben. Die Bildausschnitte sind in [ibarra_study.py](../unity/Tests/ibarra_study.py)
angegeben. Die Projektauswertung enthält ausschließlich Messwerte und
eigene Abbildungen der Simulation.
