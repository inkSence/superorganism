# Nestbau im Unity-Versuch · Begegnungsräume

> Forschungsarchiv · Nummern und Bedienhinweise gelten für den damaligen Stand. Letzter gemeinsamer Code mit Nummernauswahl in Git unter `0f6c298`. [Aktuelles Modell](EXCAVATION_RESTART.md)

[Rangliste der Hauptserie](passage-study/ranking.csv) · [Einzelmessungen](passage-study/runs.csv) · [Bei 700 mm³](passage-study/volume-700.csv) · [Effekt je Schalter](passage-study/effects.csv)

[Gegenprobe](passage-study/validation-ranking.csv) · [Einzelmessungen](passage-study/validation-runs.csv) · [Bei 700 mm³](passage-study/validation-volume-700.csv) · [Bilder nach gleicher Zeit](passage-study/equal-time.png) · [Bilder bei gleichem Aushub](passage-study/equal-volume.png)

## Ausprobieren

**Experiment · Gründung → Nestbau → Vorbereiten**. Beim pausierten Start
**Neu** drücken. Das wählt Regel 108 und zeigt die acht Schalter. Ein Klick
wechselt die jeweilige Stufe und aktualisiert die Regelnummer. Alternativ
eine Nummer eintippen und **Setzen** drücken. Mit **Start** beginnen, mit
**M** die Draufsicht öffnen. **Zum Ausgangszustand** stellt Regel 415 wieder
her. **Kontrolle** wählt die ursprüngliche Regel −1. Die Regel kann nur vor dem ersten
Schritt gewählt werden. Ein Lesezeichen merkt den Start ohne Versuchsregel.

**Seitlich** zählt das Volumen, das durch die neue Reaktion auf seitliche
Enge gelöst wurde. Im bisherigen Modell gibt es schon andere seitliche
Griffe. **Ausgewichen** zählt Umkehraktionen wegen Gedränge im niedrigen
Gang. Beide Anzeigen beginnen bei null.

[Linux-Player mit allen acht Schaltern auf hoher Stufe](passage-study/controls.png)

## Ergebnisse

**Regel 79 eignet sich für die Beobachtung von Seitenkammern.** Sie erzeugte
in der Gegenprobe nach 30.000 Schritten bei allen zehn Starts mindestens
eine getrennte Seitenkammer. Mit **352** lässt sich untersuchen, wie sich
starkes seitliches Weiten und seltenes Umkehren auf den Verkehr auswirken.
**56** ergab die meisten langen Arme. Die Standardgründung bleibt unverändert.

Die Hauptserie umfasste 1.290 Läufe. Die besten drei neuen Varianten
erzeugten in allen fünf Ausgangskolonien Seitenkammern. Bei zehn weiteren
Starts fiel die Trefferquote auf 50 bis 70 Prozent. Die erste Rangfolge
ließ sich somit nicht bestätigen. Alle 1.350 Läufe erreichten das Zeitende
mit ausgeglichener Erdbilanz, lebender Königin und Arbeiterinnen.

| Regel | Punkte Hauptserie | Punkte Gegenprobe | Nester mit Seitenkammer in der Gegenprobe | Seitenkammern je Nest | Lange Arme je Nest | Aushub in mm³ |
|---|---:|---:|---:|---:|---:|---:|
| 79 | 71,48 | 72,57 | 10/10 | 1,7 | 3,5 | 1.097 |
| Kontrolle | 68,83 | 70,56 | 9/10 | 1,5 | 2,9 | 916 |
| 352 | 79,83 | 68,05 | 7/10 | 1,1 | 3,5 | 1.106 |
| 144 | 80,04 | 68,02 | 6/10 | 1,0 | 3,3 | 1.008 |
| 56 | – | 66,28 | 7/10 | 1,0 | 5,3 | 1.260 |
| 117 | 79,79 | 58,24 | 5/10 | 0,8 | 3,4 | 811 |

Die letzten drei Spalten sind Mittelwerte der Gegenprobe einschließlich
der Nester ohne Seitenkammern. Trotz der höchsten Gesamtwertung übertraf
79 den Einzelwert der Kontrolle nur in vier von zehn Paaren. Bei gleichem
Aushub von 700 mm³ erreichten beide Regeln die Marke in acht gemeinsamen
Starts. Zu diesem Zeitpunkt hatte die Kontrolle in allen acht Fällen
Seitenkammern, 79 erst in fünf. Über alle Regeln erreichten 1.170 von
1.290 Hauptläufen und 54 von 60 Gegenproben die Marke.

### Was die einzelnen Schalter bewirken

