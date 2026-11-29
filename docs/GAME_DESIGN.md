# Spieldesign

## Spielschleife

1. Kolonie beobachten und einen Engpass erkennen, etwa stockenden Nahrungstransport.
2. Einen Körperentwurf oder eine Verhaltensregel verändern.
3. Die Folgen bei den Individuen und in der Kolonie beobachten.
4. Den Entwurf anhand der sichtbaren Auswirkungen weiterentwickeln.

Der Spieler beeinflusst die Voraussetzungen für das Handeln der Kolonie.
Einzelne Ameisen handeln selbstständig. Im ersten Szenario lassen sich
Futterbestand, Lieferungen, Brut und Arbeiterinnen direkt beobachten.

## Verhalten und Körpergestaltung

Verhaltensregeln beginnen mit wenigen kombinierbaren Sensoren, Bedingungen und
Aktionen. Eine Ameise könnte bei lokal wahrgenommener Nahrung und freier
Transportkapazität Nahrung aufnehmen. In der ersten Version wählt der Spieler
zwischen **Ausgewogen**, **Erkunden** und **Spur folgen**. Die Auswahl verändert
sofort, wie stark Ameisen lokale Spuren und gelernte Richtungen bei der
Wegwahl gewichten. Eine frei kombinierbare Regelsprache und ein visueller Editor
bleiben Perspektiven.

Anatomische und physiologische Eigenschaften beeinflussen Fähigkeiten und
Bedürfnisse. Größere Mandibeln können beispielsweise die Grableistung
verbessern und in der Entwicklung zusätzliche Ressourcen kosten. Ein Merkmal
soll im Spiel eine erklärbare Wirkung und einen Nachteil oder eine Grenze
haben. Die leichte Arbeiterin kann eine Insekteneinheit oder zwei Einheiten
flüssige Nahrung aufnehmen. Die Trägerin trägt jeweils eine Einheit mehr,
bewegt sich langsamer, verbraucht mehr Energie und kostet mehr in der Aufzucht. Ein ausgewählter Körperbau gilt ab neu
begonnener Brut.

## Darstellung und Bedienung

Eine orthografische Seitenkamera zeigt den Innenraum des räumlichen Baus
im Querschnitt. Schmale Gänge verbinden höhere Kammern. Die Zellen des
Standardbaus haben auf jeder Achse die halbe Kantenlänge des früheren
Rasters. Damit lassen sich Gangränder und Grabstellen feiner abstufen.
Schatten an den Kanten machen die Öffnungen sichtbar. Über dem Erdreich
stehen Gräser, Blüten und Blattlauspflanzen. Die sammelbaren Vorräte sind
dort dargestellt, wo sie im Bau tatsächlich aufgenommen werden. Ziehen verschiebt den Ausschnitt, Mausrad und Pinch zoomen.
Touch im iPhone-Querformat ist die primäre Eingabe.
Vom unteren Startbereich führt ein offener Gang über die obere Ebene
bis an die Oberfläche. Arbeiterinnen finden dort eine Honigtaupflanze
und können mit Honigtau bis in den unteren Gang zurückkehren.
Arbeiterinnen variieren ihre Laufspur im Gang und drehen sich beim
Übergang zwischen Boden und Schachtwand stufenlos in Laufrichtung.
Insektenstücke liegen im oberen Gang, Nektar im unteren.
Die mintfarbene **Pheromonspur** ist standardmäßig sichtbar. Sie wird
heller, wo mehr Pheromone vorhanden sind, und verblasst mit abnehmender
Konzentration. Der Schalter blendet sie bei Bedarf aus.
Mit **Schacht graben** lässt sich eine zweite Verbindung zwischen
den beiden Ebenen öffnen. Arbeiterinnen tragen vier kleine Erdschichten
einzeln ab und bringen die Erde in die Kammer.
Nektar und Honigtau übernehmen beim Transport die Farbtöne der
Legende. [ADR 0007](adr/0007-volumetric-nest.md)

## Mit dem Bau wachsen

Nach der Nestöffnung entsteht zusätzlicher Platz durch die Arbeit der
Arbeiterinnen. Sie unterbrechen die Nahrungssuche und Brutpflege nur,
wenn lokale Enge, eine erreichbare Erdfläche und ihr eigener Zustand
das Graben begünstigen. Begegnungen mit Nestgenossinnen und Arbeit in
der Nähe können sie zusätzlich anregen. Erfahrene Arbeiterinnen können
zu einer erfolgreichen Grabstelle zurückkehren. Mit mehr freiem Raum
kann eine Front auslaufen. Eine Portion Erde ist zwischen den Mandibeln
sichtbar. Oben wächst durch die Ablagen ein Haufen. In der Nahansicht
**Nestbau** folgt die Kamera einer arbeitenden Ameise bis zur Ablage.
Der Tiefenregler bewegt den seitlichen Schnitt durch den 3D-Bau.
Die Analyseansicht zeigt, was die Arbeiterin gerade tut, wie stark sie
zum Graben motiviert ist und wie viel Erde tatsächlich bewegt wurde.
[Nestbau](NEST_CONSTRUCTION.md)

## Spieleinstieg

Eine einzelne Königin gründet einen Bau und zieht die ersten Arbeiterinnen auf.
Die [Konzeption zur Koloniegründung](COLONY_FOUNDING.md) beschreibt den
beobachtbaren Ablauf, die Simulationsregeln und ihre Abnahme. Der frühere
Start mit erwachsenen Arbeiterinnen ist als Testbau verfügbar.

## Erster spielbarer Prototyp

Die Arbeiterinnen sammeln Nektar, Honigtau und Insektennahrung. Sie nutzen
flüssiges Futter für ihren eigenen Energiebedarf und können es an nahe
Nestgenossinnen weitergeben. Vorräte in der Brutkammer versorgen Königin
und Brut. Die sechs Kennzahlen über dem Schnitt zeigen Arbeiterinnen,
Zucker, Brut, Eiweiß, Futterweitergaben und geschlüpfte Arbeiterinnen.
Das sichtbare Kolonieziel ist das Öffnen des zweiten Schachts.

**Pheromonspuren** verstärkt die eingeblendete Spur.
**Aktivitäten** markiert die Tätigkeit jeder sichtbaren Arbeiterin mit
einem Farbring. **Sozialmagen** zeigt mit der Helligkeit des Rings an,
wie viele Einheiten flüssiger Nahrung die Arbeiterin bei sich hat.
**Futtersymbole** markiert den Rückweg mit einem Tropfen oder einem
Insektenfragment und ergänzt die sichtbare Fracht an der Ameise.

**Speichern** sichert die aktuelle Kolonie lokal. **Laden** stellt sie
einschließlich des Layouts wieder her.
[Roadmap](ROADMAP.md#erster-spielbarer-prototyp)
