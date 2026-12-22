# Erreichen Arbeiterinnen ihre Grabfront erneut?

> Forschungsarchiv · Nummern und Bedienhinweise gelten für den damaligen Stand. Letzter gemeinsamer Code mit Nummernauswahl in Git unter `0f6c298`. [Aktuelles Modell](EXCAVATION_RESTART.md)

**Historische Versuchsreihe.** Für den Vergleich mit den wissenschaftlichen Vorbildern gilt jetzt die [Neuvermessung mit zwei Referenzabständen](NEST_REFERENCE.md). Die damalige Rangfolge und die Empfehlungen auf dieser Seite dokumentieren die ursprüngliche gestalterische Auswahl.

**Unity · Experiment → Nestbau → Vorbereiten**. Vor dem ersten Schritt die Regelnummer einsetzen. 415 bleibt Standard und Vergleichsregel. 420 bis 674 testen das Wiederfinden von Grabstellen. Die Nummer ist unabhängig vom Saatwert.

## Ergebnis der vier Stufen

**Zum Ausprobieren empfehle ich 464 für längere Wege und 425 für frühe Seitenkammern.** Der Gesamtunterschied in der Schlusswertung ist zu klein für einen Wechsel des Standards. Bei 464 steigt die Ausbeute später Ausflüge, gleichzeitig gibt es Hinweise auf weniger Brutfütterung. Keine der Regeln reproduziert im Mittel den von Toffin beschriebenen späten Anstieg des Exponenten.

![Nester bei gleichem Aushub](nest-return/comparison.png)

Der erste gemeinsame Saatwert mit mindestens 2.500 mm³ Aushub ist 2309. Jede Spalte zeigt dieselbe Aushubschwelle. Die Markierungen stammen aus der 3D-Kammermessung. Im Beispiel wachsen bei 415 zwei dominante Ausläufer, 425 weitet früh mehrere Räume nahe der Mitte und 464 entwickelt längere, deutlich abgesetzte Verbindungen. Manche scheinbaren Kontaktstellen liegen auf unterschiedlichen Höhen. Die Bilder illustrieren einen Verlauf, die Tabellen umfassen auch die anderen Starts.

| Stufe | Schritte ab Nestbau | Läufe | Bis zum Ende | Kleinster Wert nach Auswahlregel | Daten |
|---|---:|---:|---:|---|---|
| Vorauswahl | 30.000 | 768 | 768 | 514 und 546 gleichauf | [Rang](nest-return/s1-rank.csv) · [Läufe](nest-return/s1-runs.csv) |
| Vertiefung | 60.000 | 160 | 160 | 432 | [Rang](nest-return/s2-rank.csv) · [Läufe](nest-return/s2-runs.csv) |
| Langzeitvergleich | 90.000 | 80 | 70 | 425 | [Rang](nest-return/s3-rank.csv) · [Läufe](nest-return/s3-runs.csv) |
| Unabhängige Starts | 150.000 | 45 | 30 | 464 | [Rang](nest-return/s4-rank.csv) · [Läufe](nest-return/s4-runs.csv) |

1.053 Läufe im .NET-10-Kern von `e38987e`, 45.676.547 ausgeführte Schritte ab Nestbau, 33 verschiedene Saatwerte, ausgeglichene Erdbilanz in jedem Schritt. Die 25 vorzeitigen Enden traten jeweils bei Verlust der Königin mit noch lebenden Arbeiterinnen auf. Die Ursache ist ungeklärt. Die Stufen sind unabhängig besetzt, daher sind ihre Mittelwerte keine Zeitreihe derselben Kolonien.

### Wirkung einzelner Regeln

In der [Vorauswahl](nest-return/paired.csv) wurden für jeden Schalter 127 Kombinationen aller übrigen Parameter bei jeweils drei gemeinsamen Starts verglichen. Diese 381 Paare teilen sich Saatwerte und sind keine 381 unabhängigen biologischen Replikate.

