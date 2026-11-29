# Biologiemodell

Die Simulation führt den Zustand und die Entwicklung jedes Individuums.
Individuelle Wahrnehmung, Gedächtnis und physiologischer Zustand begrenzen
seine Entscheidungen. Die Kolonie entwickelt sich aus den Handlungen ihrer
Individuen und deren Wechselwirkungen mit der Umgebung.

## Claustrale Gründung

Die Königin gräbt die Kammer aus, verschließt den Eingang und versorgt
einzelne Eier, Larven und Puppen ohne Nahrungssuche an der Oberfläche.
Eiablage und Fütterung verbrauchen Reserven. Der Abbau der Flugmuskulatur
liefert im Modell Baustoffe. Begrenzte Rationen und unterschiedliche
Entwicklungsbedingungen führen zu unterschiedlich großen Arbeiterinnen.
Ernährte Larven verpuppen sich, und frisch geschlüpfte Arbeiterinnen
härten vor ihrer ersten Aufgabe aus.

Arbeiterinnen übernehmen Pflege und übergeben Nahrung lokal an die
Königin. Kontakt und beobachtete Pflege erhöhen die wahrgenommene
Unterstützung. Sie nimmt ohne Kontakt ab. Hoher Pflegebedarf kann die
Königin weiterhin zur Pflege veranlassen. Standortreize, Nährstoffmengen,
Entwicklungsdauer und soziale Gewichte sind Spielapproximationen.
[Wissenschaftliche Grundlagen](COLONY_FOUNDING.md#wissenschaftliche-grundlage-und-grenzen-des-modells)

## Vereinfachungen im räumlichen Testbau

Arbeiterinnen nutzen kontinuierliche Positionen und lokal begehbare Strecken
mit Halt am Boden oder an einer Wand. Das Aufsteigen im Versuchsschacht ist
eine Spielapproximation. Freie Richtungswahl wie in der weiterentwickelten
2D-Bewegung, detaillierte Klettermechanik und beidseitiges Abtasten mit den
Fühlern sind separate Erweiterungen der 3D-Lokomotion.

Die vorhandenen Nahrungsarten, der individuelle Energieverbrauch, die
Futterweitergabe und individuelle Brutentwicklung sind im Testbau vereinfacht
abgebildet. Die Brutkammer nutzt lokale Vorräte für die Königin und die Larven.
Das ergänzt den Sozialmagen und direkte Futterkontakte der Arbeiterinnen.
Grabungsmarkierungen sind ein Spielerreiz. Jede Arbeiterin nimmt ihn aus
ihrer Nähe wahr und löst selbst eine Einheit Erde. Die Markierung ist eine
Spielabstraktion, ebenso die fest angelegten Futterstellen im unterirdischen
Versuchsbau. Pheromonwerte diffundieren ausschließlich zwischen benachbarten
Luftzellen.


## Biologische Referenz

*Lasius niger* dient als Referenz für die weitere Ausgestaltung. Nektar
und Honigtau liefern Zucker. Insekten liefern Eiweiß für das Wachstum der
Brut. Die beiden Nährstoffgruppen und die Entwicklungszeiten sind
Spielabstraktionen.
[Honigtau und Nektar bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC3440389/#s2) ·
[Insekten als Nahrung bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC2773997/#s3) ·
[Nahrungstyp und Brutbedarf bei L. niger](https://academic.oup.com/beheco/article-abstract/13/6/776/196385)

## Reproduzierbare Experimente

`colony_founding_test.gd` prüft an drei Seeds die Abfolge von Einzelgründung,
Schlupf, Nestöffnung und erster Futterübergabe. Kontrollierte Versuche prüfen
Ernährung, Temperatur und die Rückkehr der Königin zur Pflege nach Verlust
der lokalen Unterstützung. [Abnahme](COLONY_FOUNDING.md#inkremente-und-abnahme)

Der 3D-Domänentest prüft unter anderem, wann Arbeiterinnen mit den Seeds
17, 42 und 73 die Oberfläche erreichen und Honigtau in den Startgang
zurückbringen. Weitere Prüfungen betreffen Duftfelder, Körperfreiheit
und Aushub. [Testaufrufe](TECHNOLOGY.md#prototyp-starten-und-prüfen)

Die kontrollierten Versuche der früheren 2D-Fassung liegen unter dem
Git-Tag `last-2d` in `tests/biological_experiments.gd`. Sie bleiben eine
Referenz für künftige räumliche Experimente zu Entdeckung, Versiegen
einer Quelle, Spurauf- und -abbau, Futterübergabe, Sättigung, Wechsel
zwischen Tätigkeiten, Weglernen und Überfüllung.
[Weglernen bei L. niger](https://journals.plos.org/plosone/article?id=10.1371/journal.pone.0149720) ·
[Negative Rückkopplung bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC3627113/) ·
[Futterkontakte bei L. niger](https://www.nature.com/articles/s41598-019-52019-6) ·
[Graben bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC4747701/)

## Unverbindliche Perspektiven

Später können sich Genotyp, Entwicklungsprogramm, Phänotyp und physiologischer
Zustand als getrennte Fachkonzepte lohnen. Sie könnten Vererbung,
ernährungsabhängige Entwicklung und Kastenbildung abbilden. Artgenaue
Entwicklungszeiten, Mutation, Rekombination und Haplodiploidie werden bei
konkretem Spielbedarf betrachtet.

Neben Pheromonen kommen beispielsweise Temperatur, Feuchtigkeit, Gase und
Licht als Umweltfelder infrage. Bodenmaterial kann den vorhandenen lokalen Nestbau vertiefen. Bezug zu Spielentscheidungen
und gemessener Aufwand bestimmen die Auswahl.
