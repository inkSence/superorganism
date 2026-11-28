# Biologiemodell

Die Simulation führt den Zustand und die Entwicklung jedes Individuums.
Individuelle Wahrnehmung, Gedächtnis und physiologischer Zustand begrenzen
seine Entscheidungen. Die Kolonie entwickelt sich aus den Handlungen ihrer
Individuen und deren Wechselwirkungen mit der Umgebung.

## Referenz und Umsetzung

*Lasius niger* ist die biologische Referenz für neue Kolonien. Die technischen
Lasttests und die älteren Spielstände verwenden weiterhin ihre bisherigen
vereinfachten Regeln.

| Mechanismus | Umsetzung und Einordnung |
| --- | --- |
| Erkundung | Eine richtungskorrelierte Zufallswahl gewichtet die letzte Laufrichtung. Ameisen drehen mit begrenzter Geschwindigkeit, bremsen an Kurven und ruhen bei Sättigung. Die Weltoberflächen bilden ein Raster mit kontinuierlicher Bewegung zwischen Nachbarzellen. [Versuche zur Erkundung bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC13419209/) |
| Lokale Wahrnehmung und Gedächtnis | Zwei virtuelle chemische Messpunkte bewerten begehbare Nachbarrichtungen. Individuen speichern den letzten erfolgreichen Weg und meiden eine versiegte Quelle vorübergehend. Die Rasterfühler und der begrenzte Wegspeicher sind Spielmodelle. [Versuche zum individuellen Weglernen bei L. niger](https://journals.plos.org/plosone/article?id=10.1371/journal.pone.0149720) |
| Pheromonrückkopplung | Erfolgreiche Rückkehrerinnen legen beim Laufen eine Spur. Das Feld verblasst je Tick. Hohe Konzentration und lokale Dichte hemmen die Ablagerung. Überfüllte Quellen werden seltener angesteuert und können bis zur Entlastung kein weiteres Individuum aufnehmen. Feldstärke und Zeiten sind Spielwerte. [Versuche zur negativen Rückkopplung bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC3627113/) |
| Sozialer Stoffwechsel | Persönliche Energie und Futter im Sozialmagen haben eigene Zustände. Im direkten Kontakt können Arbeiterinnen eine Einheit weitergeben. Die Buchung erfolgt beim Kontaktbeginn, anschließend bleiben beide Tiere sieben Ticks in derselben Interaktion. Sättigung und persönliche Reaktionsschwellen beeinflussen Ruhe und Abgabe. [Messungen der Kontaktnetzwerke bei L. niger](https://www.nature.com/articles/s41598-019-52019-6) · [Sättigungsabhängige Futterabgabe bei C. sanctus](https://elifesciences.org/articles/31730) |

Arbeiterinnen versorgen einander durch lokale Kontakte. Ein kleiner Futtervorrat
im Nest finanziert zunächst die Aufzucht. Die individuelle Brut behält beim
Übergang zur Arbeiterin ihre Identität. Tragfähigkeit, Bewegung und
Energieverbrauch hängen vom Körperbau ab.

## Reproduzierbare Experimente

```sh
godot --headless --path . --script res://tests/biological_experiments.gd -- --ticks=2400 --strict
```

Die Läufe protokollieren Zeitpunkt der Entdeckung und Erschöpfung, spätere
Ernte an der entfernten Quelle, Spurauf- und -abbau, Futterübergaben,
Tätigkeitswechsel, Wegnutzung und Spielziel. Kontrollversuche halten
Zufallsseeds, Positionen und Ressourcen fest. Diese Versuche prüfen das
Spielmodell. Die Messwerte geben keine Naturzeiten oder Populationswerte vor.

## Unverbindliche Perspektiven

Später können sich Genotyp, Entwicklungsprogramm, Phänotyp und physiologischer
Zustand als getrennte Fachkonzepte lohnen. Sie könnten Vererbung,
ernährungsabhängige Entwicklung und Kastenbildung abbilden. Reale
Entwicklungsstadien, Mutation, Rekombination und Haplodiploidie werden bei
konkretem Spielbedarf betrachtet.

Neben Pheromonen kommen beispielsweise Temperatur, Feuchtigkeit, Gase und
Licht als Umweltfelder infrage. Bodenmaterial und eine dynamische Begehbarkeit
können relevant werden, sobald Graben spielbar ist. Bezug zu Spielentscheidungen
und gemessener Aufwand bestimmen die Auswahl.