- Die zusätzliche seitliche Wahrnehmung nach Enge verringerte den Fehler in 276 Paaren. Es entstanden 1,43 gegenüber 0,81 erkannten Seitenkammern bei etwas weniger Aushub (1.076 gegenüber 1.106 mm³). Auch der frühere Formabstand sank von 0,3686 auf 0,2851.
- Eine höhere maximale Rückkehrwahrscheinlichkeit erhöhte den Fehler im Mittel von 0,1695 auf 0,2096. Länger verfügbare Erinnerung erhöhte ihn von 0,1783 auf 0,2012. Die bevorzugten Kombinationen 425 und 464 verwenden beide höchstens 40 % und 2.400 Schritte.
- Der einmalige Rückweg zur Abzweigung half in 207 Paaren. Das stärkere Schonen des Suchbudgets auf bekannten Wegen änderte den gerundeten Fehler in 341 Paaren gar nicht. 432 und 464 unterschieden sich bei 60.000 Schritten nur bei einem der fünf Starts. Einzelne erfolgreiche Regeln kombinieren mehrere Änderungen.

### Vergleich bei gleichem Aushub und gleicher Population

[Schwellenwerte](nest-return/thresholds.csv) · [Einzelbeobachtungen](nest-return/matched.csv). Je Zeile gehen nur die Starts ein, bei denen alle drei Regeln die Schwelle erreichen. Die letzten beiden Zeilen beschreiben daher eine kleinere Auswahl. Kein Lauf der Schlussprüfung erreichte 100 Arbeiterinnen.

| Schwelle | Gemeinsame Starts | Seitenkammern 415 / 425 / 464 | Radius in mm 415 / 425 / 464 |
|---|---:|---|---|
| 50 Arbeiterinnen | 15 | 0,33 / 1,60 / 1,20 | 20,66 / 19,77 / 19,94 |
| 75 Arbeiterinnen | 15 | 0,93 / 2,20 / 1,93 | 22,20 / 21,90 / 23,20 |
| 1.000 mm³ | 15 | 0,47 / 2,13 / 1,40 | 21,15 / 20,62 / 22,03 |
| 1.500 mm³ | 15 | 1,60 / 2,40 / 2,13 | 22,85 / 23,02 / 24,28 |
| 2.500 mm³ | 8 | 2,63 / 4,25 / 4,25 | 26,15 / 25,89 / 28,20 |
| 4.000 mm³ | 6 | 2,50 / 6,17 / 6,67 | 30,27 / 29,00 / 31,25 |

Bei 1.500 mm³ erreicht 464 in elf von 15 Paaren einen größeren Radius als 415. Der mittlere beladene Weg aller Tiere zusammen steigt von 25,02 auf 27,41 m. 464 braucht bis zur Schwelle im Mittel 45.111 statt 42.277 Schritte. Bei gleicher Menge entstehen also andere Strukturen mit längeren Transportwegen. Die mittlere Zahl radial erkannter Gabelungen ist bei 425 am höchsten (3,07 gegenüber 2,00 bei 464 und 1,40 bei 415).

### Zeitvergleich und Überlebensauswahl

![Entwicklung über die Zeit](nest-return/growth.png)

Der Radius ist die größte horizontale Entfernung ab Kammermitte. Die [Intervalle](nest-return/intervals.csv) enthalten Endstände für Radius, Oberfläche, Körpervolumen und Arbeiterinnen sowie Zuwächse je 30.000 Schritte für Arbeit und Versorgung. Nur sechs Saatwerte erreichen mit allen drei Regeln 150.000 Schritte. In dieser gemeinsamen Gruppe beendet 464 im letzten Zeitabschnitt 43,6 % der abgeschlossenen Ausflüge mit Ladung, 425 erreicht 34,7 %, 415 erreicht 32,7 %. Auch bei 464 sinkt der Anteil. Alle sechs Kolonien mit 464 haben weniger Leerfahrten als ihr Gegenstück mit 415. Der Befund gilt für diese Auswahl. Die mittlere Zahl der Brutfütterungen beträgt über den gesamten Lauf bei 464 etwa 612, bei 415 etwa 674, bei 425 etwa 768. Für eine Ursachenaussage fehlen Kontrollen zum tatsächlichen Brutbedarf.