- **Toleranz**. Bei Umkehr ab vier statt zwei Nachbarinnen ergeben sich
  im Mittel 178 Umkehraktionen weniger, 257 mm³ mehr Aushub und 0,42
  zusätzliche Seitenkammern nach gleicher Zeit. Bei gleichem Aushub
  beträgt der Unterschied in den 534 vollständigen Paaren nur 0,03
  Kammern. Die höhere Toleranz beschleunigt vor allem die Arbeit.
- **Breite**. Die höhere Reaktionsschwelle für freie Breite verschiebt
  81 mm³ zusätzlich in seitliche Griffe. Der Gesamtaushub sinkt um
  133 mm³, der Kontrastwert um 6 Punkte. Ein durchgehend breiter Gang
  macht einzelne Erweiterungen schwerer erkennbar.
- **Geradeaus**. Geringere Winkelstreuung ergibt im Mittel 0,41 lange
  Arme mehr nach gleicher Zeit und 0,23 mehr bei gleichem Aushub
  in 536 Paaren. Die mittlere Einzelwertung ändert sich um weniger
  als einen Zehntelpunkt.

Die Spalten mit Suffix `_700` in der Effekttabelle berücksichtigen nur
Paare, in denen beide Stufen die Marke erreichen. Unterschiedliche
Stichproben können einen Teil der Unterschiede zwischen Zeit- und
Volumenvergleich erklären. Die Effekte gelten für die getesteten
Stufen und Startbedingungen. Eine nächste Versuchsreihe könnte prüfen,
ob sich Engstellen gezielt an häufigen Begegnungsorten weiten lassen,
während die Verbindungsgänge schmal bleiben.

## Hypothese und Parameter

