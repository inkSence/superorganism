# Nestbau durch Arbeiterinnen

## Ausgangspunkt

Im bisherigen regulären Spiel öffnete die erste Arbeiterin den Gründungspfropf.
Der weitere Aushub erforderte eine Markierung durch den Spieler und endete
nach zwei vorgegebenen Zellen. Die Arbeiterinnen transportierten die beim
Öffnen gewonnene Erde zum Futterdepot. In einem Lauf über 9.000 Ticks
wuchsen die Kolonien mit Seeds 17, 42 und 73 auf 20, 20 und 17 Arbeiterinnen.
Alle drei Läufe blieben ohne zusätzlichen Ausbau.

## Domäne

Nach der Öffnung des Nesteingangs reagieren einzelne Arbeiterinnen auf
Platzmangel an erreichbaren Erdflächen. Sie vergleichen den freien Raum in
ihrer unmittelbaren Umgebung mit Kontakten zu Nestgenossinnen. Eine laufende
Grabung verstärkt den lokalen Reiz begrenzt. Individuelle Reaktionsschwellen,
Reserven und konkurrierende Nahrungssuche und Brutpflege bestimmen, wer
darauf reagiert. Mehr Platz schwächt den Reiz. Koloniegröße und Bodenbilanz
sind Messgrößen für Beobachtung und Tests.

Teilweise gelöste Grabfronten bleiben als lokaler Reiz bestehen. An neu
freigelegten Stellen bevorzugen Arbeiterinnen geschlossenes Erdreich,
in das hinein ein Gang weiterwachsen kann. Eine geeignete Grabfront am
benachbarten Wegpunkt kann die nächste Bewegung auslösen, wenn dort noch
genügend Reiz besteht und kein wahrgenommenes Futterziel Vorrang hat.
So können getrennte Äste aus derselben Kammer entstehen.

Eine Arbeiterin untersucht die Erdfläche, richtet sich aus, löst eine
Erdportion, nimmt sie auf und trägt sie nach oben. Unterwegs orientiert
sie sich an einem modellierten lokalen Ausgangsgefälle. Am Ausgang sucht
sie seitlich eine Ablage mit Kontakt zum Boden. Vorhandene Haufen machen
nahe Stellen attraktiver. Brutplätze und der Eingang bleiben frei.
Bereits gelöste Portionen können nach einem Abbruch von einer anderen
Arbeiterin aufgenommen werden.

Das Erdvolumen verwendet feste, gelöste, getragene und abgelagerte
Masseneinheiten. Materialtyp, Feuchte und Kohäsion bestimmen den
Widerstand. Körperbau und Energie begrenzen Portion und Aufwand.
Liegt der Widerstand nahe an der Kraftgrenze einer Arbeiterin, löst sie
kleinere Portionen. Harte Erde kann den Ausbau dadurch bremsen.
Die Domäne öffnet eine Zelle erst bei ausreichendem Abtrag und prüft die
Begehbarkeit weiterhin über das räumliche Modell. Ein Spielstand erfasst
Teilabtrag, offene Zellen, Haufen und individuelle Handlungszustände.
Die erste Gründungskammer und ihre Öffnung verwenden weiterhin den
festgelegten Gründungsablauf. Die nachfolgende Erweiterung findet an
vor Ort entdeckten Flächen statt.

Neue Grabstellen der Arbeiterinnen reichen in Bildtiefe höchstens eine
Rasterzelle vor und hinter die Gründungskammer. Im Standardbau umfasst
der Korridor `z = 5–7`. `EXCAVATION_DEPTH_RADIUS` und `EARTHWORK_SPEED`
stehen in [construction_settings.gd](../src/application/config/construction_settings.gd).
`EARTHWORK_SPEED` verkürzt die Dauer von Untersuchen, Abstützen, Graben,
Aufnehmen und Abladen. Der Faktor `2.0` halbiert diese Zeiten, auf ganze
Ticks aufgerundet. `1.0` entspricht dem ursprünglichen Tempo. Der kleinste
wirksame Faktor ist `0.5`, jede Arbeitsphase dauert mindestens einen Tick.
Der Transport dazwischen hat seine eigene Laufgeschwindigkeit.
Vorhandene Gänge bleiben beim Laden erhalten. Geladene Arbeitsphasen
behalten die gespeicherten Restticks. Der neue
Faktor greift beim nächsten Phasenwechsel.

## Darstellung und Bedienung

Die Kamera blickt seitlich in den volumetrischen 3D-Bau. Die gewählte
Schnitttiefe zeigt auch Grabungen quer zu dieser Ansicht. Der Adapter
leitet Ausrichtung, Antennen, Vorderbeine, Mandibeln, Aufnehmen und
Abladen aus dem beobachteten Arbeitszustand ab. Die Größe und Farbe einer
Erdportion folgen der gemessenen Ladung. Oberirdische Haufen zeigen
tatsächlich abgelegte Erde. Die Analyseansicht zeigt Arbeitsphase,
Platzdruck und Materialfluss. `godot --path . -- --earthworks-demo` springt reproduzierbar zu
einer Grabstelle, die sich im Seitenschnitt beobachten lässt.

Das vorhandene Block-Meshing kann bearbeitete Flächen lokal nachführen.
Ein geglätteter 3D-Volumenalgorithmus wäre erst bei nachgewiesenem Bedarf
sinnvoll. Die Darstellung darf weder einen Durchgang vorzeitig öffnen
noch eine begehbare Verbindung scheinbar verschließen.

## Umfang

Der erste Ausbau konzentriert sich auf erreichbare Seitenwände am unteren
Nestniveau. Material landet auf dem Boden, wo es bestehende Wege frei
lässt. Mehrstufige Übergabe, aktive Reparaturen und frei tragende
Überbauten bleiben mögliche Erweiterungen. Biologische Belege und die
Grenzen der Modellübertragung stehen unter [Biologie](BIOLOGY.md).

## Akzeptanz

`nest_earthworks_test.gd` führt natürliche Gründungen mit Seeds 17, 42
und 73 aus. Kontrollierte Szenarien prüfen den Unterschied zwischen
engen und geräumigen Kammern sowie konkurrierende Arbeitsabläufe.
Im Spiel lässt sich verfolgen, wie eine bearbeitete Wand zuerst eine
Vertiefung und erst nach vollständigem Abtrag einen Durchgang erhält.
Die Grabsequenz ist in [Entwicklungsstand](DEVELOPMENT_STATUS.md)
mit den tatsächlich ausgeführten Prüfungen verknüpft.