| Regel | Überlebt | Erweiterter Fehler inkl. Ausfälle | Nur Überlebende | Alte Distanz der Überlebenden | Kammer / Gang in mm | Exponenten früh → spät |
|---|---:|---:|---:|---:|---|---|
| 415 | 10/15 | 0,3877 | 0,0816 | 0,2458 | 4,65 / 2,03 | 0,96 → 0,67 |
| 425 | 10/15 | 0,3892 | 0,0838 | 0,2674 | 4,44 / 2,19 | 0,99 → 0,58 |
| 464 | 10/15 | 0,3869 | 0,0803 | 0,2478 | 4,32 / 2,24 | 0,95 → 0,68 |

Diese Tabelle enthält pro Regel alle zehn Überlebenden, darunter verschiedene Saatwerte. Beim alten Abstand liegt 415 knapp vorn. Betrachtet man nur die sechs gemeinsamen Überlebenden, erreicht 464 die kleinste mittlere alte Distanz (0,2458 gegenüber 0,2521 bei 415), verliert aber den erweiterten Vergleich gegen 415 in vier der sechs direkten Paare. Die Rangfolge ist empfindlich gegenüber Gewichtung und Stichprobe.

### Wie empfindlich ist die Kammerzählung?

[75 Nachmessungen](nest-return/dense.csv) verwenden sechs statt drei Messpunkte je Millimeter und Achse auf denselben Hohlräumen. Bei 1.500 mm³ steigt die Zahl der erkannten Seitenkammern im Mittel von 1,60 auf 1,80 bei 415 und von 2,40 auf 2,67 bei 425. Bei 464 bleibt sie bei 2,13. Nach 150.000 Schritten zählen wir bei den zehn Überlebenden je Regel mit dem gröberen Messraster 3,1 / 7,5 / 8,0 und mit dem feineren 3,5 / 8,3 / 8,9 Kammern (415 / 425 / 464). Unter den sechs gemeinsam überlebenden Starts hat 464 beim feineren Raster fünfmal mehr und einmal gleich viele Kammern wie 415. Eine kleine Öffnung kann getrennte Kerne verbinden und so die Zahl verändern.

**Nächster Versuch** · Die Spätverluste vor einer weiteren Optimierung untersuchen. Für dieselben Starts die Energiebilanz der Königin, den Verlauf der Arbeiterinnenzahl sowie Nachfrage, Ankunft und Verteilung der Nahrung bis zum Ausfall protokollieren. Für die Nestform getrennt untersuchen, ob mehrere kleine Kammerkerne tatsächlich eigenständig genutzten Räumen entsprechen. Der vorliegende Vergleich liefert keine Begründung dafür, möglichst viele Kammern anzustreben.

## Messung vor der Änderung

Die [69 archivierten Versuche](nest-return/archive.csv) wurden aus den 3D-Hohlräumen der [vorigen Serie](NEST_FINE.md) neu vermessen. Die alte Distanz lässt sich auf 0,0001 reproduzieren. In der Vorauswahl mit drei Saatwerten hat 415 bei der neuen Wertung den geringsten mittleren Fehler (0,1131). Bei zehn anderen gemeinsamen Starts liegt 387 mit 0,2141 vor 415 mit 0,2679 und 410 mit 0,3025. Das spricht dafür, die Vorauswahl an weiteren unabhängigen Starts zu überprüfen.

