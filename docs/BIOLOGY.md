# Biologiemodell

Die Simulation führt den Zustand und die Entwicklung jedes Individuums.
Individuelle Wahrnehmung, Gedächtnis und physiologischer Zustand begrenzen
seine Entscheidungen. Die Kolonie entwickelt sich aus den Handlungen ihrer
Individuen und deren Wechselwirkungen mit der Umgebung.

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


## Referenz und Umsetzung

*Lasius niger* ist die biologische Referenz für neue Kolonien. Die technischen
Lasttests und Spielstände mit gröberer Karte verwenden ihre bisherigen
vereinfachten Bewegungsregeln.

| Mechanismus | Umsetzung und Einordnung |
| --- | --- |
| Erkundung | Eine richtungskorrelierte Zufallswahl gewichtet die letzte Laufrichtung. Ameisen drehen mit begrenzter Geschwindigkeit, bremsen an Kurven und ruhen bei Sättigung. Auf der Mikrozellenkarte bewegen sie sich in ihrer tatsächlichen Blickrichtung. Eine vereinfachte quadratische Körperfläche begrenzt Wandkontakte. [Versuche zur Erkundung bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC13419209/) |
| Lokale Wahrnehmung und Gedächtnis | Zwei virtuelle chemische Messpunkte bewerten begehbare Nachbarrichtungen. Individuen speichern Wegpunkte des letzten erfolgreichen Weges, nutzen auf der Mikrozellenkarte freie Abkürzungen und meiden eine versiegte Quelle vorübergehend. Futter und Nestgenossinnen müssen bei direktem Kontakt innerhalb der Reichweite und ohne trennendes Erdreich erreichbar sein. Messpunkte und Wegspeicher sind Spielmodelle. [Versuche zum individuellen Weglernen bei L. niger](https://journals.plos.org/plosone/article?id=10.1371/journal.pone.0149720) |
| Pheromonrückkopplung | Erfolgreiche Rückkehrerinnen legen beim Laufen eine Spur. Das Feld verblasst je Tick. Hohe Konzentration und lokale Dichte hemmen die Ablagerung. Überfüllte Quellen werden seltener angesteuert und können bis zur Entlastung kein weiteres Individuum aufnehmen. Feldstärke und Zeiten sind Spielwerte. [Versuche zur negativen Rückkopplung bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC3627113/) |
| Sozialer Stoffwechsel | Persönliche Energie und Futter im Sozialmagen haben eigene Zustände. Im direkten Kontakt können Arbeiterinnen eine Einheit weitergeben. Die Buchung erfolgt beim Kontaktbeginn, anschließend bleiben beide Tiere sieben Ticks in derselben Interaktion. Sättigung und persönliche Reaktionsschwellen beeinflussen Ruhe und Abgabe. [Messungen der Kontaktnetzwerke bei L. niger](https://www.nature.com/articles/s41598-019-52019-6) · [Sättigungsabhängige Futterabgabe bei C. sanctus](https://elifesciences.org/articles/31730) |

## Zucker und Eiweiß

Die Schwarze Wegameise (*Lasius niger*) nutzt Honigtau von Blattläusen und
Blütennektar als Zuckerquellen. Sie frisst auch lebende oder tote Insekten.
Studien mit Zucker- und Eiweißangeboten zeigen, dass die Kolonie die
Nahrungsarten unterschiedlich nutzt und der Brutbedarf die Sammelaktivität
beeinflusst.
[Honigtau und Nektar bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC3440389/#s2) ·
[Insekten als Nahrung bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC2773997/#s3) ·
[Nahrungstyp und Brutbedarf bei L. niger](https://academic.oup.com/beheco/article-abstract/13/6/776/196385)

In der feineren Spielwelt trinken Arbeiterinnen Nektar oder Honigtau. Zucker
füllt den Sozialmagen und liefert Energie. Insektenstücke tragen sie separat
in den Mandibeln. Der Zuckerbestand und die Eiweißmenge, die Larven vor Ort
erhalten haben, erscheinen getrennt. Larven benötigen hier Eiweiß für das
weitere Wachstum. Zucker allein reicht im Modell dafür nicht aus.
Die Einteilung in zwei Nährstoffgruppen vereinfacht eine in der Natur gemischte
Ernährung. Nektar und Honigtau verwenden dasselbe Energiemodell und unterscheiden
sich im Szenario durch Vorrat und Erneuerung.

Arbeiterinnen geben Nahrung direkt weiter. Überschuss kann in einem kleinen
Nestvorrat gesammelt werden. Die Königin besitzt einen eigenen Sozialmagen,
einen Energiehaushalt und einen Legerhythmus. Arbeiterinnen versorgen die
Königin sowie hungrige Larven vor Ort. Die Brut durchläuft Ei, Larve und Puppe
und behält beim Schlüpfen ihre Identität. Larvenwachstum pausiert ohne neue
Fütterung. Frühere Spielstände behalten die vereinfachte Ernährung. Arbeiterinnen tragen neu gelegte Eier in benachbarte Kammerzellen.
Die Nahrungsart, Entwicklungsdauer und Brutkammern sind Spielabstraktionen.
[Versuche zu Königin und Brutpflege bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC6238135/)

Arbeiterinnen, die bei lokaler Enge graben, bevorzugen angrenzende Erde mit
mehr bereits offenen Nachbarzellen. Eine gelöste Zelle ergibt ein Erdteilchen.
Die grabende Arbeiterin trägt es zu einem erreichbaren benachbarten
Ablageplatz. Die veränderte Geometrie beeinflusst späteres Graben. Im Modell
wächst eine vorgegebene Kammer um höchstens 14 Zellen. Bodenfeuchte,
Materialparameter und Baustoffpheromone werden dabei abstrahiert.
[Experimente zum Graben bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC2982035/) ·
[Experimente zum stigmergischen Bauen bei L. niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC4747701/)

## Reproduzierbare Experimente

```sh
godot --headless --path . --script res://tests/biological_experiments.gd -- --ticks=2400 --strict
godot --headless --path . --script res://tests/nest_life_test.gd
godot --headless --path . --script res://tests/fine_colony_test.gd
```

Die Läufe protokollieren Zeitpunkt der Entdeckung und Erschöpfung, spätere
Ernte an der entfernten Quelle, Spurauf- und -abbau, Futterübergaben,
Tätigkeitswechsel, Wegnutzung und Spielziel. Kontrollversuche halten
Zufallsseeds, Positionen und Ressourcen fest. Diese Versuche prüfen das
Spielmodell. Die Messwerte geben keine Naturzeiten oder Populationswerte vor.

## Unverbindliche Perspektiven

Später können sich Genotyp, Entwicklungsprogramm, Phänotyp und physiologischer
Zustand als getrennte Fachkonzepte lohnen. Sie könnten Vererbung,
ernährungsabhängige Entwicklung und Kastenbildung abbilden. Artgenaue
Entwicklungszeiten, Mutation, Rekombination und Haplodiploidie werden bei
konkretem Spielbedarf betrachtet.

Neben Pheromonen kommen beispielsweise Temperatur, Feuchtigkeit, Gase und
Licht als Umweltfelder infrage. Bodenmaterial kann den vorhandenen lokalen Nestbau vertiefen. Bezug zu Spielentscheidungen
und gemessener Aufwand bestimmen die Auswahl.
