# Nestbau und Nutzung des Baus

## Laufende Unity-Kolonie

Nestbau ist ein eigenes fachliches Konzept. Er umfasst Standortwahl,
Gründung, Verschluss, Wiederöffnung und wiederholten Ausbau bei laufender
Nutzung. Die Kolonie braucht dazu keine Instanz, die einen Bauplan verteilt.

| Zuständigkeit | Kennt und verändert | Beziehung zu anderen Konzepten |
|---|---|---|
| `FoundingSiteSearch` | Besuchte Stellen und bisher beste Bewertung | Die Königin kehrt nach dem Abtasten zum bevorzugten Ort zurück. |
| `NestSoil` | Lokales Wasserprofil und Widerstand am Griffpunkt | Liest Standortfeuchte und Pfahlwurzelgeometrie der Ackerbohnen. |
| `FoundingNest` | Freiraum, reservierte Arbeitsstellen, Pfropf, Aushub und Ablage | Das gleiche Raster bestimmt Begehbarkeit und sichtbare Öffnungen. |
| `SoilFace` | Verbleibende Proben der Grabfront, Griffgröße und Widerstand | Eine Portion kann mehrere Griffe erfordern. |
| `ExcavationActivity` | Individuelle Aktivierung | Ein anhaltender Kontakt löst nur einen Impuls aus. |
| `ExcavationPerception` | Nachbarinnen und direkte Kontakte | Eine geschlossene Wand unterbricht die Wahrnehmung. |
| `ExcavationRules` | Bereitschaft, Suchaufwand, Verbreiterung und Neigung | Dieselben Regeln gelten in Gründung und Versuch. |
| `ExcavationMemory` | Ein erfolgreicher Weg und schwindendes Vertrauen | Die Arbeiterin prüft den Weg erneut. |
| `NestExpansion` | Individuelle Suchrichtung, Weg, Ladung und Erholung | Nachbarschaft, Energie, Körpergröße und lokale Engstellen beeinflussen die Arbeit. |
| `ChamberVisit` | Erkundete Richtung und Rückweg | Ruheplätze und Kokonablage nutzen tatsächlich entstandene Hohlräume. |

Eine begonnene Grabung schließt überlappende Auflagen für den
Kokontransport aus. Umgekehrt prüft das Nest beim Reservieren einer
Grabfront, ob die geplanten Griffe ruhende Brut unterhöhlen würden.
So begrenzt die tatsächliche Nutzung den weiteren Ausbau.

Die Gründerin bearbeitet einen unregelmäßigen Schacht und die erste Kammer.
Nach der Öffnung wachsen die Wege in allen drei Raumrichtungen durch
individuelle Arbeit. Die 240 mm tiefe Bodensäule wird mit zwölf Proben je
Millimeter abgetastet. Beim Drehen der Ansicht ändert sich nur der sichtbare
Schnitt. Für Messungen verwenden wir das Luftvolumen des gesamten Baus.

