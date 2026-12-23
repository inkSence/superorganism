# Biologiemodell

Die Simulation führt den Zustand und die Entwicklung jedes Individuums.
Individuelle Wahrnehmung, Gedächtnis und physiologischer Zustand begrenzen
seine Entscheidungen. Die Kolonie entwickelt sich aus den Handlungen ihrer
Individuen und deren Wechselwirkungen mit der Umgebung.

### Lokale Grabentscheidungen in Unity

Die Koloniegröße beeinflusst bei *Lasius niger* die [Grabaktivität](https://doi.org/10.1023/A:1011163804217).
Unser [Modell](EXCAVATION_RESTART.md) lässt die einzelne Arbeiterin erreichbare
Nachbarinnen und Körperkontakte wahrnehmen. Die Aktivierung zählt eine anhaltende
Berührung einmal und halbiert sich in 160 Ticks. Das ist eine Übertragung aus
einem [Modell für Feuerameisen](https://pmc.ncbi.nlm.nih.gov/articles/PMC10189599/).
Bei Enge begünstigen Kontakte und frischer Boden das Ausweichen und Verbreitern.
Ab vier engen Kontakten kehrt die Arbeiterin im schmalen Gang um. Nach einer
Engstelle verkürzt viel Platz die Suche. Wenig Energie begrenzt die Reichweite.
Mit dem zurückgelegten Weg steigt die Bereitschaft zu Seitenarbeit.
Die Präferenz für absteigende steile Gänge, die Wirkung von Kreuzungen und
sämtliche Schwellen sind Modellannahmen. Ein Zielvolumen kennt kein Tier.

Bei *Lasius niger* ist [individuelles Weglernen auf der Nahrungssuche](https://pubmed.ncbi.nlm.nih.gov/22972897/)
untersucht. Die Übertragung auf unterirdische Grabstellen bleibt eine Hypothese.
Eine Arbeiterin kann sich einen erfolgreichen Anmarsch mit bis zu 256 Punkten
merken. Sie prüft jeden Abschnitt erneut. Die Bindung sinkt innerhalb von 2.400
Ticks auf null. Ein Fehlschlag halbiert das Vertrauen, zwei löschen die Route.
Ein leerer Seitenversuch erlaubt einmaliges Zurückgehen bis zur Abzweigung.
Die physische Wurzelgrenze gilt unabhängig von der Wahl der Grabstelle.

**Naturnahe Varianten.** Zwei wählbare Parametersätze lassen Kammern aus Nischen
wachsen und bevorzugen an Gabelungen den Weg nach unten. Beides sind
Modellannahmen, angepasst an CT-Ansichten von 17 Kolonien.
[Quellen, Messung und Grenzen](NEST_MATCH.md)

### Platz am Schachtausgang

[Dussutour et al.](https://pubmed.ncbi.nlm.nih.gov/16043595/) beobachteten bei *Lasius niger* auf schmalen Brücken zeitlich gruppierten Gegenverkehr. Die Wahl eines seitlichen Ruheplatzes in einer Kammer ist eine Spielannahme. Nur eine wartende Jungarbeiterin im mittleren Bereich prüft bei engem Kontakt die beiden angrenzenden Tiefenschichten. Sie berücksichtigt Wandabstand, die eigene Breite und nahe Körper. Die Schwellen, Schrittlängen und die Seitenpräferenz bei Gleichstand sind Modellwerte. Die Regel organisiert weder den Verkehr der gesamten Kolonie noch legt sie von vornherein Ruheplätze fest.

### Erste Ausflüge und Nachschub

Bei *Lasius niger* beeinflussen sowohl Alter als auch soziales Umfeld die [Aufgabenteilung](https://www.nature.com/articles/s41598-022-26515-1). Auch junge Tiere können sammeln. Die [Nachdunklung der Cuticula](https://bazawiedzy.uwm.edu.pl/seam/resource/rest/download/UWM0af26f66548745c18fd44a62e41c2a66?entityId=UWM8dd0b8abf17b4ce2964ab1e6a9ed7d4c&entityType=article#page=6) dauert mehrere Tage. Lokale Kontakte mit beladenen Tieren als Signal für sichere Versorgung und sämtliche Zeitgrenzen sind Modellannahmen.

### Erkennbare Insektenreste

Merkmale der [Stubenfliege bei LSU AgCenter](https://www.lsuagcenter.com/articles/page1669656019180) und das [Bild von Virginia Tech](https://vtechworks.lib.vt.edu/server/api/core/bitstreams/c1947862-f280-49ae-8ae0-862dce6eedc6/content#page=1) dienen als Vorlage für rotbraune Augen, Borsten, vier dunkle Rückenstreifen und die Zeichnung des Hinterleibs. Die Verformung bei Gewebeverlust ist eine visuelle Annäherung. Der feste Brustpanzer bleibt erhalten.

### Pflegerinnen am Gelege

[Toffin et al.](https://pmc.ncbi.nlm.nih.gov/articles/PMC2982035/) beschreiben die altersbezogene Arbeitsteilung von *Lasius niger*. Der Verbleib an einer Larve ist eine lokale Näherung. Die Wartebereitschaft nach einer Gabe nimmt mit dem Alter ab, andere Aufgaben und Mangel können sie abbrechen. Auch ältere Tiere können füttern. Die Höchstdauer von 76 Schritten ist am Verdauungsintervall des Spiels orientiert.

### Sättigung zwischen Larvenmahlzeiten

[Cassill und Tschinkel](https://www.sciencedirect.com/science/article/abs/pii/0003347295801405) beobachteten bei *Solenopsis invicta* individuelle Fütterungsraten abhängig von Größe und Hunger. Als Übertragung auf *Lasius niger* erhält eine frisch geschlüpfte Larve bei normaler Wärme nach einer vollen Mahlzeit bis zu 58 Schritte Ruhe. Bei größerer Larve und in Wärme kehrt der Bedarf schneller zurück. Während der Sättigung läuft die Hungerfrist nicht weiter. Die Zeitwerte und die zusammengefasste Mischkost sind Annahmen.

### Eiablage und Futterbedarf

Bei *Lasius niger* unterscheiden sich die Effekte der Larven auf die Eiablage je nach Gründungssituation, siehe [Majidifar et al.](https://besjournals.onlinelibrary.wiley.com/doi/full/10.1111/1365-2435.14536). Als Näherung berücksichtigt die Königin beim Legen den offenen Bedarf naher Larven einschließlich gerade betreuter Tiere und eine erste Portion von 0,12 für das neue Ei. Regelmäßige Hilfe kann diese Sicherheitsmarge halbieren. Die Größe der Portion und die Abschwächung sind Spielparameter. Eine stimulierende Wirkung in etablierten Kolonien ist damit nur teilweise abgebildet.

### Wechsel am Larvenmund

[Majidifar et al.](https://besjournals.onlinelibrary.wiley.com/doi/full/10.1111/1365-2435.14536) zeigen bei *Lasius niger* eine reversible Abnahme der Brutpflege der Königin bei sozialer Unterstützung. Die Simulation nutzt bei anwesenden Arbeiterinnen eine kurze Wartezeit von neun Schritten für eine neu angetroffene hungrige Larve, sofern Futter für eine Arbeiterinnengabe verfügbar ist. Tatsächlicher Kontakt verstärkt die Pause nach einer Gabe. Einzelzugang und Wartezeiten sind Näherungen für den Platz am Kopf und die Arbeitsteilung.

### Kontakt zur Larve

[Die Untersuchung an Lasius niger](https://pmc.ncbi.nlm.nih.gov/articles/PMC6238135/) beschreibt Brutpflege bei Königinnen und Arbeiterinnen. [Cassill und Tschinkel](https://www.bio.fsu.edu/~tschink/publications/1996-3.pdf#page=9) beschreiben die Mundkontakte zur Larve bei Feuerameisen. Die ruhige Haltung am aufgerichteten Vorderende, Annäherungswinkel und Kontaktzeit sind Modellannahmen. Die tatsächlich übertragene Nahrung bleibt eine bilanzierte Mischportion.

### Wurzelhauben der Ackerbohne

Der botanische [Längsschnitt der Seitenwurzeln von *Vicia faba*, Abb. 20](https://darwin-online.org.uk/converted/pdf/1880_Prantl_text-book_botany_A5569.pdf#page=31) zeigt die Haube am Ende der wachsenden Achse. Auf allen drei Achsenordnungen modellieren wir einen kontinuierlichen Übergang zur Haube. Ein Endradius von 58 % des lokalen Radius vor der Spitzenverjüngung und die halbkugelige Form sind Annäherungen für die Lupe. Zellumsatz und abgelöste Zellen simulieren wir nicht.

### Verzweigung und Wurzelhaare der Ackerbohne

Die [3D-Untersuchung an Vicia faba](https://journals.plos.org/plosone/article?id=10.1371/journal.pone.0193669) motiviert die Unterscheidung der Verzweigungsordnungen. Die Lupe übernimmt die Größenordnung aus dem [Feldversuch, S. 17](https://www.12-isrr-2024.de/assets/isrr2024----book-of-abstracts-2024-06-13.pdf#page=17) mit 0,545 mm Haarlänge und 26,9 Haaren je mm². Gleiche Kenngrößen und dieselbe Reifezone an allen Wurzelordnungen sind eine grafische Annäherung.

### Ruhende Königin in Versorgungslücken

[Vergleich des Stoffwechsels bei *Lasius niger*](https://pubmed.ncbi.nlm.nih.gov/41070840/) motiviert einen niedrigen Ruhebedarf der Königin relativ zur Körpergröße. Das Spiel skaliert den Ruheverbrauch einer Arbeiterin mit dem Körpervolumen. Schwelle, Unterbrechung der Pflege und Verbrauch pro Schritt sind Modellannahmen. Ein leerer Kropf erzeugt keine Energie.

## Untersuchen einer Grabfront in Unity

[Monaenkova et al., Abb. 7](https://crablab.gatech.edu/pages/publications/pdf/J%20Exp%20Biol-2015-Monaenkova-1295-305.pdf#page=6) und [Gravish et al.](https://crablab.gatech.edu/pages/publications/pdf/PNAS-2013-Gravish-1302428110.pdf#page=5) beschreiben den Fühlereinsatz von Feuerameisen beim Graben und im Gang. Das Tasten vor einer Wurzel bei *Lasius niger* ist eine Übertragung. Die fünf Schritte mit freien Mandibeln und drei bei angefangener Erdportion sind Spielannahmen.

## Querschnitt der Ackerbohne in Unity

Die [USDA-Beschreibung von Vicia faba](https://plants.sc.egov.usda.gov/DocumentLibrary/plantguide/pdf/pg_vifa.pdf) nennt einen vierkantigen Stängel. Die vier abgerundeten Kanten mit ±7 % Abweichung vom mittleren Radius und der verbreiterte Stängelgrund sind Modellannahmen. Kletterkontakt, Blattlausposition, Abzweig am Blattstiel und sichtbares Profil verwenden dieselbe Form. Die Richtung vom Stängelzentrum nach außen bleibt eine Näherung für die Körperausrichtung.

## Begegnungen auf einem Stängel

[Dussutour et al.](https://pubmed.ncbi.nlm.nih.gov/16043595/) untersuchten Gegenverkehr von *Lasius niger* auf Brücken. Das seitliche Ausweichen im kleinen Bereich vor dem Kopf auf einer gekrümmten Pflanzenoberfläche ist unsere Übertragung. Die stärkste lokale Behinderung lenkt die Bewegung tangential ab. Unmittelbar am Ziel nimmt die Ablenkung ab. Die Tiere haben keine festen Spuren oder bevorzugten Seiten.

## Erscheinungsbild von Aphis fabae (Unity)

Das [Artenprofil des INRAE](https://eng-encyclopedie-pucerons.hub.inrae.fr/species/aphids/aphis/a.-fabae) beschreibt gedrungene, mattschwarze bis grünliche ungeflügelte Tiere und drei Paar Wachsflecken bei Nymphen. Die [Bestimmungshilfe](https://eng-encyclopedie-pucerons.hub.inrae.fr/species/aphids/aphis/a.-fabae/identification-file) zeigt die seitlichen Höcker. Das Netz nähert Form und Pigmentierung an. Die Darstellung fasst alle Nymphenstadien unter einer Zeichnung zusammen.

## Gruppenbildung auf der Ackerbohne (Unity)

Die Saugplätze orientieren sich an Kolonien der Schwarzen Bohnenlaus auf [Fotos des PGRO, S. 69](https://www.pgro.org/downloads/PeaBeanCWG_WEB_2018-04-241.pdf#page=69) und am [Besuch von Lasius niger bei Aphis fabae, Abb. 2](https://stud.epsilon.slu.se/8627/1/danielsson_o_151013.pdf#page=11). Zwei Ortsschwerpunkte, ihre Abstände, der Wahrnehmungswinkel und ortsfeste Plätze sind Modellannahmen. Wanderungen zwischen Saugplätzen werden bisher nicht simuliert.

## Platz zum Vorbeigehen · Durchgang 42

[Gravish et al.](https://pubs.rsc.org/en/content/articlelanding/2015/sm/c5sm00693g) beschreiben in engen Tunneln von *Solenopsis invicta* Verzögerungen durch körperliche Hindernisse und soziale Kontakte. Im Spiel bremst eine folgende Arbeiterin, weicht bei Gegenverkehr in der Tiefe aus und bevorzugt die freie Seite neben ruhenden Tieren. Körperbreite und freie Schicht begrenzen die Bewegung. Die Seitenwahl ist eine Näherung für *Lasius niger*.

## Lokale Erinnerung im Bau · Durchgang 41

[Czaczkes et al.](https://pubmed.ncbi.nlm.nih.gov/22972897/) untersuchten das Lernen von Wegen bei der Nahrungssuche von *Lasius niger*. Die Erinnerung an eine unpassierbare Grabfront ist eine Modellübertragung. Reichweite, Dauer und Vorziehen der Biegung sind Spielparameter. Es gibt keine Karte der unterirdischen Wurzeln für die Arbeiterinnen.

## Wurzelhaare der Ackerbohne

Der [ISRR-Feldversuch, S. 17](https://www.12-isrr-2024.de/assets/isrr2024----book-of-abstracts-2024-06-13.pdf#page=17) nennt für *Vicia faba* rund 545 µm mittlere Länge und 26,9 Haare/mm². Die [Auswertung der Feldstudie](https://link.springer.com/article/10.1007/s11104-025-07448-w) untersucht auch den Zusammenhang mit anhaftender Erde. Das zugängliche Hauptwurzelstück der Lupe nutzt diese Größenordnung. Die Übergänge 5–22 mm hinter der Spitze, die Krümmung und der Ansatzdurchmesser von 16 µm sind Darstellungsannahmen. Die Geometrie beeinflusst weder Wasseraufnahme noch Grabwiderstand.

## Verkehr im Gründungsschacht (Unity)

[Dussutour et al.](https://pubmed.ncbi.nlm.nih.gov/16043595/) beobachteten an schmalen Brücken bei *Lasius niger* wechselnde Gruppen beider Richtungen. Wir übertragen nur die lokale Reaktion auf Verkehr. Beim Annähern scheren Arbeiterinnen abhängig vom verfügbaren Querschnitt seitlich und in die Tiefe aus und bremsen hinter einer Nachbarin. Auch Erdträgerinnen benutzen diese Regel. Die bevorzugte Seite, Abstände und zeitliche Glättung sind Annahmen für den senkrechten Schacht. Ein enger Kontakt zur Nahrungsübergabe hat Vorrang. Die lokale Regel ist keine vollständige Kollisionsphysik.

### Wurzelgewebe im Bild

Eine [Untersuchung an Vicia faba](https://bp.ueb.cas.cz/artkey/bpl-196606-0003_Position-and-extent-of-the-elongation-zone-in-the-root-tip-of-the-broad-beanVicia-faba-L.php) verortet die Streckungszone etwa 1–2 bis 7–8 mm hinter den Initialen. Der Helligkeitsverlauf in den ersten acht Millimetern ab der Spitze ist daran angelehnt. Die Farben, Längsstruktur, Rundung und die Übertragung auf Seitenwurzeln sind gestalterische Annahmen. Daraus folgt keine zusätzliche Wasseraufnahme.

## Erkundung der Blattunterseite

Beim [Klettern auf Pflanzen](https://www.mdpi.com/2223-7747/15/18/2751) beeinflusst die Oberflächenstruktur die Haftung von *Lasius niger*. Der [Versuch zum kopfüber Laufen](https://www.sciencedirect.com/science/article/pii/S1467803903001361) betrifft *Oecophylla smaragdina*. Im Spiel sind beide Seiten begehbar. Die Drehtendenz beim Aufstieg entscheidet über die Seite. Das ist eine unkalibrierte Wegwahl. Ein Wechsel über den Rand, Abrutschen und eine Rechnung mit Kontaktkräften fehlen. Die deutlicheren Seitenadern unten orientieren sich an der [Beschreibung von Vicia faba](https://www.insidecotton.com/sites/default/files/article-files/Plant_and_weed_ID.pdf#page=104).

## Wurzelkontakt beim Nestbau in Unity

[Toffin et al.](https://pmc.ncbi.nlm.nih.gov/articles/PMC2982035/) untersuchen den Einfluss des Substrats auf die Ausgrabung bei *Lasius niger*. [Minter et al.](https://pmc.ncbi.nlm.nih.gov/articles/PMC3262427/) untersuchen Schichtgrenzen bei *Lasius flavus*. Wie eine Schwarze Wegameise auf eine Ackerbohnenwurzel reagiert, bleibt hier eine Modellannahme.

Im obersten Boden gelten Pfahlwurzel und Seitenwurzeln erster Ordnung ab rund 0,32 mm **Radius** als fest. Das Nest erfasst sie einmal zur Gründung mit einer Zugabe für die Körperdicke. Dünne Fasern und späteres Spitzenwachstum dürfen nachgeben. Die Gründerin lässt das Gewebe stehen. Arbeiterinnen prüfen an einer blockierten Front beide Seiten auf begehbaren Raum oder einen möglichen neuen Anschnitt. Reservierungen, Brut und Transportweg bleiben bindend. Es gibt keinen Wurzelverzehr.

[Der Versuch zur Körperkondition](https://academic.oup.com/biolinnean/article/142/4/397/7342048) betrifft gründende Königinnen. Die im Spiel auch später wirksame Vorsorge vor der Eiablage ist eine Annahme. Nach Eikosten und einem Legeintervall Grundumsatz soll die Summe aus Energie und Fett die bisherige Mobilisierungsschwelle noch decken.

## Erkundung der Ackerbohne in Unity

[*Lasius niger* besucht an *Vicia faba* Blattläuse und extraflorale Nektarien](https://pmc.ncbi.nlm.nih.gov/articles/PMC3825118/). Die Erkundung von Verzweigungen und Blattflächen orientiert sich zusätzlich an [Gordons Beobachtungen an *Cephalotes goniodontus*](https://journals.plos.org/plosone/article?id=10.1371/journal.pone.0050472). Die Übertragung auf die Wegameise ist eine Annahme. Im Modell können erfahrene Tiere mit mindestens 55 % Energie und ohne Last seitlich abbiegen. Die Chancen von 8 % am erinnerten Futterplatz und 22 % an anderen Pflanzen sowie 72 % für das Weitersteigen am Knoten sind Spielparameter. Ein Ausflug auf ein leeres Blatt bringt keinen Zucker.

## Larvenwachstum und Reserven beim Schlupf in Unity

Die Brut ruht auf dem jeweils freigelegten Kammerboden. Ein
[Foto einer Kolonie von *Lasius niger*](https://commons.wikimedia.org/wiki/File:Lasius-niger-colony.jpg)
dient als visueller Vergleich für die Nähe der Tiere zur Brut. Die
Verteilung auf zwei Tiefen und die Größe der Lücken zwischen den
Bruttieren sind Modellannahmen. Die Projektion im Querschnitt ändert
weder Kontaktabstände für die Pflege noch die Lage des Geleges.

[Jemielity und Keller, Tabelle 1](https://doi.org/10.1046/j.1365-294X.2003.01838.x)
maßen bei *Lasius niger* Larven und Vorpuppen. Die Arbeiterinnenbrut
der vierten Probe war im Mittel 3,04 ± 0,31 mm lang. Das ist eine
Größenordnung für späte Brut aus Freilandkolonien. Die Außenmaße eines
Seidenkokons und die erste Gründungsbrut wurden damit nicht bestimmt.
[Kramer et al.](https://doi.org/10.1016/j.exger.2016.09.008) fanden
in frühen und späteren Kolonien überlappende Kopfbreiten von im Mittel
1,08 und 1,15 mm. Deshalb bleibt die individuelle Größenvariation
erhalten. Die Größenverhältnisse sind keine Messung der Körperlänge.

Im Modell entsprechen drei volle Fütterungen durch Arbeiterinnen
0,45 Nahrungseinheiten. Bezogen auf diese Versorgung erreicht die
Larve vor der Verpuppung etwa 2,92 mm, der Kokon 3,04 mm. Beide
Längen skalieren mit der späteren Körpergröße. Drei kleinere Mahlzeiten
der Königin ergeben 0,36 Einheiten, rund 2,80 mm Kokonlänge und 80 %
Startenergie. Die Aufnahme weiterer Nahrung endet bei der Verpuppung.
Der gefüllte Anteil der persönlichen Energiereserve beim Schlupf
entspricht dem Verhältnis zur Referenzration, höchstens 100 %.
Der Sozialmagen ist leer. Ein Kokon kann nur einmal schlüpfen.

Die Übernahme von Reserven ist durch den [Insektenfettkörper](https://pmc.ncbi.nlm.nih.gov/articles/PMC3075550/)
motiviert. Verhältnis, Rationen und Energieanteile sind Modellannahmen.
Der Futterwert beschreibt die gesamte Larvenversorgung. Eine Bilanz in
Gramm Fett, Protein und Kohlenhydraten erfordert weitere Messungen.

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
[Toffin et al. (2010)](https://pubmed.ncbi.nlm.nih.gov/20410036/) ·
[Khuong et al. (2016), Abbildungen und Zusatzmaterial](https://pmc.ncbi.nlm.nih.gov/articles/PMC4747701/#app01) ·
[García Ibarra et al. (2024), CT-Querschnitte](https://besjournals.onlinelibrary.wiley.com/doi/full/10.1111/1365-2656.14040)

**Vergleich mit anderen Arten.** Avinery et al. kombinierten Beobachtungen
an Feuerameisen mit einem Modell, in dem häufige Kollisionen Ruhe
unwahrscheinlicher machen. Die Übertragung auf *Lasius niger* ist eine
Approximation. Bei Blattschneiderameisen untersuchten Bruce et al. die
Wahrscheinlichkeit, die Grabfront in unterschiedlich langen Tunneln zu
erreichen. Kleine Gruppen von *Acromyrmex lundi* gruben in langen
Versuchstunneln weniger. Bei den größeren Gruppen war der Unterschied
statistisch nicht signifikant. Die Bewegungsanalyse der Studie verwendete
*Atta colombica*. Zwischenablagen und mehrstufiger Transport sind bei
*Atta vollenweideri* beschrieben und bleiben eine mögliche Erweiterung.
[Avinery et al. (2023)](https://pubmed.ncbi.nlm.nih.gov/37194494/) ·
[Bruce et al. (2019)](https://research.monash.edu/en/publications/the-digging-dynamics-of-ant-tunnels-movement-encounters-and-nest-/) ·
[Pielström und Roces (2013)](https://journals.plos.org/plosone/article?id=10.1371%2Fjournal.pone.0057040)

**Modell und Spielabstraktionen.** Kontaktgedächtnis, Grabermüdung,
Grabstellentreue und der Zusammenhang aus unmittelbarer Zellbelegung und
verfügbaren Wegpunkten sind Regeln der Simulation. Eine bearbeitete
Wand oder sichtbare Nestgenossin ersetzt im Modell aufwendige sensorische
Details. Ein artspezifisches Grabpheromon ist dafür nicht vorausgesetzt.
Empirisch beobachtete Formwechsel aus flachen Versuchsanordnungen
bestimmen keine Winkel, Wegbreiten oder Volumenregeln in der 3D-Welt.
Die CT-Temperaturstudie begründet die Bedeutung der Umwelt, während
Temperatur im aktuellen Grabmodell statisch bleibt. Bodenwiderstand,
Feuchte, Ermüdung und Zeitspannen sind Spielparameter. Ein Ausgangsgefälle
vereinfacht den Transport einer Portion zur Oberfläche.
[Nestbau](NEST_CONSTRUCTION.md)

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

### Nahrungsverteilung und Ruhe in Unity

Bei *Lasius niger* verteilen heimkehrende Sammlerinnen flüssige Nahrung
auch an andere Arbeiterinnen. Die Kontakte sind im Nest räumlich ungleich
verteilt. [Versuch an zuvor ausgehungerten Kolonien](https://pmc.ncbi.nlm.nih.gov/articles/PMC6821819/).
Die gegenläufige Änderung der Kropffüllung während eines Kontakts
ist bei [*Camponotus sanctus* direkt gemessen](https://pmc.ncbi.nlm.nih.gov/articles/PMC4519732/).
Wir übertragen das Prinzip des schrittweisen Flusses auf die Wegameise.
In Unity folgen auf vier Ticks Kontakt im Schacht bis zu vier Schlucke.
Zusammen betragen sie höchstens 46 % der ursprünglichen Zuckerladung.
Jeder Schluck wechselt zwischen den beiden Sozialmägen. Ein voller
Kropf fasst 0,34 Einheiten mal individueller Größenskala. Die Empfängerin
deckt nach Kontaktende oder Abbruch den eigenen Bedarf bis zum Energiewert
0,73. Dazu verwertet sie pro Stoffwechselschritt höchstens 0,0035 Einheiten
mit 80 % Wirkungsgrad, wie eine Sammlerin beim Abstieg. Lehnt die Königin
die Abgabe ab, zieht sich die Arbeiterin mit der Restladung zurück und
kann ihren eigenen Vorrat bis 0,82 Energie ergänzen. Ein leerer Kropf
beendet diese Eigenversorgung auch bei noch bestehendem Bedarf.
Übriger Zucker behält seine Herkunft und kann auf dem Weg zur Königin
erneut weitergereicht werden. Bereits bezahlte Eigenversorgung steht
für die nächste Übergabe nicht mehr zur Verfügung.

Im Versuch mit *L. niger* gaben auch Tiere im Nest ohne eigenen
Sammelgang Nahrung weiter. [Kropffüllung und lokale Regulation](https://elifesciences.org/articles/31730)
motivieren den Kapazitätsbezug über Artgrenzen hinweg. Die Umrechnung,
der Schwellenwert und die Pausen sind Spielannahmen. Die Geberin wartet
90 Ticks ab Kontaktbeginn. Die Empfängerin kann frühestens nach vier
weiteren Ticks selbst anbieten, sobald der eigene Bedarf gedeckt und
ihre frühere Geberpause abgelaufen ist.
Empfangen können bisher nur hungrige, unbeladene Arbeiterinnen auf
dem Weg hinaus. Die Abgabe an die Königin zählt separat.

[Buffin et al.](https://doi.org/10.1007/s00040-010-0133-y) untersuchten
Häufigkeit und Dauer von Mundkontakten bei Arbeiterinnen von *L. niger*.
Für die Königin übertragen wir die zeitlich ausgedehnte Übergabe als
Annahme. Die Geberin erreicht eine ruhende Königin in Kopfreichweite.
Beide richten sich aus und bleiben im Kontakt. Nach vier Kontaktticks
fließt die bei Beginn in den Kropf passende Ration in vier Schritten.
Die Grenze von 46 % unter Arbeiterinnen gilt hier nicht. Bei Unterbrechung
bleibt alles bereits Übertragene im Kropf der Königin und unterliegt
ihrem gewöhnlichen Stoffwechsel. Dauer, Ration und Ausschluss der
gleichzeitigen Eiablage sind Modellregeln, keine Messwerte für Königinnen.
Die bei Arbeiterinnen beschriebenen geöffneten Mandibeln und der direkte
Mundkontakt dienen als Vorlage. Wie hoch die Partnerinnen dazu den Kopf
heben, ergibt sich aus der Geometrie unserer beiden Modelle. Die Höhe
ist keine beobachtete Körperhaltung einer *L. niger*-Königin.
Bei zwei Arbeiterinnen im Schacht teilt die Darstellung den Abstand
der Körperachsen im Verhältnis ihrer Körpergrößen auf. Das Beugen zur
Wand erhält dabei einen gemeinsamen Kontaktpunkt. Die Winkel folgen
der Länge der Modellköpfe. Für diese Winkel fehlen Messwerte der Art.

Eine gesättigte Königin veranlasst die Trägerin, mit Restladung einen
Ruheplatz zu suchen. Sie folgt begehbaren Gängen, berücksichtigt dort
ruhende Tiere und findet über eigene Wegpunkte zurück. Ruhe verbraucht
weniger Energie als Bewegung. Die Richtung dieses Unterschieds stützt
sich auf [Messungen an Camponotus](https://pubmed.ncbi.nlm.nih.gov/15695763/).
Verbrauch, Austauschdauer, Ruhezeiten und Schwellen sind Modellannahmen.

[Weggedächtnis](https://pubmed.ncbi.nlm.nih.gov/22972897/) und
[weniger Markierungen bei viel Gegenverkehr](https://pubmed.ncbi.nlm.nih.gov/23365196/)
sind bei *L. niger* untersucht. Die Simulation fasst den Oberflächenweg
zu einem schmalen Streifen zusammen.
[Mailleux et al. (2000)](https://pubmed.ncbi.nlm.nih.gov/10860533/)
beobachteten bei *L. niger* mit größeren Tropfen mehr markierende
Kundschafterinnen. Unter den markierenden Tieren änderte sich die
Intensität dabei kaum. Für eine individuelle, über Besuche beständige
Mengenschwelle sprechen [weitere Versuche](https://doi.org/10.1016/j.jinsphys.2004.12.001).

In Unity vergleichen Sammlerinnen die Füllung nach dem Abstieg mit
ihrer persönlichen Schwelle von 25 bis 75 % der Kropfkapazität.
Die Streuung ist eine Annahme. Der verbliebene Zucker steht für die
aufgenommene Flüssigkeitsmenge, ohne Unterschiede in der Konzentration.
Beim Überqueren eines neuen Abschnitts von 1 mm gibt die Markiererin
eine Dosis von 0,48 geteilt durch eins plus die Zahl naher Arbeiterinnen
ab. Die noch ungesättigte Kapazität begrenzt den Zuwachs. Die Stärke
sinkt in 550 Ticks auf null. Diese Werte dienen dem Spiel. Die Nähe
ersetzt das Zählen von Begegnungen mit Gegenverkehr.
Am Ausgang kann der Unterschied
zwischen beiden Seiten die Richtung beeinflussen. Erinnerung hat Vorrang,
ein erfolgloser Besuch hemmt die sofortige Rückkehr. Die grüne Anzeige
ist eine Messansicht. Die Wölbung des Hinterleibs folgt der Kropffüllung.
Der Mundtropfen ist nur bei Aufnahme oder Übergabe sichtbar.
Die [Kokons](https://commons.wikimedia.org/wiki/File:Coccons_of_Black_Garden_Ant_Lasius_Niger_9925.jpg)
dienen als Formreferenz. Brutgrößen und Farben sind angenähert.

### Entwicklung und Kokontransport in Unity

Die [claustrale Gründung bei Lasius niger](https://academic.oup.com/biolinnean/article/142/4/397/7342048)
begrenzt die Versorgung der ersten Generation. Die Körpergrößen
[unterschiedlicher Jahrgänge](https://www.rug.nl/research/gelifes/tres/_pdf/kramer_etal_expgerontol_2016.pdf)
überlappen. Im Modell hängt der Größenfaktor einer Arbeiterin von der
Summe ihrer Larvenmahlzeiten ab. Die Königin reicht jeweils höchstens
0,12, eine Arbeiterin bis zu 0,15 aus dem vorhandenen Baustoffvorrat.
Die Werte und die lineare Umrechnung sind Spielparameter. Spätere
Arbeiterinnen können ebenso klein bleiben wie die ersten.

[Okrutniak et al. (2023)](https://doi.org/10.1111/ens.12549)
beschreiben für *Lasius niger* eine über mehrere Tage nachdunkelnde
Kutikula. Die Pigmentierung wächst im Modell unabhängig von der
Bewegungsfreigabe nach 36 Ticks. Als Annäherung verwenden wir 720 Ticks
(drei Tage im Takt der Pflanzen) und 17 Farbstufen von Honiggelb bis
Dunkelbraun. Das ist keine Messreihe zu Härte oder Farbwerten. Die
begattete Königin startet bereits ausgefärbt.

[Retrieval-Versuche an L. niger](https://www.dictionnaire-amoureux-des-fourmis.fr/Publications/1981-Lenoir-Sociobiol.pdf)
belegen die Aufnahme und den Transport von Kokons. Unsere Ortswahl
ist eine Hypothese. Eine Arbeiterin merkt sich bei einem Ruhegang die
Abfolge ihrer Schritte zu einer freien Nische. Neue Abzweigungen auf
diesem Weg ändern die Erinnerung nicht. Ohne dringenden Fütterungsbedarf kann
sie eine nahe, noch junge Puppe aufnehmen. Sie prüft den Gang erneut,
kehrt bei Platzmangel mit dem Kokon zurück und gibt ihn bei Ausfall
am letzten Ort frei. Die junge Arbeiterin schlüpft dort, wo der Kokon
liegt. Zur Orientierung dient die Geometrie des offenen Rückwegs.
Für die Ablage tastet die Trägerin einen kurzen Abschnitt neben ihrem
Weg ab. Die Puppe braucht Platz über die ganze individuelle Länge und
eine Auflage unter beiden Hälften. Die Toleranz von einer Bodenprobe
und die angenommene Höhe sind geometrische Näherungen. Aktive Grabfronten
und belegte Auflagen schließen sich gegenseitig aus. Beim Rücktransport
merkt sich die Trägerin die ursprüngliche Stelle. Diese Kollisionsregeln
sind Modellannahmen.
Die Trägerin prüft auch den lokalen Bodenfeuchteindex. Die Lufttemperatur
ist im ganzen Nest gleich.

**Unterbrochener Transport.** [Lenoir](https://www.dictionnaire-amoureux-des-fourmis.fr/Publications/1981-Lenoir-Sociobiol.pdf)
untersuchte das Eintragen außerhalb des Nests angebotener Brut. Die
Übertragung auf einen unterwegs verlorenen Kokon im Nest ist unsere
Hypothese. Bei Ausfall im Gang sinkt der Kokon auf eine Auflage. Fehlt
Platz in Längsrichtung, prüfen wir die Lage quer oder aufrecht im Schacht.
Dafür kann der Kokon seitlich um bis zu einen Radius verrutschen. Die
Momentaufnahme unterscheidet den abgelegten Kokon anhand seines tatsächlich
zurückgelegten Transportwegs von einem Ei auf dem Boden der Gründungskammer.
Der runde Querschnitt hat einen Radius von 20,5 % der Länge wie
im sichtbaren Hüllenmodell. Das ist eine vereinfachte Kontaktrechnung
ohne Dynamik der Seide. In der Gründungskammer bleibt beim Abbruch die
Auflage am Gelege maßgeblich.

Eine auf dem Hinweg vorbeikommende Arbeiterin kann den Kokon bei freiem
Zugang aus höchstens 2 mm aufnehmen, sofern sie keine Nahrung trägt und
mindestens 32 % Energie hat. Sie folgt ihrem eigenen Rückweg. Bleibt
der Kontakt aus, kann das Tier im Gang schlüpfen. Die Reichweite,
Energiegrenze und sofortige Drehung sind Spielparameter. Wir modellieren
keinen Fernruf und keine aus den Versuchen abgeleitete Rettungsquote.

### Temperaturversuch in Unity

[Urban abiotic stressors drive changes in the foraging activity and
colony growth of the black garden ant Lasius niger](https://pubmed.ncbi.nlm.nih.gov/38242447/)
berichtet unter erhöhter Temperatur sowohl kürzere Entwicklungszeiten
der Brut als auch höhere Sterblichkeit der Arbeiterinnen. Die Effekte
unterschieden sich je nach Herkunft der Kolonie.

Die Simulation trennt drei relative Bedingungen. In „Kühl“ beträgt der
Entwicklungsfaktor 0,59, in „Temperiert“ 1 und in „Hitze“ 1,22. Die
Ernährung bleibt eine eigene Bedingung für die Verpuppung. Nur während
der Hitze besteht für jede lebende Arbeiterin pro Tick ein zusätzliches
Risiko von 1/48000. Der Versuch verwendet einen separaten, vom Saatwert
abhängigen Zufallsstrom. Beim Umschalten endet das Zusatzrisiko sofort.
Aktive Transporte werden wie bei Energieverlust unterbrochen.

Die Parameter zeigen den Zielkonflikt. Sie sind weder Celsiusstufen
noch empirische Mortalitätsraten. Die Simulation überträgt diesen
Effekt weder auf die Königin noch auf die Läuse. Sie unterscheidet keine Stadt- und
Landpopulationen. Entwicklung, Pflanzenwachstum und Verhalten sind
unterschiedlich stark zeitlich komprimiert.

### Ackerbohne und Schwarze Bohnenlaus in Unity

**Empirischer Bezug.** Die Kombination aus *Vicia faba*, *Aphis fabae*
und *Lasius niger* ist in einem
[Versuch zur Betreuung der Läuse](https://doi.org/10.1007/s00442-013-2659-y)
belegt. Die Versuchspflanzen maßen 13,5 ± 1,8 cm. Das ist eine Referenz
für Jungpflanzen. [Collingwood](https://zenodo.org/records/6283850) gibt
3,5–5 mm für Arbeiterinnen und 8–9 mm für Königinnen an. Ungeflügelte
adulte [Schwarze Bohnenläuse](https://ahdb.org.uk/knowledge-library/management-of-the-black-bean-aphid-in-field-beans-and-sugar-beet)
messen 1,5–3 mm. Bei 4 mm pro Arbeiterin entspricht die mittlere
Versuchspflanze etwa 34 Körperlängen, eine 2 mm lange Laus einer halben.

**Form und Nahrungsquellen.** Die [RHS](https://www.rhs.org.uk/plants/105463/vicia-faba/details)
und das [USDA-Pflanzenporträt](https://www.midwestcovercrops.org/wp-content/uploads/2020/07/NRCS_2020_Fava-Bean-Vicia-faba-Plant-Guide.pdf)
dienen als Vorlagen für den kantigen Stängel, paarige Fiederblättchen
und das dunkle extraflorale Nektarium am Nebenblatt. Die Läuse haben
sechs Beine, kurze Fühler und zwei dunkle Hinterleibsröhren.
Adulte sind mattschwarz bis grünlich. Nymphen tragen drei Paar helle Wachsflecken
([INRAE](https://eng-encyclopedie-pucerons.hub.inrae.fr/species/aphids/aphis/a.-fabae)).
Die rötlichere Färbung der Nymphen folgt [UC IPM](https://ipm.ucanr.edu/agriculture/dry-beans/aphids/).
[Honigtau tritt am After aus](https://eng-encyclopedie-pucerons.hub.inrae.fr/aphids-and-their-environment/aphids-and-diptera-cleptotrophobiosis).
Der Tropfen sitzt deshalb hinten zwischen den Röhren. Die Modelle
sind eigene prozedurale Geometrie.

**Im Modell.** Ein Millimeter entspricht 0,075 Welteinheiten.
`BroadBean` wächst an der Spitze je nach Bodenfeuchte und Befall
bis zu einer Stängelhöhe von 122, 135 oder 148 mm. Die linke Pflanze
beginnt ohne Läuse und bleibt als Vergleich frei von Honigtau.
Jede `BlackBeanAphid` hat eine auf der Pflanze eindeutige Identität,
einen Sitzplatz, ein Entwicklungsalter und eine endliche Honigtaumenge.
Nymphen wachsen von 0,85 mm auf 1,9–2,38 mm. Erwachsene können
Jungtiere hervorbringen. Bei anhaltender Trockenheit fallen erst
Sekretion und dann die Läuse selbst aus. Der angezeigte Gesamtvorrat
ist die Summe der einzelnen Tropfen. Nektar stammt aus der Pflanze.

**Temperatur und Nachwuchs.** An Ackerbohnen der Sorte Sevilla
betrug die Zeit bis zur Reife bei konstanten 15, 20, 25 und 30 °C
im Mittel 11,54, 7,70, 5,28 und 7,18 Tage. Die adulte Lebensdauer
sank zwischen den Extremen von 35,6 auf 11,06 Tage. Bei 30 °C
entstanden im Mittel nur 3,61 Nachkommen pro Weibchen
([Demography and Population Projection of Aphis fabae, Tab. 1](https://pubmed.ncbi.nlm.nih.gov/26470285/)).

Auf der Spielfläche zählt jeder Wachstumszyklus bei genügend Saft
anteilig zur aktuellen Lebensstufe. Kühl und heiß orientieren sich
an den Extremwerten, temperiert bleiben sieben Zyklen als Nymphe und
im Mittel 26 als adulte Laus. Ein Wechsel erhält erreichten Fortschritt.
Bei Hitze braucht eine Mutter drei statt eines Zyklus für ein Jungtier.
Die Pflanze lässt höchstens eine Neuansiedlung je Zyklus zu. Pro Mutter
kann nur eine Geburt ausstehen. Das begrenzt die Dichte für die Nahansicht.
Eine erhöhte Nymphensterblichkeit bei Hitze und direkte Temperatureffekte
auf den Saft fehlen. Die Temperaturen sind relative Versuchsbedingungen.

[Fischer et al. (2005), Abb. 1](https://www.eje.cz/pdfs/eje/2005/02/06.pdf)
ermittelten bei *Aphis fabae fabae* an der Ackerbohne rund 55 µg
Honigtau je Tier und Stunde. Auf Rainfarn war die Rate mehr als
doppelt so hoch. Das beschreibt die abgegebene Flüssigkeit über die
Zeit. Eine Einzelportion oder ihre verwertbare Zuckermasse bleibt
damit offen. In einem [Versuch mit zwei Zuckertropfen](https://comptes-rendus.academie-sciences.fr/biologies/articles/10.1016/j.crvi.2008.10.005/)
konnten *Lasius niger* an einer weiteren Quelle nachtrinken und
auch vor vollständiger Füllung umkehren. Die angebotenen 0,7 µl
pro Tropfen stammen aus dem Fütterungsversuch.

[Banks (1958)](https://doi.org/10.1017/S0007485300053979) beobachtete
bei *Aphis fabae* an Ackerbohnen verändertes Ausscheidungsverhalten in
Anwesenheit von *Lasius niger*. Der [Literaturüberblick zu Banks](https://oaktrust.library.tamu.edu/server/api/core/bitstreams/0196297d-63a6-4df1-9629-fc906f9561d3/content#page=16)
beschreibt das Einziehen eines Tropfens bis zum nächsten Kontakt.
Das Modell trennt deshalb den Vorrat der Laus vom dargebotenen Anteil.
In Ruhe bleibt ein Achtel des Volumens sichtbar, also der halbe
Durchmesser. Durch Fühlerkontakt wächst das Angebot über sechs Ticks.
Fehlt der Kontakt, sinkt es binnen höchstens vier Ticks auf den Ruhewert.
Diese Werte dienen der Beobachtbarkeit. Die Fühler lösen keine zusätzliche
Produktion aus. Die Tagessumme hängt weiterhin von Pflanze und Laus ab.

Eine [Nahaufnahme einer sammelnden Schwarzen Wegameise](https://www.warrenphotographic.co.uk/15292-ant-collecting-honeydew-from-aphids)
zeigt die enge Anordnung der Tiere am Stängel. Für die Orientierung
der Füße gibt es [Kletterversuche an Weberameisen](https://doi.org/10.1371/journal.pone.0141269).
Sie untersuchen *Oecophylla smaragdina* auf glatten Flächen.
Der gekrümmte Halt an der Bohne und die seitliche Haltung von bis
zu 26° bei einer zweiten Laus sind geometrische Näherungen für die
Darstellung. Wir simulieren keine Haftkräfte.

Arbeiterinnen untersuchen auf dem Weg nach oben ihre Stängelseite.
Nach acht Kontaktticks trinken sie höchstens die freie Kropfmenge.
Der Rest verbleibt bei der Laus. Mit Teilfüllung können sie weiter
oben eine andere Laus aufsuchen. Bei Erschöpfung, individueller
Sättigung oder am Ende der besiedelten Zone kehren sie um. Nur
ohne Honigtau kommt der Nektar des Nebenblatts noch infrage.
Insektenreste bleiben eine eigene Eiweißquelle am Boden.

**Nektardrüsen der Ackerbohne.** Am Ansatz eines zusammengesetzten
Blatts stehen zwei Nebenblätter mit bis zu zwei dunklen extrafloralen
Nektarien auf der Unterseite. [Versuch an Vicia faba, Abb. 1](https://doi.org/10.1007/s10682-016-9875-y)
beschreibt die Lage und misst Nektar nach drei Tagen an blühenden Pflanzen.
Das liefert keine Tagesrate für unsere Jungpflanzen. Wir zeigen ein aktives
Paar. Ein voller Tropfen misst im Bild rund 1,07 mm, als Kugel etwa
0,64 µl. Der Durchmesser ist eine Größenordnung für die Darstellung.
Die beiden Drüsen teilen sich den bisherigen pflanzlichen Nachschub
hälftig. Jede kann unabhängig geleert werden.

[Fotos und Beschreibung von *Vicia faba*](https://pmc.ncbi.nlm.nih.gov/articles/PMC4614782/)
zeigen die dunkelviolette Färbung und beschreiben mehrere hundert
sekretorische Trichome je Feld. Die Unity-Ansicht nähert die Textur
dieser Drüsenhaare auf dem Nebenblatt an. Die Verteilung der Glanzpunkte,
die Ellipsenform und das Einsinken des Tropfens um 22 % seines Durchmessers
sind grafische Annahmen.

Die [Übersicht zum Mundapparat](https://pmc.ncbi.nlm.nih.gov/articles/PMC10577024/)
beschreibt die Flüssigkeitsaufnahme über den Maxillolabialkomplex.
Die Darstellung führt den Punkt zwischen den Mandibeln an die Flüssigkeit.
Er vertritt den Mundapparat, dessen Einzelteile wir nicht auflösen.
[Messungen an *Oecophylla smaragdina*](https://pubmed.ncbi.nlm.nih.gov/26559941/)
belegen unterschiedliche Belastungen der Beine beim Klettern. Zwei
Vorderfüße am Nebenblatt und vier weitere am Stängel sind eine mögliche
Haltung im Modell, keine gemessene Regel für *Lasius niger*.

[Detrain und Prieur (2014)](https://pubmed.ncbi.nlm.nih.gov/24667145/)
beobachteten bei *Lasius niger* eine Konzentrationsabhängigkeit von
Annahme, Trinkdauer und Aufnahmerate. Im Spiel prüft die Sammlerin
zunächst den Kontakt zur Drüse. Danach nimmt sie in vier Schritten
jeweils höchstens ein Viertel ihrer Kropfkapazität auf. Sinkt die Menge
auf null, bleibt der Kropf beim weiteren Prüfen unverändert. Die Zeit
ist gerafft. Die Zuckerkonzentration wird noch nicht simuliert.
Honigtau bleibt eine einzelne Portion pro erfolgreichem Besuch einer Laus.

**Spielannahmen.** Wachstums- und Sekretionsraten, Haltbarkeit, zehn
mögliche Saugstellen, ein aktives Nebenblattpaar und die zwei
Kletterseiten sind Vereinfachungen. Ein sichtbarer Tropfen fasst
mehrere Ausscheidungen zusammen. Sein Vorrat ist bei guter Versorgung
auf 0,16 × (Länge in mm / 2,38)² begrenzt. Das sind bei der größten
Laus rund 47 % eines Kropfs mit 0,34 Spieleinheiten. Die Rückkehrschwelle
von 62–82 % und die Skalierung mit der Körpergröße sind Annahmen,
für die eine Kalibrierung pro Besuch fehlt. Das Betasten löst keine zusätzliche
Sekretion aus. Schutz vor Feinden, Wirtswechsel und geflügelte Tiere
sind offen. Das Wetterexperiment der Grabaufnahme beeinflusst die
aufgezeichneten Ameisen weiterhin nicht.

### Proteinnahrung und das Experiment „Läuse als Beute“

**Befund.** Bei *Lasius niger* mit Larven wuchsen Kolonien von *Aphis
fabae* langsamer. [Ant Larval Demand Reduces Aphid Colony Growth
Rates](https://nora.nerc.ac.uk/id/eprint/16835/1/N016835JA.pdf)
diskutiert mehrere Erklärungen, darunter höheren Aufwand für Honigtau
und direkte Prädation. Die Studie weist die Ursache nicht eindeutig nach.

**Versuch.** In der Voreinstellung sammeln Arbeiterinnen Honigtau und
nutzen Insektenreste am Boden. Im zuschaltbaren Versuch kann sich eine
Arbeiterin einen Proteinengpass bei pflegebedürftigen Larven merken.
Erst nach acht Kontaktticks an derselben Laus kommt ein Fang infrage.
Nur ein erwachsenes Tier, ausreichend Energie, freie Tragkapazität und
ein passendes Zeitfenster erlauben ihn. Individuenkennungen und Alter
verteilen diese Fenster deterministisch auf fünf Gruppen. Das ist keine
gemessene Fangwahrscheinlichkeit. Die Pflanze verliert genau dieses Tier
mitsamt seinem Tropfen. Die Arbeiterin trägt es als Ganzes zum Nest.
Das Protein der Beute skaliert mit der dritten Potenz der Körperlänge.
Anzahl, Schwellen und Nährwerte sind Versuchsparameter.

Der Parallelversuch in `--verify-colony` vergleicht bei gleichem Wetter
und Saatwert je 128 Bestandsaufnahmen der Pflanzen nach Tick 5400 bis
36000. Mit Fang lagen im Mittel 18,97 bis 19,32 Läuse auf den Pflanzen,
ohne Fang 19,95. Das misst die Belegung der begrenzten Plätze im Spiel.
Eine natürliche Wachstumsrate lässt sich daraus nicht ableiten.

**Fallinsekten.** In einem [Laborversuch mit *Lasius niger*](https://elifesciences.org/articles/45450)
erhielten die Ausgangskolonien wöchentlich *Drosophila*. Die Häufigkeit
natürlicher Funde ist daraus nicht ableitbar. Die bisherige Essigfliege
lieferte fast siebenmal so viel wie eine große Bohnenlaus. Dazu passen
die gemessenen Körpermassen schlecht. In einzelnen Laborversuchen
wogen [Essigfliegen](https://pmc.ncbi.nlm.nih.gov/articles/PMC2931542/)
im Mittel 0,77 bzw. 1,03 mg und [adulte Bohnenläuse](https://pmc.ncbi.nlm.nih.gov/articles/PMC12386711/)
je nach Wirtspflanzenstadium im Mittel 1,31 bis 1,40 mg.

Für den mehrfach besuchten Fund dient daher eine
[Stubenfliege](https://www.uoguelph.ca/nadsfly/FFP/house.htm) als Vorbild.
Sie ist grau mit vier dunklen Thoraxstreifen und gelblichen Flanken.
Eine [Vergleichsmessung an Laborfliegen](https://repository.lib.ncsu.edu/server/api/core/bitstreams/b73f47a3-e0c0-4123-8bd2-155abec34572/content#page=31)
ergab 15,8 mg Frischmasse für *Musca domestica*. Zur Plausibilitätsprüfung
ergibt 0,18 × 15,8 / 1,36 × 0,60 rund 1,25 Einheiten. 0,18 ist der
Spielwert einer großen Laus. Der relative nutzbare Anteil von 60 % ist
eine Schätzung für schwer zugängliches Gewebe. Die Studien messen
weder diesen Anteil noch den Eiweißertrag für Ameisen.

[Lanan](https://pmc.ncbi.nlm.nih.gov/articles/PMC4267257/) beschreibt
bei verschiedenen Ameisen verstreute und gehäufte Beute. Bei *L. niger*
untersuchten [Portha et al.](https://doi.org/10.1016/j.anbehav.2003.10.016)
Tropfen aus Eiweiß- oder Zuckerlösung. Die Anwesenheit von Brut änderte
die anfängliche Trinkentscheidung in diesem Versuch nicht. Ob sich
eine Sammlerin bei der Suche nach fester Beute vom Stängel abwendet,
wurde damit nicht untersucht.

Im Modell erreicht jede Pflanze alle sieben Oberflächentage ein
Fallinsekt. Zwei getrennte Streifen halten je eine Hülle für 14 Tage.
Je Fall ändern sich seitlicher Abstand zum Stängel (6,9–11,1 mm),
Tiefe im Schnitt und Körperachse. Der Saatwert reproduziert die Lage.
Eine suchende Arbeiterin wählt den nächsten freien Zugang zum Hinterleib
innerhalb von 10 mm. Sie kann die Gewebemengen nicht vorab vergleichen.
Bei zuvor an der Brut festgestelltem Eiweißbedarf kann sie den Aufstieg
bis zum Ende der ersten 120 Ticks ihrer Erkundung aufschieben. Unter
48 % Energie darf sie schon früher klettern. Mit höchstens 39 % hat
die Zuckeraufnahme Vorrang. Diese Entfernungen, Zeit und Schwellen sind
Spielannahmen. Jeweils eine Arbeiterin entnimmt am Fund höchstens
ihre Traglast. Je Tag verbleiben 78 % des noch nutzbaren Gewebes.
Die Hülle behält ihre Länge von 6 mm. Der Hinterleib fällt in sieben
sichtbaren Stufen ein. Abstände, Verfall, Aufräumfrist und Verformung
sind Modellannahmen. Einheiten des Eiweißbudgets sind keine Milligramm.

Die [Abbildungen der Oregon State University, insbesondere Abb. 18](https://extension.oregonstate.edu/pub/pnw-770)
ergänzen die Vorlage für *Musca domestica*. Das umgedrehte Tier zeigt
kurze Fühler mit Borste, rötliche Augen, einen Rüssel mit zwei Polstern,
gebogene Flügelader und unterschiedlich gefaltete Beine. Die Faltung
und der Farbverlauf sind zeichnerische Annäherungen.

[Versuche mit *L. niger* auf komplexen Wegen](https://pmc.ncbi.nlm.nih.gov/articles/PMC4784821/)
behandeln Orientierung und Lernen. Für die Bewegung mit einem abgetrennten
Stück Fliege liefern sie keine Schrittfolge. Im Spiel weicht die Sammlerin
nach der Entnahme um 1,4 mm zurück. Beim Wenden in Richtung Fliegenkopf
passiert sie eine Flanke. Auf dem Heimweg berücksichtigt sie auch weitere
Hüllen bis rund 7,3 mm Entfernung. Das sind geometrische Näherungen für
den Platzbedarf von Körper und Last. Es gibt keine feste Umgehungsseite.

### Wurzelsystem der Ackerbohne in Unity

**Beobachtung.** [Belachew et al. (2018), Abb. 2–3 und Tab. 5](https://pmc.ncbi.nlm.nih.gov/articles/PMC5826991/)
vermaßen die Pfahlwurzel und zwei Ordnungen von Seitenwurzeln junger
Ackerbohnen. Im Rhizotron erreichten acht Herkünfte 19 Tage nach
Behandlungsbeginn im Mittel 72 cm Tiefe bei guter Wasserversorgung und
36 cm bei Wassermangel. Das sind Tiefen des Wurzelsystems, keine
Summen aller Wurzellängen. In einem [anderen Versuch, Tab. 1](https://pmc.ncbi.nlm.nih.gov/articles/PMC11436915/)
wurden an Kontrollkeimlingen 14,5 cm Spross- und 7 cm Wurzellänge
gemessen. Die Bedingungen und Messgrößen unterscheiden sich. Ein
festes Verhältnis von Wurzeltiefe zu Pflanzenhöhe lässt sich daraus
nicht ableiten. Als Formreferenz dient ein [Feldfoto mit Maßband](https://static.tygodnik-rolniczy.pl/images/2024/05/20/536397.jpg).
Alle Geometrien und Farben sind selbst erzeugt.

**Simulation.** Jede `BroadBean` besitzt ein `BeanRootSystem`. Ein
kräftiger Wurzelhals verjüngt sich zur Pfahlwurzel. Mit wachsender
Distanz zur Spitze entwickeln sich versetzt Seitenwurzeln, später
feinere Verzweigungen. Ihre dreidimensionalen Ansätze bleiben beim
Wachstum ortsfest. Mehr Seitenwurzeln verbessern bis zur Sättigung
die Wasseraufnahme. Diese beeinflusst Vitalität, weiteres Wachstum,
Nektar und die Versorgung der Läuse. Es gibt je Standort eine gemeinsame
Bodenfeuchte, keine zusätzlichen Wasservorräte in der Tiefe.

**Maßstab und Grenzen.** Der Unity-Versuch zeigt ein begrenztes
Jungpflanzenstadium. Anfangstiefen von rund 10 cm und Endtiefen von
16,5 bis 18,9 cm, Verzweigungswinkel, Dicken, Wasseraufnahme und
Wachstum pro Spieltag sind Spielannahmen. Die Wurzeln reichen über
den rund 5,3 cm tiefen grabbaren Bereich hinaus. `RootSection` projiziert
die räumlichen Wurzelkörper bei Wachstum in das Bodenmaterial. Offene
Gänge lassen den Blick auf die Ameisen frei. Die Pfahlwurzel erhöht den
lokalen Grabwiderstand. Ein Durchbeißen der Wurzel wird nicht simuliert.
Wurzelknöllchen und Stickstofffixierung sind nicht modelliert.

### Standort und Boden in Unity

**Befund.** In den flachen Grabversuchen mit *Lasius niger* änderte
das Substrat die Häufigkeit von Formübergängen im Nest
([Toffin et al. 2010](https://pmc.ncbi.nlm.nih.gov/articles/PMC2982035/)).
Das ergibt keine feste Schachtgeometrie oder optimale Feuchte für eine
einzelne Königin. Bei *Atta vollenweideri* sank die kollektive Grabung
in sehr nassem Ton trotz hoher individueller Leistung
([Pielström und Roces 2014](https://journals.plos.org/plosone/article?id=10.1371/journal.pone.0095658)).
Eine mechanische Verstärkung durch Wurzeln ist in
[Bodenversuchen](https://www.sciencedirect.com/science/article/abs/pii/S0038080620303802)
beschrieben. Wie viele zusätzliche Griffe eine Wegameise an einer
Ackerbohnenwurzel benötigt, ist offen.

**Modell.** Drei Oberflächenwerte stammen aus den Pflanzenstandorten.
Zwischen ihnen wird linear interpoliert, außen gilt der nächste Wert.
Bis 40 mm Tiefe steigt der Anteil des verzögerten Tiefenwerts linear an.
Dieser nähert sich je Wachstumszyklus um 12 % einem gedämpften Ziel
von 0,12 + 0,72 × Oberflächenindex. Das ist ein relativer Index ohne
Wasserbilanz oder Aussage über Luftfeuchte. Der Live-Shader dunkelt
feuchtes Erdreich mit demselben Profil ab.

Die Königin besucht drei Stellen und bevorzugt einen Index nahe 0,56
bei geringer Wurzelbindung. Individuelle Streuung kann die Wahl ändern.
Nahe der räumlichen Pfahlwurzel und bei Feuchtewerten unter 0,24 oder
über 0,87 steigt der Grabaufwand allmählich. Der Zuschlag für Trockenheit
oder Nässe erreicht bei 0,12 bzw. 0,99 sein Maximum. Die Nässegrenze ist eine
Spielvereinfachung für ungünstiges Arbeiten. Auch die Auswahl von
Kokonnischen im Bereich 0,18 bis 0,97 und der Einfluss des Bodens auf
die Hydration nach dem Verschluss sind Hypothesen. Diese Parameter
sind keine gemessenen Vorlieben von *Lasius niger*.

### Gründung und Maßstab in Unity

Für die Unity-Gründung setzen wir 8,5 mm Körperlänge an. Die
[Bestimmungskarte des BUND](https://streuobstwiesen-buendnis-niedersachsen.de/documents/10133/86113/BUND_Bestimmungskarten_Tiere_klein.pdf#page=68)
nennt 8–9 mm. Eine typische Tiefe der allein gegrabenen ersten Kammer
konnten wir nicht belegen. [García Ibarra et al.](https://doi.org/10.1111/1365-2656.14040)
untersuchten 17 junge Kolonien. Am Tag 88 lag das Maximum des relativen
Aushubvolumens bei milder Oberflächentemperatur in 3,69 cm Tiefe.
Dieser Wert dient als Orientierung für die Kammermitte im Spiel.
Die Übertragung auf die Einzelgründung ist eine Modellannahme.

Vom Hinterleibsende bis zur Kopfkapsel misst das Modell je nach
Kopfhaltung rund 0,64 Welteinheiten. Die Kammermitte liegt 440
Rasterabstände unter der Oberfläche (2,75 Einheiten, rund 4,3
Körperlängen). Beim bisherigen Weltmaßstab bleiben das rund 36,7 mm,
der Boden liegt bei 40,1 mm.
Im längeren Gründungsversuch gelten 6,6 Spieleinheiten Fett, 0,00105
Energieverbrauch und 0,00015 Muskelabbau pro Tick vor dem Verschluss.
Die angenommene Umgebungsfeuchte beim Graben liegt bei 0,49.
Diese Spielparameter lassen Zeit für die zusätzlichen Griffe und Wege.

Die laufende Unity-Kolonie verwendet eigene Individuen und dieselben
Oberflächenquellen. Die Königin verbraucht bei Gründung und Aufzucht
Fettreserven und nutzbare Baustoffe aus der Flugmuskulatur. Separate
Zustände für Ei, Larve, Puppe und frisch geschlüpfte Arbeiterin erhalten
die Identität jedes Tiers. Kühlung verlangsamt die Entwicklung.
Die Versorgung der Larve beeinflusst die spätere Körpergröße.
Aushärtung geht der ersten Arbeit voraus. Arbeiterinnen suchen lokal,
merken sich erfolgreiche Standorte und übergeben tatsächlich
aufgenommene Nahrung in der Kammer. Die Königin reagiert auf die Nähe
pflegender Arbeiterinnen. Das Unterstützungssignal fällt mit der Zeit ab.

Die Entwicklungsdauer ist stark komprimiert. Physiologische Schwellen,
Nestfeuchte, Nährstoffumwandlung und Bodengeometrie sind Spielparameter.
Die Gründungskammer entsteht aus einzelnen Erdportionen nach einem kleinen
räumlichen Grabmuster. Arbeiterinnen öffnen den Pfropf und nutzen lokale
Wegpunkte. Die Duftspur beeinflusst die erste Richtung an der Oberfläche.

### Zuckeraufnahme der Königin in Unity

[Zusatzfütterung bei *Lasius niger*](https://academic.oup.com/biolinnean/article/142/4/397/7342048)
belegt einen Zusammenhang zwischen Versorgung und Brutproduktion.
Die Gründung bleibt im Spiel bis zur Öffnung ohne externe Nahrung.
[Tragust et al.](https://elifesciences.org/articles/60287) verfolgten
bei Arbeiterinnen von *Camponotus floridanus* mit Markern die zeitliche
Passage aus dem Kropf in den Mitteldarm. Wir übertragen die Trennung
von Speicherung und Verwertung auf Königin, Sammlerinnen und die
Empfängerinnen im Nest. Die Raten und Energieschwellen sind Spielwerte.

Beim Abstieg und auf dem Rückweg zieht die Sammlerin bei weniger als
46 % Energie vor den Bewegungskosten höchstens 0,0035 Einheiten Zucker
je Tick aus dem Kropf. Eine Einheit ergibt 0,8 Energie. Bei einem
Mundkontakt bleibt die für die Partnerin reservierte Portion unangetastet.
Ein getragenes Insektenstück steht als Energiequelle nicht zur Verfügung.

Die Königin beginnt mit 0,62 Energie. Der Kropf nutzt wie bei den
Arbeiterinnen 0,34 × Körperfaktor, bei der Königin also 0,561 Einheiten.
Er enthält jeweils Nektar oder Honigtau. Pro Tick liefert er nach dem
Grundumsatz höchstens 0,0035 Einheiten Flüssigkeit mit Faktor 0,8
bis zu einem Energiewert von 0,90. Darunter kann bei weniger als 0,60
Energie zusätzlich Fett verbraucht werden. Eiablage, Pflege und Graben
belasten dasselbe Energiekonto. Mit vollem Kropf entspricht der Vorrat
0,90 + 0,561 × 0,8 = 1,3488 Energieeinheiten. Damit bleibt die Größenordnung
des bisherigen gemeinsamen Maximums von 1,35 erhalten. Die Werte und die
schwächere sichtbare Dehnung bei der Königin sind Modellannahmen.

### Körperform von Lasius niger in Unity

[Seiferts Bestimmungsschlüssel](https://bwars.com/sites/default/files/diary_downloads/2561_Seifert%20Lasius%201992.pdf)
beschreibt das hohe Mesosoma der Königin und die Behaarung beider
Formen. Als visuelle Referenzen dienen das
[Profil einer Arbeiterin bei AntWeb](https://commons.wikimedia.org/wiki/File:Lasius_niger_casent0005404_profile_1.jpg)
und die [Makroaufnahme einer Königin mit Arbeiterinnen](https://www.nationalgeographic.com/magazine/article/explore-basic-instincts-black-ant-queen-sex)
von Antcenter. Die Fotos dienen ausschließlich zum Vergleich.

Die flügellose Gründerin hat einen kräftigen, gewölbten Brustabschnitt
mit Flügelnarben, drei Punktaugen zusätzlich zu den seitlichen Facettenaugen,
einen relativ kleinen Kopf und eine breite Gaster. Bei der Arbeiterin
sind der Einschnitt im Rückenprofil und die einzelne Schuppe am
Hinterleibsstiel deutlicher sichtbar. Die Panzerplatten überlappen sich
optisch. Brauntöne an den Gelenken und feine helle Haare brechen das
dunkle Erscheinungsbild auf.

Die Profile, Lichtreflexe und Haardichte sind gestalterische Annäherungen.
Die Antennengeißel und die Fußglieder bewegen sich jeweils gemeinsam.
Körpergröße und Aushärtung stammen weiterhin aus dem individuellen
Simulationszustand. Die sichtbaren Körperteile verändern weder
Grabreichweite noch Durchlassprüfung.

### Nestausbau nach der Gründung in Unity

**Befund bei Lasius niger.** In den Bodensäulen von
[García Ibarra et al.](https://doi.org/10.1111/1365-2656.14040)
änderte sich die maximale Nesttiefe von Tag 7 bis Tag 88 im Gruppenvergleich
nicht signifikant. Einzelne Bauten wuchsen noch in die Tiefe. Die Arbeiterinnen
vergrößerten Kammern und verfüllten teils zuvor geöffnete Bereiche. Im CT unterschieden sich
röhrenförmige Gänge und bauchige Kammern. Die Autoren berichten mittlere
Dicken von 1,68–3,67 mm beziehungsweise 4,41–7,61 mm, bestimmt mit
einbeschriebenen Kugeln. Die Grabaktivität sank nach
Tag 28. Diese Zeiten gelten für das Experiment mit jungen Kolonien.
[Toffin et al.](https://doi.org/10.1073/pnas.0902685106) beobachteten
in flachen Versuchsanordnungen Übergänge von kompakten Hohlräumen zu
verzweigten Strukturen. Die Dichte spielte im Modell eine wichtige Rolle.
Zur Regulation der Nestgröße siehe auch
[Rasse und Deneubourg](https://doi.org/10.1023/A:1011163804217).

**Versuche mit tiefem Boden.** Die [Seitenansichten und Messungen](IBARRA.md)
ergänzen die Dicken um Schachtverlauf, Tiefenverteilung und Breite. In der
Simulation beeinflussen die Neigung des zuletzt benutzten Wegs, der lokale
Widerstand der Seitenwand und die dortige Enge die Arbeit am nächsten
Abschnitt. Weitere Versuche variieren die Bereitschaft zu Seitenarbeit mit dem
zurückgelegten Weg und prüfen kurze Griffe an Verzweigungen. Diese Regeln sind
Hypothesen über individuelles Verhalten. Aus den CT-Bildern lassen sich
weder einzelne Grabentscheidungen noch Wahrscheinlichkeiten ableiten.
Die Luftintervalle zeigen nur den Aushub. Der Versuch bildet das gezielte
Wiederverfüllen oberer Kammern und den Temperaturvergleich der Studie nicht nach.
Gründung und Nestbau verwenden inzwischen dieselben Verhaltenswerte.
Die früheren Vergleichsreihen bleiben über Git reproduzierbar.

**Gründung in der Simulation.** Für eine einzelne Königin leiten wir
aus diesen Versuchen weder eine Sollform noch feste Maße ab. Die Königin
erweitert den Schachtfuß in kurzen Bögen. Reichweite und Neigung der
beiden Flanken variieren pro Gründung. Boden, Decke und seitliche
Reichweite verändern sich auf benachbarten Schnitten allmählich.
Wurzelgewebe begrenzt den Abtrag. Die Form bleibt eine parametrisierte
Annäherung. Das Modell legt die Reihenfolge der Griffe bei der Platzwahl
fest. Erst der tatsächliche Aushub schafft Platz und belastet die
Königin. Die erste Kammer bleibt am Schacht ausgerichtet.

**Ausbau in der Simulation.** Nach der Öffnung konkurriert der Ausbau mit
Brutpflege und Futtertransport. Ausreichend Energie und zwei bis vier
nahe Nestgenossinnen begünstigen je nach Arbeiterin den Aufbruch.
Stärkere lokale Enge verlängert die Suche. Jeder Wegabschnitt verbraucht
einen Teil dieser Reichweite. Ein neuer Vorstoß kann jeden horizontalen
Winkel wählen. Beim freien Vorstoß behält die Arbeiterin Winkel, Neigung
und die genaue Position zwischen den Schritten. Sie prüft den Weg
alle rund 0,22 mm in der Horizontalen. Für Durchlass, Material und
das Wiederfinden benachbarter Tritte verwendet sie weiterhin Rasterzellen.
Drei kurze Schritte entsprechen einer früheren Wegstrecke von rund 0,67 mm.

`FoundingNest` merkt sich benachbarte Tritte und angearbeitete Vertiefungen.
Eine Arbeiterin prüft vor jedem Schritt den Durchlass. Ihre individuelle
Präferenz an Verzweigungen bleibt häufig über mehrere Wege erhalten.
Gelegentlich eröffnet sie eine neue Richtung. Auch Besucherinnen und
Brutträgerinnen folgen diesen lokalen Verbindungen und können den
tatsächlich gegangenen Weg zurücklaufen. Das dauerhaft verfügbare
Weggedächtnis des Bodens ist eine Vereinfachung der lokalen Orientierung.
Ein besonderes Grabpheromon wird nicht vorausgesetzt.

**Kammerbildung hinter einem Engpass.** Bei *Lasius niger* zeigen
[Toffin et al.](https://pmc.ncbi.nlm.nih.gov/articles/PMC2773997/) anfangs
kompakten Aushub und in einem Teil der Versuche später wachsende Ausläufer.
[García Ibarra et al.](https://doi.org/10.1111/1365-2656.14040) unterscheiden
in CT-Daten breitere Kammern und schmalere Gänge. Die [frühere Kammerstudie](NEST_CHAMBERS.md)
testete eine eigene Erklärung dafür. Eine Arbeiterin wendet nach einer
niedrigen Passage verzögert und trifft die Wand einer Öffnung aus wechselnden
Winkeln. Zusätzlich kann sie den ersten Engpass pro Ausflug kurz seitlich
sondieren, wenn beim Aufbruch wenig Verkehr herrschte oder Erde vorausliegt.
Die Verzögerung erhält häufiger den schmalen Hals vor der Erweiterung.
Die konkreten Sinnesreize und Schrittzahlen sind Hypothesen. Der simulierte
zeitliche Verlauf weicht weiterhin von den verzweigenden Labornestern ab.

**Freiraum nach einem Engpass.** [Rasse und Deneubourg](https://doi.org/10.1023/A:1011163804217)
beschreiben bei gleichbleibender Gruppengröße nachlassenden Aushub und
erneutes Graben nach dem Hinzufügen von Arbeiterinnen. Wie ein einzelnes
Tier das Platzangebot bewertet, bleibt offen. Die [frühere Freiraumstudie](NEST_CLEARANCE.md)
prüfte eine Hypothese. Eine Arbeiterin merkt sich für den laufenden Ausflug,
ob sie eine niedrige Passage durchquert hat. Erst danach dämpfen zugleich
hohe und breite Abschnitte ihren Suchantrieb. Die Breite wird quer zur
Ankunftsrichtung geprüft. Die Gründungskammer allein löst den Effekt
beim Aufbruch nicht aus. Die Zahl naher Tiere bestimmt weiterhin die
anfängliche Suchstrecke. Die Schwellen sind Versuchsparameter, keine
empirisch bestimmten Wahrnehmungsgrenzen.

**Frühere Experimente.** Die [ersten Versuche](NEST_STUDY.md) untersuchten
unter anderem die Zahl vorheriger enger Schritte, die Neigung seitlicher
Griffe und die Hemmung an einer Gabelung. Die [Versuche zu Begegnungen](PASSAGE_STUDY.md)
ergänzten die Reaktion auf Verkehr. Die Parameter waren Hypothesen über
individuelles Verhalten. Die Laborversuche kalibrieren weder die
Wahrscheinlichkeiten noch die Suchweite oder die Reaktion auf Bodenwasser.

**Begegnungen im gemeinsamen Modell.** Heute prüft die
Arbeiterin bei der Aufgabenwahl, ob die Verbindung zu nahen
Nestgenossinnen frei ist. Enger Kontakt erhöht vorübergehend die
Aktivierung. Die erste Beobachtung einer Kontaktphase zählt einmal,
auch wenn mehrere Tiere vorbeikommen. Nach einer kontaktfreien Beobachtung
kann ein neuer Kontakt frühestens 20 Ticks nach dem letzten Impuls zählen.
Die Aktivierung ist auf zwei Impulse begrenzt und halbiert sich alle
160 Ticks. Beobachtet wird bei der Aufgabenwahl und an Wegpunkten auf
dem Hinweg. Dies ist eine grobe Annäherung an Berührungen.
[Avinery et al.](https://pmc.ncbi.nlm.nih.gov/articles/PMC10189599/)
untersuchten Feuerameisen in einer flachen Arena. Die Übertragung
des Kontaktmodells auf *Lasius niger* und seine Kopplung an die
seitliche Erweiterung sind Hypothesen.

Auf dem Hinweg tastet die Arbeiterin zusätzlich horizontal quer zur
Laufrichtung beide Seiten ab. In einem niedrigen Gang mit zu vielen
Nachbarinnen kehrt sie um. Sonst kann sie bei seitlicher Enge an der
näheren Wand ansetzen. Größere Tiere empfinden dieselbe Breite als enger.
Mit zunehmendem Raum schwindet dieser Anreiz. Ein seitlicher Griff
reserviert eine reale Arbeitsstelle, kostet Energie, respektiert Wurzeln
und Brut und führt mit seiner Ladung zurück. Er markiert keinen neuen
Durchgang. Ein erfolgreicher Transport begünstigt dieselbe individuelle
Wegpräferenz beim nächsten Ausflug. Das garantiert keine Rückkehr.

Nach einem Griff bleibt am genauen Standpunkt eine zeitlich abklingende
Spur des zuletzt bearbeiteten Randes. Sie kann eine erneute Erweiterung
oder an einer Gabelung die Wahl dieses bekannten Ausgangs begünstigen.
Sie steht für lokal verändertes Erdreich. Die Rückkopplung erfordert
keinen besonderen Botenstoff. Die Dauer und die Gewichtungen sind
Versuchsparameter. Die Messung von Gangachsen und Kammern beeinflusst
keine einzige Grabentscheidung.

**Vom Gang zur Kammer.** Nach längerer Enge können Arbeiterinnen eine
Wand bearbeiten. Öffnet sich der Gang, biegen sie nach wenigen Schritten
häufiger zur Wand ab. Sie arbeiten auch quer zur Laufrichtung und verteilen
die Griffe fächerförmig über Boden, Decke und Flanken. Bei großer freier
Höhe sinkt der Anreiz zum Weiten. Die Reaktion auf Engstellen, die Wahl
der Seite und die Reichweite sind Modellannahmen. Die Versuche mit
flachen Nestern liefern keine Vorgabe für konkrete 3D-Winkel. Für ein
regelmäßiges Achsenkreuz oder ein festes Ellipsoid als typische
Gründungskammer liefern die genannten Arbeiten keinen Beleg.

Am Ende einer Suche reserviert die Arbeiterin Standplatz und Erdfläche,
richtet sich aus und sammelt mehrere kleine Abträge zu einer Ladung.
Sie kehrt über die besuchten Zellen und den Schacht zur Ablage zurück.
Die Portion bleibt beim Verlust der Trägerin an ihrer Position.
Das gilt auch für teilweise gelöste Erde beim Öffnen des Pfropfs.
Eine weitere Arbeiterin kann am verbliebenen Verschluss weitergraben.
Eiablage und Larvenfütterung bleiben in der Gründungskammer.
Arbeiterinnen ruhen auch in Seitengängen und können Kokons in dort
entdeckte Nischen tragen.

**Messung im Volumen.** Die Auswertung sucht außerhalb von 8,33 mm
um die Mitte der Gründungskammer nach einer freien Kugel. Dabei zählen
auch Erweiterungen direkt unter der Königin. Ausgeschlossen sind Zentren,
die von der Gründungskammer durchgehend mit mindestens 1,5 mm Abstand
in allen sechs Achsenrichtungen erreichbar sind. Die größte freie Kugel
jenseits dieser Engstellen wird am feinen Raster geprüft und als Durchmesser
in Einheiten des ursprünglichen Rasters (1/6 mm) ausgegeben.

Die Regression erfasst die Breite nach 36.000 und 60.000 Schritten ab
Gründung. Bei den Starts 17, 42 und 73 erreichte das neue Modell die
frühere Mindestbreite von 25 Einheiten nach 36.000 Schritten nur einmal.
Wir dokumentieren den Rückgang. Nach 60.000 Schritten soll der Median
mindestens 27 Einheiten (etwa 4,5 mm) erreichen. Pro Nest muss die gröbere
Achsenprobe der Anzeige eine Erweiterung erkennen. Sie kann auch bei
unregelmäßigen Wänden anschlagen, in die keine vollständige Kugel passt.
Die [Studienauswertung](EXCAVATION_RESTART.md) segmentiert unabhängig davon
die gesamten Hohlräume bei drei Proben je Millimeter.

Ein solches Maximum ist mit den mittleren Dicken der CT-Studie nur
qualitativ vergleichbar. Als Kontrolle auf das frühere Kreuz messen wir zusätzlich,
welcher Anteil des äußeren Hohlraums höchstens zehn Rasterabstände
(1,67 mm) von einer der beiden horizontalen Achsen entfernt liegt.
Eine einzelne gerade Strecke ist plausibel. Das wiederkehrende Kreuz
mit identischer Ausrichtung über viele Nester war ein Modellfehler.

### Erdportionen und Gangprofil in Unity

**Befunde.** [Toffin et al. (2010)](https://pmc.ncbi.nlm.nih.gov/articles/PMC2982035/)
verglichen den Aushub von *Lasius niger* in körnigem und bindigem Boden.
Die Bodenart beeinflusste den Verlauf der Grabung und die entstehenden
Formen. Bei *Lasius niger* beschreiben
[Khuong et al. (2016)](https://pmc.ncbi.nlm.nih.gov/articles/PMC4747701/)
das Formen, Transportieren und Ablegen von Materialportionen beim Bauen.
Nahaufnahmen von **Feuerameisen** zeigen zwei Techniken. Ein grobes Korn
kann mit den Mandibeln gegriffen und rückwärts herausgezogen werden.
Feine Partikel sammeln und verdichten die Tiere mit Unterstützung von
Vorderbeinen und Fühlern zu einem transportierbaren Klümpchen.
[Monaenkova et al. (2015)](https://doi.org/10.1242/jeb.113795)

**Modellannahmen.** Griff, Ladung und Durchlass haben verschiedene Größen.
Ein stetiges, ortsfestes 3D-Feld liefert Dichte und Körnung auch zwischen
den Materialproben. Der Saatwert der Landschaft bestimmt drei überlagerte
Strukturen mit Abständen von 3,2, 0,85 und 0,24 mm. Zwischen den Stützstellen
interpoliert das Modell kubisch entlang aller drei Achsen. Feuchte und
Wurzelbindung erhöhen lokal den Widerstand. Gröbere Aggregate lassen
mehr Material pro Griff zu, höherer Widerstand verringert die Ausbeute.
Der Unity-Schnitt verwendet dasselbe Feld für Helligkeit und Kornkontrast.
Seine Farbtextur fasst die feinen Schwankungen räumlich zusammen.

Die Volumenbilanz und die Prüfung auf freien Raum verwenden Würfel
mit 0,00625 Welteinheiten bzw. 1/12 mm Kantenlänge. Ein Griff beginnt an einer
zugänglichen Kontaktstelle. Er wächst ausschließlich über gemeinsame
Flächen benachbarter Proben innerhalb der Reichweite der Mandibeln.
Die Richtwerte für den Durchmesser betragen 0,25–0,45 mm bei der Königin
und 0,12–0,30 mm bei Arbeiterinnen vor Skalierung mit der Körpergröße.
Widerstand und Körnung beeinflussen die Größe. Ein Tick fasst mehrere
Griffe in Reichweite zusammen. Eine Ladung kann mehrere Ticks erfordern.
Bei der Wegprüfung begrenzen wir den rechnerischen Zwischenabstand
auf etwa 0,111 mm vor Rundung, der Verhaltenstakt bleibt erhalten.

Teilweise abgelöste Anteile bleiben am Kontakt, bis sie abgeholt werden.
Bis zu 255 von 256 Anteilen können lose an einer noch gesperrten Probe
liegen. Ein Abbruch lässt sie dort zurück. Die Bilanz prüft sowohl
diese Anteile als auch die vollständig entnommenen und verlagerten Proben.
Die Reservierung
berücksichtigt den Körperradius und die Länge des Vorstoßes.
Körpergröße und
freie Tragkapazität begrenzen die Ausbeute. Die Mengen, Abstände und
Rhythmen sind Spielparameter. Eine physikalische Verdichtung einzelner
Körner oder eine artspezifisch kalibrierte Griffgröße ist damit nicht belegt.

Die Königin folgt einer leicht geschwungenen räumlichen Achse.
Der lokale Radius hängt von Bodenwiderstand, Körperfreiheit und Richtung ab.
Wurzelgewebe bleibt erhalten. Der Schacht weitet sich vor der Kammer.
Verschluss und Wiederöffnung verwenden die tatsächlich offenen Zellen.
Sie folgt einem vereinfachten Gründungsmuster und trägt unterschiedlich
große Ladungen ab. Den Pfropf setzt sie mit einem Teil des Aushubs am
Schachthals über der Kammer. Die erste Arbeiterin öffnet ihn von innen.
Arbeiterinnen prüfen auf kurzen, auch schrägen Wegen an jedem Zwischenpunkt
den freien Querschnitt für ihren Körper einschließlich Bewegungsspielraum.
Sie können in eine Vertiefung nachrücken, kleine Mengen zu einer Ladung
sammeln und für einen größeren Körper eine Engstelle nacharbeiten.
Nach der Verfeinerung dürfen sie auch beim Bearbeiten der Wand bis zu
75 % statt 40 % Beladung nachrücken. So bleiben mehrere kleine Griffe
an derselben Flanke möglich.
Die Körperfreiheit wird mit einem gerundeten Volumen geprüft. Beine und
Fühler haben keine eigene Kollisionsprüfung. Die Gangwahl bezieht sich
auf die Erweiterung durch Arbeiterinnen. Der Gründungsschacht und die
Wege zur Versorgung bleiben vereinfacht.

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
