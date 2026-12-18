# Realitätsprüfung der laufenden Unity-Kolonie

Geprüft wurde **Kolonie live** im Unity-Versuch auf Linux. Die
Grabaufnahme spielt einen früheren Lauf ab. Für Versuche zu Verhalten
und Ernährung ist die laufende Kolonie maßgeblich. Godot bleibt von
diesen Änderungen unberührt. Die [biologischen Quellen](BIOLOGY.md)
und die [Bedienung](../unity/README.md) ergänzen diese Übersicht.

## Was die Modelle erklären

| Konzept | Verhalten und sichtbare Folge | Grenze der Aussage |
|---|---|---|
| Gründung | Eine begattete Königin gräbt, transportiert Erde, verschließt den Zugang und zehrt von Fett und Flugmuskulatur. | Die Standortsuche wählt zwischen drei Positionen. Tiefe und Form der ersten Kammer sind angenähert. Ein lokaler Standortvergleich fehlt. |
| Königin und Arbeitsteilung | Pflege in der Nähe senkt die eigene Fütterungsfrequenz der Königin. Beim Entfernen der Arbeiterinnen fällt die Unterstützung wieder ab. | Eine abklingende Größe ersetzt unbekannte soziale Signale. Die Begrenzung auf zwölf gleichzeitige Bruttiere ist eine Spielregel. |
| Körper und Bewegung | Gestalt, Körpergröße und Bewegungen unterscheiden Königin und Arbeiterinnen. Jüngere Tiere härten vor Beginn der Arbeit aus. Die Tiere wenden sich Futter und Partnerinnen zu. | Im engen Schacht können Körper und Beine einander durchdringen. Die Gliedmaßen haben keine einzeln simulierten Kontaktkräfte. |
| Brut | Ei, wachsende Larve und Kokon sind getrennt erkennbar. Die individuelle Ernährung verändert die spätere Größe. | Die Mahlzeiten und die Größenskala sind angenähert. Der Schlupf startet noch mit einem festen Energievorrat. |
| Bruttransport und Ruhe | Auf Ruhegängen entdeckte Nischen können später Kokons aufnehmen. Die Trägerin prüft den Platz erneut. Das Jungtier schlüpft dort und nutzt den offenen Rückweg. | Die Wahl richtet sich nach Zugänglichkeit, Belegung und Bodenauflage. Mikroklima, Umsetzen von Larven und gemeinsames Sortieren fehlen. |
| Erdreich und Nest | Die Königin und die Arbeiterinnen entfernen einzelne Portionen. Standplatz, Durchlass und bereits freigelegter Raum begrenzen die Grabung. Schacht, Kammern, Ladungen und Haufen zeigen dieselbe Materialbilanz. | Der Ausbau nach der Gründung nutzt die mittlere Ebene des schmalen 3D-Rasters. Die Kammermessung erfasst einen Schnitt. Eine Flächenmessung ersetzt keine Volumentomographie. |
| Navigation und Rekrutierung | Frühere Erfahrungen und lokale Duftstärken am Ausgang beeinflussen die Suche. Gegenverkehr dämpft die Markierung. Die Spur lässt sich einblenden. | Die Spur liegt auf einem Oberflächenstreifen. Die Wege im Nest verwenden vereinfachte Wegpunkte. |
| Versorgung | Arbeiterinnen nehmen Zucker auf und geben Teilmengen im Schacht oder an die Königin ab. Die Traglast wird sichtbar. | Der Tropfen an den Mandibeln veranschaulicht auch intern transportierten Zucker. Eiweiß wird nach der Rückgabe gemeinsam bilanziert. Eine geschlossene Stoffbilanz der gesamten Kolonie fehlt. |
| Tierische Nahrung | Eine Essigfliege am Boden wird mit der Entnahme kleiner. Erbeutete Blattläuse bleiben beim Abstieg sichtbar. | Regelmäßig eintreffende Insektenreste sind ein externer Eintrag. Gelegentliche Jagd auf Läuse ist eine abschaltbare Hypothese und anfangs aus. |
| Ackerbohne und Wurzeln | Feuchte, Wurzelaufnahme und Befall beeinflussen die Pflanze. Verzweigte Wurzeln, Nebenblätter und extrafloraler Nektar sind sichtbar. | Die Wurzeln reichen über das bearbeitbare Erdvolumen hinaus. Sie bilden bisher kein Hindernis für Mandibeln und Tunnel. |
| Schwarze Bohnenlaus | Jede Laus wächst an einem Sitzplatz, kann Nachwuchs erzeugen und liefert einen endlichen Tropfen. Die linke Pflanze dient als Vergleich ohne Befall. | Zehn Sitzplätze je Pflanze, feste Kletterseiten und keine Ausbreitung auf neue Wirte begrenzen die Aussage über Populationswachstum. |
| Wasser und Temperatur | Trockenheit verändert Pflanzen und Zuckernachschub. Kühle verzögert den Schlupf. Hitze beschleunigt ihn und bringt ein zusätzliches Risiko für Arbeiterinnen. | Die Nestfeuchte benutzt die mittlere Pflanze als Näherung. Die Temperatur ist räumlich einheitlich. Es gibt keine kalibrierte Umrechnung von Ticks in Lebenstage. |

## Überprüfung wiederholen

1. Im [Linux-Player](../unity/README.md) mit Saatwert 42, Wechselwetter
   und temperierter Umgebung starten. **Kammer** und **Brut folgen**
   zeigen ab dem Verschluss das erste Gelege. Bei Tick 5400 auf 1×
   wechseln und zwischen **Blattläuse** und **Königin** vergleichen.
2. **Nestbau** und später **Brut folgen** bis etwa Tick 36000 ansehen.
   Eine Trägerin kann erfolglos zurückkehren. Bei anderen Saatwerten
   können die Kammern leer bleiben.
3. Pro Neustart nur eine Größe ändern. Bei **Hitze** den ersten Schlupf
   und die Verluste vergleichen. Bei **Läuse als Beute** den Bestand über
   viele Wachstumszyklen und die Zahl der Fänge getrennt betrachten.
4. `--verify-colony` prüft die fachlichen Zusammenhänge.
   `--capture-colony` erzeugt Aufnahmen für die Sichtkontrolle. Diese
   prüfen keine Pixel automatisch. Ergebnisse und ältere Vergleichsläufe
   stehen im [Entwicklungsstand](DEVELOPMENT_STATUS.md).

## Nächste Prüfung

Die wichtigste offene Verbindung zwischen den Modellen ist die lokale
Nestumgebung. Die Königin orientiert sich beim Graben noch an einer
vorgegebenen Gründungstiefe. Die Wurzeln beeinflussen zwar den Wasserhaushalt
der Pflanze, aber keine Grabstelle. Für einen isolierten Versuch bieten sich
zwei gleich gut erreichbare Kammern mit unterschiedlichen Feuchteverläufen
an. Erst die räumliche Verteilung messen, dann die Feuchte tauschen und
beobachten, welche Kokons erneut bewegt werden. Die Vorzugsbereiche von
*Lasius niger* sind dafür noch zu klären. Hinweise zur temperaturabhängigen
Brutverlagerung [bei anderen Arten und gemischten Artengruppen](https://link.springer.com/article/10.1186/s12983-021-00429-6)
liefern dafür keine artspezifische Schwelle.