[Einheitliches Modell und Messung](EXCAVATION_RESTART.md) ·
[Biologie und Annahmen](BIOLOGY.md#standort-und-boden-in-unity) ·
[Zusammenspiel](UNITY_REALISM.md) · [Bedienung](../unity/README.md)

# Nestbau durch Arbeiterinnen im Godot-Prototyp

## Ausgangspunkt

Vor diesem Inkrement reagierten Arbeiterinnen bereits auf Zellbelegung und
vorhandene Grabspuren. Der Materialkreislauf war vollständig. Kontakte
hatten kein Gedächtnis, die nächste Tätigkeit begann ohne Erinnerung an
die vorige Grabstelle und mehrere Arbeiterinnen konnten sich am selben
Arbeitsplatz mit derselben Erdfläche befassen.

## Domäne

Nach der Nestöffnung schätzen Arbeiterinnen Enge über die Belegung lokal
verbundener Wegpunkte und den freien Raum in ihrer Umgebung ab. Ein kurzer
Körperkontakt in der kontinuierlichen 3D-Position erhöht die individuelle
Aktivierung. Erst nach beobachteter Trennung kann wieder ein neuer Kontakt
zählen. Die Wahrnehmung tastet versetzt alle vier Ticks die eigene und
direkt benachbarte horizontale Zellen ab. Sie prüft höchstens sechs
Nachbarinnen pro Zelle. Aktivierung klingt bei ausbleibenden Begegnungen
ab, in Ruhe schneller. Das Lösen von Erde kostet Energie und erhöht
vorübergehend die Grabermüdung. Brutpflege, Futteraufnahme und
Futterübergabe haben bei einer frei entscheidenden Arbeiterin Vorrang.

Die Ameise wählt aus angrenzenden, bearbeitbaren Erdflächen. Eine belegte
Arbeitsposition oder Erdfläche ist bis zur Aufnahme der Portion gesperrt.
Andere Arbeiterinnen können ausweichen oder weiter erkunden. Bearbeitete
Flächen und laufende Arbeit verstärken die Motivation begrenzt und lokal.
Die Wandform kann eine Fortsetzung in festes Erdreich begünstigen. Wo bereits
mehrere Seiten offen sind, hat ein weiterer Schnitt geringere Priorität.
Körpergröße beeinflusst die Schwierigkeit eines Arbeitsplatzes mit wenig
Raum. Unterschiedliche Reaktionsschwellen und eine deterministisch variierte
Rangfolge lassen Raum für verschiedene Grabstellen.

Nach einer erfolgreichen Ablage erinnert sich eine Arbeiterin zeitweise
an den Weg und die Arbeitsfläche. Die Rückkehr folgt bekannten benachbarten
Wegpunkten, wenn die Reserven ausreichen und kein dringenderes Ziel erkannt
wird. Auch eine bekannte Stelle wird vor der nächsten Grabung neu bewertet.
Mehr Platz und ausbleibende Begegnungen können eine Front auslaufen lassen.
Koloniegröße und Bodenbilanz dienen der Beobachtung und den Tests.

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
wirksame Faktor ist `0.5`, jede Arbeitsphase dauert mindestens zwei Ticks, damit der Zustandswechsel sichtbar bleibt.
Der Transport dazwischen hat seine eigene Laufgeschwindigkeit.
Vorhandene Gänge bleiben beim Laden erhalten. Geladene Arbeitsphasen
behalten die gespeicherten Restticks. Der neue
Faktor greift beim nächsten Phasenwechsel. Kontaktreaktion, soziale
Verstärkung und Grabstellentreue stehen in derselben Konfiguration.
Der Speicherzustand enthält Aktivierung, Kontaktphase, Ermüdung und
Grabgedächtnis. Ältere Dateien ohne diese Felder laden mit neutralen
Werten. Alte gleichzeitig belegte Arbeitsplätze werden beim Laden für
weitere Ansprüche gesperrt, bis die gespeicherten Grabhandlungen enden.

## Darstellung und Bedienung

Die Kamera blickt seitlich in den volumetrischen 3D-Bau. Die gewählte
Schnitttiefe zeigt auch Grabungen quer zu dieser Ansicht. Der Adapter
leitet Ausrichtung, Antennen, Vorderbeine, Mandibeln, Aufnehmen und
Abladen aus dem beobachteten Arbeitszustand ab. Die Größe und Farbe einer
Erdportion folgen der gemessenen Ladung. Oberirdische Haufen zeigen
tatsächlich abgelegte Erde. Die Analyseansicht zeigt Arbeitsphase,
Aktivierung, Grabmotivation, Ablehnungs- und Abbruchgründe, erinnerte
Grabstelle sowie den Aushub des letzten vollständigen 120-Tick-Fensters.
Die Beobachtungen sind eine Stichprobe der letzten Entscheidungen. `godot --path . -- --earthworks-demo` springt reproduzierbar zu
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

`godot --headless --path . --script res://tests/domain/nest_earthworks_test.gd`
prüft die Materialbilanz, exklusiv belegte Arbeitsplätze, individuelle
Kontaktreaktion und lokale Platzregulation. Das Experiment vergleicht je
drei reguläre Gründungen mit je einer Kontrollreihe ohne Kontaktaktivierung,
soziale Verstärkung oder Grabstellentreue. Gemessen werden kumulativer
Aushub, geöffnete Zellen, laterale Reichweite und durch intaktes Erdreich
getrennte Gangarme. Die Zeitfenster und Grenzwerte sind Testkriterien
für die Simulation. Die Messreihe kalibriert keine realen Grabzeiten.

| Seed | Aushub bis Tick 4.500 / 6.750 / 9.000 | Zellen vorher → jetzt | Seitliche Reichweite vorher → jetzt | Getrennte Gangspalten jetzt |
| --- | --- | --- | --- | --- |
| 17 | 101 / 194 / 202 | 17 → 24 | 4 → 8 | 2 |
| 42 | 65 / 133 / 158 | 17 → 18 | 4 → 5 | 3 |
| 73 | 84 / 152 / 152 | 13 → 18 | 4 → 5 | 3 |

Die seitliche Reichweite ist der größte Abstand zur Kammermitte entlang
der X-Achse in Rasterzellen. Eine getrennte Gangspalte zählt, wenn in
der vorderen und hinteren Grabebene je ein Gang geöffnet wurde und
die Zelle dazwischen fest bleibt. Im letzten der beiden gleich langen
Messfenster ging der Aushub bei allen drei Seeds zurück. Im
Kontrollvergleich ohne Grabstellentreue erreichten alle drei Läufe nur
drei Zellen seitliche Reichweite. Ohne soziale Verstärkung fiel der
Aushub in diesen Läufen niedriger aus. Das Abschalten der
Kontaktaktivierung hatte je nach Seed unterschiedliche Auswirkungen.
Die Ergebnisse gelten für die konfigurierte flache Gründung und die
getesteten Seeds.

## Vergleichsläufe

Der Headless-Versuch startet pro Seed dieselbe Gründung mit regulärer
Grabstellentreue und als Kontrolle mit Grabstellentreue 0. Er schreibt
pro Lauf eine JSON-Zeile mit Seed, Grabparametern und drei Messfenstern.

```sh
godot --headless --path . --script res://tests/benchmarks/formicarium_experiment.gd -- --build=lokaler-buildstand
```

Der Aushub wird je Messfenster angegeben, die Ablage als bisherige Summe.
Die seitliche Reichweite ist der Abstand der am weitesten entfernten
geöffneten Zelle vom Depot entlang der X-Achse. Die Werte sind
Simulationsergebnisse in Rasterzellen und Materialeinheiten. Im Spiel
lassen sich die Einzelhandlungen über **Grabdemo**, **Einzeltick** und
Antippen einer Arbeiterin beobachten.