Arbeiterinnen könnten über wiederholte Begegnungen und seitlich begrenzten
Raum zur lokalen Erweiterung von Engstellen beitragen. Dieselbe Reaktion
könnte die Ausbildung getrennter Kammern auch behindern, wenn schon die
Verbindungsgänge breit werden. Die [biologische Einordnung](BIOLOGY.md#nestausbau-nach-der-gründung-in-unity)
trennt die Befunde bei *Lasius niger* von den Modellannahmen.

Alle Varianten übernehmen die sieben bisherigen Parameter von
[Regel 79](NEST_STUDY.md). Die neue ID ist 108 plus die Summe der Werte
in der letzten Spalte für die jeweils hohe Stufe.
[Konfiguration](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs)

| Schalter | Gering | Hoch | Wert |
|---|---:|---:|---:|
| Breite in individuellen Durchmessern | 1,65 | 2,50 | 1 |
| Treue zur Wegpräferenz nach Erfolg | 48 % | 90 % | 2 |
| Kontaktgewicht | 0,35 | 1,20 | 4 |
| Geradeaus, gesamte Winkelstreuung in rad | 0,85 | 0,30 | 8 |
| Frische, anfängliches Gewicht | 0,20 | 0,85 | 16 |
| Spurdauer, Halbwertszeit in Ticks | 240 | 1.200 | 32 |
| Weiten, Gewicht der Seitenreaktion | 0,16 | 0,65 | 64 |
| Toleranz, Umkehr ab so vielen nahen Tieren | 2 | 4 | 128 |

Die Weite ergibt sich aus den freien Rasterproben links und rechts
einschließlich der Mitte. Gemessen wird senkrecht zur horizontalen
Laufrichtung bis 25 Proben je Seite. Der Durchmesser ist die doppelte
individuelle Radiusangabe des Grabmodells plus eine Probe. Unterhalb
der eingestellten Breite multipliziert die Arbeiterin den fehlenden
Breitenanteil mit dem Gewicht fürs Weiten und der Summe aus gewichteter
Aktivierung und lokaler Frische. Das Ergebnis, auf 0 bis 1 begrenzt,
ist die Versuchswahrscheinlichkeit. Eine tatsächliche Abtragung
erfordert die normale Freigabe der Grabstelle und verfügbare Erde.

## Versuchsaufbau

Die Matrix umfasst 256 Kombinationen, die Kontrollregel −1 und die
Ausgangsregel 79. Mit jedem der fünf Saatwerte 17, 42, 73, 40 und 41
beginnen alle Varianten mit einer isolierten Kopie derselben Kolonie
aus dem Einstieg **Nestbau**. Die erste Arbeiterin ist bereits unterwegs.
Ihre erste Aufgabenwahl liegt vor dem Regelwechsel. Unterschiede im
Zufallsverbrauch und in der Entwicklung nach diesem Punkt sind möglich.

- **Gleiche Zeit** · Pro Lauf 30.000 weitere Schritte. Der Treiber prüft
  nach jedem Schritt Materialbilanz, Überleben der Königin und Anwesenheit
  von Arbeiterinnen. Alle 500 Ticks erfasst er die Kolonie und den
  Arbeitsaufwand. Räumliche Abzüge bei 0, 7.500, 15.000 und 30.000.
- **Gleiche Arbeit** · Weitere Abzüge beim ersten Erreichen von 200, 400,
  700 und 1.000 mm³ zusätzlichem Aushub. Der letzte Griff kann die Marke
  überschreiten. Bei 700 mm³ messen wir die Geometrie erneut. Eine fehlende
  Marke hat in den Zeitspalten den Wert 0 und erscheint nicht als vermessenes
  Nest im Volumenvergleich. Für direkte Vergleiche nur gemeinsame Seeds
  verwenden, sonst verzerren langsame Kolonien das Ergebnis.
- **Einzelfaktoren** · Für jeden Schalter 640 Vergleiche. Jeweils hohe
  minus geringe Stufe bei identischem Start und gleichen sieben anderen
  Schaltern. Der Mittelwert kann gegenläufige Wechselwirkungen verdecken.
  Das sind fünf Kolonieausgänge mit vielen Varianten, keine 640 unabhängigen
  biologischen Replikate.
- **Gegenprobe** · Die drei neuen Regeln mit dem höchsten Gesamtwert
  treten auf zehn weiteren Saatwerten gegen −1, 56 und 79 an. Dabei bleiben
  die Gewichte und Schwellen unverändert. Auch diese Stichprobe ist klein.

## Messung und Bewertung

Die [bisherige Messung](NEST_STUDY.md) bleibt für Arme, Aufspaltungen,
getrennte Seitenkammern und Weiten erhalten. Die Rohwerte `toffin`,
`ibarra` und `score` in den Einzelmessungen erlauben den Vergleich
mit der ersten Studie. Der neue Gesamtwert steht als `total` in der
Rangliste. Alle sieben Gewichte und die folgenden Grenzwerte sind
Projektentscheidungen. Die Punktzahl ist kein Prozentwert für Realismus.

| Anteil | Berechnung auf der Skala 0 bis 100 |
|---|---|
| 25 % Geometrie | Bisheriger García-Ibarra-Wert für Weiten und Seitenkammern. |
| 20 % Entwicklung | Halb bisheriger Toffin-Wert, halb Zunahme des relativen Umfangs über vier Volumenstufen. Pro Stufe zählt ein Zuwachs bis 0,25. Rückgang oder nicht erreichte Stufen bringen dort null. |
| 15 % Kontrast | Verhältnis von mittlerer Seitenkammerweite zu medianer Gangweite. Von 1 bis 1,9 linear. Unter 1,68 mm Gangweite bzw. 4,41 mm Kammerweite jeweils proportional abgeschwächt. |
| 15 % Regulation | Abtrag pro 1.000 Arbeiterinnenticks im ersten und letzten Drittel. Ein Rückgang um die Hälfte bringt volle Punkte. Unter 700 mm³ Gesamtarbeit und unter 0,2 mm³ pro 1.000 Arbeiterinnenticks im letzten Drittel jeweils proportional abgeschwächt. |
| 10 % Funktion | Zur Hälfte Brutfütterungen, Zuckerrückkehr und Futteraustausch relativ zur Kontrolle, zur Hälfte umgekehrtes Verhältnis von Rückweglänge je Ladung und Grabenergie je Volumen. Pro Merkmal maximal der Kontrollwert. |
| 10 % Orientierung | Eins minus Betrag des mittleren Kosinus des vierfachen horizontalen Segmentwinkels, mal 100. So fallen regelmäßige Achsen- und Diagonalmuster auf. Ohne Segmente null. |
| 5 % Robustheit | Schlechtester Saatwert der sechs anderen, auf 100 normierten Komponenten. Die restlichen 95 % stammen aus deren Mittelwert. |

Die Regulation ist ein Indikator. Sie kann auch durch längere Transporte
oder andere Kolonieaufgaben sinken. Die mittlere Zahl der Arbeiterinnen
beruht auf den 500-Tick-Stichproben. Die Transportstrecke umfasst die
Rückwege mit Erde einschließlich laufender Rücktransporte. Energie misst
nur die unmittelbaren Kosten der Griffe. Absolute Versorgungszahlen
hängen auch von der Koloniegröße ab.

### Räumliche Zusatzmessungen

- Aus den 3D-Hohlräumen bilden wir ab 5 mm Schachtabstand konzentrische
  Zylinderschalen mit 2 mm Breite. Innerhalb einer Schale gehören
  zusammenhängende Bereiche mit mindestens 0,60 mm freier Kugelweite
  zusammen. Über gemeinsame Flächen angrenzender Schalen verbinden wir
  die Schwerpunkte der Abschnitte ab acht Rasterpunkten. Daraus folgen
  Weglängen, Aufspaltungen, Winkel, Zusammenführungen und äußere Enden.
  Für die Krümmung teilen wir die Länge unverzweigter Abschnitte ab zwei
  Verbindungen durch die Luftlinie. Ein Rücklauf kann als zweite Front
  erscheinen. Vertikale Gänge ohne radialen Fortschritt werden unterschätzt.
- Das ist eine eigene Näherung an die CT-Auswertung von
  [García Ibarra et al.](https://doi.org/10.1111/1365-2656.14040).
  Abstände beziehen sich auf die Schwerpunkte aller Paare getrennter
  Seitenkammerkerne. Seitenverhältnis und relative Höhe beruhen auf
  achsenparallelen Ausmaßen der Kerne plus 3 mm. Das Kernvolumen umfasst
  nur die möglichen Kugelmittelpunkte. Null steht bei fehlender Struktur
  für keine Messung. Die Rangliste mittelt Kammerweiten, Kontrastverhältnisse,
  Krümmung und Winkel nur über positive Messwerte.
- Für den zeitlichen Vergleich zählen wir reale Luftproben in festen
  Würfeln von etwa 2 mm Kantenlänge. Ab 1 mm³ zusätzlichem Abtrag pro
  Intervall gilt eine Zone als aktiv. Arbeit im selben oder einem direkt
  flächenbenachbarten Würfel gilt als Fortsetzung. Wir erfassen den
  fortgesetzten Anteil, neue und ruhende Zonen und die Konzentration
  des Aushubs als Summe der quadrierten Volumenanteile. Die Intervalle
  sind unterschiedlich lang. Eine Zone kann mehrere Grabstellen enthalten.
  Die Nettoabnahme von Luft in einer Zone würde Wiederverfüllung anzeigen.
  Die Arbeiterinnen legen den Aushub derzeit an der Oberfläche ab.
- Die ersten Beobachtungen von 2 und 6 mm zusätzlicher horizontaler
  Reichweite dienen als grobe zeitliche Anhaltspunkte. Die von
  [Toffin et al.](https://pmc.ncbi.nlm.nih.gov/articles/PMC2982035/)
  in flachen Versuchen beobachteten Übergänge lassen sich daraus allein
  nicht belegen. Die simulierte Tiefe endet bei rund 53 mm.

## Reproduktion

.NET 10 und Python mit NumPy und SciPy. Für Abbildungen zusätzlich
Matplotlib. Kommandos ab Projektwurzel, pro Serie ein leeres Verzeichnis.
Die Rohvolumina bleiben unter `build/`.

```bash
dotnet run -c Release --project unity/Tests -- experiment colony
(cd unity/Tests && python3 -B -m unittest test_nest_study test_passage_study)
dotnet run -c Release --project unity/Tests -- passage-study build/passage-main
python3 -B unity/Tests/passage_study.py build/passage-main
dotnet run -c Release --project unity/Tests -- passage-study build/passage-check-seeds \
  101,211,307,419,523,631,743,857,967,1061 -1,56,79,144,352,117
python3 -B unity/Tests/passage_study.py build/passage-check-seeds
python3 -B unity/Tests/passage_study.py build/passage-check-seeds --atlas
```

Zur Kontrolle wurden die fünf Läufe mit Saatwert 42 und den Regeln
−1, 79, 108, 144 und 238 separat wiederholt. Die Messwerte waren identisch, die
41 zugehörigen Rohdateien bytegleich. Nach Unterbrechungen bei 965
und 1.185 fertigen Versuchen wurden die jeweils fehlenden Läufe mit
demselben Programm nachgeholt. Die fünf neu erzeugten Startvolumina
stimmten bytegenau mit den ursprünglichen
Dateien überein. Das Kommando für neue Studien verlangt ein leeres
Verzeichnis, damit sich Ergebnisse verschiedener Serien nicht vermischen.

Die Messdaten stammen aus dem .NET-10-Kern. Der Unity-Linux-Player bestand
den separaten Kolonietest mit `--verify-colony`. Im Player wurden bei
1.152 × 720 Pixeln unter Xvfb und OpenGL die Schalter von 108 bis 363,
der Start und das Zurücksetzen auf die Kontrolle geprüft. Abweichende
Einzelverläufe zwischen Mono und .NET sind möglich.
