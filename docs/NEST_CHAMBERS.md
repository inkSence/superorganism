# Wie entstehen getrennte Seitenkammern?

> Forschungsarchiv · Nummern und Bedienhinweise gelten für den damaligen Stand. Letzter gemeinsamer Code mit Nummernauswahl in Git unter `0f6c298`. [Aktuelles Modell](EXCAVATION_RESTART.md)

**Zum Ausprobieren** im Linux-Player unter **Experiment → Nestbau → Vorbereiten** bei +0 Ticks die Regelnummer eingeben, **Setzen → Start** und mit **M** die Draufsicht öffnen. **415** ist voreingestellt. **Zum Ausgangszustand** stellt den gleichen Start mit Regel **415** wieder her.

**Stand der Messreihe** · Die folgenden Bilder und Ranglisten stammen vom früheren Bodenmodell mit sechs Proben pro Millimeter. Das [neue Bodenfeld](BIOLOGY.md#erdportionen-und-gangprofil-in-unity) und die kürzeren Schritte verändern auch bei gleichem Saatwert den Verlauf. Die [Wiederholung mit zwölf Proben je Millimeter](NEST_FINE.md) umfasst die fünf Vergleichsregeln und acht neue Varianten.

![Draufsicht desselben Anfangsnests, oben Regel 79 und unten 387, jeweils bis 30.000 Schritte](nest-chambers/comparison.png)

Bei Saatwert 42 erkennt die 3D-Auswertung im oberen Lauf eine Seitenkammer und im unteren drei. Die dunklen Flächen zeigen größere Tiefe. Die Projektion kann übereinanderliegende Hohlräume verdecken. In diesem Beispiel ist die einzelne obere Kammer etwas weiter als der Durchschnitt der drei unteren. Die Breitenwirkung ergibt sich erst aus der Serie.

## Welches Verhalten wurde verändert?

Bei Regel 79 kann die Arbeiterin nach mehreren niedrigen Wegabschnitten beim Eintritt in eine höhere Öffnung seitlich abbiegen. Auch anhaltende Enge kann eine Wendung auslösen. Eine frühe Wendung trägt leicht den schmalen Übergang ab. Ein Versuch mit häufigeren Wendungen direkt am Rand ließ teilweise die Trennung von Gang und Kammer verschwinden.

Die neuen [Einstellungen](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs) bauen auf 79 auf. Die [Arbeiterin](../unity/Assets/Simulation/Domain/Excavation/NestExpansion.cs) entscheidet während ihres eigenen Weges.

- **382–393** verlängern die Wartezeit bis zur Wendung um ein bis vier Wegschritte. An hohen Öffnungen streut die Richtung der seitlichen Bewegung um höchstens 0, 0,45 oder 0,90 Radiant. So können benachbarte Griffe eine Tasche verbreitern. **387** kombiniert zwei zusätzliche Schritte mit 0,45 Radiant.
- **394–402** ergänzen 387 um einen kurzen schrägen Versuch an der ersten niedrigen Stelle. Nur bei höchstens drei, vier oder fünf Nachbarinnen beim Aufbruch besteht diese Chance. Sie beträgt 45, 67 oder 89 %. **394** verwendet drei und 45 %.
- **403–411** koppeln den Versuch an ein nahes Hindernis in Bewegungsrichtung. Die Arbeiterin prüft eine Strecke von zwei bis vier lokalen Schritten. Die Chance beträgt 55, 75 oder 95 %. **410** verwendet vier Schritte und 75 %.

Pro Ausflug gibt es höchstens einen solchen Versuch am ersten Engpass mit bis zu zwei schrägen Schritten. Alle Varianten nutzen die bestehenden Prüfungen auf erreichbare Erde, Wurzeln, freie Arbeitsposition und verbleibende Tragfähigkeit. Nur wirklicher Abtrag verändert den Bau. Weder Formmessungen noch die gewünschte Kammerweite gehen in den Entscheid ein. Winkel, Schritte und Wahrscheinlichkeiten sind Modellannahmen.

## Vergleich mit den biologischen Vorbildern

[García Ibarra et al. (2024), Abschnitt 2.4](https://horizon.documentation.ird.fr/exl-doc/pleins_textes/2024-02/010088927.pdf) berichten aus CT-Daten mittlere Dicken von 4,41–7,61 mm für Kammern und 1,68–3,67 mm für Gänge. Wir schätzen je Lauf die Kammerweite aus den größten Innenkugeln räumlich getrennter Kammerkerne ohne Gründungskammer. Die Gangweite ist ein Median lokaler Weiten. Die Methoden unterscheiden sich. Die Spannen sind Vergleichswerte, keine biologischen Grenzwerte.

[Toffin et al. (2009), Abb. 2 und Tabelle 1](https://pmc.ncbi.nlm.nih.gov/articles/PMC2773997/) beobachteten in zwölf von zwanzig Versuchen mit 50 Tieren einen Wechsel vom kompakten Graben zur Verzweigung. Der Umfang-Fläche-Exponent stieg im Mittel von 0,56 auf 1,55. Acht Nester blieben annähernd rund. Unser [Formabstand](NEST_MORPHOLOGY.md) verwendet die erste Gruppe und die beiden CT-Spannen. Er gewichtet die vier Abweichungen gleich. Fehlende Kammern zählen beim Breitenfehler voll, im Breitenmittel werden sie ausgelassen. Kleinere Abstände sind günstiger. Hier wachsen die Kolonien in drei Dimensionen ab einer bestehenden Gründungskammer. Der Übergang bei 60 % der Endfläche ist eine feste Auswertungshilfe.

### 23 identische Ausgangszustände je Regel nach 30.000 Schritten

| Regel | Mit Seitenkammer | Im Kammerbereich | Kammer mm | Gang mm | Exponent früh → spät | Formabstand |
|---|---:|---:|---:|---:|---:|---:|
| 79 | 20 | 1 | 4,09 | 2,35 | 1,13 → 0,94 | 0,2718 |
| 372 | 17 | 1 | 4,09 | 2,35 | 1,15 → 0,93 | 0,3057 |
| 387 | 21 | 11 | 4,43 | 2,35 | 1,14 → 0,81 | 0,2742 |
| 394 | 22 | 6 | 4,29 | 2,37 | 1,10 → 0,81 | 0,2646 |
| 410 | 21 | 6 | 4,29 | 2,37 | 1,11 → 0,87 | 0,2648 |

**387** trennt die Breiten am besten. Der mittlere Abtrag steigt gegenüber 79 nur von 1.139 auf 1.164 mm³. **394** erzielt den kleinsten mittleren Abstand, schneidet aber nur bei 9 von 23 paarweisen Vergleichen besser als 79 ab. **410** gewinnt 10 von 23. Schon zwischen den beiden Zehnergruppen wechselt die Rangfolge. Ein verlässlicher Gesamtsieger steht aus. Damals wurde 387 wegen der deutlicheren Kammerbildung als Standard gewählt. 79 bleibt die Vergleichsregel.

**Zeitlicher Verlauf.** Nach 7.500 Schritten beträgt der Umfang relativ zum flächengleichen Kreis bei 79 im Mittel 1,497, bei 394 dagegen 1,426 und bei 410 nur 1,362. Die Anteile des bis dahin an Wänden gelösten Materials betragen im Laufmittel 10,2 %, 18,9 % und 35,9 %. Die Zählung umfasst auch Boden, Decke und Umwege um Wurzeln. Sie zeigt die Arbeitsrichtung, keine sichere Zuordnung zu Kammern. Der frühe Umriss wird kompakter, aber der spätere Exponent bleibt bei allen fünf Varianten im Mittel unter dem frühen. Das Wachstum der Ausläufer weicht weiterhin von der verzweigenden Gruppe bei Toffin ab.

**Gleicher Aushub.** Beim erstmaligen Erreichen von 700 mm³ in der zweiten Zehnergruppe haben mit 79 fünf Kolonien eine Seitenkammer, mit 387 drei, mit 394 vier und mit 410 drei. Die mittleren Weiten dieser Teilgruppen betragen 4,06 / 4,13 / 4,42 / 4,10 mm. Aus dem Endzustand lässt sich keine frühere Kammerbildung ableiten.

**Raumregulation.** [Rasse und Deneubourg (2001)](https://doi.org/10.1023/A:1011163804217) beschreiben bei fester Population nachlassenden Aushub. Bei vier vorgegebenen Nachbarinnen sinkt die Zahl abgeladener Portionen von den ersten zu den letzten 60 Besuchen mit 79 in 8 von 12 Läufen, mit 372 in 11, mit 387 und 394 jeweils in 10 und mit 410 in 9. Ohne Kontakte gibt es bei keiner Regel Ablagen. Der bestehende strengere Test für die Standardregel bleibt offen.

## Daten und Wiederholung

216 Kombinationen aus Regel und Saatwert, jeweils mit sieben [Messungen der Grabarbeit](nest-chambers/history.csv). An jedem Messpunkt wird die Summe aus Wandabtrag und übrigem Aushub gegen die Zunahme des freien Volumens geprüft. Für die Vergleichbarkeit verwendet der Formabstand weiterhin nur den Start sowie 7.500, 15.000 und 30.000 Schritte.

- [Drei Startwerte für alle 30 neuen Regeln und zwei Referenzen](nest-chambers/three.csv), [zehn weitere Starts](nest-chambers/ten.csv) und [zweite Zehnergruppe](nest-chambers/holdout.csv). Die Auswahl erfolgte schrittweise, die Reihen sind explorativ.
- [Gemeinsame 23 Starts](nest-chambers/all.csv), [Einzelmessungen](nest-chambers/runs.csv), [Formprofile](nest-chambers/profiles.csv), [40 Volumenvergleiche](nest-chambers/volume-700.csv) und [60 Kontaktversuche](nest-chambers/fronts.csv). Die alten Punktwerte in runs.csv gehen nicht in den Formabstand ein.

Mit .NET 10, NumPy und SciPy lässt sich der Kernversuch in einem neuen Verzeichnis wiederholen. Matplotlib wird für die Abbildung benötigt. Unity Mono kann trotz gleichem Startwert von .NET abweichen.

```sh
dotnet build unity/Tests -c Release -o build/chamber-exe
dotnet build/chamber-exe/Section.dll chamber-study build/chamber-example 17,42,73 79,372,387,394,410
python3 unity/Tests/nest_study.py build/chamber-example
python3 unity/Tests/nest_study.py build/chamber-example --compare 387 42 --baseline 79
python3 unity/Tests/nest_morphology.py build/chamber-example build/chamber-example --tables build/chamber-example/runs.csv
python3 unity/Tests/nest_morphology.py build/chamber-ranking --profiles docs/nest-chambers/profiles.csv
```
