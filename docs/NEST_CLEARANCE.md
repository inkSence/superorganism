# Wie viel Freiraum bremst den Nestbau?

> Forschungsarchiv · Nummern und Bedienhinweise gelten für den damaligen Stand. Letzter gemeinsamer Code mit Nummernauswahl in Git unter `0f6c298`. [Aktuelles Modell](EXCAVATION_RESTART.md)

**Zum Ausprobieren** · Im Unity-Player **Experiment → Nestbau → Vorbereiten** wählen. Bei +0 Schritten **372** eingeben, **Setzen** und **Start** drücken. **M** öffnet die Draufsicht. **Zum Ausgangszustand** setzt die Regel wieder auf **415**.

**Ergebnis** · 372 bildet das Abklingen der Grabaktivität bei konstantem Reiz verlässlicher ab. Für die Nestform bleibt 79 über alle gemeinsamen Starts die bessere Wahl. Beide lassen frühe Ausläufer entstehen und beide erzeugen zu selten das spät beschleunigte Wachstum des Umfangs aus den flachen Versuchen.

![Regel 79 und 372 im Nestbau mit Saatwert 42, im gleichen Maßstab](nest-clearance/comparison.png)

Die Grafik zeigt vier Projektionen des tatsächlich ausgegrabenen Hohlraums im .NET-Versuch. Bei 42 stimmen die Formen anfangs überein. Nach 30.000 Schritten erkennt die Volumenanalyse bei 79 eine und bei 372 zwei Seitenkammern. Überlagerungen können diese in der Draufsicht verdecken.

## Biologische Hypothese und Versuch

