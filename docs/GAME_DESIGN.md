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
haben. In der 2D-Kolonie fasst der Sozialmagen der leichten Arbeiterin zwei Futtereinheiten.
Die Trägerin fasst vier Einheiten, bewegt sich langsamer, verbraucht mehr Energie
und kostet mehr in der Aufzucht. Ein ausgewählter Körperbau gilt ab neu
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

### Detailregeln der 2D-Kolonie

Im Formicarium erkennt man beim Heranzoomen den gegliederten Körper,
die sechs animierten Beine, die geknickten Fühler und die Mandibeln.
Die größere Königin hat eine kräftigere Brustpartie. Die Naturansicht zeigt
bei der Futterübergabe einen kleinen Tropfen. In den Analyseansichten
für Aktivitäten und Sozialmägen hebt eine Linie den Austausch hervor.
Form und Markierung unterscheiden Ei, Larve und Puppe. Getragene Brut
behält in den Mandibeln ihre Form und erscheint nach der Ablage wieder
am Boden. Kantige Erdkrümel und längliche Insektenstücke ragen beim
Transport sichtbar vor die Mundwerkzeuge.
Ein kleiner Tropfen an den Mandibeln macht flüssiges Futter auf dem
Rückweg sichtbar. Er ist ein visuelles Signal für Zucker im Sozialmagen.
Nektar erscheint wie in der Legende warmorange, Honigtau hellgrün.
Die Farbe folgt der Futterquelle der aktuellen Sammeltour.
Die Zeile **Rückweg** zählt beladene Arbeiterinnen. Die zusätzlichen
Übersichtssymbole sind über `show_food_return_badges` an der Spielszene
konfigurierbar und standardmäßig ausgeschaltet.

Zwei geschwungene Tunnel führen zur Oberfläche und treffen sich über der
Nestkammer. Neue Kolonien nutzen 384 × 192 Geländezellen. Gangbreiten,
Ameisengrößen und die Karte behalten ihren ungefähren Maßstab.
Arbeiterinnen lenken stufenlos und bremsen beim Drehen. Vor jedem Schritt
prüft die Simulation, ob der Körper auf der gesamten Strecke durch den Gang
passt. Auf einem bekannten Weg können sie sichtbare Wegpunkte überspringen.
Futter in Reichweite können sie auch neben dem Mittelpunkt einer Zelle
aufnehmen. Die Gangränder folgen den tatsächlich offenen Zellen.
Eine Grabung löst einen schmalen Streifen mit dem Volumen einer
Erdladung. Frühere Spielstände behalten ihr Gelände. Auf der Mikrozellenkarte
wechseln ihre Arbeiterinnen nach dem nächsten erreichten Wegpunkt zur freien
Bewegung.

Der Erdquerschnitt orientiert sich an einer mitteleuropäischen Braunerde.
Unter der dünnen Streuauflage liegt ein dunkler, durchwurzelter Oberboden.
Er geht unregelmäßig in einen wärmeren mineralischen Unterboden und
schließlich in steinreicheres Ausgangsmaterial über. Gras, Wurzeln, Steine
und die Textur bleiben beim Zoomen an ihrem Ort. Die Schichten sind Teil
der Darstellung. [Bodenprofil Forellenbuchet](https://www.umweltprobenbank.de/de/documents/details/17889.de)

## Versiegende Quelle

Die Kolonie startet mit 12 Arbeiterinnen, einer Königin und 8 Einheiten Zucker
im Nest. Die nahe Nektarquelle versiegt. Zwei Honigtauquellen an den
Wegausgängen erneuern sich.
Insekten finden sich an zwei Stellen und gehen zur Neige. Eine Blüte zeigt
Nektar, Blattläuse auf einer Pflanze zeigen Honigtau und ein totes
Fluginsekt zeigt tierische Nahrung. Der sichtbare Tropfen und die Reste am
Insekt richten sich nach dem Vorrat. Leere endliche Quellen sind beschriftet.
Bestandszahlen stehen in den Analyseansichten und bei Nahansicht bereit,
bei Nahansicht zusammen mit dem Namen der Quelle.
Beim Honigtautrinken richtet sich die Arbeiterin auf den Tropfen aus.
Ein hellgrüner Ring markiert den Kontakt und klingt kurz danach ab.
Auf dem Rückweg kann die Arbeiterin Zucker selbst verbrauchen oder durch
Trophallaxis weitergeben. **Zucker heim** zählt die bei Ankunft im Nest
verbliebene Menge. **Eiweiß an Larven** zählt die Fütterung der Brut.
Arbeiterinnen können einer verblassenden Spur zur leeren Quelle folgen
und kehren mit einem sichtbaren blauen Ring zurück. Erfahrene Tiere nutzen gelernte Wege. Die
Ansichten **Pheromonspuren**, **Aktivitäten** und **Sozialmagen** helfen dabei,
diese Entscheidungen zu verfolgen.

Im 3D-Querschnitt verstärkt **Pheromonspuren** die eingeblendete Spur.
**Aktivitäten** markiert die Tätigkeit jeder sichtbaren Arbeiterin mit
einem Farbring. **Sozialmagen** zeigt mit der Helligkeit des Rings an,
wie viele Einheiten flüssiger Nahrung die Arbeiterin bei sich hat.
**Futtersymbole** markiert den Rückweg mit einem Tropfen oder einem
Insektenfragment. Der aktivierbare Hinweis ergänzt die sichtbare Fracht
an der Ameise.

Die Bilanz zeigt Zuckerzufluss und -verbrauch im Nest sowie leere Rückwege
der vergangenen sechs Sekunden. **Zucker heim** zählt die bei der Rückkehr
von einer Zuckersammelfahrt vorhandenen Einheiten. Arbeiterinnen können
Zucker unterwegs oder im Nest direkt weitergeben. Larven wachsen weiter,
wenn Arbeiterinnen ihnen vor Ort Eiweiß bringen. Ein neuer Körperentwurf
gilt für Eier, die die Königin nach der Änderung legt.

Nach dem Versiegen zählen mindestens 14 Arbeiterinnen und 6 Vorratseinheiten
bei positivem Zufluss, der den Verbrauch deckt. Sind die Bedingungen sechs
Simulationssekunden lang erfüllt, gilt das Versorgungsziel als erreicht. Alte
Spielstände behalten ihre früheren Regeln.

**Speichern** sichert die aktuelle Kolonie im lokalen Spielstand. **Laden**
stellt sie wieder her. Der Techniktest kann unabhängig davon aus dem Spiel
aufgerufen werden und pausiert die Kolonie während der Messung.
[Roadmap](ROADMAP.md#erster-spielbarer-prototyp)