Die bisherige Regel verbraucht für jeden bekannten Schritt Suchbudget. In langen, bereits erschlossenen Gängen bleibt wenig Zeit zum Erkunden. Nach einem erfolglosen seitlichen Versuch kehrt die Arbeiterin oft ganz zurück. Ein längerer Radius allein garantiert dabei keine ausgeprägten Kammern. Auch übereinander liegende Gänge erscheinen von oben als ein gemeinsamer Raum.

## Was wird verglichen?

- [Toffin et al. 2009, Tabelle 1](https://pmc.ncbi.nlm.nih.gov/articles/PMC2773997/) beschreiben das Verhältnis von Umfang zu Fläche im flachen Versuch. Bei 12 von 20 Versuchen mit 50 Tieren wechselte der Exponent im Mittel von 0,56 auf 1,55. Acht blieben annähernd rund. Wir testen gezielt die verzweigende Form. Die Population der Simulation wächst, das Versuchsnest hat beim Start bereits eine Kammer.
- [García Ibarra et al. 2024](https://doi.org/10.1111/1365-2656.14040) untersuchten *Lasius niger* dreidimensional, darunter Volumen, Oberfläche, Sphärizität, Tiefe und Vernetzung. Als Orientierung dienen die berichteten mittleren Dicken der Gänge (1,68–3,67 mm) und Kammern (4,41–7,61 mm). Die [Originaldaten](https://doi.org/10.23708/ZJTSDI) werden laut Publikation auf Anfrage bereitgestellt. Wir haben keine CT-Masken abgeglichen. Der obere Schacht wird bei unserer 3D-Auswertung bis 20 mm Tiefe ausgeblendet. Die simulierte Tiefe endet bei rund 53,3 mm und ist daher nur bedingt vergleichbar.
- [Khuong et al. 2016](https://pmc.ncbi.nlm.nih.gov/articles/PMC4747701/) untersuchten unter anderem Hügelbauten. Deren Abstände zwischen aufgebauten Strukturen sind kein Sollwert für den Aushub einer jungen Kolonie.

### Zwei Wertungen je Nest

Der [bisherige Abstand](NEST_MORPHOLOGY.md) bleibt als `distance` erhalten. Für 30.000 Schritte gehen weiterhin 0, 7.500, 15.000 und 30.000 ein, danach alle weiteren 15.000. Die Trennung bei 60 % der jeweiligen Endfläche verschiebt sich mit dem Beobachtungsende. Fehlt der erforderliche Flächenzuwachs, kennzeichnet `valid=0` die Ersatzwerte von null für beide Exponenten. Zusätzlich schätzen wir für mindestens fünf verschiedene Flächen zwei stetig verbundene Geraden im logarithmischen Diagramm. `pivot` ist der Flächenanteil mit kleinster Fehlerquadratsumme, `before` und `after` sind die Steigungen. `gain` misst die relative Fehlerreduktion gegenüber einer Geraden. Das ist explorativ und kein Nachweis eines Übergangs.

Die zusätzliche [Wertung](../unity/Tests/nest_form.py) heißt `loss`. Kleinere Werte sind besser. Die Gewichte und Akzeptanzbereiche sind gestalterische Hypothesen. Beide Wertungen teilen sich Messgrößen und sind keine unabhängigen biologischen Belege.

| Anteil | Fehlerterm |
|---|---|
| 15 % Gesamtform | Relative Abweichung der Kompaktheit vom breiten Bereich 0,25–0,65. Oberfläche geschätzt aus freien Grenzflächen in drei Achsen mal 2/3. Kompaktheit ist die Oberfläche der volumengleichen Kugel geteilt durch diese Schätzung. |
| 25 % Kammern | Je zur Hälfte Dickenfehler und Kombination aus Anzahl (gesättigt ab zwei Seitenkammern) und Kontrast von Kammer zu Gang (1,6–4). |
| 20 % Gänge | 65 % Dickenfehler und 35 % Betrag der mittleren vierfachen Winkelkomponente. Erfasst Vorzug für Hauptachsen oder Diagonalen. |
| 15 % Vernetzung | Je zur Hälfte fehlende Ausläufer bis drei und fehlende Gabelung. |
| 15 % Formwechsel | Mittel der zwei relativen Exponentenfehler aus der alten Wertung. |
| 10 % Zugänglichkeit | Anteil der Hohlraumpunkte mit mindestens 1 mm lokaler Weite, die bei gleicher Mindestweite über gemeinsame Zellflächen von der Gründungskammer getrennt sind. |

Die 3D-Messung verwendet drei Proben/mm, der Boden zwölf. Der Zugangstest ist eine Näherung für Passage, keine vollständige Laufprüfung. Kompaktheit und Zugang trennen in der archivierten Serie kaum. Die [bestehende Schalenanalyse](../unity/Tests/passage_study.py) liefert zusätzlich Schätzwerte für Weglänge, Krümmung, Winkel, Enden und Zusammenführungen. Schalen können quer verlaufende Wege verfehlen. Die Anzahl radialer Verzweigungen ist keine vollständige Graphrekonstruktion. Die Kammererkennung zählt abgetrennte Kerne ab 3 mm mit mindestens 3,8 mm maximaler Weite, ohne Gründungskammer. `side_core_mm3` bezeichnet nur das Kernvolumen. Der Median der Gangweiten berücksichtigt lokale Maxima unter 3 mm. Das schränkt die Vergleichbarkeit mit der CT-Methode ein.

`first_side` und `first_fork` geben die erste positive Stichprobe ab 7.500 Schritten an, null bedeutet bis zum Ende nicht nachgewiesen. `retention` erfasst weitere Arbeit im gleichen oder angrenzenden 2-mm-Bereich zwischen zwei Aufnahmen. Die Zeitabstände sind ungleich. Weder die Wiederkehr eines bestimmten Individuums noch die Identität einer Kammer lassen sich allein aus diesen Messwerten ableiten.

## Individuelles Verhalten

[ExcavationMemory](../unity/Assets/Simulation/Domain/Excavation/ExcavationMemory.cs) hält pro Arbeiterin genau einen tatsächlich begangenen Weg mit bis zu 256 Punkten und das Ziel des letzten produktiven Griffs. Der bis dahin erreichte Füllgrad beeinflusst das Vertrauen. Die Erinnerung verblasst linear. Nach einer erfolglosen Wiederkehr halbiert sich die Verlässlichkeit, nach einer zweiten geht der Weg verloren. Die gespeicherten Punkte bleiben nach dem Lernen unverändert, auch bei einer Verzweigung des Experiments.

Die Wahl einer Grabaufgabe hängt weiter von Kontakten, Energie, Versorgung und Ruhe ab. Erst dann entscheidet die Arbeiterin, ob sie den bekannten Weg versuchen will. Jeder Schritt erfordert Bewegung und eine erneute Freiraumprüfung. Eine versperrte Anreise endet in lokaler Suche. Am Ziel gelten die üblichen Reservierungen, Wurzel- und Brutprüfungen. Wurde die Stelle schon geöffnet, geht die Arbeiterin hinein und sucht von dort weiter. Nach einem gescheiterten Seitenversuch kann sie ohne Ladung höchstens einmal bis zur Abzweigung zurücklaufen, sofern die verbleibende Reichweite genügt.

Diese Regeln sind Hypothesen über individuelles Lernen. Es gibt keinen artspezifischen Nachweis der genauen Gedächtnisdauer oder Abläufe. Die Ameisen lesen keine globalen Messwerte. Die 3D-Messung, das Sortieren der Varianten und die Versuchswiederholungen finden ausschließlich im Testwerkzeug statt.

### Parameter

Die [Application-Konfiguration](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs) interpretiert die Bits von Regelnummer minus 419 für die Alternativen 420–674. 415 bleibt unverändert. Die acht Schalter ergeben 255 Kombinationen mit mindestens einem gesetzten Bit. Das ist kein vollständiger faktorieller Versuchsplan mit einer einzigen isolierten Gedächtnisänderung.

| Bit | Mechanismus | 0 | 1 |
|---|---|---:|---:|
| 0 | Einmaliger Rückweg nach gescheitertem Seitenversuch | aus | an |
| 1 | Schräger Versuch am ersten niedrigen Rand | 75 % | 25 % |
| 2 | Nach Enge zusätzlich auf seitliche Öffnung reagieren | aus | an |
| 3 | Zusatzkosten weiter Räume vor Entlastung durch Kontakte | 3 | 1 |
| 4 | Verzweigungschance pro ursprünglichem Schritt | 0,018 | 0,006 |
| 5 | Bekannte Teilwege pro verbrauchtem Suchschritt | 2 | 6 |
| 6 | Maximale Wahrscheinlichkeit der Wegerinnerung | 40 % | 88 % |
| 7 | Verblassen nach Schritten der individuellen Lebenszeit | 2.400 | 9.600 |

### Versuch und Dateien

Die vier Stufen vergleichen 256 × 3 × 30.000, 32 × 5 × 60.000, 8 × 10 × 90.000 und 3 × 15 × 150.000 Schritte ab Nestbau. 415 ist in jeder Stufe enthalten. Alle übrigen Plätze erhalten die Regeln mit den meisten lebensfähigen Läufen, bei Gleichstand entscheidet der mittlere Fehler, danach die Regelnummer. Ende durch Königinnenverlust oder fehlende Arbeiterinnen zählt mit Fehler 1. Detailmittel beziehen sich nur auf Überlebende. Ein Bilanzfehler bricht das Programm ab. Bei vorzeitigem Ende bleiben spätere Schwellen unerreicht.

Pro Stufe enthält `plan.txt` Saatwerte, Regeln und Horizont. Eine neue Versuchsreihe braucht ein eigenes Verzeichnis. Gleiches Programm und gleichen Plan im selben Verzeichnis erneut starten, um nach Abbruch an der letzten fertigen Kombination fortzufahren. Ein vollständiges CSV je Lauf wird nach Abschluss umbenannt. Die Datei `Saat_Regel_Marke.gz` enthält das tatsächliche Luftvolumen in zusammenhängenden Intervallen. Positive Marken sind Schritte. Negative Marken stehen für das erstmalige Erreichen von 10/25/50/75/100 Arbeiterinnen oder 250/500/1.000/1.500/2.500/4.000 mm³ Aushub. Es gibt keine Interpolation und keine erfundenen Messungen nach dem Ende. Die Dateien dienen zur Nachmessung und enthalten keinen vollständigen Spielstand.

`trips` zählt Aufbrüche, `empty` beendete leere Rückwege, `loads` Ablagen. Bei Messende können noch Tiere unterwegs sein. `recalls` zählt gewählte Anreisen, `arrivals` die erreichte Arbeitsposition. `recall_loads` zählt abgeschlossene Ablagen nach einer Ankunft, auch wenn erst eine benachbarte Stelle Material lieferte. `retries` und `retry_loads` zählen Wiederaufnahmen und daraus hervorgegangene Ablagen. Die beiden Gruppen können sich überschneiden. `energy` enthält die Grabkosten, `haul_mm` die beladene Wegstrecke. Gleicher Aushub bedeutet nicht gleichen Energieverbrauch.

Mit .NET 10, Python, NumPy und SciPy im Projektverzeichnis ausführen. Für Bilder wird Matplotlib benötigt.

```sh
dotnet build unity/Tests -c Release -o build/return/study
dotnet build/return/study/Section.dll excavation-trials
python3 -m unittest discover -s unity/Tests -p 'test_*.py'
python3 unity/Tests/return_study.py build/return build/return/study/Section.dll --legacy-design
python3 unity/Tests/return_study.py build/return build/return/study/Section.dll --crossings
python3 unity/Tests/nest_report.py build/return build/return/report --dense
```
