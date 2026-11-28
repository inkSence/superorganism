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
sofort, wie oft Ameisen die Richtung wechseln und wie stark sie lokalen Spuren
folgen. Eine frei kombinierbare Regelsprache und ein visueller Editor bleiben
Perspektiven.

Anatomische und physiologische Eigenschaften beeinflussen Fähigkeiten und
Bedürfnisse. Größere Mandibeln können beispielsweise die Grableistung
verbessern und in der Entwicklung zusätzliche Ressourcen kosten. Ein Merkmal
soll im Spiel eine erklärbare Wirkung und einen Nachteil oder eine Grenze
haben. Im ersten Szenario trägt der leichte Körper eine Futtereinheit pro Gang.
Die Trägerin fasst zwei Einheiten, bewegt sich langsamer, verbraucht mehr Energie
und kostet mehr in der Aufzucht. Ein ausgewählter Körperbau gilt ab neu
begonnener Brut.

## Darstellung und Bedienung

Der seitliche Querschnitt zeigt Oberfläche und Ameisenbau. Die Spielwelt ist
zweidimensional, die Grafik vermittelt einen 2.5D-Eindruck. Touch-Bedienung im
iPhone-Querformat ist der Ausgangspunkt, beginnend mit Verschieben und Zoomen.

## Erster spielbarer Prototyp

Die Kolonie startet mit 12 Arbeiterinnen und 8 Futtereinheiten im Nest. Die
nahe Futterquelle ist ergiebig und versiegt mit der Ernte. Die weiter entfernte
Quelle wächst nach. Ameisen können einer verblassenden Spur bis zur leeren
Quelle folgen. Wer dort erfolglos sucht, kehrt mit einem sichtbaren leeren
Rückweg zum Nest zurück.

Die Vorratsbilanz zeigt Zufluss, Verbrauch und leere Rückkehrten aus den
letzten sechs Simulationssekunden. Der Verbrauch umfasst die Versorgung der
Arbeiterinnen und die Aufzucht der Brut. Ein negativer Saldo zeigt, dass in
diesem Zeitraum mehr Futter verbraucht als geliefert wurde.

Das Ziel zählt nach dem Versiegen der nahen Quelle. Die Kolonie muss erneut
mindestens 18 Arbeiterinnen und 22 Futtereinheiten halten. Der jüngste Zufluss
muss dabei positiv sein und den Verbrauch decken. Sind die Bedingungen sechs
Simulationssekunden lang erfüllt, ist die Versorgung wieder gesichert.

**Speichern** sichert die aktuelle Kolonie im lokalen Spielstand. **Laden**
stellt sie wieder her. Der Techniktest kann unabhängig davon aus dem Spiel
aufgerufen werden und pausiert die Kolonie während der Messung.
[Roadmap](ROADMAP.md#erster-spielbarer-prototyp)
