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

## Dezentraler Nestbau nach der Nestöffnung

**Empirische Grundlage bei *Lasius niger*.** Versuche verbinden die
Grabdynamik mit der Gruppengröße und zeigen Übergänge von kompakten
Ausgrabungen zu Ausläufern. Unterschiedliche Substrate verändern die
Häufigkeit solcher Übergänge. In Bauversuchen von Khuong et al. förderten
bereits abgelagerte Portionen weitere Ablagen. Die Messreihe von García
Ibarra et al. beschreibt räumliche Gänge und Kammern mittels CT sowie
einen unter Versuchsbedingungen nichtlinearen Temperatureffekt.
[Rasse und Deneubourg (2001)](https://difusion.ulb.ac.be/vufind/Record/ULB-DIPOT%3Aoai%3Adipot.ulb.ac.be%3A2013/96643/Details) ·
[Toffin et al. (2009)](https://pmc.ncbi.nlm.nih.gov/articles/PMC2773997/) ·
[Toffin et al. (2010)](https://doi.org/10.1098/rspb.2010.0176) ·
[Khuong et al. (2016), Abbildungen und Zusatzmaterial](https://pmc.ncbi.nlm.nih.gov/articles/PMC4747701/#app01) ·
[García Ibarra et al. (2024), CT-Querschnitte](https://besjournals.onlinelibrary.wiley.com/doi/full/10.1111/1365-2656.14040)

**Vergleich mit anderen Arten.** Beobachtungen an Feuerameisen informieren
die Darstellung von Mandibeln, Stützbeinen und Erdportionen. Deren
Größenverhältnisse und Grabzeiten sind keine Messwerte für *Lasius niger*.
Transport in Etappen wurde bei Blattschneider- und Ernteameisen
beobachtet und bleibt eine mögliche spätere Erweiterung.
[Gravish et al. (2012)](https://pmc.ncbi.nlm.nih.gov/articles/PMC3481571/) ·
[Monaenkova et al. (2015)](https://doi.org/10.1242/jeb.113795) ·
[Pielström und Roces (2013)](https://journals.plos.org/plosone/article?id=10.1371%2Fjournal.pone.0057040) ·
[Tschinkel et al. (2015)](https://journals.plos.org/plosone/article?id=10.1371%2Fjournal.pone.0139922)

**Modell und Spielabstraktionen.** Die Grabentscheidung verwendet Kontakte
im lokal verbundenen Raum, freie Nachbarzellen, beobachtete Grabaktivität,
Energie und individuelle Schwellen. Kapazität und entwickelte Körpergröße
beeinflussen die Portion. Widerstand, Feuchtigkeit und Energiekosten sind
Spielparameter. Das Ausgangsgefälle ist ein vereinfachter räumlicher Reiz.
Die Vorliebe für vorhandene Ablagen bildet die beobachtete Rückkopplung
über die Haufenmasse ab. Ein eigenes Feld für Baupheromone und dynamische
Bodentemperatur gehören zu den möglichen Erweiterungen. Die Bildfolgen
und die Beschreibung der Ablageversuche im Zusatzmaterial dienen als
Referenz für die Auflösung von Aufnahme und Ablage in eigene sichtbare
Handlungen. [Nestbau](NEST_CONSTRUCTION.md)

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
und Aushub. Der Nestbautest prüft drei natürliche Gründungen sowie
kontrollierten Platzmangel, konkurrierende Grabungen, Abbruch und
rückgewinnbare Ladung. [Testaufrufe](TECHNOLOGY.md#prototyp-starten-und-prüfen)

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