[Rasse und Deneubourg (2001)](https://doi.org/10.1023/A:1011163804217) beobachteten bei *Lasius niger* eine Abnahme der Grabaktivität bei konstanter Gruppengröße. Wir prüfen, ob eine Arbeiterin mit einer einfachen lokalen Erinnerung zu diesem Verlauf beitragen kann. Die individuelle Regel und alle Schwellen sind Modellannahmen.

Die Arbeiterin merkt sich pro Ausflug, ob sie eine niedrige Passage durchquert hat. Die bisherige Grenze liegt bei 19 Rasterpunkten Höhe. Trifft sie danach auf mehr Höhe und zugleich genügend Breite quer zur Laufrichtung, verkürzt sie ihre verbleibende Suche. Jede weitere geräumige Stelle verstärkt diesen Effekt. Der Rückweg samt bereits aufgenommener Erde bleibt erhalten. Der Start in der offenen Brutkammer reicht für sich allein nicht aus. Die Schätzung der Breite aus zwei kurzen seitlichen Abfragen ist eine geometrische Näherung. Die Ameise kennt weder die Nestgröße noch die Zielgestalt.

| Zusätzliche verbrauchte Suchschritte pro geräumiger Stelle | ab 22 Punkten | ab 25 Punkten | ab 28 Punkten | ab 31 Punkten |
|---|---:|---:|---:|---:|
| 1 | 364 | 365 | 366 | 367 |
| 2 | 368 | 369 | 370 | 371 |
| 3 | 372 | 373 | 374 | 375 |

Sechs Rasterpunkte entsprechen etwa einem Millimeter. Die Breiten sind lokale Reizschwellen. Die später gemessenen Kammerdurchmesser stammen aus dem dreidimensionalen Hohlraum. Die übrigen Parameter entsprechen Regel 79.

In den Varianten **376–378** wird die Hemmung von 372 pro zusätzlicher Nachbarin über vier beim Aufbruch um einen, zwei oder drei Schritte vermindert, höchstens bis null. **379–381** prüfen zusätzlich bei der Nachbarzählung, ob die direkte Verbindung durch offenes Gelände führt. Bei 79 und 364–378 zählt wie bisher die räumliche Nähe, was auch Tiere hinter einer dünnen Wand erfassen kann.

## Drei getrennte Prüfungen

1. **Rückkopplung** · An einem geöffneten Nest erfolgen 180 aufeinanderfolgende Besuche mit jeweils einer frischen Arbeiterin und vier vorgegebenen Nachbarinnen als Reiz. Wir vergleichen die abgeladenen Portionen der ersten und letzten 60 Besuche. Im Gegenversuch ohne Nachbarinnen zählen alle 180. Energie, freie Mandibeln und Ruhezeit sind beim Start vergleichbar. Dieser Test isoliert die Auswirkung des veränderten Nests. Er simuliert keine dauerhaft gleich große Kolonie.
2. **Form nach gleicher Zeit** · Pro Saatwert starten alle Varianten aus derselben Kopie einer lebenden Kolonie im Einstieg Nestbau. Über 30.000 weitere Schritte prüfen wir in jedem Schritt die Erdbilanz, das Überleben der Königin und das Vorhandensein von Arbeiterinnen. Nahrung, Brut und Population entwickeln sich frei. Wir verwenden den [unveränderten Formabstand](NEST_MORPHOLOGY.md). Kleinere Werte stehen für größere Ähnlichkeit im Rahmen dieses Maßes.
3. **Form bei gleichem Aushub** · Der erste Schritt mit mindestens 500 mm³ zusätzlichem Hohlraum dient als Vergleichspunkt. So lässt sich erkennen, ob eine Regel nach gleicher Zeit einfach weniger Material abgetragen hat. Die Zahl der Arbeiterinnen und der Zeitpunkt dürfen sich dabei unterscheiden.

[Toffin et al. (2009), Tabelle 1](https://pmc.ncbi.nlm.nih.gov/articles/PMC2773997/) liefern die Vergleichswerte für den Übergang von kompaktem zu verzweigtem Wachstum. Bei 50 Tieren zeigten zwölf von zwanzig Versuchsnestern diesen Wechsel. Nur für diese Gruppe vergleichen wir die frühen und späten Exponenten mit 0,56 und 1,55. Eine Projektion eines 3D-Nests mit vorhandener Gründungskammer ist nur bedingt mit dem flachen Laboraufbau vergleichbar.

[García Ibarra et al. (2024), Abschnitt 2.4](https://doi.org/10.1111/1365-2656.14040) berichten mittlere Dicken von 1,68–3,67 mm für Gänge und 4,41–7,61 mm für Kammern. Unsere Messung nutzt lokale Gangweiten und die weitesten Stellen separater Kammerkerne. Die Gründungskammer bleibt außen vor. Die Spannen sind Vergleichswerte, keine individuellen Grenzwerte.

## Was die Messungen zeigen

**Bei festem Reiz** · In der [ersten Serie](nest-clearance/fronts.csv) sank die Zahl der abgelegten Portionen für 79 in acht von zwölf Versuchen, zusammen von 563 auf 508. Für 372 waren es elf von zwölf, von 559 auf 315. Bei Saatwert 41 blieb die Zahl gleich. Alle sechs Varianten 376–381 ergeben bei genau vier Nachbarinnen erwartungsgemäß die Werte von 372. In der [unabhängigen Gegenprobe](nest-clearance/holdout-fronts.csv) sank die Zahl bei 79 in sieben von zehn Fällen von insgesamt 436 auf 375, bei 372 in allen zehn von 436 auf 189. Ohne den Reiz wurde in keinem Lauf Erde abgelegt. Die Richtung der Änderung lässt sich mit Rasse und Deneubourg vergleichen. Die Stärke des Rückgangs ist hier keine biologisch kalibrierte Größe.

**Bei wachsender Kolonie** · Die [ersten drei Starts](nest-clearance/three.csv) legten Vorteile für 365, 366, 373 und 374 nahe. Für die [nächsten zehn Starts](nest-clearance/ten.csv) verglichen wir 365, 373 und 374 sowie die besonders deutlich regulierende 372 mit 79. Zusätzlich erprobten wir dort die sechs Dichtevarianten. Keine übertraf 79 nach Formabstand. Bei [500 mm³ Aushub](nest-clearance/volume-500.csv) erkannten wir für 79 in fünf, für 372 in vier und für 373 in zwei dieser zehn Nester separate Seitenkammern. Die mittlere Zeit bis dahin betrug rund 20.024, 20.254 und 20.071 Schritte.

Für die [zehn neuen Starts](nest-clearance/holdout.csv) wählten wir 79, 372 und die im vorigen Vergleich beste Dichtevariante 376. Kammerweiten sind Mittel nur über Nester mit messbarer Seitenkammer.

| Regel | Nester mit Seitenkammer | Kammer in mm | Gang in mm | Früher → später Exponent | Formabstand ↓ |
|---|---:|---:|---:|---:|---:|
| 79 | 7/10 | 4,01 | 2,34 | 1,13 → 0,96 | 0,3118 |
| 372 | 8/10 | 3,98 | 2,37 | 1,15 → 0,98 | 0,2881 |
| 376 | 6/10 | 4,03 | 2,36 | 1,14 → 0,92 | 0,3401 |

372 lag in sechs der zehn neuen Paare näher an den Vergleichswerten. Über **alle 23 gemeinsamen Starts** entstanden bei 79 in 20 Fällen Seitenkammern, bei 372 in 17 und bei 376 in 16. Die mittleren Abstände betrugen 0,2718, 0,3057 und 0,3175. Die geringere Häufigkeit von Seitenkammern wiegt in diesem Maß schwer. Die Gangweiten liegen im Bereich von García Ibarra, die Kammerweiten häufig darunter. Bei jedem der drei Regelsätze stieg der Exponent nur in einem der zehn neuen Läufe. Der typische Formwechsel der ausgewählten Toffin-Gruppe bleibt damit eine offene Aufgabe.

**Nächster Versuch** · Nach dem Erreichen einer Vertiefung die Arbeit am Rand und den weiteren Vortrieb getrennt erfassen. Kürzere Suchen können auch den Zugang zu den Grabstellen unterbrechen, die eine Kammer verbreitern würden. Frühere explorative Varianten mit bevorzugter Wahl der näheren Flanke oder Hemmung allein durch Deckenhöhe überzeugten im Formvergleich nicht. Die archivierten Daten umfassen die dauerhaft auswählbaren Regeln dieser Reihe.

## Wiederholen

[182 unterschiedliche Läufe](nest-clearance/runs.csv) und [Formprofile](nest-clearance/profiles.csv) wurden mit dem .NET-Kern erzeugt. Die älteren Hilfswerte am Ende von runs.csv gehen nicht in den Formabstand ein. Einzelfälle im Unity-Player können abweichen. Zum Nachrechnen der Formtabellen genügen die Profile und die [Python-Umgebung](NEST_MORPHOLOGY.md).

```sh
python3 unity/Tests/nest_morphology.py build/check-clearance --profiles docs/nest-clearance/profiles.csv
dotnet run -c Release --project unity/Tests -- experiment
```

Frische Volumina und die Kontrollversuche lassen sich aus dem Projektverzeichnis mit Bash erzeugen. Pro Reihe ein leeres Verzeichnis verwenden.

```bash
known=101,211,307,419,523,631,743,857,967,1061
fresh=1201,1301,1409,1511,1601,1709,1801,1901,2003,2111
root=build/clearance-study
mkdir -p "$root"
study() { dotnet run -c Release --project unity/Tests -- "$@"; }
study front-study 17,42,73,43,49,40,41,44,45,46,47,48 79,$(seq -s, 364 381) > "$root/fronts.csv"
study front-study "$fresh" 79,372,376 > "$root/holdout-fronts.csv"
study nest-study "$root/first" 17,42,73 79,$(seq -s, 364 375)
study nest-study "$root/next" "$known" 79,365,372,373,374,376,377,378,379,380,381
study nest-study "$root/new" 17,42,73,"$fresh" 79,372,376
study nest-study "$root/equal" "$known" 79,372,373 500
python3 unity/Tests/nest_study.py "$root/equal" --volume 500
for subset in first next new; do
    python3 unity/Tests/nest_study.py "$root/$subset"
done
python3 unity/Tests/nest_study.py "$root/first" --compare 372 42 --baseline 79
python3 unity/Tests/nest_morphology.py "$root" "$root"/{first,next,new} --tables "$root"/{first,next,new}/runs.csv
```
