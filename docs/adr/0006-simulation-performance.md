# ADR 0006 – Fachliche Kapselung bei datenorientierter Simulation

**Status** · Akzeptiert

## Kontext

Die Simulation braucht individuelle Zustände und Entwicklung. Auf dem iPhone
konkurrieren Simulations- und Darstellungsaufwand um ein begrenztes Zeitbudget.

## Entscheidung

Das Rich Domain Model hat zunächst Vorrang gegenüber einem generischen ECS.
Datenorientierte Repräsentationen sind erwünscht, wo sie fachlich passen oder
ein reproduzierbarer Benchmark einen Vorteil belegt. Fachliche Invarianten und
die Zuständigkeit für Änderungen bleiben auch bei effizienter Speicherung erhalten.

## Folgen

Ein räumliches Feld kann bereits als kompakter Puffer modelliert werden, weil
das zur fachlichen Rasterrepräsentation passt. Optimierungen wie spaltenweise
Speicherung von Individualdaten oder Stapelverarbeitung werden gegen die
Ausgangsversion gemessen. Derselbe Vergleich prüft fachliche Referenzwerte und
reproduzierbare Abläufe. Interne Speicherindizes und veränderbare Puffer bleiben
beim zuständigen Modell. Die Wahl des konkreten Datenlayouts bleibt von den
ersten Anwendungsfällen und Messergebnissen abhängig.
