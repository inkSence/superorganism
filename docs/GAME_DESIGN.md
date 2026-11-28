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
folgen. Bei **Erkunden** verlassen sich zudem weniger Individuen auf bereits
gelernte Wege. Eine frei kombinierbare Regelsprache und ein visueller Editor
bleiben Perspektiven.

Anatomische und physiologische Eigenschaften beeinflussen Fähigkeiten und
Bedürfnisse. Größere Mandibeln können beispielsweise die Grableistung
verbessern und in der Entwicklung zusätzliche Ressourcen kosten. Ein Merkmal
soll im Spiel eine erklärbare Wirkung und einen Nachteil oder eine Grenze
haben. Der Sozialmagen der leichten Arbeiterin fasst zwei Futtereinheiten.
Die Trägerin fasst vier Einheiten, bewegt sich langsamer, verbraucht mehr Energie
und kostet mehr in der Aufzucht. Ein ausgewählter Körperbau gilt ab neu
begonnener Brut.

## Darstellung und Bedienung

Der seitliche Querschnitt zeigt Oberfläche und Ameisenbau. Die Spielwelt ist
zweidimensional, die Grafik vermittelt einen 2.5D-Eindruck. Touch-Bedienung im
iPhone-Querformat ist der Ausgangspunkt, beginnend mit Verschieben und Zoomen.

Im Formicarium erkennt man Lauf- und Ruhezustände, Nahrungsaufnahme und
lokale Futterübergaben. Die Königin ist größer dargestellt. Form und
Markierung unterscheiden Ei, Larve und Puppe. Arbeiterinnen tragen Brut
sichtbar zur nächsten Kammerzelle. Gelöstes Erdmaterial wird mit den Mandibeln
getragen und bleibt am Ablageort sichtbar.

## Versiegende Quelle

Die Kolonie startet mit 12 Arbeiterinnen, einer Königin und 8 Futtereinheiten im Nest. Die
nahe Futterquelle erschöpft sich, die entfernte wächst nach. Arbeiterinnen
können einer verblassenden Spur zur leeren Quelle folgen und kehren mit einem
sichtbaren blauen Ring zurück. Erfahrene Tiere nutzen gelernte Wege. Die
Ansichten **Pheromonspuren**, **Aktivitäten** und **Sozialmagen** helfen dabei,
diese Entscheidungen zu verfolgen.

Die Vorratsbilanz zeigt Zufluss und Aufwand für die Nestversorgung sowie leere
Rückwege der vergangenen sechs Sekunden. Lokale Abgaben an Königin und
Brut zählen als unmittelbarer Zufluss und Verbrauch. **Heimgebracht** erfasst die bei
der Rückkehr vorhandenen Futtereinheiten. Arbeiterinnen können Nahrung schon
unterwegs oder im Nest direkt weitergeben. Nur gefütterte Larven entwickeln
sich zur Puppe weiter. Ein neuer Körperentwurf gilt für Eier, die die Königin
nach der Änderung legt.

Nach dem Versiegen zählen mindestens 14 Arbeiterinnen und 6 Vorratseinheiten
bei positivem Zufluss, der den Verbrauch deckt. Sind die Bedingungen sechs
Simulationssekunden lang erfüllt, gilt das Versorgungsziel als erreicht. Alte
Spielstände behalten ihre früheren Regeln.

**Speichern** sichert die aktuelle Kolonie im lokalen Spielstand. **Laden**
stellt sie wieder her. Der Techniktest kann unabhängig davon aus dem Spiel
aufgerufen werden und pausiert die Kolonie während der Messung.
[Roadmap](ROADMAP.md#erster-spielbarer-prototyp)
