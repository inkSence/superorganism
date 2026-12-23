# Entwicklungsstand

## Aktuelle Entwicklung · Unity 6 und URP

### Wählbares Grabverhalten nach CT-Nestern · 23.12.2026

Im Experimentmenü stehen **Bisher**, **Naturnah A** und **Naturnah B** zur Wahl.
[Kennzahlen, Vergleichsmaß, Suche und Grenzen](NEST_MATCH.md) ·
[Entscheidung](adr/0011-selectable-digging-behaviors.md).

- Auf zehn unbenutzten Starts sinkt der Abstand zu echten Nestern von 1,36 auf
  0,98, die Tiefe steigt von 71 auf 119 und 114 mm (Vorbild 148 mm).
- **Zielkonflikt** · Nach 60.000 Ticks leben im Mittel 18 und 19 statt 47
  Arbeiterinnen. Standard bleibt deshalb das bisherige Verhalten.
- Die bisherigen Verläufe sind unverändert. Geprüft über 60.000 Ticks mit den
  Saatwerten 101 und 211 gegen den Stand vor der Änderung.
- `digging-behaviors`, `niches`, `gallery-transport 49` und 37 Python-Tests bestanden.
  Windows-Build über Unity, Auswahl, Zurücksetzen und Lesezeichen im Spieler geprüft.
- **Offene Regressionen** · Unter Windows mit .NET 10 brechen `experiment`
  (Saat 42, getrennte Kammer bis +60.000) und `colony` (Saat 17, 99,4 %
  Achsenanteil) ab. Beide Meldungen treten auch ohne diese Änderung auf. Die
  Prüfungen in `experiment` nach der Abbruchstelle bestehen einzeln.
- Als Nächstes den Rückgang der Kolonien untersuchen, danach breitere Nester
  und größere Kammern.

### Einstieg in die Simulation · 23.12.2026

Die [README](../README.md) beschreibt den Start der eingecheckten
Unity-Szene und zeigt den Nestbau bei Saat 42 nach +15.000 Ticks.
Die [Bedienungsanleitung](../unity/README.md) trennt die Live-Simulation
vom historischen Vergleichsbuild. Nur dieser erzeugt die optionale
Grabaufnahme mit Godot. Die Lauffähigkeit des früheren Godot-Prototyps
ist ungeprüft. Der Editorstart aus einem frischen Klon steht noch aus.
Der dokumentierte .NET-Aufruf `experiment` bestand mit den Saatwerten
17, 42 und 73 für alle fünf Einstiege. Die 35 Links beider READMEs und
die direkten Szenenreferenzen im Git-Stand wurden geprüft.

### Nestbau · Standard ab 23.12.2026

**Versuch 5** gilt für neue Gründungen und den Einstieg Nestbau.
[Auswahl und Einschränkungen](EXCAVATION_RESTART.md) ·
[Artkonfiguration](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs).
Der Formvergleich hat auf Wunsch Vorrang vor der Häufigkeit getrennter Kammern.
Bei der früheren Nachprüfung erreichte Versuch 5 im Schnitt 76,8 mm Tiefe,
Versuch 4 erreichte 68,4 mm. Die Kennung 0 im Testtreiber folgt jetzt Versuch 5.

- .NET `experiment` mit fünf Einstiegen, 32 Python-Tests und Unity-Linux-Build
  bestanden. Spieler über `./build/unity/linux/Superorganism.x86_64` bei
  +15.000 aus zwei Richtungen geprüft. Vier Wiederholungen mit je 60.000
  Schritten stimmen in Geometrie und Messwerten mit Versuch 5 überein.
- **Offene Regression** · `colony` stoppt bei Saat 17 nach 36.000 Ticks
  wegen 87,0 % Achsenanteil. Bei Tick 60.000 fällt er auf 12,2 %.
  Die getrennte Nachmessung verfehlt auch das Kammerziel im Median.
  Testgrenzen unverändert. [Messwerte und Einordnung](EXCAVATION_RESTART.md#regression-mit-versuch-5).
  Als Nächstes zeitweilige Achsenbindung und Engstellen vor Kammern untersuchen.

### Neustart Nestbau · historischer Stand mit Versuch 4

[Arbeitsplan und Abnahme](EXCAVATION_RESTART.md). Ausgangsstand `0f6c298`, Vergleichsreihen mit eigenen lokalen Nummern.

Lokale Aktivierung, Verkehr, Freiraum, Arbeit an Gabelungen, substratabhängige
Seitenarbeit und vergängliches Gedächtnis arbeiten im selben Modell.

**Experiment → Nestbau → Vorbereiten** verwendet dieselben Regeln wie die
Gründung. Die [Artkonfiguration](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs)
entspricht Versuch 4 der neuen Studie. Nummern bleiben in den Tests.
[Profile der vier Kontrollstarts](excavation/profiles.png) und
[Einzelmessungen und Reproduktion](EXCAVATION_RESTART.md#daten-und-reproduktion).

- 88 Läufe bis +60.000, 5,28 Millionen geprüfte Erdbilanzen, 24 Kontaktversuche.
  32 Python-Tests und die .NET-Versuche für alle fünf Einstiege bestanden.
- Gegenüber dem früheren Standard im Mittel 69,1 statt 46,1 mm Tiefe,
  Profilabstand 0,0255 statt 0,1236. Breitenverhältnis, Verzweigungen und
  Koloniewachstum bleiben zurück. Versuch 5 lag im Formvergleich vorn,
  zeigte in acht Läufen aber keine getrennten Kammern. Entscheidung für
  Versuch 4 nach Sichtung. Bei der [unabhängigen Nachprüfung](excavation/confirmation.png)
  zeigten 4/4 gegenüber 3/4 Nestern getrennte Kammern. Der Standard hatte
  in allen vier Paaren weniger Leerfahrten. Versuch 5 erreichte mehr Tiefe.
- Fünf Assemblies, .NET `experiment`, `colony`, `niches`, Linux-Player,
  vier Wiederholungen und zwei Ansichten desselben Zustands geprüft.
  Start über `./build/unity/linux/Superorganism.x86_64`. Bei 90° kann eine
  Wurzel den Schacht verdecken. Keine Messung am iPhone.
- Die räumliche Messung erfasst Kammern unter dem Gründungsraum und
  Kokontransporte in absteigenden Gängen. 24/24 gezielte Bergungen.
  Das frühere Kammerziel bei 36.000 Ticks verfehlen zwei von drei Nestern.
  Bei 60.000 Ticks erreicht der Median 28 Rastereinheiten. Die getrennte
  Kugelprobe findet bei 73 weiterhin keine Kammer. Die Regression wurde
  auf den späteren Median und die zusätzliche Achsenprobe umgestellt.
- [Langzeittest](EXCAVATION_RESTART.md#abnahme-im-spiel-und-regressionen)
  mit 37 Kokons in Nischen und 346 Rückgaben zum Abholort. Drei von zwölf
  Kolonien ohne Nischenablage. Jetzt prüfen wir erfolgreiche und erfolglose
  Transporte getrennt. Als Nächstes Eignung entdeckter Ruheplätze für
  beladene Tiere und Wiederholungen nach Fehlversuchen untersuchen.

Die folgende Chronik hält jeweils den damaligen Stand fest.

### Tiefenverteilung und Kammern nach García Ibarra

- [Studie mit Bildtafeln, Rohmessungen und Startanleitung](IBARRA.md). 34 publizierte Ansichten von 17 Nestern vermessen. **Experiment → Nestbau → Vorbereiten** bietet bei +0 Ticks die Direktwahl **698 · Gabelungen**, **699 · Tiefe Gänge** und **700 · Kammern**. **Standard** wählt 415. Die früheren Favoriten 25, 56 und 79 bleiben über das Zahlenfeld erreichbar. Die experimentellen Regeln 675–701 verwenden eine 240 mm tiefe Bodensäule.
- Direktwahl im neu gebauten Linux-Player mit `--capture-experiment` bei 1152 × 720 auf Lesbarkeit geprüft. `excavation-trials` vergleicht für alle drei Favoriten je 7.500 Schritte mit der direkt gesetzten Regel und prüft die Sperre während des Laufs sowie das Zurücksetzen.
- 111 vollständige Läufe mit Materialprüfung in jedem der 4.770.000 Schritte. Bei gleicher Regel liefert mehr Boden in sieben Paaren denselben Bau. Nach 60.000 Schritten erreicht 698 in vier Starts im Mittel 73,3 mm Tiefe gegenüber 46,0 mm bei der Kontrolle. Die Detektion findet in drei Fällen Kammeranteile tiefer als 45 mm. 699 erreicht 99,0 mm, aber nur in einem Fall solche Kammeranteile. Die Nachversuche verwenden bereits gesichtete Starts. Die absoluten Labortiefen und die spätere Kammerverteilung bleiben offen.
- 30 Python-Tests, .NET-Grundtests und `excavation-trials`, fünf Assembly-Prüfungen und isolierter Unity-Linux-Build bestanden. Zwei Blickwinkel bei 694 (+30.000) und 699 (+45.000) im Player geprüft. Keine Messung am iPhone. Lokale Rohdaten in `build/ibarra/a` bis `g`. Als Nächstes Kammerbildung an tieferen Ausweichstellen und Versorgung bei längeren Arbeitswegen mit neuen Starts prüfen.

### Vergleich mit den Laborversuchen

- [Neue Bewertungsregeln und Ergebnisse](NEST_REFERENCE.md). Alle 1.053 archivierten Läufe neu vermessen. Neue Serien in `return_study.py` wählen anhand der getrennten Abstände zu Toffins Wachstumskurven und den mittleren 3D-Dicken bei García Ibarra aus. Die gestalterische Auswahl bleibt über `--legacy-design` reproduzierbar. Keine Änderung der Spielregeln oder des Standards 415.
- 415 liegt unter den drei Finalisten bei 60.000 und 150.000 Schritten vorn. Nach 150.000 Schritten bleiben sechs gemeinsame Starts. Der späte Formwechsel ist bei gleicher Fläche ungeprüft. 36 Kontrollmessungen und 21 Vergleiche mit je einem ausgelassenen Start bestätigen die erste Position. 25 Python-Tests und ein Durchlauf der neuen Auswahl mit drei vorhandenen Rohprofilen bestanden.
- Nächster Vergleich mit unabhängigen Starts für 672 und 583 gegen 415. Ausreichende gemeinsame Projektionsfläche über 1.260 mm² anstreben und frühe Kammererweiterung getrennt von Ausläufern untersuchen.

### 3D-Vergleich und individuelles Grabstellengedächtnis

- [Messung und Versuchsplan](NEST_RETURN.md). 69 alte Nester vermessen. 415 ist weiterhin Standard. Unter **Experiment → Nestbau → Vorbereiten** stehen in der neuen Version 420–674 zur Wahl. Ein erfolgreicher Griff erneuert die Erinnerung an den tatsächlich gelaufenen Weg. Leere Seitenversuche können einmalig zur Abzweigung zurückführen.
- 1.053 Läufe auf 33 Saatwerten, 45.676.547 Schritte mit ausgeglichener Erdbilanz. 25 Ausfälle vor dem jeweiligen Ende. [Schlussprüfung](NEST_RETURN.md) mit 15 unabhängigen Starts pro Regel, jeweils zehn bis 150.000 Schritte. 464 erreicht bei 1.500 mm³ den größten mittleren Radius, 425 die meisten Seitenkammern. 75 Nachmessungen bestätigen die Reihenfolge der Kammerzahlen. Die alte und die erweiterte Wertung haben unterschiedliche knappe Sieger. Rohdaten lokal in `build/return/s1` bis `s4`, Auswertung unter [docs/nest-return](nest-return/).
- 18 Python-Tests, .NET-Grundtests, fünf getrennte Assemblies, `excavation-trials` und isolierter Unity-Linux-Build bestanden. Im gebauten Player unter Unity Mono die Application-Assembly für 415, 420, 425, 464 und 674 jeweils zweimal über 7.500 Schritte mit gleichem Aushub pro Regel geprüft. Kein grafischer oder mobiler Gerätetest in dieser Serie. Als Nächstes späte Verluste von Arbeiterinnen und Königin sowie die Versorgung vor dem Ausfall untersuchen.

### Grabregel 415 als Standard

- Gründung, Neustart und **Zum Ausgangszustand** verwenden [415](NEST_FINE.md). Regel 387 bleibt im Experiment Nestbau über das Zahlenfeld wählbar.
- .NET 10 Release und `excavation-trials` bestanden. Linux-Player neu gebaut. Seine Application-Assembly unter Unity Mono mit Saatwert 42 ab Nestbau geprüft. Beim ersten Start und nach Wechsel auf 387 mit anschließendem Zurücksetzen ergaben 7.500 Schritte jeweils Regel 415, 13 Arbeiterinnen, 91,75 mm³ Aushub und eine ausgeglichene Erdbilanz.

### Grabregeln auf dem verfeinerten Boden

- [Messreihe und Bildvergleich](NEST_FINE.md) mit 69 Nestbau-Läufen über je 30.000 Schritte und 69 Paaren von Kontaktversuchen. Varianten 412–419 sind im Linux-Player unter **Experiment → Nestbau → Vorbereiten** vor dem Start wählbar. Damals war 387 Standard.
- Bei zehn weiteren Starts ergaben 387 / 410 / 415 in 8 / 3 / 5 Nestern abgesetzte Kammern. Mit doppelt so feiner 3D-Messung waren es 8 / 5 / 6. 415 zeigt häufiger nachlassende Grabaktivität und mehr Verzweigungen als 387. Der zeitliche Formwechsel bleibt offen. Der frühere Befund für `colony` bei 387 ist unverändert. Als Nächstes die seitliche Ausdehnung hinter einer Engstelle getrennt vom weiteren Vorstoß untersuchen.
- .NET 10 Release, `excavation-trials`, 13 Python-Tests und isolierter Unity-Linux-Build bestanden. Der aktualisierte Player unter `build/unity/linux/Superorganism.x86_64` bestand `--capture-experiment` mit vier Einstiegen, Wiederholung und Zurücksetzen. Die Regelvergleiche liefen im .NET-Kern, die grafische Prüfung mit der Standardregel.

### Feiner Boden und Schacht · Unity

- [Vorhaben und Abnahmekriterien](UNITY_EXCAVATION_DETAIL.md) mit Referenzstand `9b74b48` erfasst.
- Mandibelgriffe, räumliche Schachtachse und Teilmengen umgesetzt. Beim Test `shaft-study` verschlossen alle drei Königinnen die Kammer. Bei Saat 42 entfielen die 30 quadratischen Ausbrüche, die Frontkontur änderte sich bei 301 von 601 statt 97 von 661 Änderungen. Teilmengen bleiben nach Abbruch an der Wand. Die Wegprüfung teilt schräge Schritte weiter auf.
- Das Schnittmodell enthält jetzt Wandtiefe, Hohlraumspanne und Anbruch. Reine Tiefenänderungen können die Konturgeometrie wiederverwenden. Schnittdicke 0,5–50 mm. Die engste relative Breite im Schachttest beträgt 91,1 % bei 14 Winkeln und 360 Höhen. .NET-Grundtests, Projektionsvergleich und isolierter Unity-Linux-Build erfolgreich.
- Vergleich Detail 2 und 4 bei 17, 42 und 73 bestanden. Ab **Nestbau** dauerte der Versuch mit 30.000 Schritten bei Detail 4 rund 29- bis 32-mal so lange. Die Messung erfolgte mit Regel 387. Detail 2 bleibt Standard. Grundtests beider Raster, 13 Python-Tests und zwölf pausierte Linux-Ansichten geprüft. Die zusätzliche Zoomfahrt erreichte 47,04 FPS ohne Terrainaufbau. Einschränkungen bei Drehung und Zeitraffer siehe [Messprotokoll](UNITY_EXCAVATION_DETAIL.md). Kein Gerätetest.
- Beim Ausbau bleibt der Weg der Kokonträgerin trotz neuer Verzweigungen erhalten. Abschließender Linux-Build unter `build/unity/linux/Superorganism.x86_64`. `experiment` und `gallery-transport 49` bestanden. Bei Saat 42 nach 30.000 Schritten ab Nestbau 64 Arbeiterinnen, 1.207,1 mm³ Aushub und zwei geschätzte Seitenkammern.
- **Offen** · `colony` passiert alle 24 Transportunterbrechungen und scheitert danach an `Space and contact feedback`. `front-study 17,42,73 387` zeigt wie im Ausgangsstand bei 17 und 73 keinen Rückgang. Als Nächstes Reiz, Freiraum und Grabaktivität über die Zeit vergleichen.

### Gründungsschacht beim Drehen · Unity

- Bei Saatwert 42 liegt die Schachtachse 6,67 mm neben dem ursprünglichen Drehpunkt. Bei 10 mm Schnittdicke verlor die Startansicht bei 90° an 182 von 360 untersuchten Höhen den ganzen Gang. Die Startansicht und **Nestbau** drehen jetzt um die Schachtachse. [Bedienung](UNITY_SECTION.md#ausprobieren) und Grabregeln bleiben voneinander unabhängig.
- [Regressionstest](../unity/Tests/FoundingShaftTests.cs) mit .NET 10 Release bei Tick 6.500 bestanden. Bei 14 Winkeln stimmen beide Ränder aller 360 Höhen mit dem breiten Referenzschnitt überein. Bei 82° stieg die kleinste sichtbare Breite von 7 auf 44 Proben, bei 90° blieben alle Höhen sichtbar. Die tatsächliche Form bleibt kantig und wirkt diagonal breiter.
- Linux-Player neu gebaut und zwölf Ansichten mit `--capture-section` bei pausiertem Tick 36.000 geprüft. Front und Rückkehr waren bytegleich. Die gesonderte Messung des versetzten Startblicks erfolgte an den Projektionsdaten. Kein Test auf dem iPhone.

### Performance der Live-Ansicht · geprüfter Stand `92954be`

- [Plan](UNITY_PERFORMANCE_PLAN.md) und [Messergebnisse](UNITY_PERFORMANCE_RESULTS.md) dokumentieren vier umgesetzte Schritte und die begründete Entscheidung gegen einen GPU-Versuch zum jetzigen Zeitpunkt. Der reguläre Player liegt in `build/unity/linux/Superorganism.x86_64`. Die Vorgängerversion liegt lokal in `build/perf/linux-before/`.
- **Ergebnis** · Bei 68 Arbeiterinnen im Linux-Player stieg die Bildrate bei 1× von 29,46 auf 56,00 FPS und bei 4× von 13,27 auf 37,11 FPS. Der Zeitplan erreicht bei 4× 79,71 von 80 Schritten/s. Feste Kamera bei 4× benötigte im Mittel 4,60 ms je Teilaktualisierung. Bei 32× bleibt Rückstand. Die Drehung mit Karte erreicht in Pause 14,20 FPS.
- **Prüfung** · .NET 10 Release, Grundtests, `section-benchmark`, `experiment`, Unity-Build, sieben Player-Messreihen mit je neun Fällen sowie zwölf Vergleichsbilder bei Tick 36.000. Zehn Bilder waren identisch, in beiden Wurzelansichten zusammen wichen 18 Pixel ab. Der gesonderte bekannte `colony`-Befund bei 17 bleibt offen.
- **Nächster Schritt** · Kontur, Triangulierung, Normalen und Texturübertragung getrennt messen. 60 FPS bei 1×, 30 FPS beim Drehen und der Test auf dem iPhone SE 2020 stehen aus.

### Modellgrenzen für Gelände, Schnitt und Wiedergabe · Unity

- [ADR 0009](adr/0009-unity-presentation-models.md) und AGENTS verankern die fünf Assemblies. Der Simulationskern meldet geänderte 3D-Bereiche. Pro Beobachter plant die Präsentation den betroffenen Ausschnitt. Kontur und Bodenproben sind ohne Unity testbar. Die Simulationsuhr bestimmt den Tageswechsel, die Wiedergabe das Schrittbudget und die Präsentation die Bildanforderung.
- **Prüfung** · .NET 10 Release mit `dotnet build unity/Tests -c Release` und anschließend `dotnet Section.dll experiment` einschließlich [Architekturtests](../unity/Tests/ArchitectureTests.cs), 256 Parameterkombinationen und fünf Einstiegen für 17/42/73 bestanden. Saatwert 42 ab Nestbau nach 30.000 Schritten mit Regel 387 ergab 64 Arbeiterinnen, 1.104,7 mm³ Abtrag und fünf geschätzte Kammern. Der eigenständige Test `colony` mit der bekannten offenen Seitenkammerprüfung bei 17 wurde hier nicht wiederholt.
- **Bildvergleich** · Unity 6000.7.0f1 unter Linux mit OpenGL und 1152 × 720, jeweils `--capture-section` mit eigenem Ausgabeordner. Der bisherige und der neu gebaute Player blieben bei Tick 36.000. Zehn von zwölf PNGs waren bytegleich. Bei `roots` wichen acht und bei `oblique-roots` sieben Pixel ab, maximal zehn von 255 Stufen je Farbkanal. Eine ältere lokale Bildserie verwendete ab der Schrägansicht einen anderen Winkel und wurde deshalb für den Vergleich neu aufgenommen.
- **Offen** · Weiterhin vollständige Projektion und Mesh-Erzeugung bei jeder Terrainrevision. Die eingebettete Drehprobe meldete in je einem Lauf 161,03 ms je Aktualisierung im neuen und 124,18 ms im bisherigen Player. Der neue Lauf überlappte mit dem .NET-Versuch. Vor einer Optimierung unter gleicher Last wiederholen, dann partielle Aktualisierung gegen die Vollprojektion prüfen. Kein neuer FPS- oder iPhone-Nachweis.

### Lasttests zum kontinuierlichen Boden

- [Messungen und Auswertung für bcab63c](UNITY_LOAD_TESTS.md) · 270.000 Schritte in drei Wiederholungen mit identischen Endwerten pro Saatwert. Bei künstlich erhöhter Besetzung auf 1.000 Arbeiterinnen benötigte der Kern im Mittel 6,50 ms je Schritt ohne Grafik. Beim natürlichen Verlauf blieb die Bilanz bis Tick 76.000 ausgeglichen.
- Im Linux-Player mit 68 Arbeiterinnen erreichte Normaltempo 31,68 FPS, aber nur 16,84 von 20 Schritten pro Sekunde. Drehen bei pausierter Simulation mit Draufsicht erreichte 7,46 FPS. Zuerst Projektion und Bodentextur optimieren, dann Zeitraffer und Bildzeiten erneut messen. Keine Änderung der Spielregeln oder Auflösung.

### Kontinuierlicher Boden und feiner Aushub · Unity

- **Ausprobieren** · Experiment → Nestbau → Vorbereiten → Start. Damals war 387 Standard. Mit M die Spur des Schnitts prüfen, mit den Pfeiltasten drehen bzw. verschieben. Alte Startmarken können wegen anderer Tick- und Probenzahlen abgewiesen werden. Dann den Einstieg frisch vorbereiten.
- **Modell** · [Dichte und Körnung](BIOLOGY.md#erdportionen-und-gangprofil-in-unity) sind ortsfeste, stetige 3D-Felder. Der freie Vorstoß erfolgt in Schritten von rund 0,22 mm. Das Materialraster hat 12 statt 6 Proben/mm je Achse, die Kontur an Mischzellen 24 Teilungen/mm. Die Duftspur wird alle 0,5 mm abgetastet. `FoundingNest.Detail` steuert die Auflösung, `NestExpansion.Probes` die Schrittteilung. Die Schachtbreite, physische Tragkapazität und ursprüngliche Kammertiefe bleiben erhalten.
- **Wirksamkeit** · 30.000 Schritte ab Nestbau bei Saatwert 17/42/73 ergaben in der 3D-Auswertung mit ⅓ mm Messabstand 3/4/3 Arme, 0/1/1 Verzweigungen und 0/2/1 abgesetzte Kammern. Die schnelle Schätzung in der Oberfläche zählt teils mehr. Frühere Ranglisten gelten für die alte Auflösung.
- **Tests** · .NET 10 Release, Grundtests, `experiment` mit aktiver Grabung beim Kopieren und 13 Python-Tests bestanden. `colony` bestand unter anderem Materialbilanz, Wurzelkontakt und die unterbrochenen Bruttransporte, scheiterte bei Tick 36.000 für 17 an `Chamber beyond a narrow passage`. Die Vorgabe einer ausreichend großen Seitenkammer je Lauf bleibt offen. Höhere seitliche Ladungsgrenze, längerer Seitenschwenk und steilere Folgegriffe ergaben jeweils bei mindestens einem anderen Start ebenfalls keine passende Kammer. Der bestehende Rückkopplungstest bleibt kritisch. Bei vier Kontakten ergab `front-study` für 387 bei 17/42/73 jeweils 47→54, 50→48 und 48→49 Ablagen, ohne Kontakte null.
- **Kosten ohne Grafik** · `dotnet run --project unity/Tests -c Release -- soil-benchmark` startet 17/42/73 jeweils ab dem eigenen Nestbau-Einstieg. Für 90.000 Schritte nach der Vorbereitung brauchte der bisherige Kern (`bd770e0`) 8,37 s und der neue 26,12 s (0,29 ms/Schritt, Faktor 3,12). Maximale Prozessbelegung laut `/usr/bin/time` einschließlich Vorbereitung 100 bzw. 198 MiB. Beide Release-Binaries nacheinander unter Linux. Der Vergleich umfasst auch geänderte Laufwege und Populationsverläufe. Die Erdbilanz stimmte nach jedem Schritt. Neu wurden 1.025,0 / 1.104,7 / 732,3 mm³ abgetragen, zuvor 1.026,3 / 1.394,8 / 1.263,1 mm³.
- **Linux-Player** · Zwölf Ansichten bei Tick 36.000 aufgenommen und die unveränderte Simulationszeit geprüft. Mit Draufsicht bei 1152 × 720 benötigten 48 Drehschritte im Mittel 139,21 ms pro Aktualisierung des Schnitts. Vor der Optimierung der Projektion waren es mit demselben feinen Raster 262,15 ms. Frontale und diagonale Aufnahme blieben bytegleich. Die Messung schließt GUI und Bildausgabe aus. Bildrate und iPhone bleiben ungeprüft.
- **Nächster Schritt** · Die Kosten für Projektion, Kontur und Bodentextur beim Drehen getrennt messen. Bei fester Kamera prüfen, ob sich die Ansicht nach einem Griff auf die betroffenen Zeilen begrenzen lässt. Die kontinuierlichen Materialeigenschaften lassen sich unabhängig vom Volumenraster beibehalten.

### Grabregel 387 als Standard vor der Rasterverfeinerung

- Die Unity-Simulation startete damals mit [Regel 387](NEST_CHAMBERS.md). Neustart und Zurücksetzen des Experiments stellten 387 wieder her. 79 bleibt im Experiment Nestbau direkt wählbar. Die Grabregeln und bisherigen Messreihen selbst bleiben unverändert.
- .NET 10 Release und `experiment` bestanden. Für Saatwert 42 wurden ab Nestbau nach 30.000 Schritten 61 Arbeiterinnen und 1.394,8 mm³ Abtrag gemessen. `colony` scheitert weiterhin an `Space and contact feedback`. Bei vier vorgegebenen Nachbarinnen ergab `front-study` für die ersten und letzten 60 Besuche 50 → 44 Ablagen bei 17, 50 → 49 bei 42 und 52 → 52 bei 73. Ohne Kontakte jeweils null. Der Test fordert für jeden Start einen Rückgang.
- Linux-Player neu gebaut und seine Assembly unter Unity Mono ohne Grafik geprüft. Mit Saatwert 42 lief Nestbau zuerst ohne Regelauswahl, dann erneut nach Wechsel auf 79 und Zurücksetzen. Beide Male waren nach 30.000 Schritten mit Regel 387 die Königin am Leben, die Erdbilanz ausgeglichen und 57 Arbeiterinnen bei 1.463,63 mm³ Abtrag vorhanden.

### Kammern hinter Engpässen · Regeln 382–411

- **Ausprobieren** · Experiment → Nestbau → Vorbereiten → 387 → Setzen → Start → M. Zum Zeitpunkt dieser Messreihe war 79 der Standard. [Versuch, Bild und Messwerte](NEST_CHAMBERS.md) umfassen 216 Kolonieläufe, 40 Vergleiche bei 700 mm³ und 60 Kontaktversuche.
- **Ergebnis** · Über 23 gemeinsame Starts erreicht 387 im Mittel 4,43 mm Kammerweite bei 2,35 mm Gangweite. Mit 79 sind es 4,09 und 2,35 mm. 394 liefert den geringsten mittleren Formabstand (0,2646), 410 einen kompakteren frühen Umriss. Der spätere Anstieg des Umfang-Fläche-Exponenten aus Toffins verzweigenden Nestern fehlt weiterhin im Mittel.
- **Geprüft** · .NET 10 Release, `experiment`, zwölf Python-Tests und erneute Berechnung aller vier Ranglisten aus den Profilen bestanden. `colony` scheitert weiterhin für 79 an `Space and contact feedback`. Linux-Player gebaut, seine Assembly unter Unity Mono mit Startwert 42 je zweimal nach Rücksetzen über 30.000 Schritte geprüft. Bei lebender Königin und ausgeglichener Erdbilanz wiederholten sich die Aushubmengen für 387 (1.463,63 mm³), 394 (1.459,64 mm³) und 410 (1.349,26 mm³). Kein grafischer oder iPhone-Test.
- **Nächster Versuch** · Die Verteilung der Arbeit auf neue und wiederholt besuchte Vertiefungen über die Zeit messen. Prüfen, ob lokale Konzentration an einzelnen Kerben den Übergang zur Verzweigung verbessert, ohne die breiteren Kammern zu verlieren.

### Lokale Reaktion auf Freiraum · Regeln 364–381

- **Ausprobieren** · Experiment → Nestbau → Vorbereiten → 372 → Setzen → Start. M zeigt die Draufsicht. 79 bleibt der Standard. [Versuchsaufbau, Formvergleich und Rohmessungen](NEST_CLEARANCE.md) umfassen 182 unterschiedliche Kombinationen aus Regel und Startwert sowie 30 Vergleiche bei gleichem Aushub.
- Nach einer niedrigen Passage hemmen Höhe und Breite gemeinsam die weitere Suche. 376–381 gewichten zusätzlich die Dichte am Ausgangspunkt, 379–381 prüfen dabei freie Verbindungen. Alles sind Hypothesen über lokale Reize. Bei vier vorgegebenen Nachbarinnen sinkt die Grabaktivität über beide Testserien bei 372 in 21 von 22 Fällen, bei 79 in 15 von 22. In den wachsenden Kolonien liegt der Formabstand über 23 gemeinsame Starts bei 0,3057 für 372 und 0,2718 für 79. Kleinere Abstände sind günstiger.
- .NET 10 Release mit `experiment` und elf Python-Tests bestanden. Die drei Ranglisten sind aus den archivierten Profilen reproduzierbar. `colony` scheitert mit 79 weiterhin an `Space and contact feedback`. Das Kriterium bleibt bestehen. Für 372 prüft `experiment` denselben Rückgang und alle 180 Besuche ohne Reiz für 17, 42 und 73.
- Linux-Player neu gebaut. Seine Assembly unter Unity Mono bei Startwert 42 je zweimal nach 30.000 Schritten mit Rücksetzen geprüft. Regel 372 ergab 62 Arbeiterinnen und 1.116,65 mm³ Aushub, 79 ergab 63 und 1.616,00 mm³. Die Werte wiederholten sich je Regel bei ausgeglichener Erdbilanz und lebender Königin. Der Verlauf weicht von .NET ab. Kein neuer grafischer oder iPhone-Test.
- **Nächster Versuch** · Abtrag an Kammerflanken und Gangspitzen zeitlich trennen und die frühen Formänderungen häufiger messen. Die Ausläufer entstehen weiterhin früh und Kammern bleiben oft schmal.

### Grabregel 79 als Standard

- Die [Konfiguration](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs) setzt `DefaultTrial` auf 79. Neue Gründungen, vorbereitete Starts und **Zum Ausgangszustand** verwenden die Regel. Im pausierten **Nestbau** bleibt die alte Regel −1 über **Kontrolle** verfügbar.
- .NET 10 Release mit `experiment` bestanden. Der Standard reproduziert die explizite Wahl von 79 über 7.500 Ticks. Bei Saatwert 42 nach 30.000 weiteren Ticks ab Nestbau wurden 65 Arbeiterinnen, 1.294,3 mm³ Abtrag und vier geschätzte Seitenkammern gemessen.
- Für 42 stimmten sieben Volumenabzüge der Regeln −1 und 79 mit der bisherigen Serie überein. Linux-Player neu gebaut. Im grafischen Test waren die Start- und Rücksetzbilder für erste Generation, Nestbau und kleine Kolonie jeweils bytegleich. Bei der wachsenden Kolonie lief der Grafiktest in das Zeitlimit von 300 Sekunden. Die gebaute Player-Assembly erreichte unter Unity Mono ohne Grafik bei Tick 32.128 die 50 Arbeiterinnen mit Regel 79 und wiederholte 1.200 Ticks nach dem Zurücksetzen mit gleichem Nestvolumen und ausgeglichener Erdbilanz.
- **Offen** · Der vollständige .NET-Test `colony` scheitert an `Space and contact feedback`. Ein Diagnoselauf ergab bei konstanter Kontaktzahl für die ersten und letzten 60 Besuche 45 → 47 abgeladene Erdportionen bei Saatwert 17, 46 → 44 bei 42 und 44 → 47 bei 73. Über alle zwölf vorhandenen `GallerySeeds` zusammen sank die Zahl von 563 auf 508, ohne Kontakte war sie jeweils null. Regel und Prüfkriterium blieben unverändert. Als Nächstes die Streuung der Reaktion auf Freiraum untersuchen.

### Nestbau · Morphologischer Vergleich

- [Formabstand und Zeitverlauf](NEST_MORPHOLOGY.md) für 1.816 Nester einschließlich 50 neuer Läufe. Regel 105 mit Saatwert 17 führt im Einzellauf, Regel 79 unter elf Varianten mit zehn weiteren Starts. Die Spielregeln bleiben unverändert.
- Elf Python-Tests bestanden. Alle vier Ergebnistabellen aus den gespeicherten Messprofilen bytegleich reproduziert. Als Nächstes den frühen Umriss häufiger messen und den Übergang zu Seitengängen je Nest bestimmen.

### Nestbau · Begegnungsräume

- Der pausierte Versuch **Nestbau → Neu** bietet acht umschaltbare Reaktionen (108–363). Nach dem Start zeigt die Ansicht den zusätzlichen seitlichen Abtrag und die Zahl der Umkehraktionen wegen Gedränge. Die Standardgründung und die bisherigen IDs bleiben erhalten.
- .NET 10, Release, `experiment colony` bestanden. Geprüft sind u. a. alle 256 Kombinationen, Kontaktabklingen, räumliche Wahrnehmung, echte seitliche Griffe, Fortsetzung einer Kopie und Rücksetzen. Der Referenzlauf 42 endet nach weiteren 30.000 Ticks weiterhin mit 58 Arbeiterinnen und 1.048,3 mm³ Aushub.
- [Ergebnisse und Bedienung](PASSAGE_STUDY.md) · [30.000 Schritte](passage-study/equal-time.png) · [700 mm³](passage-study/equal-volume.png) · [Effekte](passage-study/effects.csv). 1.290 Hauptläufe und 60 Gegenproben mit ausgeglichener Erdbilanz. Die neuen Favoriten 144, 352 und 117 hielten ihre Wertung bei zehn weiteren Starts nicht. 79 ergab nach gleicher Zeit in 10/10 Fällen Seitenkammern, die Kontrolle in 9/10 und 352 in 7/10. Bei 700 mm³ hatte die Kontrolle in den acht gemeinsamen Starts häufiger Seitenkammern als 79.
- Sieben Python-Tests bestanden. Bei Saatwert 42 lieferten Wiederholungen von −1, 79, 108, 144 und 238 identische Einzelmessungen und 41 bytegleiche Rohdateien. Unity-Linux-Player gebaut, nach abgebrochenen Versuchen bestand der vollständige Test mit `--verify-colony`. Im Player unter Xvfb und OpenGL alle acht Schalter von 108 auf 363, Start, Aushub und Rücksetzen auf Kontrolle geprüft. Die Serien wurden mit .NET 10 gemessen.
- Nächster Versuch mit länger anhaltenden lokalen Begegnungen an Engstellen. Prüfen, ob sich einzelne Ausweichräume bei gleichem Aushub deutlicher von Verbindungsgängen abheben. Keine neue Regel als Standard übernommen.

### Nestbau · 108 experimentelle Grabregeln

[Versuch, Literatur und Bedienung](NEST_STUDY.md) · [Formenatlas](nest-study/atlas.png) · [Vorher und nachher](nest-study/comparison.png) · [Rangliste](nest-study/ranking.csv)

- **Experiment · Gründung → Nestbau → Vorbereiten**. Bei +0 Ticks die Regel **56** wählen, starten und mit **M** die Draufsicht öffnen. **Zum Ausgangszustand** stellt die Kontrolle wieder her. Auch 25 und 79 sind direkt anwählbar, das Zahlenfeld akzeptiert inzwischen 0–363. Die normale Gründung bleibt bei der bisherigen Regel.
- 327 Versuche mit 17, 42, 73 und 99 weitere mit neun anderen Saatwerten. Jeweils 30.000 Schritte ab der ersten Ausbauentscheidung. Regel 56 erzielte in elf von zwölf Paaren mehr Formpunkte als die Kontrolle. 79 lag bei den neun Zusatzkolonien im Mittel vorne. Die Kammerweite und die Regulation des Aushubs sind weiterhin offene Probleme. Keine einheitliche Überlegenheit im vollständigen Kolonietest.
- .NET 10 Release mit `colony experiment` bestanden. Für 25, 56, 79 den gewählten Anwendungsfall nach 7.500 Schritten mit dem Messpfad verglichen. Sechs Läufe mit Saatwert 42 einschließlich Kontrolle ergaben bei erneuter Auswertung dieselben CSV-Werte. Zwei Python-Tests prüfen die Messung an künstlichen Hohlräumen und einer Gabelung.
- Unity 6 Linux-Player gebaut. Der Kolonietest mit `--verify-colony` bestand für die Kontrolle. `--capture-experiment` bei 1440 × 810 bestand für alle vier späteren Einstiege. Auswahlzeile im Nestbau-Bild geprüft, Aufnahme nach dem Zurücksetzen bytegleich. Die Variantenwahl wurde im Anwendungstest ausgeführt. Die Formmessungen stammen aus dem .NET-Kern. Ergebnisse unter Mono können abweichen.
- [36 weitere Läufe bis 700 mm³ Aushub](nest-study/volume-700.csv). 56 zeigte 3,92 lange Arme gegenüber 3,00 in der Kontrolle. 79 zeigte in 10/12 Nestern Seitenkammern gegenüber 6/12. Als Nächstes Kammerbildung und Abnahme der Grabaktivität bei mehreren gleichen Volumenstufen prüfen, bevor eine Regel für die normale Gründung übernommen wird.

### Reproduzierbare Startzustände für Grabversuche

Im Linux-Player führt **Experiment · Gründung → Nestbau → Vorbereiten** mit Saatwert 42 bei Wechselwetter und gemäßigter Temperatur bis Tick 6593. Sechs Arbeiterinnen leben im geöffneten Nest. Der erste Ausbauversuch beginnt, die Wand ist noch unverändert. **Erste Generation** hält früher bei vier einsatzfähigen Tieren. [Bedienung der fünf Starts](../unity/README.md#nestbau-beobachten-und-wiederholen)

- **Zum Ausgangszustand** kopiert den vollständigen Ausgangszustand im Speicher. Verknüpfungen zu Trägerinnen und Grabstellen bleiben intakt. Bei neuen veränderlichen Feldern die Kopierpfade und die Kontrollsimulation ergänzen. Die Zufallsfolgen werden anhand der bisherigen Einzelziehungen wiederhergestellt.
- Lokal gemerkte Startbedingungen werden nach einem Neustart durch Vorlauf rekonstruiert. Tick, Arbeiterinnenzahl und freies Volumen dienen als Plausibilitätsprüfung. Ein dauerhafter vollständiger Spielstand oder identische Ergebnisse über Laufzeiten und Regeländerungen hinweg sind damit nicht garantiert. Beispiel für 50 Arbeiterinnen bei Saatwert 42 ist Tick 33921 in Unity und 33521 in .NET.
- `dotnet run -c Release --project unity/Tests -- experiment` prüft alle fünf Starts mit 17, 42 und 73, Abbruch, abweichende und gültige Merkdaten sowie die Fortsetzung während der Erdarbeit. Nach Entfernen der Arbeiterinnen, Wetterwechsel, Zurücksetzen und 1200 Ticks stimmten alle 15 Läufe mit der durchlaufenden Kontrolle überein. Beim Nestbaustart mit Saatwert 42 stimmte der Vergleich alle 500 Ticks bis zum Ende nach 30.000 Ticks. Dann gab es 58 Arbeiterinnen, 1.048,3 mm³ Abtrag und vier geschätzte Seitenkammern. Auch die bestehenden Kolonietests in .NET (`colony`) und Unity (`--verify-colony`) bestanden.
- Linux-Player mit `--capture-experiment build/unity/reference/exp2` bei 1920 × 1080 geprüft. Die vier Bildpaare vor und nach Reset waren pixelgleich. Der erneute Abtrag nach 1200 Ticks betrug jeweils 6,02, 11,48, 36,39 und 67,15 mm³ in der Reihenfolge der vier späteren Starts. Auch Kodierung und erneuter Vorlauf des Nestbau-Lesezeichens wurden im Player geprüft. Das Laden nach echtem Prozessneustart ist noch offen.
- Die Seitenkammerzahl schätzt verbundene weite Innenräume und sollte zusammen mit Ansichten und Volumen bewertet werden.

### Gänge und Seitenkammern im Unity-Live-Bau

Bei `efc924e` liefen die Vorstöße fast immer parallel zu X oder Z. Eine feste Ellipse und drei Tiefenstreifen bestimmten die Gründung. Jetzt bearbeiten die Gründerinnen unterschiedlich geneigte Flanken. Arbeiterinnen folgen lokalen Tritten auch auf gekrümmten Wegen und weiten Vertiefungen nach längerer Enge seitlich. Die Brutträgerinnen prüfen den Platz für die Ladung an Kurven. [Modell und Grenzen](BIOLOGY.md#nestausbau-nach-der-gründung-in-unity) · [Ansicht und Prüfungen](UNITY_SECTION.md).

.NET-Vergleich des Luftvolumens nach 36.000 Schritten. Außerhalb von 8,33 mm um den Schacht messen wir den Anteil innerhalb von 1,67 mm zur X- oder Z-Achse durch den Schacht. Die letzte Spalte gibt den größten freien Kugeldurchmesser hinter einer Engstelle an.

| Startwert | Achsenanteil vorher | Achsenanteil jetzt | Seitenkammer jetzt |
|---|---:|---:|---:|
| 17 | 97,8 % | 11,3 % | 4,50 mm |
| 42 | 97,1 % | 19,1 % | 4,50 mm |
| 73 | 94,5 % | 0,0 % | 4,17 mm |

Für die zusätzliche .NET-Stichprobe verwendeten wir alle zwölf Startwerte des Kokontests (17, 40–49, 73). Bei Schritt 36.000 erreichten elf Nester mindestens 25 Proben Kugeldurchmesser, bei 60.000 alle zwölf. Startwert 43 erreichte den Wert später. Der Achsenanteil lag bei Schritt 36.000 zwischen 0 und 25,2 %.

Die Kolonieprüfung bestand in .NET und im Unity-Linux-Player einschließlich unterbrochener Transporte und eines gezielten Grabversuchs an einer Pfahlwurzel. Im Player betrug der Achsenanteil 25,2 %, 18,1 % und 20,2 % in der Reihenfolge der Tabelle. Die Kugeldurchmesser stimmten überein. Der .NET-Test prüfte zusätzlich die Wiederholbarkeit der Gründung und die Schnittgeometrie. Die Langzeittests in .NET und im Unity-Linux-Player bestätigten jeweils die Materialbilanz und 177 abgestützte Kokons in zwölf Kolonien bis Schritt 60.000. Die Unity-Rundfahrt zeigte denselben pausierten Bau in zwölf Ansichten bei Schritt 36.000.

Die erste Kammer bleibt durch die Reichweite der Griffe parametrisiert. Die Tritte verblassen noch nicht. Als Nächstes die Verteilung von Gangweiten und die Nutzung einzelner Kammern im Zeitverlauf untersuchen. Für mobile Hardware liegt keine neue Messung vor.

### Frei beweglicher Querschnitt

[Zielbild, Arbeitsplan und Abnahmen](UNITY_SECTION.md) · Alle sechs Etappen abgeschlossen.

Der Live-Bau wächst horizontal in beide Raumrichtungen. Pfeile drehen und verschieben den Schnitt auch bei Pause, Bild auf und ab ändern die Dicke, M zeigt die Draufsicht. [Bedienung](../unity/README.md) · [ADR 0008](adr/0008-unity-observation-section.md)

.NET und Linux-Player bestanden die Kolonieprüfungen. Drei Saatwerte erschlossen beide Tiefenrichtungen. Zwölf Kolonien bis Schritt 60.000 ergaben 255 abgestützte Kokons. Zwölf Schnittansichten und 61 Aufnahmen zum Kolonieverlauf erzeugt. Bei dicken Schnitten können Öffnungen optisch überlappen. Nächste Messung am großen Nest und auf mobiler Hardware vornehmen. Die Projektion kostete im lokalen Drehversuch im Mittel 32,37 ms pro Aktualisierung ohne GUI und Bildausgabe.

### Platz am Schachtausgang · Durchgang 63

Wartende junge Arbeiterinnen weichen bei Kontakt in eine freie, ausgegrabene Seite der Brutkammer aus. In zwölf Läufen sank der Anteil sehr enger Nachbarkontakte bei ruhenden Arbeiterinnen unterhalb des Schachts von 11,8 auf 5,5 %. Bei laufenden Tieren bleiben Überschneidungen möglich. Der Kerntest prüft auch einen besetzten Ruheplatz, die Schachtwand, die Körperbreite und das Ende der Bewegung. .NET und der Unity-Linux-Player bestanden die Kolonieprüfung. Der zusätzliche Linux-Langzeittest `--verify-niches` bestätigte 222 abgestützte Kokons in zwölf Kolonien bis Schritt 60.000.

### Erste Ausflüge und Nachschub · Durchgang 62

Junge Arbeiterinnen bleiben bei eintreffenden Lieferungen länger im Nest und können dort weiterhin pflegen und bauen. Messung mit zwölf Startwerten über 60.000 Schritte. Bei mindestens acht lebenden Arbeiterinnen sank der Anteil erster Oberflächenkontakte vor Alter 240 von 1.042/1.545 auf 65/1.463. Die erste Arbeiterin kam nach 121–122 eigenen Schritten an die Oberfläche. Die Gründung blieb möglich.

### Erkennbare Insektenreste · Durchgang 61

Der Linux-Player zeigt den Proteinabriss an einer Fliege mit zusammenhängendem Hinterleib. Die Ansicht von Kopf, Brust und Beinen bleibt beim Entleeren stabil. Kontrollpaar `fly` und `fly-remains` im Lauf `proof61`.

### Pflegerinnen am Gelege · Durchgang 60

Junge Pflegerinnen können nach einer Mahlzeit bei der Larve bleiben. Die Brutansicht unterscheidet Anwesenheit von Fütterung. Der Test für ruhende Tiere deckte einen veralteten Zustand beim Aufbruch auf. Die Bewegung in den Gang beendet nun die Ruhe bereits beim Start.

### Sättigung zwischen Larvenmahlzeiten · Durchgang 59

Die Brutansicht trennt kurzfristige Sättigung von der bereits aufgenommenen Nahrung. Der Vergleich über zwölf Saatwerte bis Schritt 20.000 erfasst bei 289 Verpuppungen keinen Fall mit weniger als 60 Schritten von erster bis letzter Fütterung. Vorher waren es 134 von 317.

### Eiablage und Futterbedarf · Durchgang 58

Die Königin verschiebt bei knappem Vorrat ihre Eiablage. Die Königinnenansicht zeigt die Ursache. Zwölf gemäßigte Läufe über 60.000 Schritte ergaben 322 statt 571 Brutverluste bei 899 statt 903 lebenden Arbeiterinnen. Nächste Prüfung ist der zeitliche Abstand der Larvenmahlzeiten.

### Wechsel am Larvenmund · Durchgang 57

Eine Larve hat nur einen Pflegekontakt gleichzeitig. Unter **Brut folgen** erscheint die zugehörige Pflegerin. .NET, Saatwerte 17, 42 und 73, je 18.000 Schritte. Die Zahl der Larven mit parallelem Mundkontakt pro beobachtetem Kontaktschritt sank von 638/3.648 auf 0/3.442. Die Arbeiterinnen übernahmen 95 von 305 Gaben. .NET und Linux `--verify-colony` bestanden. Im Linux-Bild `worker-nursing` bei Schritt 6869 versorgen Königin und Arbeiterin 5 verschiedene Larven.

### Kontakt zur Larve · Durchgang 56

Königin und Arbeiterinnen stellen sich vor der Fütterung an das Kopfende der Larve. Die Linux-Aufnahme `nursing` zeigt die erste Gabe bei Tick 4778. In der .NET-Stichprobe mit 17, 42 und 73 über je 18.000 Ticks lag bei allen 287 Zuwächsen der Larvenversorgung mindestens ein passender Mundpunkt innerhalb von 0,21 mm. .NET und Linux `--verify-colony` bestanden. Mehrfachkontakte bleiben zu prüfen.

### Wurzelhauben · Durchgang 55

Die Wurzeln verjüngen sich bis zu einer gerundeten, hellen Haube. .NET und Linux `--verify-colony` bestanden. Im Linux-Lauf mit Saatwert 42 tastete Arbeiterin 27 bei Schritt 17.608 die Wurzel ab und wich bei 17.611 nach oben aus. 55 Ansichten aus dem laufenden Spiel. Linux `--verify-niches` bestand mit zwölf lebenden Königinnen bis Schritt 60.000 und 222 abgestützten Kokons.

### Haare der Seitenwurzeln · Durchgang 54

**Wurzeln → Pflanze 3D → Seitenwurzel** zeigt die erste große Seitenwurzel mit ihren Feinwurzeln. Der Linux-Test `--verify-colony` bestand. 55 Bilder, davon zwei neue Ansichten derselben Seitenwurzel.

### Energie sparen · Durchgang 53

Die Königin kann bei erschöpften Fettreserven in der geschlossenen Kammer ruhen, bis sie einen Futteranteil erhält. .NET und Linux bestanden `--verify-colony`. In der Linux-Langzeitprüfung lebten alle zwölf Königinnen nach 60.000 Schritten, darunter Startwert 40. 222 abgestützte Kokons, 53 Linux-Aufnahmen einschließlich `queen-fasting`.

### Fühler an der Wurzel · Durchgang 52

Unter **Nestbau → Stopp Wurzel** pausiert die Simulation bei einer frontalen Wurzelprobe. Mit **Einzeltick** den nächsten Schritt beobachten. Linux und .NET bestanden die Kolonieprüfung. 52 Linux-Aufnahmen, darunter die untersuchende Arbeiterin 27 bei Schritt 17.608 und ihre Ausweichgrabung bei 17.611 (Saatwert 42).

### Ein Stängelprofil für alle Bewohner · Durchgang 51

Ameisen, Blattläuse und Blattstielansätze nutzen den kantigen Querschnitt. .NET und Linux `--verify-colony` bestanden, 51 Bilder. Nach der Aufnahme meldete `Dispose` eine bereits zerstörte Kamera. Korrektur im nächsten Durchgang.

### Halt am kantigen Stängel · Durchgang 50

Die Beine der Arbeiterinnen greifen beim Klettern auf das Stängelnetz. Linux-Build, 51 Aufnahmen und `--verify-colony` erfolgreich.

### Die bewohnte Bohne drehen · Durchgang 49

**Wurzeln → Pflanze 3D → Am Stängel** zeigt die Blattläuse, Tropfen und kletternden Arbeiterinnen. `bean-visit.png` und `bean-back.png` zeigen denselben Tick mit um 180° gedrehter Pflanze. Linux `--verify-colony` und 51 Aufnahmen erfolgreich.

### Begegnungen am Stängel · Durchgang 48

Kletternde Arbeiterinnen weichen einander am Umfang der Bohne aus. Sehr enge Paarbeobachtungen gingen über zwölf .NET-Läufe von 35 457 auf 2 595 zurück. Ein quer gefallener Kokon sinkt nach, wenn eine laufende Grabung ihm die Auflage nimmt. Linux `--verify-colony` mit 21 Rückholungen nach 24 Unterbrechungen und 49 Aufnahmen erfolgreich. `--verify-niches` bestätigte 193 gestützte Kokons in zwölf Kolonien bis Tick 60 000.

### Körper der Schwarzen Bohnenlaus · Durchgang 47

Neue gemeinsame 3D-Netze für erwachsene Tiere und Nymphen mit feinen Segmenten, seitlichen Höckern und mattem Rücken. Linux `--verify-colony` im Einzellauf bestanden. 48 Linux-Aufnahmen, darunter der direkte Vergleich bei der Honigtauabgabe.

### Blattlausgruppen am Stängel · Durchgang 46

Die drei Bohnen tragen je zwei versetzte Gruppen mit stabilen Saugplätzen. Arbeiterinnen bemerken nur Tiere auf der erreichbaren Stängelseite. Über zwölf .NET-Läufe kam fast gleich viel Zucker zurück (342,8 → 344,9). Linux `--verify-colony`, 48 Aufnahmen und `--verify-niches` (182 versorgte Kokons bei zwölf Kolonien bis Tick 60.000) geprüft.

### Zwei Blickachsen für die lebende Bohne · Durchgang 45

Unter **Wurzeln → Pflanze 3D** lassen sich Spross und Wurzel gemeinsam drehen und neigen. Der pausierte Blick auf die Spitze folgt beiden Reglern. Linux-Build, `--verify-colony` und 48 Aufnahmen erfolgreich.

### Erdkontur an der Grabfront · Durchgang 44

Das Schnittmodell interpoliert die Grenzen der tatsächlich geöffneten Zellen. Rechnerischer Test aller 65 536 lokalen Masken, Linux-Build, `--verify-colony` und 46 Aufnahmen erfolgreich.

### Kontaktschatten auf Bohnen · Durchgang 43

Die Arbeiterinnen schatten ihre direkte Umgebung an der lebenden Bohne ab. Linux-Build, 46 Aufnahmen und `--verify-colony` erfolgreich. Die Aufnahmen von Wurzelspitze und Kammern blieben im Vergleich zu Durchgang 42 unverändert.

### Begegnungen in Seitengängen · Durchgang 42

Ruhende Arbeiterinnen liegen seitlich, laufende weichen aus und bremsen. Linux `--verify-colony` mit 2 016/2 915 räumlich getrennten Nahbegegnungen an Ruheplätzen, `--verify-niches` mit 197 abgestützten Kokons bis Takt 60 000. 46 Aufnahmen mit `gallery-traffic`.

### Gelernte Biegung an Wurzeln · Durchgang 41

Arbeiterinnen erinnern sich an eine blockierte Wand. Linux `--verify-colony` mit 3/6/6 erfolgreichen Wiederannäherungen, 45 Aufnahmen und `--verify-niches` mit 173 abgestützten Kokons bis Tick 60 000.

### Wurzelhaare und Maßstab · Durchgang 40

Die Lupe der Pfahlwurzel zeigt eine räumliche Haarzone auch bei Pause. Der Maßstab der Livekamera folgt dem Zoom. Linux-Bildprüfung mit 1920 × 1080 ergab 140 px für 2 mm bei erwarteten 139,7 px. Nur die vergrößerte Hauptwurzel trägt das Detail.

### Begegnungen im Gründungsschacht · Durchgang 39

Arbeiterinnen weichen im offenen Schacht räumlich aus. Linux `--verify-colony` mit 1.736/1.838 getrennten Gegenverkehrsproben, `--verify-niches` mit 177 abgestützten Kokons in zwölf Kolonien bis Tick 60 000. 45 Aufnahmen einschließlich `passing`.

### Wurzeln in der Schnittebene · Durchgang 38

Der Nestquerschnitt zeigt die Wurzeln, die seine Schicht treffen. „Wurzeln“ zeigt weiter alle Tiefen. Linux-Build, 44 Aufnahmen und `--verify-colony` erfolgreich.

### Wachsende Wurzelspitze · Durchgang 37

**Wurzeln → Pflanze 3D → Wurzelspitze** folgt der Hauptwurzel in Nahansicht. Linux-Build, 44 Aufnahmen und `--verify-colony` bestanden.

### Laufweg auf dem Blattstiel · Durchgang 36

Der Laufweg folgt dem Radius des Blattstiels bis zur Gabel. Linux mit 43 Bildern, `--verify-colony` mit 189/212/248 geprüften Kontakten und `--verify-niches` mit 181 abgelegten Kokons in zwölf Kolonien bis Tick 60.000 bestanden.

### Beide Blattseiten · Durchgang 35

- **Blattläuse → Stopp Blatt** einmal für oben, zweimal für unten. Bei 17/42/73 waren 11/11/12 Oberseiten und 12/12/12 Unterseiten in der Stichprobe vertreten. Unity Linux `--verify-colony`, 43 Aufnahmen und .NET bestanden.
- Eine zusätzliche Messung fand im mittleren Stielabschnitt Laufpunkte bis zu 0,57 mm innerhalb des Stiels. Das betrifft die Bahn der Tiere trotz passender Fußkontakte.

### Fußkontakt an Blatt und Stiel · Durchgang 34

- Der kombinierte Start endete nach der Bilderstellung mit Status 143. `--verify-colony` bestand separat im Linux-Spiel.

- In den Unity-Aufnahmen `leaf-walk` und `petiole` sank der größte gemessene Abstand der Standfüße von 0,1844 bzw. 1,2698 mm auf jeweils unter 0,002 mm. 42 Bilder bei Startwert 42. Das betrifft die Darstellung. Die Laufwege sind unverändert.

### 3D-Ackerbohne und Wurzelkontakt · Durchgang 33

- Unity Linux bestand `--verify-colony` (16/14/14 direkte Ausweichgrabungen) und `--verify-niches` (176 gestützte Kokons in zwölf Kolonien, zuvor 305). 41 Aufnahmen mit `--capture-colony`. Die Verläufe von Unity und .NET unterscheiden sich bei 42 in der Anzahl der Ansätze.

- **Wurzeln → Pflanze 3D** zeigt jede Bohne drehbar mit ihrem Wurzelsystem. Grabende Tiere schonen starke Wurzelachsen, prüfen seitliche Wege und ziehen sich bei Platzmangel zurück.
- In der Kernprüfung mit 17/42/73 blieben alle geprüften Pfahlwurzelkerne intakt. Bei 49 brachte der geänderte Nestverlauf ein Energiedefizit der Königin ans Licht. Sie prüft jetzt vor der Eiablage auch die Reserve für den Grundumsatz. Alle zwölf Königinnen überlebten im .NET-Versuch bis Tick 60.000.

### Begehbare Ackerbohne · Durchgang 32

- Die Domäne beschreibt Stängel, Stiele und gefaltete Fiederblätter gemeinsam mit der Ansicht. Unter **Blattläuse → Stopp Blatt** lässt sich eine erkundende Arbeiterin beobachten.
- Linux-Spiel, 38 Aufnahmen, `--verify-colony` und `--verify-niches` erfolgreich. Drei Startwerte erreichten alle zwölf Umfangssektoren. Die Fußstellung auf gekrümmten Blättern blieb zunächst eine Annäherung.

### Halt am Nektarium · Durchgang 31

- Die Vorderfüße stützen sich beim Nektartrinken auf dem Nebenblatt ab. Der Kopf folgt dem schrumpfenden Tropfen.
- Unity Linux hat die Kolonieprüfung und 37 Aufnahmen abgeschlossen. Gemessene Abstände zwischen Mund und Zielpunkt bei Nektar und Honigtau jeweils 0,0000 mm in der Kontaktaufnahme.

### Nektarfelder am Nebenblatt · Durchgang 30

- Die beiden dunklen Körper wurden durch violette Drüsenfelder im Blatt ersetzt. Die Tropfen haften auch bei abnehmender Menge. Ein Bein verschwindet teilweise hinter dem Nebenblatt.
- Linux `--verify-colony` bestanden, 37 Aufnahmen mit `--capture-colony`. Im Bildpaar `nectar` und `nectar-end` bleibt der linke Tropfen unverändert, rechts verschwindet er. Die Nahrungsbilanz blieb unverändert.

### Halt am runden Stängel · neunundzwanzigster Prüfdurchgang

- Beim Klettern greifen die Tarsen um den Stängel. Beim Trinken weicht die Sammlerin mit ihrem Rumpf einer tiefer sitzenden Laus aus. Sie hält die schräge Position über den Schluck. Überschneidungen einzelner Beine und die schnelle Kehrtwende beim Abstieg bleiben möglich.
- .NET-Ausgabe für 17/42/73 unverändert, Linux `--verify-colony` und `--verify-niches` (305 gestützte Kokons) bestanden. 37 Aufnahmen, neue Prüfung aller sechs Fußpunkte und der Mandibeln. Zwischen `offered` und `drunk` sank der Anteil veränderter Pixel im Ausschnitt um den Hinterleib nach Korrektur des Haltungssprungs von 35,4 auf 1,6 % (Seed 42, 475×280 ab 500/760, ImageMagick AE mit 4 % Toleranz).

### Fühlerkontakt und Honigtau · achtundzwanzigster Prüfdurchgang

- Die Laus bietet ihren vorhandenen Honigtau schrittweise an und zieht ihn nach Abbruch ein. Die Sammlerin richtet ihre Mandibeln auf den Tropfen. Bei Seed 42 und Laus 13 steigt das Angebot von 0,033 auf 0,046. Beim Trinken steigt die Kropffüllung von 21,4 auf 36,9 %.
- .NET und Linux `--verify-colony` erfolgreich (42/58/37 Aufnahmen von Honigtau für 17/42/73), Linux `--verify-niches` mit 305 gestützten Kokons bestanden. 37 Bilder, verglichen wurden `honeydew`, `offered` und `drunk`. Der Abstand der Mundwerkzeuge zum Tropfenmittelpunkt wird beim Aufnahmestopp geprüft. Im Nahbild überschneidet sich der Thorax mit einer tiefer sitzenden Laus.

### Entwicklungsalter der Bohnenlaus · siebenundzwanzigster Prüfdurchgang

- Temperatur verändert Reife, Alterung und Nachwuchs. Nymphen tragen drei Paar helle Wachsflecken. Bei Seed 42 im neunten Wachstumszyklus sind auf der mittleren Pflanze in Kühle 7 von 10 Läusen jung, temperiert 5 von 10. Das ergibt 0,500 gegenüber 0,633 Einheiten Honigtau. Die Obergrenze von zehn Sitzplätzen dämpft den Einfluss auf die Anzahl.
- .NET und Linux `--verify-colony` einschließlich Wechselversuch und Reproduktionsbilanz, Linux `--verify-niches` (305 gestützte Kokons) erfolgreich. 35 Aufnahmen, darunter die Kontrolle `nymphs` mit deaktivierter Jagd. Die sichtbare Tropfenmenge reagiert bisher erst bei Entnahme auf den Besuch.

### Rückweg vom Fallinsekt · sechsundzwanzigster Prüfdurchgang

- Sammlerinnen weichen nach dem Biss zurück und umgehen bei Bedarf auch weitere Hüllen. 3D-Fliege mit Fühlern, Beinen, Flügeladern, matteren Flanken und Augen nach Fotovorlage.
- .NET, 17/42/73 bis Tick 36.000. Körpermitte innerhalb einer Kapsel um die Fliegenachse (Halbachse 0,155 Welteinheiten, Radius 1 mm) bei 2.904/14.942 → 52/19.537 Rückwegschritten am Boden, Lastpunkt 2.703 → 524. Längster Oberflächenabschnitt mit Fliegenstück 90 Ticks. Am Schacht bleiben Überschneidungen möglich.
- Bei Startwert 42 fand bis Tick 8.500 erst ein Nektarbesuch statt. Der Test verlangt weiterhin frühe Aufnahme und prüft die beidseitige Nutzung jetzt bis Tick 18.000 (32/29, 16/18, 25/24). .NET und Linux `--verify-colony`, Linux `--verify-niches` mit 305 gestützten Kokons sowie 34 Aufnahmen erfolgreich. Verglichen wurden `fly` und `fly-remains`. Nächste Lücke ist der Temperatureinfluss auf Läuse.

### Energie nach dem Teilen · fünfundzwanzigster Prüfdurchgang

- Empfängerinnen verwerten Zucker auch bei Abbruch und abgewiesener Abgabe schrittweise. Neue Prüfungen bilanzieren beide Kröpfe und Energie. **Stopp beim Teilen** zeigt sechs Einzelschritte später für Nr. 5 in der Linux-Aufnahme 71,8 → 72,6 % Energie.
- .NET, Startwerte 17/42/73. Bis Tick 36.000 Weitergaben nach Empfang 12/21/24 → 29/28/16, lebende Arbeiterinnen 82/76/85 → 59/59/77. Bis Tick 46.000 Bestand 91/99/93 → 94/94/95. Die Umstellung verschiebt den Verlauf. Drei Läufe belegen keinen langfristigen Vorteil.
- .NET und Linux `--verify-colony`, Linux `--verify-niches` (312 gestützte Kokons in zwölf Kolonien bis Tick 60.000), 34 Aufnahmen einschließlich `after-exchange` erfolgreich. Im Gründungsraum überlagern sich nach dem Austausch teils die Tiere. In der Außenansicht fallen die sehr gleichförmigen Fliegenkörper auf.

### Fundorte und Eiweißsuche · vierundzwanzigster Prüfdurchgang

- Fliegenreste liegen je nach Startwert anders. Eine Arbeiterin sucht bei Eiweißbedarf zunächst kurz am Boden und prüft freie, nahe Fraßstellen. Blickrichtung, Zugriff und 3D-Körper verwenden denselben Kontaktpunkt. Der Suchradius von 10 mm ist eine Spielannahme. 8 mm ohne Bodensuche ließen in einem Kontrolllauf den Bruttransporttest scheitern.
- .NET, Startwerte 17/42/73 bis Tick 36.000, vorher → nachher. Angekommenes Eiweiß 45,48/48,70/39,85 → 48,14/43,90/50,67, Schlupf 82/81/68 → 82/76/85, Erweiterungen 192/195/187 → 215/196/194. Kein einheitlicher Wachstumseffekt.
- .NET-Prüfung, Linux-Build, `--verify-colony`, `--verify-niches` (433 gestützte Kokons in zwölf Kolonien bis Tick 60.000) und 33 Aufnahmen erfolgreich. Sichtprüfung am Fundort und im Überblick. Offen bleibt die Energieaufnahme nach einer Übergabe unter Arbeiterinnen.

### Eigenversorgung auf dem Rückweg · dreiundzwanzigster Prüfdurchgang

- Sammlerinnen entnehmen beim Rückweg bis zu 0,0035 Einheiten Zucker
  je Tick. Der Test mit fast erschöpfter Arbeiterin prüft Schrittkosten,
  Umwandlung und Ausschluss fester Beute. In den normalen Läufen vor
  und nach dem Eingriff gab es keine zuckerbeladene Arbeiterin unter 1 %
  Energie. Die Änderung korrigiert den Zeitverlauf der Nahrungsnutzung.
- .NET, Startwerte 17/42/73 bis Tick 36.000. Zuckerübergabe an die
  Königin 28,500/29,051/28,144 → 28,582/29,196/28,060. Schlupf
  80/82/67 → 82/81/68. Der geringe Unterschied erlaubt keine Aussage
  über einen Wachstumsvorteil.
- **Blattläuse → Abstieg**, Startwert 42, sechs Einzelschritte. In
  `descent.png` steigt die Energie von Sammlerin 7 von 33,6 auf 35,2 %
  und die Kropffüllung fällt von 36,7 auf 30,5 %. 33 Ansichten geprüft.
  Linux `--verify-colony` bestanden. Kokonbergung nach zweitem Ausfall
  in 7/12 Fällen gegenüber 8/12 unter .NET. Die Läufe sind zwischen
  Laufzeitumgebungen nicht identisch. Linux `--verify-niches` fand
  416 gestützte Kokons in zwölf Kolonien
  bis Tick 60.000. Nächste Prüfung gilt der Verteilung der Insektenfunde.

### Teilen im Schacht · zweiundzwanzigster Prüfdurchgang

- Startwerte 17/42/73, jeweils 36.000 Ticks. Bei 318/431, 345/467
  und 202/285 Kontakten wich der Körperabstand beim ersten Schluck um
  mehr als 0,2 mm von der rechnerischen Reichweite ab. Schwelle im
  Modell 0,015 bei 0,075 Welteinheiten pro mm. Die Reichweite ist
  0,164 mal der Summe der beiden Größenfaktoren.
- Bei Nachrechnung der früheren Kopfneigung lag der Abstand der
  Mundanker in 287, 303 und 183 Fällen über 0,2 mm. Das misst die
  Geometrie, keine biologische Toleranz. Der Adapter nutzt jetzt die
  beiden individuellen Größen und ihren Abstand. **Stopp beim Teilen**
  zentriert den Kontakt. Der Linux-Test prüft die Mundanker am ersten
  erfassten Paar mit einer Toleranz von 0,001 Welteinheiten.
- .NET-Ergebnis identisch mit Durchgang 21. Linux `--verify-colony`
  und `--verify-niches` bestanden, 423 gestützte Kokons in zwölf
  Kolonien bis Tick 60.000. 32 Aufnahmen gesichtet. Bei Startwert 42
  und Tick 7.264 liegt der Nektar zwischen den Mandibeln. Als Nächstes
  die Eigenversorgung beladener Arbeiterinnen auf langen Wegen prüfen.

### Sichtbarer Mundkontakt · einundzwanzigster Prüfdurchgang

- 32 Linux-Ansichten geprüft. Bei Startwert 42 ist der erste Tropfen
  jetzt über der Larve zu sehen. Die beiden animierten Mundpositionen
  liegen dabei weniger als 0,001 Welteinheiten auseinander. Füße,
  Tierpositionen und Gelege bleiben unverändert.
- Vergleich der Projektion bei 17/42/73 bis Tick 36.000. Von 6.016
  Schlucken lagen bei angenommener früherer Kontakthöhe 0,058 rund
  1.815 hinter dem Begrenzungsrechteck vorderer Brut, bei 0,1485 noch
  61. Grobe Schätzung mit halber Brutlänge als Höhe und 0,026 seitlichem
  Zuschlag, keine Messung verdeckter Bildpunkte.
- .NET und Linux `--verify-colony` bestanden. Die .NET-Ergebniszeile
  stimmt mit Durchgang 20 überein. Linux `--verify-niches` bestätigte
  423 gestützte Kokons in zwölf Kolonien bis Tick 60.000. Nächste
  Sichtprüfung an den Begegnungen der Arbeiterinnen im engen Schacht.

### Königin im Mundkontakt · zwanzigster Prüfdurchgang

- Die Königin nimmt Flüssigkeit nur in Ruhe an. Vier Kontaktticks
  gehen vier Schlucken voraus. Beim Abbruch bleibt die bisherige Ration
  erhalten. **Königin → Stopp bei Zuckerübergabe** zeigt beide Kröpfe.
- .NET mit 17/42/73 bis Tick 36.000. Vorher fielen 230 von 1.602
  Einzelübergaben mit Brutpflege oder Eiablage zusammen. Nun 479/521/504
  Übergaben in je vier Schritten ohne Überschneidung. Die Zuckersummen
  änderten sich von 29,391/28,659/27,328 auf 28,500/29,051/28,144.
- .NET und Linux `--verify-colony` bestanden. Linux `--verify-niches`
  prüfte 423 gestützte Kokons in zwölf Kolonien bis Tick 60.000.
  32 Aufnahmen. Beim ersten Kontakt verdeckt eine Larve Teile der
  Mundwerkzeuge. Als Nächstes den Platzbedarf im Gelege prüfen.

### Rekrutierung und Rückwege · neunzehnter Prüfdurchgang

- Persönliche Schwellen bestimmen, ob eine Arbeiterin markiert. Keine
  Mehrfachdosis beim Stillstand. **Duftspur zeigen** zählt auch die
  markierten Rückwege und die Richtungswahlen am Ausgang.
- .NET bei 17/42/73 bis Tick 36.000. Markierungen auf 389/834, 361/817
  und 295/549 Rückwegen mit Zucker. Mittlere Signalstärke aller 97 Orte
  ab Tick 6.000 alle 40 Ticks von 0,299/0,294/0,213 auf 0,208/0,209/0,161.
  Richtungswahlen 8/7/11 statt 14/6/15. Keine empirische Kalibrierung.
- Beim ersten Transport gelang in 0 von 12 Läufen die Bergung. Bei
  Unterbrechung des zweiten Kokons in frischen Läufen gelang sie 4 von
  12 Mal. Beide Reihen prüfen Ablage und Schlupf. Die Aufnahme nutzt
  den zweiten Kokon von Startwert 17. .NET und Linux `--verify-colony`
  bestanden, 32 Aufnahmen. Linux `--verify-niches` mit 460 gestützten
  Kokons bis Tick 60.000. Als Nächstes Übergabe an die Königin prüfen.

### Nektar schluckweise aufnehmen · achtzehnter Prüfdurchgang

- Tropfen und Kropf ändern sich pro Schluck. Die benachbarte Blattspreite
  verdeckt den Kopf nicht mehr. Die Aufnahmen `nectar` und `nectar-end`
  zeigen dieselbe Sammlerin bei 25 und rund 61 Prozent Kropffüllung.
- .NET bis Tick 36.000 bei 17/42/73. 335/327/196 Besuche mit Restladung,
  davon 22/19/15 mit vier Zunahmen. Kleine Tropfen reichen oft nur für
  einen Teil der möglichen Menge. 79/77/52 geschlüpfte Arbeiterinnen.
- .NET und Linux `--verify-colony` bestanden, 32 Aufnahmen. Linux
  `--verify-niches` mit 425 gestützten Kokons in zwölf Kolonien bis
  Tick 60.000. Nächste Prüfung betrifft Kropffüllung und Rekrutierung.

### Nektar an beiden Nebenblättern · siebzehnter Prüfdurchgang

- Zwei einzeln trinkbare Drüsen teilen das Angebot. Der Stopp bei Nektar
  zeigt die Aufnahme. Im Bild verdeckt ein Blatt einen Teil des Kopfes.
- .NET, Startwerte 17/42/73 bis Tick 36.000, jeweils ohne Eingriffe.
  Rechts nach acht Kontaktticks mit Ladung zuvor 0/0/0, jetzt 150/151/110.
  Links zuvor 181/170/177, jetzt 163/163/88. Schlupfzahlen von 75/69/73
  auf 76/78/54. Ein genereller Wachstumsvorteil ist daraus nicht abzuleiten.
- .NET und Linux `--verify-colony` bestanden. Im Linux-Langtest 480 gestützte
  Kokons in zwölf Kolonien bis Tick 60.000. 31 Bilder erzeugt, Nektar und
  Honigtau verglichen. Als Nächstes Sicht auf den Kontakt am Stängel prüfen.

### Boden im Brutraum · sechzehnter Prüfdurchgang

- Querschnitt und Bodenkontakt der Brut abgeglichen. In 759
  Beobachtungen vor der Öffnung (jeder zehnte Tick, Saatwerte
  17/42/73) lag die Brut auf festem Boden. 343 Beobachtungen
  entfielen auf die im Schnitt bisher ausgeblendete Vorderseite.
  Der Höhenunterschied betrug bis zu 5/6/6 Zellen. Die Kante folgt
  nun dem Gelände. Die Darstellung lässt beide Tiefen sichtbar.
- .NET und Linux `--verify-colony` bestanden. Linux `--verify-niches`
  prüfte 436 abgestützte Kokons in zwölf Kolonien bis Tick 60000.
  30 Ansichten unter `build/unity/reference/nursery/` geprüft,
  insbesondere `brood`, `cocoon` und `queen-fed`. Keine Messung am iPhone.
- Nächste Prüfung am Nebenblatt der Ackerbohne. Derzeit sammeln
  Arbeiterinnen rechts auch an gut versorgten Pflanzen keinen Nektar.

### Zucker im Kropf der Königin · fünfzehnter Prüfdurchgang

- Erneute Prüfung der zwölf Konzepte und 30 Spielansichten. Ein
  Energiekonto ersetzt die auseinanderlaufenden Werte von Individuum
  und Kolonie. **Königin → Stopp bei Zuckerübergabe** zeigt bei
  Saatwert 42 und Tick 5787 den ersten Honigtau im Kropf (43,2 %)
  bei 60 % Energie. Siehe `build/unity/reference/queen-crop/queen-fed.png`.
- .NET bis Tick 36000 für 17/42/73. Zuvor lagen 28766/29239/29410
  Beobachtungen nach der Öffnung über 100 % Energie, nun keine.
  Spitzenwert 90 %, Schlupfzahl 75/69/73. Der Einzeltest prüft
  Grundumsatz, Aufnahme, Speicherung und Mobilisierung von Fett.
- Kolonieprüfung in .NET und Linux. Bei veränderten Verkehrszeiten
  fand in der Dreiergruppe keine Besucherin die zurückgelassene Brut.
  Besuchende Arbeiterinnen prüfen nun auch am Ruheplatz und auf dem
  Rückweg. In der vollständigen Nischenserie gelang die Bergung
  in 2 von 12 Läufen. Das Bildpaar verwendet Saatwert 45.
  Linux prüfte außerdem 436 gestützte Kokons bis Tick 60000.
  Wiederholungen sind innerhalb der Laufzeit stabil. Bei Saatwert 17
  zählen .NET und Linux 343 bzw. 342 Austauschvorgänge.
- Offen bleiben der sichtbare Bodenkontakt der Brut im Gründungsraum
  und die räumliche Trennung mehrerer Arbeiterinnen bei der Übergabe.

### Nachtrinken am Stängel · vierzehnter Prüfdurchgang

- Erneute Prüfung der zwölf Konzepte und 29 Ansichten. Die Portion
  jeder Laus hängt von Größe und Pflanzensaft ab. Sammlerinnen
  können mehrere Tropfen am selben Stängel aufnehmen. **Blattläuse
  → Stopp bei nächster Laus** hält mitten im Kontakt an. Siehe
  `build/unity/reference/honeydew/honeydew.png` bei Tick 6521.
- .NET und Linux bestanden die Kolonieprüfung. Von 55/47/52
  Honigtauaufnahmen bis Tick 8500 bei Seed 17/42/73 waren 34/34/31
  weitere Portionen derselben Tour. Tests decken Kontaktzeit,
  Kropfgrenze und Überschuss ab. Linux prüfte außerdem 452 gestützte
  Kokons in zwölf Kolonien bis Tick 60000. Die Aufnahme der
  Kokonbergung verwendet nun den erfolgreichen Lauf mit Seed 73.
- Rückwirkung auf den Ausbau und die Versorgung beobachten. In der
  .NET-Stichprobe schlüpften bis Tick 36000 nun 72/86/87 Tiere.
  Die Portionsgrößen sind Spielwerte. Eine quantitative Prüfung der
  Zufuhr gegenüber dem Energiebedarf bleibt offen.

### Größenverhältnis am Fressplatz · dreizehnter Prüfdurchgang

- Erneute Prüfung der zwölf Konzepte und 28 Ansichten. Eine 6 mm
  lange Stubenfliege ersetzt die 2,4 mm lange Essigfliege. Das
  Größenverhältnis zur Bohnenlaus passt besser zum Ertrag. Die
  Arbeiterin wendet sich zum Hinterleib und trägt ein unregelmäßiges
  Stück weg. Siehe `build/unity/reference/housefly/fly.png` und
  `fly-remains.png`. Beim Wenden überlappen sich die Silhouetten.
- .NET und Linux bestanden die Kolonieprüfung. Bei Seed 17/42/73
  bis Tick 36000 kamen 32,66/20,24/29,14 Eiweißeinheiten an.
  46/27/45 Arbeiterinnen schlüpften. Änderungen der Weglänge
  beeinflussen auch spätere Begegnungen und Ausbauten. Linux prüfte
  zusätzlich 288 gestützte Kokons in zwölf Kolonien bis Tick 60000.
- Offen bleiben der tatsächliche verwertbare Anteil je Insekt,
  die Menge an Honigtau je Laus und die Messung am iPhone.

### Einzelne Fallinsekten · zwölfter Prüfdurchgang

- Die zwölf Konzepte und ihre Wechselwirkungen erneut an Kolonieläufen
  und 28 Bildern geprüft. Vorher ließ jeder Neuzugang eine alte Fliege
  wachsen. Nun haben beide eigene Fressplätze, Vorräte und Hüllen.
- .NET und Linux bestanden die Kolonieprüfung und den Langtest mit
  306 gestützten Kokons in zwölf Kolonien bis Tick 60000. Bei Seed
  17/42/73 bis Tick 36000 kamen 31,20/18,97/20,76 Eiweißeinheiten an.
  50/25/24 Arbeiterinnen schlüpften. Bei zwei von drei unterbrochenen
  Transporten wurde der Kokon geborgen.
- `build/unity/reference/litter/fly.png` und `fly-remains.png` zeigen
  denselben Fund sechs Ticks auseinander. Die getragene Portion ist
  noch rund. Im Seitenbild überdecken sich Tiere teilweise.
- Offen bleiben die Größenrelation von Beute und Nährwert, die
  Häufigkeit des Eintrags und die Messung am iPhone.

### Bergung im Gang · elfter Prüfdurchgang

- **Brut folgen → Stopp beim Transport → Trägerin entfernen** lässt
  einen Kokon auf den Gangboden sinken. Vorbeikommende Arbeiterinnen
  können ihn aufnehmen und entlang ihrer eigenen Route zurückbringen.
- .NET und Linux bestanden die Kolonieprüfung. Bei Seed 17 wurde Kokon
  65 von Arbeiterin 22 geborgen. Bei 42 und 73 schlüpfte die Arbeiterin
  am Fundort. Eine garantierte Bergung gibt es nicht.
- Geometrieprobe über 8.299 mögliche Ablagen im Gang ohne Wanddurchtritt,
  davon 7.234 quer. Linux-Langtest mit 351 gestützten Kokons über zwölf
  Kolonien bis Tick 60000. 27 Aufnahmen in
  `build/unity/reference/cocoon-return/`, darunter dieselbe Kennung vor
  und nach dem Aufnehmen. Keine Prüfung am iPhone. Im Gedränge können
  Körper und Beine einander durchdringen.
- Als Nächstes einzelne Futterreste und die sichtbare Entnahme prüfen.

### Sozialmagen und Weitergabe · zehnter Prüfdurchgang

- Empfangene Flüssigkeit bleibt bis zum Eigenverbrauch oder der nächsten
  Weitergabe im individuellen Sozialmagen. **Stopp beim Teilen** zeigt
  Quelle, Energie und Füllstand beider Beteiligten.
- .NET und Linux bestanden die Kolonieprüfung. Bei 17/42/73 bis Tick 36000
  gab es 97/89/100 Kontakte mit Übergabe und 2/2/1 Weitergaben ohne
  erneutes Sammeln. Mit 90 Ticks Pause für beide Seiten waren es 0/0/0
  Weitergaben. Vier Ticks Erholung für die Empfängerin sind eine Annahme.
- Linux-Langtest über zwölf Kolonien bis Tick 60000 mit 329 gestützten
  Kokons vor der letzten Textverschiebung. 25 Aufnahmen unter
  `build/unity/reference/social-crop/`. Beschriftung der Kontaktaufnahme
  nach dem neuen Build visuell geprüft. iPhone und Handbetrieb offen.
- Als Nächstes die Ablage von Brut bei unterbrochenem Transport prüfen.

### Larvenversorgung und Schlupf · neunter Prüfdurchgang

- Die individuelle Futtermenge wirkt über die Verpuppung hinaus auf
  Körpergröße und Energievorrat. **Brut folgen** zeigt die Länge und
  je nach Stadium die Versorgung oder die erwartete Startenergie.
- .NET und Linux bestanden die Kolonieprüfung und den Langtest über
  zwölf Kolonien bis Tick 60000. Alle 264 beobachteten Kokons behielten
  ihre Auflage. 25 Bilder unter `build/unity/reference/brood-condition/`.
  Larven, Kokons und Ablage im Seitengang wurden visuell geprüft.
- .NET-Vergleich bis Tick 36000 für 17/42/73. Pro Saatwert schlüpften
  drei Arbeiterinnen vor der ersten Versorgung der Königin mit je 80 %
  Startenergie. Die späteren 20/25/46 Tiere starteten im Mittel mit
  88,2/88,7/90,7 %. Zuvor starteten alle mit 100 %. Die Streuung der
  Koloniegrößen erlaubt keine Aussage über einen Überlebensvorteil.
- Nächste Prüfung am Übergang von Flüssignahrung zu Sozialmagen und
  Eigenversorgung. Manuelle Bedienung und iPhone bleiben ungeprüft.

### Futteraustausch · achter Prüfdurchgang

- **Stopp beim Teilen** zeigt den ersten Schluck eines Kontakts zwischen
  Arbeiterinnen. Je Kontakt gibt es bis zu vier Teilmengen. Der Test
  prüft Bilanz, Abbruch, Doppelausführung und die Anzahl der Übergaben.
- .NET und Linux-Player bestanden `--verify-colony`. Für die Saatwerte
  17/42/73 waren es 32/33/26 Kontakte mit Transfer bis Tick 36000.
  Erste Schlucke in .NET bei Tick 15199/10259/8858. Im Linux-Langtest
  `--verify-niches` blieben 277 Kokons in zwölf Kolonien bis zum
  Schlupf oder Testende bei Tick 60000 gestützt.
- 24 Bilder in `build/unity/reference/nest-social/`. Sichtkontrolle
  von Übergabe an die Königin, Pigmentierung und Stopp beim Teilen
  (Saatwert 42, Tick 10259). Die Aufnahme nutzt dieselbe Schrittprüfung
  wie die Schaltfläche. Keine manuelle Eingabeprüfung oder iPhone-Messung.
- Nächster Versuch gemäß [Realitätsprüfung](UNITY_REALISM.md) ist die
  Reaktion der Brutträgerinnen auf veränderte Feuchte nach der Ablage.
  Für den Stoffwechsel bleiben der Energieübergang beim Schlupf und
  die Weitergabe von aufgenommenem Zucker durch die Empfängerin offen.

### Schlupf und Pigmentierung · siebter Prüfdurchgang

- Die Kutikula dunkelt nach dem Schlupf weiter nach. Der Linux-Player
  zeigt die erste Arbeiterin in drei Altersstufen. Gemeinsame Materialien
  lassen die Augen, die Ladung und die Wölbung des Kropfs unabhängig.
- .NET und Linux bestanden den Standardversuch. Im Linux-Langtest
  blieben 277 von 277 Kokons gestützt. Sichtkontrolle von Standortsuche,
  Schlupf, Rückweg und ausgefärbter Arbeiterin. Die Aufnahmereihenfolge
  wurde danach korrigiert, damit die erste Abgabe vor der letzten
  Farbaufnahme liegt.

### Brut und Grabfronten · sechster Prüfdurchgang

- Belegte Auflagen und laufende Grabungen schützen sich gegenseitig.
  Die Kamera folgt der größten erreichten Tiefe. Der Rückweg führt
  wieder zum Aufnahmeort des Kokons.
- .NET, zwölf Saatwerte bis Tick 60000 mit Wechselwetter. Vorher
  verloren 6 von 269 seitlich abgelegten Kokons mindestens eine Stütze.
  Mit der Änderung blieben 277 von 277 gestützt. Die Läufe entwickelten
  sich unterschiedlich. `--verify-niches` prüft die Auflage in jedem Tick.
  Der Standardversuch bestand mit 355/474/535 Griffen im Wurzelbereich.

### Standort und Nestboden · fünfter Prüfdurchgang

- [Nestbau](NEST_CONSTRUCTION.md) verbindet Standortsuche, lokalen
  Grabaufwand, Wasserhaushalt, Wurzelgeometrie und Nischenwahl.
  **Nestbau** zeigt den Bodenindex und zählt Griffe im Wurzelbereich.
- .NET und Linux-Player bestanden `--verify-colony` mit Saatwerten
  17/42/73. Bis Tick 36000 gab es 355/748/696 Griffe im Wurzelbereich.
  Ein isolierter Ausflug darf im Test bis zu 1200 statt 400 Schritte
  dauern, da wurzelgebundene Erde mehr Griffe erfordert.
  Zwölf .NET-Läufe bis Tick 60000 mit Wechselwetter erreichten
  80–126 lebende Arbeiterinnen. 20 Aufnahmen unter
  `build/unity/reference/nest-check/`, Schacht, Wurzeln, Seitengänge
  und Kokon gesichtet.
- Anschlussprüfung über dieselben zwölf Läufe ergab bei sechs von
  269 seitlich abgelegten Kokons Verlust der Bodenauflage während
  weiterer Grabung. Der sechste Durchgang behebt diesen Fehler.

### Temperatur und Gesamtprüfung · vierter Prüfdurchgang

- Die [Realitätsprüfung](UNITY_REALISM.md) erfasst zwölf Bereiche der
  laufenden Simulation, ihre sichtbaren Folgen und offenen Modellgrenzen.
  **Temperiert** schaltet über **Kühl** zu **Hitze**. Das zusätzliche
  Sterberisiko endet mit dem Umschalten. Entwicklung und Verluste sind
  relative Modellwerte ohne Zuordnung zu konkreten Temperaturen.
- .NET und neu gebauter Linux-Player (`--verify-colony`) bestanden.
  Bei Saatwert 17/42/73 schlüpfte die erste Arbeiterin unter Hitze bei
  Tick 5161/5111/5111 gegenüber 5288/5238/5238. Bis Tick 18000 gab es
  3/4/3 Hitzeverluste. Die Materialbilanz blieb auch dabei erhalten.
  Die zwölf langen .NET-Kontrollläufe des dritten Durchgangs lieferten
  bis Tick 60000 bei Wiederholung identische Protokolle.
- `--capture-colony` erzeugte 20 Aufnahmen unter
  `build/unity/reference/final-check/`. Sichtkontrolle unter anderem
  von Ablage, Transport, Fliege, Beute und Seitenkammern. Engstellen
  verdecken teils die getragene Brut, im Schacht überlagern sich Tiere.
  Temperaturwechsel über den Anwendungsfall getestet. Manuelle Bedienung
  des Schalters und Leistung auf dem iPhone SE 2020 bleiben offen.
- Als Nächstes lokale Feuchte in Seitennischen und den Einfluss der
  Wurzeln auf das Graben untersuchen. Für eine Prüfung zwei gleich
  zugängliche Nischen mit wechselnder Feuchte vergleichen.

### Bodenauflage und Materialverlust · dritter Prüfdurchgang

- Die Länge der Brut folgt im Kern demselben Maßstab wie Pflanzen und
  Insekten. Eine belegbare Nische braucht Boden unter beiden Hälften
  des Kokons. Nach Entfernen der Öffnerin bleibt ihre Erde an Ort und
  Stelle, auch mitten im Abtrag. Die Tests zählen die offenen Bodenproben
  unabhängig von den Transportzählern.
- .NET erfolgreich. Bei 17/42/73 bis Tick 36000 wurden 5/3/4 Kokons
  getragen. Davon schlüpften 0/2/1 abseits der Gründungskammer. Nicht
  jeder Gang eignet sich als Ablage. Im Fangversuch 57/59/77 Fänge und
  Bestandssummen 2453/2473/2428 gegenüber jeweils 2553. Bei 17, 40–49 und
  73 ohne Fang bis Tick 60000 überlebten alle Königinnen, die Kolonien
  hatten 74–152 Arbeiterinnen.

### Ernährung und Blattläuse · zweiter Prüfdurchgang

- Fliegen liegen am Boden, die Arbeiterinnen wenden sich ihnen beim
  Fressen zu. **Läuse als Beute** aktiviert einen Hypothesentest.
  Standardmäßig bleibt der Fang aus. Die Anzeige trennt lebende und
  erbeutete Läuse. Die Zeitangabe der Pflanze zählt Wachstumszyklen.
- Linux-Player gebaut, `--verify-colony` und 20 Aufnahmen mit
  `--capture-colony` erfolgreich. Geprüft wurden unter anderem Fliege,
  Beutetransport, belegte Kammern und Kokons. Am Boden der Seitennische
  verdeckt Erdreich einen Teil des Kokons. Das wird erneut geprüft.
- Erweiterte .NET-Prüfung bei 17/42/73 bis Tick 36000 bestanden.
  Fänge 62/55/60 gegenüber 0, Summen der 128 Bestandsproben
  2439/2473/2461 gegenüber jeweils 2553. Ohne Fang 9/3/4 transportierte
  Kokons und insgesamt acht beobachtete Schlupfvorgänge in Seitennischen.
  Zusätzliche lokale .NET-Läufe bei 17, 40–49 und 73 ohne Fang bis Tick
  60000 mit lebender Königin in allen zwölf Läufen. Das sind
  Modellprüfungen, keine biologische Kalibrierung.

### Brut und Raumnutzung · erster Prüfdurchgang

- Der Linux-Player ist neu gebaut. **Brut folgen** zeigt das Gelege,
  bevorzugt getragene Kokons und danach belegte Seitenkammern. Zoomen
  und Verschieben lösen die Verfolgung. **Duftspur zeigen** und
  **Nestbau** bleiben verfügbar.
- .NET und Linux-Player mit `--verify-colony` bestanden. Für 17/42/73
  bis Tick 36000 wurden 12/5/6 verschiedene getragene Kokons beobachtet.
  Neun Tiere schlüpften nach beobachtetem Transport außerhalb der
  Gründungskammer. Erste drei Arbeiterinnen je Lauf mit Größenfaktor
  0,879, die letzten 25 im .NET-Vergleich im Mittel 0,933/0,923/0,927.
  Das sind interne Modellwerte. Die älteren Messreihen weiter unten
  beziehen sich auf frühere Versionen.
- Mit `--capture-colony` unter Linux Gründung, Brut, Übergabe, Austausch
  unter Arbeiterinnen, Seitenkammern und Spur überprüft. Bei Saatwert 42
  zeigen `brood-haul.png` und `brood-niche.png` den Transport und eine
  Ablage. Das Gelege liegt nun an offenen Bodenproben. Bei hoher Dichte
  überlagern sich weiter Tiere und Kokons an der unebenen Bodenlinie.
  Als Nächstes Futteraufnahme und ökologische Wechselwirkungen prüfen.

### Laufende Kolonie

- **Nestbau** folgt den Seitengängen bis zum manuellen Zoom oder
  Verschieben. In der laufenden Kolonie bei Saatwert 42, Wechselwetter
  und 32× zwischen Tick 18000 und 36000 beobachten. Die Arbeiterinnen
  orientieren sich an beiden Wänden. Nach anhaltender Enge oder beim
  Eintritt in eine Nische können sie abbiegen und diese erweitern.
  Abstand zur Wand und verfügbarer Platz begrenzen den Abtrag.
  [Mechanismus und Messverfahren](BIOLOGY.md#nestausbau-nach-der-gründung-in-unity)
- Bei Tick 36000 ergab dieselbe Schnittmessung auf dem Vorgänger
  `b2c3c05` für 17/42/73 keine separate Seitenkammer. Mit der neuen
  Grabstellenwahl betrugen die Kreisdurchmesser links/rechts in mm
  5,50/5,83, 4,83/6,17 und 5,17/5,83. .NET und der neu gebaute
  Linux-Player bestanden `--verify-colony` einschließlich Materialbilanz.
  Die Bilder `passages.png` und `galleries.png` aus `--capture-colony`
  wurden geprüft. Die Arbeiterinnen graben weiter in der mittleren
  Schicht. Die Brut bleibt vorerst in der Gründungskammer.
- Ergänzender .NET-Lauf bei Wechselwetter mit Saatwerten 40–49.
  Bei Tick 30000 hatten alle zehn Kolonien beidseits eine messbare
  Erweiterung. Bei 43 und 49 erschöpfte die Königin ihre Energie bei
  Tick 35709 bzw. 33858. Im Vorgänger überlebten diese beiden bis
  Tick 36000. Ab Tick 30400 gab es dort im neuen Lauf keine weiteren
  Ablagen mehr, die Zuckerlieferungen deckten zuletzt den Bedarf nicht.
  Nächster Prüfpunkt ist die langfristige Nahrungssuche bei rund 50
  Arbeiterinnen. WebGL und iPhone bleiben ungeprüft.

- **Wurzeln** zeigt alle drei Ackerbohnen mit Maßangaben zur mittleren.
  Jede Pflanze besitzt ein [Wurzelsystem](BIOLOGY.md#wurzelsystem-der-ackerbohne-in-unity).
  `BeanRootSystem` bestimmt Wachstum und Wasseraufnahme, `RootSection`
  projiziert die Wurzelkörper ins Bodenmaterial. Neue Fiederblätter,
  Nebenblätter, Blattadern und Wurzelhälse ergänzen das Sprossmodell.
  `--capture-colony` schreibt zusätzlich `roots.png` und `grown.png`.
  Der grabbare Bereich endet weiter bei 5,3 cm. Wurzeln behindern
  die Ameisen bisher nicht. Mobile Leistung und WebGL sind ungeprüft.
- Vergleich im .NET-Test mit Seed 42 nach 3360 Ticks. Die mittlere
  Pfahlwurzel wuchs von 10,0 cm auf 14,1 cm bei Wechselwetter und auf
  10,6 cm bei Trockenheit. Die Prüfungen umfassen außerdem feste
  Verzweigungsansätze, Verjüngung, Wasseraufnahme und Reproduzierbarkeit.

- **Oberfläche** zeigt die Ackerbohnen, **Blattläuse** die mittlere
  Pflanze in Nahaufnahme. Im Linux-Player mit Seed 42 erscheinen die
  ersten Arbeiterinnen ab Tick 5167. Nach der Nestöffnung auf 1×
  wechseln und das Trinken am Hinterleib beobachten.
  [Maßstab und Quellen](BIOLOGY.md#ackerbohne-und-schwarze-bohnenlaus-in-unity)
- `BroadBean` wächst und erzeugt extrafloralen Nektar. Jede
  `BlackBeanAphid` entwickelt sich und scheidet ihren eigenen Honigtau aus.
  `SurfaceAnatomy` und `Bean.shader` stellen sie in beiden Modi dar.
  Die Kameraaufnahmen **beans.png** und **aphids.png** liegen nach
  `--capture-colony` im gewählten Zielverzeichnis.
- .NET und Linux-Player mit `--verify-colony` bestanden. Für 17/42/73
  gab es bis Tick 8500 jeweils 27/32/28 Honigtauaufnahmen mit verbleibender
  Ladung. Die Tests prüfen unter anderem eine lausfreie Kontrollpflanze,
  einzelne Entnahmen, Nachwachsen, erneute Sekretion und Dürre.
  Bei Seed 42 gelangten 3,165 Zuckereinheiten zur Königin, bei
  Trockenheit 0. Beide Bildserien liefen einschließlich Wetter- und
  Zoomprüfung. Übersichten und Nahaufnahme beim Trinken visuell geprüft.
  Die Läuse bleiben ortsfest. Kletterwege und Fußkontakt sind angenähert,
  mehrere Tiere können sich beim Vorbeilaufen überschneiden. Als Nächstes
  die Darstellung auf dem iPhone und das Verhalten bei hohem Andrang prüfen.

- Königin und Arbeiterinnen verwenden in Unity eigene Körperprofile nach
  [Lasius niger](BIOLOGY.md#körperform-von-lasius-niger-in-unity).
  **Neustart → Königin** zeigt die Gründerin im Profil. In der
  **Grabaufnahme** lässt sich die Arbeiterin mit Erdladung vergleichen.
  Die prozeduralen Formen und das Material liegen in `AntAnatomy.cs`
  und `Cuticle.shader`. Die Simulation bleibt unverändert.
- Linux-Player neu gebaut und `--verify-colony` mit Seeds 17/42/73
  bestanden. `--capture-colony` erzeugt jetzt zusätzlich `queen-profile.png`.
  Die Seitenansicht, die Rückenansicht im Schacht und die Grabhandlungen
  aus `--capture-excavation` wurden visuell geprüft. In engen Gängen können
  Beine und Fühler im Erdreich verschwinden. Bewegungen der einzelnen
  Fußglieder, Behaarung und Reflexe sind angenähert. Web und iPhone
  wurden mit diesen Modellen noch nicht getestet.

- Im Unity-Versuch verwenden Material und Wegprüfung dasselbe Raster
  mit 541 × 320 × 5 Proben. Der Abstand im Schnitt beträgt rund 0,17 mm.
  Arbeiterinnen prüfen auch schräge Passagen auf individuelle Körperfreiheit.
  Die Tiefenauflösung bleibt unverändert. Marching Squares bildet die
  Konturen ab. Bei 1× und 4× endet ein Bild spätestens nach einem Tick mit
  Materialänderung. Bei mehrfachem Zeitraffer ab 8× können mehrere Griffe
  im selben Bild liegen. Zum Beobachten **Kolonie live** starten, während
  des Grabens **Königin** oder später **Kammer** wählen und per **Einzeltick**
  den Abtrag prüfen. **Grabaufnahme** zeigt weiterhin die alte Aufzeichnung.
  [Biologische Einordnung](BIOLOGY.md#erdportionen-und-gangprofil-in-unity)
- Die Tests prüfen unterschiedliche Durchlassbreiten, Griff- und
  Ladungsgrößen, Sperre, Abbruch, Wiederaufnahme und die Materialbilanz.
  Beim Verschluss sowie bei Tick 18000 und 36000 vergleichen sie alle Luftproben mit
  der Summe aus abgelegter und getragener Erde. Für die Seeds 17/42/73
  liegen nach 36000 Ticks 179/182/173 Ladungen auf dem Haufen. Bei vier
  Nachbarinnen wurden in den ersten und letzten 60 von 180 kontrollierten
  Versuchen 39/21, 46/9 und 44/14 Ladungen abgelegt. Ohne Nachbarinnen
  begann kein Ausbau.
- Die Prüfungen liefen mit .NET und im neu gebauten Unity-Linux-Player
  über `--verify-colony`. Die Bildserie aus `--capture-colony` enthält
  Nahaufnahmen von Schacht und Kammer nach 60 Ausbauportionen
  (`shaft.png` und `passages.png`). Bei Seed 42 zeigt der Seitenschnitt
  nach 60 Ausbauportionen zwei verschieden lange seitliche Gänge. In der Kammer
  überlagern sich einzelne Tiere weiterhin. Der Schacht verläuft noch
  weitgehend senkrecht. Für das neue Raster fehlt eine mobile Messung.

- Die Gründungskammer liegt mit ihrer Mitte rund 4,33 Königinnenlängen
  tief. Die Königin setzt den Verschluss am Schachthals aus eigenem Aushub.
  Die Startkamera zeigt den gesamten Schacht. Arbeiterinnen entscheiden
  über Eiweißbedarf in der Kammer. Der Isolationstest entfernt auch
  nachschlüpfende Tiere. Im C#-Test erreichten die Seeds 17, 42 und 73
  die erste Übergabe zwischen Tick 5530 und 5586.
  [Maßstab und Annahmen](BIOLOGY.md)

- Der Unity-Linux-Player startet mit einer Königin und einem
  engineunabhängigen C#-Kern im Versuchsbranch. Die Arbeiterinnen entstehen
  aus individueller Brut. Sie öffnen den Pfropf, pflegen Larven, suchen
  lokal am Pflanzenstandort, merken sich Futterquellen und geben Nahrung
  bei Kontakt weiter. Pause, Einzeltick und Zeitraffer verwenden 20
  fachliche Ticks pro Sekunde bei Normaltempo.
- Saatwert, Wetter, Kühlung und Entfernen der Arbeiterinnen erlauben
  kontrollierte Versuche. Tests für die Seeds 17, 42 und 73 prüfen
  Materialbilanz, Reihenfolge und Wiederholung der Gründung, lokale
  Futterübergabe und geteilte Brutpflege. Der Vergleich prüft spätere
  Entwicklung bei Kühlung und weniger Zucker bei Trockenheit. Nach dem
  Entfernen der Arbeiterinnen nimmt die Königin unter den getesteten
  Bedingungen die Pflege wieder auf. [Start und Tests](../unity/README.md)
- Das kleine Grabmuster, die Bewegungswege durch den Schacht und die
  komprimierten Entwicklungszeiten bilden einen Gründungsversuch.
  Die Nutzung neuer Kammern für Brut, Pheromonrekrutierung,
  persistente Versuche und die Messung im iPhone-Browser bleiben offen.
  Als nächstes eignen sich ein Vergleich der Gründungsabläufe beider
  Engines und der Transport von Brut in neu geschaffene Räume.

### Grafik und Referenzaufnahme

- Der Unity-Erdschnitt nutzt Farb- und Normalentextur von
  [Brown Mud](https://polyhaven.com/a/brown_mud) von Rob Tuytel,
  Poly Haven, [CC0](https://polyhaven.com/license). Die beiden unveränderten
  2K-JPEGs liegen unter `unity/Assets/Resources/brown_mud_*_2k.jpg`.
  Der Shader kombiniert zwei Maßstäbe und färbt das Material nach Tiefe
  und lokaler Bodenfeuchte. Der Scan einer Bodenoberfläche dient als
  Strukturvorlage. Bodenschichten und Wurzeln beeinflussen weder die
  Grabkosten noch die Begehbarkeit.
- Im Live-Spiel folgt die Schattierung der Gangränder den Luftproben der
  Schnittebene. Die Grabaufnahme nutzt die gespeicherten Angaben zu
  Wandkontakt und Teilabtrag.
- Getragene und abgelegte Erdportionen teilen sich eine unregelmäßige
  Grundform. Die Masse bestimmt die Größe. Am Ablageort verteilt die
  Live-Ansicht die Portionen in drei Reihen übereinander. Die Position
  jedes Krümels innerhalb des Haufens ist eine Darstellungsnäherung.
- Linux-Build mit neuem Erdreich geprüft. `--verify-colony` reproduzierte
  die bisherigen Ergebnisse für 17/42/73. `--capture-colony` erzeugte
  sechs Bilder und `--capture-excavation` neun einschließlich Oberfläche
  und Tunnel. Schacht, Kammer, Aushub und Transport wurden visuell geprüft.
  WebGL und iPhone stehen für dieses Material noch aus.
- Die Unity-Arbeiterin hat ein gestuftes Mesosoma, eine Petiolusschuppe
  und ein gemeinsames, modelliertes Gaster-Mesh. Zwei Dreiergruppen
  wechseln zwischen Stütz- und Schwungphase entlang der aufgezeichneten
  Wegstrecke. Fühler und zweiteilige Mandibeln reagieren auf die
  Grabhandlung. Der Linux-Player renderte alle Grabphasen und der
  Zoomtest lief erfolgreich. Bei Drehungen und an unebenen Wänden
  bleibt der Fußkontakt eine Annäherung.
- Der Unity-Oberflächenversuch zeigt drei Pflanzenstandorte, Regen und
  Austrocknung, Blattläuse sowie getrennte Mengen für Nektar, Honigtau und
  Insektenreste. Die Schaltfläche **Oberfläche** öffnet die Ansicht.
  **Trockener Tag** und **Regentag** ändern den Zustand um je einen
  Versuchstag. Im Linux-Test lag die Feuchte nach 14 Tagen mit
  wechselndem Wetter bei 86 % gegenüber 0 % in der Trockenprobe.
  Der Test prüfte Wiederholbarkeit, die Entwicklung der Pflanzen und
  Blattläuse sowie die begrenzte Honigtauentnahme. In der Aufzeichnung
  bleibt die Nahrungssuche unverändert.

- Acht normalisierte Mausradschritte verdoppeln die Vergrößerung. Der
  Linux-Aufnahmetest prüfte den Zoom in beide Richtungen mit simulierten
  Schritten (Kameragröße 0,594 → 0,297 → 0,594). Pinch bleibt unverändert.

- Auf `experiment/unity-6` spielt Unity 6000.7.0f1 die echte Grabdemo
  von Godot als 3D-Querschnitt ab. Der Kopf, die Beine, Antennen und
  Mandibeln reagieren auf Pose, Wegstrecke und Handlung. Geländedreiecke
  ändern sich mit der jeweiligen Geometrierevision. Fracht und Ablagen
  übernehmen Mengen aus der Aufzeichnung. Abspielen, Pause, Einzeltick,
  Neustart und eine verfolgende Seitenkamera sind verfügbar.
- Seed 42 liefert 36 aufeinanderfolgende Ticks (3906–3941) für dieselbe
  Arbeiterin. Zwei Aufnahmen waren bytegleich. Unity hat den vollständigen
  Grabzyklus beim Build geprüft. Die Godot-Referenzbilder zeigen alle sechs
  Phasen sowohl mit Compatibility als auch mit Forward+. Alle sieben
  vorhandenen Godot-Testsuiten sind erfolgreich durchgelaufen.
- Der Linux-Player wurde gebaut und auf Intel UHD 620 gestartet.
  Er renderte sechs Arbeitsphasen und den Endzustand, meldete 36 Frames
  und kehrte im automatisierten Ablauf zu Tick 3906 zurück. Die
  Referenzbilder liegen lokal unter `build/unity/reference/`. Ein neu
  erzeugtes Godot-Ressourcenpaket startete die Grabdemo headless. Unity
  und die beiden Aufnahmewerkzeuge waren aus dem Paket ausgeschlossen.
- Die zweite Aufnahmeversion wechselt bei Tick 3917 von Schnitttiefe 5
  auf 6. Der alte Schnitt verdeckte die Arbeiterin auf dem Rückweg. Der
  Export erhält die Dreiecksreihenfolge und überträgt Wandkontakt und
  Abtrag an den Bodenshader. Der Build prüft zusätzlich Blickrichtung
  der Schnittflächen, Abdeckung der Arbeiterin und vollständige
  Schattierungsdaten. Zwei Aufnahmen mit Seed 42 waren bytegleich.
- In der Nahansicht interpoliert Unity Position, Orientierung, Laufweg
  und Fortschritt einer Handlung. Ladung und Abtrag folgen den Ticks.
  Bei nahezu deckungsgleicher Projektion blendet die Ansicht andere
  Arbeiterinnen aus. Abstand zum Boden, Verteilung der Erdkörner und
  Wiesenhintergrund sind grafische Näherungen. Die Aufnahme vergleicht
  weiterhin unterschiedliche Modelle, Beleuchtung und Bildausschnitte.
  Der kontrollierte Vergleich bei 100 und 1.000 Individuen steht aus.
  Die Wiedergabe misst keinen Simulationskern.
- Linux mit Aufnahme v2 erfolgreich gebaut und gestartet. Die acht
  Kontrollbilder unter `build/unity/reference/improved/` enthalten jetzt
  auch die Fahrt im Tunnel bei Tick 3924. Bodenabstand und kantige
  Tunnelränder bleiben sichtbar. Die automatische Aufnahme prüft
  Einzelbilder und Neustart, die neuen Tempostufen sind manuell zu prüfen.
- Der bisherige Unity-Webbuild mit Aufnahme v1 umfasst rund 44 MiB. Chromium
  renderte ihn über HTTP auf dem lokalen Rechner mit WebGL und
  Software-Rendering. Ein Klick auf Abspielen führte bis Tick 3941
  mit insgesamt 21 abgelagerten Erdmengeneinheiten. Der Test misst
  weder mobile Ladezeiten noch die Leistung der GPU.
- Start und Reproduktion sind in der [Unity-Anleitung](../unity/README.md)
  dokumentiert. Die Prüfung in Safari auf dem iPhone SE 2020 und die
  Entscheidung über die Portierung stehen aus.

## Aktuell · Beobachtbares 3D-Formicarium

- Die Grabdemo startet über den Linux-Schalter oder den Knopf im Spiel beim
  ersten seitlich beobachtbaren Grabvorgang von Seed 42. Sie folgt derselben
  Arbeiterin bis zur Ablage. Einzeltick hält den Lauf für die Beobachtung an.
  Im laufenden Spiel bleibt der ursprüngliche Koloniezustand für die Rückkehr
  erhalten. Die Demo startet in der Naturansicht.
- Gelände zeigt unregelmäßige Horizonte und Teilabtrag im vorhandenen
  Blockmesher. Grasbüschel liegen als instanzierte 3D-Geometrie auf der
  Oberfläche. Futterdarstellungen richten sich nach Quellenart und Vorrat.
  Laufbewegung folgt Wegstrecke und Körpergröße. Erdladung sitzt an den
  Mandibeln, Ablagen wachsen mit der Masse. Die Sozialmagenansicht zeigt
  den Rücktransport flüssiger Nahrung. Die Darstellungsparameter stehen in
  [formicarium_settings.gd](../src/application/config/formicarium_settings.gd).
- Eine ausgewählte Arbeiterin liefert einen kurzen Verlauf aus Handlungen
  und tatsächlich erfassten Grabentscheidungen. Die Auswahl und ihr
  Beobachtungsverlauf beeinflussen den Simulationszustand und Spielstand
  nicht. Die Übereinstimmung wurde mit zwei parallelen Kontrollläufen im
  Anwendungstest geprüft.
- Sieben Headless-Suiten bestanden. Die Grafikprüfung auf Linux hat alle
  sechs beobachteten Grabphasen gerendert. Der Webexport startete in
  Chromium bis zur Spielansicht. Die physische Safari-Abnahme auf dem
  iPhone SE 2020 steht aus.
- Der integrierte dreisekündige Linux-Renderbench auf Intel UHD 620
  erreichte rund 160 FPS mit 100 und 12 FPS mit 1.000 Arbeiterinnen.
  Der direkte Vergleich mit dem vorigen Stand ergab rund 82 und 14 FPS.
  Im aktuellen Lauf betrug die Framezeit p95 16,2 und 141,6 ms. Die
  Headless-Tickzeit p95 betrug 6,58 und 25,61 ms. Der Meshaufbau für
  einzelne Änderungen lag bei 5,30 bis 11,86 ms. In den integrierten
  Läufen blieben 60–61 Ticks in drei Sekunden ohne Rückstand. Die
  1.000er-Last liegt im Kurztest unter dem Leistungsziel.
- Der [Versuch zur Grabstellentreue](NEST_CONSTRUCTION.md#vergleichsläufe)
  öffnete mit der Standardeinstellung nach 9.000 Ticks pro Seed 24, 18 und
  18 Zellen. Ohne Grabstellentreue waren es 10, 10 und 11 Zellen. Die
  seitliche Reichweite lag bei 8, 5 und 5 Zellen gegenüber je 3. Zwei
  Wiederholungen mit identischer Konfiguration lieferten dieselben sechs
  JSON-Ergebnisse.
- Die sichtbaren Bodenhorizonte sind ein Grafikprofil. Die Simulation
  behält die bisherige Bodenverteilung und Ressourcenbilanz. Das
  Pflanzenmodell ergänzt vorhandene Quellen. Der kontrollierte Ausfall
  einer Futterquelle und ein spielinterner Versuchsvergleich bleiben
  weitere Ausbaustufen. [Technischer Entwurf](FORMICARIUM_TECHNICAL_DESIGN.md)
- Als nächstes denselben Demoabschnitt auf dem Referenzgerät prüfen und
  bei der 1.000er-Last Simulationsschritt, Bildzeit und Meshaufbau mit
  dem Messprotokoll der [Roadmap](ROADMAP.md#messprotokoll) vergleichen.

## Voriges Inkrement · Selbstregulierender Nestbau

- Arbeiterinnen reagieren nach der Nestöffnung auf lokale Enge,
  jüngste Kontakte, laufende Arbeit und ihren eigenen Zustand. Der
  Arbeitsplatz ist während des Grabens und Aufnehmens exklusiv belegt.
  Eine erfolgreiche Ablage stärkt die Erinnerung an die Grabstelle.
  Aktivierung, Ermüdung, Grabgedächtnis und die laufende Arbeit sind
  im Spielstand enthalten. Die Nestbauansicht zeigt die zugehörigen
  Beobachtungen und den jüngsten Aushub.
- In den Gründungen mit Seeds 17, 42 und 73 öffneten Arbeiterinnen
  bis Tick 9.000 je 24, 18 und 18 Zellen. Der vorherige Stand erreichte
  17, 17 und 13. In allen drei Läufen entstanden getrennte Gangarme
  und die Abtragsrate sank im letzten Messfenster. Die Vergleichsläufe
  ohne soziale Verstärkung, Grabstellentreue oder Kontaktaktivierung
  sind im Test reproduzierbar. [Ergebnisse und Messgrößen](NEST_CONSTRUCTION.md#akzeptanz)
- Sieben Headless-Suiten bestanden. Die Tests prüfen unter anderem
  die Sichtbarkeit echter Grabaktivität, Materialerhalt, die Fortsetzung
  eines gespeicherten Transports und Laden früherer Arbeiterinnendaten.
  Linux- und Webexport wurden neu gebaut. Die Linux-Fassung startete
  headless in Gründung, Testbau und Grabdemo. Chromium lud den
  Webexport bis zur Spielansicht.
- Ein Vergleich über 1.000 Ticks in der aktiven Gründungswelt ergab
  p95 von 1,610 ms vorher und 1,613 ms mit den Änderungen auf dem
  Linux-Entwicklungsrechner. Ein weiterer Lauf ergab 1,535 ms.
  Der große Populationsbenchmark prüft den Testbau. Die Leistung
  während der Grabphase auf dem iPhone SE 2020 bleibt zu prüfen.
  [Testbefehle](TECHNOLOGY.md#prototyp-starten-und-prüfen)
- Der Ausbau beschränkt sich weiter auf das untere Niveau des
  volumetrischen Baus. Kontaktaktivierung und lokale Verstärkung
  sind biologische Spielmodelle. Als nächster technischer Prüfschritt
  steht die Nahansicht beim Graben auf dem Referenzgerät aus.
  [Biologische Grundlagen](BIOLOGY.md#dezentraler-nestbau-nach-der-nestöffnung)

## Fachliche Quellstruktur und Adaptergrenzen

- Die Domäne liegt in den Fachpaketen Kolonie, Nahrungssuche und Nestbau.
  `domain/simulation/` verbindet ihre Regeln und enthält den Zustandsabzug
  für die Wiederherstellung. Die Quellcodeabhängigkeiten zwischen den
  Fachpaketen wurden auf Zyklen geprüft.
- Die Anwendung stellt den öffentlichen Sitzungsvertrag und die Lesemodelle
  für Kolonie, Gelände und Pheromone bereit. Die Godot-Ansicht verwendet diese
  Daten über die Anwendung. Der Datei-Adapter implementiert den Speicherport.
  `bootstrap/godot/` verdrahtet die Komponenten.
- Sieben Headless-Suiten bestanden mit Godot 4.7.2. Sie prüfen die Domäne,
  die Sitzung mit einem Speichertestadapter sowie Spielstart, Terrain-Mesh
  und den Datei-Adapter. Die JSON-v4-Spielstände für Seed 42 waren vor und
  nach dem Umbau bei Tick 9.000 und 9.100 bytegleich. Ein ursprünglicher
  JSON-v3-Spielstand ergab nach Migration und Fortsetzung denselben Stand.
- Linux- und Webexport wurden erzeugt. Die Linux-Fassung startete im
  Headless-Test in den drei Szenarien Gründung, Testbau und Grabdemo.
  Chromium lud den Webexport bis zur Spielansicht. Intern verwendet die
  Simulation weiterhin Godot-Basistypen für räumliche Berechnungen.
- Im Desktop-Benchmark betrug die Tickzeit p95 6,74 ms bei 100 und
  28,01 ms bei 1.000 Arbeiterinnen. Im getrennten Vergleich der
  Kolonieabfrage stieg p95 von 1,22 auf 1,28 ms bei 100 und von 8,99
  auf 10,64 ms bei 1.000 Arbeiterinnen. Pro Population wurden mit
  Seed 42 nach 120 Ticks und 20 Aufwärmabfragen 200 Aufrufe gemessen.
  Die Abnahme im Webexport auf dem iPhone SE steht als nächster
  technischer Prüfschritt aus.
  [Quellstruktur](ARCHITECTURE.md#quellstruktur) · [Testbefehle](TECHNOLOGY.md#prototyp-starten-und-prüfen)

## Individuelle Ameisen und fachliche Zustandsmodelle

- Die Königin, die Gründungsbrut und die aktiven Arbeiterinnen verwenden
  `Ant`. Die Gründungsbrut behält dieselbe Entität vom Ei bis zur
  Arbeiterin. `AntBody` verbindet Körperentwurf, individuell erreichte
  Körpergröße sowie Grab- und Tragfähigkeit.
- Futterquelle, Futterladung und Verhaltensprofil haben eigene fachliche
  Modelle. Grabreiz, Teilabtrag und getragene Erdportion werden
  ebenfalls fachlich modelliert. Der laufende Grabauftrag und die
  Arbeiterin verwenden dieselbe Portion.
- JSON v4 speichert pro Arbeiterin die stabile ID. Der Datei-Adapter
  übersetzt Versionen 1 bis 3. Die Gründungstests verfolgen das erste
  Individuum für Seeds 17, 42 und 73 bis zur laufenden Arbeiterin.
  Der Migrationstest ordnet einen Futterkontakt einer Ameise zu, deren
  ID vom Simulationsslot abweicht. Ein Originalspielstand aus v3
  stimmt für Seed 42 nach Migration bei Tick 9.000 und nach weiteren
  100 Ticks mit einem neuen Lauf überein.
- Die Headless-Suiten für Gründung, Nestbau, 3D-Domäne und den
  regulären Spieleinstieg liefen erfolgreich. Sie prüfen auch
  Futterentnahme, Kapazität, die aktive Erdladung und Spielstände.
  Im abschließenden Desktop-Vergleich über je 360 Ticks sank p95
  von 10,76 auf 9,49 ms bei 100 und von 40,44 auf 35,60 ms bei
  1.000 Arbeiterinnen. Der höchste Einzelwert bei 1.000 lag bei
  89,54 ms nach dem Umbau und 78,78 ms davor.
- Linux- und Webexport wurden erzeugt. Das Linux-Grabdemo startete aus
  dem exportierten Programm im Headless-Smoke-Test.
  Die nächste fachliche Vertiefung sind klare Zuständigkeiten für
  Koloniemitgliedschaft und Nachwuchs. Messungen auf dem iPhone stehen aus.
  [Architektur](ARCHITECTURE.md#fachliches-modell-und-modellgrenzen)

## Selbstorganisierter 3D-Nestbau

- Grabfronten bleiben nach Teilabtrag attraktiv. Arbeiterinnen folgen
  benachbarten Fronten und bevorzugen Flächen, an denen sich ein Gang
  ins Erdreich fortsetzen kann. Bei hartem Boden nähern sie sich ihrer
  Kraftgrenze mit kleineren Portionen. Bei `EARTHWORK_SPEED = 1000.0`
  waren nach 9.000 Ticks für Seeds 17, 42 und 73 jeweils 17, 17 und 13
  zusätzliche Zellen offen, zuvor 6, 3 und 5. Im neuen Lauf arbeiteten
  jeweils 20 Arbeiterinnen, zuvor 20, 19 und 20. Seed 42 bildete zwei
  getrennte Äste aus derselben Kammer. Der größte Teil der Arbeitszeit
  entfiel weiterhin auf den Abtransport. Grab-, Gründungs-, 3D-Domänen-
  und 3D-Starttests bestanden, einschließlich Wiederherstellung des
  verzweigten Baus.
- Das konfigurierte Grabtempo `EARTHWORK_SPEED = 1000.0` setzt die
  zeitgesteuerten Nestbauschritte auf je einen Simulationstick. Der
  Erdtransport folgt seiner eigenen Laufgeschwindigkeit.
- Die Nestbau-Konfiguration liegt unter `src/application/config/`.
  Die Anwendung übergibt Tempo und Grabtiefe beim Start und beim Laden.
  Der 3D-Starttest prüft beide Pfade. Grab-, Gründungs- und 3D-Domänentests
  liefen mit festen Testwerten erfolgreich.
- Im Tempoversuch verkürzte `EARTHWORK_SPEED = 2.0` die
  zeitgesteuerten Arbeitsschritte der Arbeiterinnen. Bei Seed 42 waren
  die erste Erweiterung und alle sechs Arbeitsphasen bis Tick 4.276
  beobachtet, zuvor bis Tick 5.094. Bei Tick 9.000 trugen die Seeds
  17, 42 und 73 jetzt 60, 44 und 48 Masseneinheiten ab, zuvor 64, 40
  und 42. Grab-, Gründungs-, 3D-Domänen- und 3D-Starttests bestanden.
- Neue Grabstellen sind auf drei Zellen in Bildtiefe um die
  Gründungskammer begrenzt. Der Grabtest prüfte beide Grenzen, die
  seitliche Erweiterung am Rand und den vollständigen Grabzyklus mit
  drei Seeds. Die Gründungs- und 3D-Regressionstests liefen erfolgreich.

- Arbeiterinnen erweitern nach der Nestöffnung erreichbare Seitenwände
  am unteren Nestniveau. Der lokale Platzreiz nimmt mit begehbarer
  Fläche ab. Energie, Körperbau, Bodentyp und konkurrierende Tätigkeiten
  beeinflussen die Arbeit. Gelöste Portionen gehen in individuelle
  Ladungen und oberirdische Ablagen über. Abbruch oder Entfernen der
  Trägerin legt die Ladung als rückgewinnbares Material ab.
- **Nestbau** folgt einer Arbeiterin und zeigt Arbeitsschritt, lokalen
  Reiz, Grabstelle, Transport und Materialmenge. Der Tiefenregler legt
  die jeweils interessante 3D-Ebene frei. `-- --earthworks-demo`
  startet an einer Seitenwandgrabung. Die Nahansicht wurde bei 960 × 540
  für sämtliche Phasen, den Haufen und die Öffnung geprüft.
- Im vorherigen Stand öffneten die Seeds 17, 42 und 73 bei Tick 9.000
  keine Erweiterung. Jetzt lagen die Werte bei 7, 5 und 5 neu
  begehbaren Zellen und 67, 49 und 48 abgelagerten Masseneinheiten.
  Bis Tick 15.000 wuchs die Zahl auf 11, 8 und 7 Zellen. Der kontrollierte
  Vergleich verwendet identische Arbeiterinnen und beobachtet bei mehr
  Platz einen geringeren Reiz. Die Messwerte beschreiben das Spielmodell.
- Godot 4.7.2 führte `nest_earthworks_test.gd`, `colony_founding_test.gd`,
  `nest_3d_test.gd` und `nest_3d_game_test.gd` erfolgreich aus. Die Tests
  prüfen unter anderem konkurrierenden Zugriff, Ladungsverlust bei
  Abbruch oder Entfernung, Teilabtrag und JSON-Fortsetzung während des
  Transports. JSON v3 ergänzt Boden, Haufen und Grabzustände.
- Linux- und Webexport sind aktualisiert. Das Linux-Demo startete und
  der Webexport erreichte in Chromium die Spielszene. Im Headless-Testbau
  über 360 Ticks lag p95 bei 6,35 ms für 100 und 29,84 ms für 1.000
  Arbeiterinnen. Vier lokale Mesh-Aktualisierungen pro Lauf lagen
  zwischen 5,25 und 13,16 ms. Das sind Desktopwerte aus dem vorgegrabenen
  Testbau. Messungen im Safari-Webexport auf dem iPhone stehen aus.
  [Nestbau](NEST_CONSTRUCTION.md)

## Koloniegründung im räumlichen Seitenquerschnitt

- Ein neues Spiel beginnt mit einer begatteten Königin über geschlossenem
  Erdreich. Sie gräbt, trägt Erde ab, verschließt den Eingang und pflegt
  individuelle Brut aus den eigenen Reserven. Die erste Arbeiterin schlüpft
  sichtbar, härtet aus und übernimmt Aufgaben. Arbeiterinnen öffnen den
  Pfropf, bringen Futter zur Königin und übernehmen Brutpflege. Die Königin
  kann nach Verlust lokaler Unterstützung wieder einspringen.
- In den Tests für die Seeds 17, 42 und 73 lag der Verschluss bei Tick
  533/539/533, der erste Schlupf bei 1809/1815/1809, die Öffnung bei
  1989/1995/1989 und die erste flüssige Futterübergabe an die Königin bei
  2196/2286/2165. Im damaligen Stand lebten nach 5.000 Ticks je neun Arbeiterinnen.
  Gemessen wurden 384/168/270 Arbeiterinnen-Ticks mit Brutpflege.
  Die zusätzlichen Grabhandlungen verändern inzwischen die Verteilung
  der Aufgaben.
  Die Werte gelten für das Spielmodell.
- `colony_founding_test.gd`, `nest_3d_test.gd` und
  `nest_3d_game_test.gd` prüfen Gründung, Pflege bei fehlender Unterstützung,
  Nährstoff- und Erdbilanz, den regulären Spieleinstieg und die
  Spielstandfortsetzung mitten in sechs Handlungen. Der Vergleich bei
  gleichem Tick bestätigt denselben Zustand im Normaltempo und Zeitraffer.
  Sieben Gründungsstadien wurden im Linux-Fenster bei 960 × 540 geprüft.
  Der aktualisierte Linux-Export und der Webexport in Chromium starten.
- JSON v2 hält Königin, Brut und die laufende Handlung fest. Der bestehende
  JSON-Testbau in Version 1 bleibt lesbar. Mit `-- --test-nest` lässt sich
  der vorgegrabene Bau für Versuche und Benchmarks starten.
  [Koloniegründung](COLONY_FOUNDING.md)

## Bisherige Versuche im 3D-Testbau

- Der lokale 3D-Spielstand ist versioniertes JSON mit typisiertem Zustandsabzug.
  Der Headless-Test vergleicht den gespeicherten Zustand und die deterministische
  Fortsetzung nach 50, 100 und 150 Ticks. Er prüft auch fehlerhafte Dateien,
  unbekannte Versionen und die exakte Speicherung beider 64-Bit-Grenzwerte
  des Zufallszustands. Ein Lauf über die regulären Spielknöpfe hat Speichern,
  Neustart und Laden geprüft. Python hat die erzeugte Datei einschließlich
  Zufallszustand und Gleitkommawerten mit seiner Standardbibliothek gelesen.
  Frühere binäre 3D-Spielstände werden nicht migriert.
  [Spielstandformat](adr/0005-model-boundaries.md#spielstandformat)
- Der direkte Einstieg lädt den räumlichen Bau. Die beiden aktuellen
  Headless-Suiten `nest_3d_test.gd` und `nest_3d_game_test.gd` sind
  bestanden. Sie prüfen unter anderem ältere 3D-Layouts, fehlerhafte
  Spielstände, Touch-Gesten, Pheromonspur und Analyseansichten.
  Der Linux-Release und der Webexport in Chromium sind gestartet.
- Im aktuellen Headless-Kurzlauf über 360 Ticks lag p95 bei 6,24 ms für
  100 und 26,10 ms für 1.000 Arbeiterinnen. Der höchste Einzelwert bei
  1.000 lag bei 67,54 ms. Der grafische Linux-Kurzlauf bei 960 × 540
  ergab 102,9 FPS mit 100 und 19,3 FPS mit 1.000 Arbeiterinnen.
  In beiden Fenstern wurden 60 Ticks ohne Rückstand ausgeführt.
  [Messaufrufe](TECHNOLOGY.md#prototyp-starten-und-prüfen)
- Unter dem 3D-Querschnitt lassen sich die natürliche Ansicht, verstärkte
  Pheromonspuren, farbige Tätigkeitsringe und der Füllstand des Sozialmagens
  auswählen. Der Spurenschalter und die standardmäßig ausgeschalteten
  Futtersymbole lassen sich unabhängig von der Ansicht schalten.
  Tätigkeitsringe, Sozialmagen und Futtersymbole wurden im
  Linux-Spiel bei 960 × 540 geprüft.
- Die Seitenleiste zeigt **Kolonieziel**, **Verhalten** und **Körperbau**.
  Der Balken zeigt
  die ausgegrabenen Abschnitte des zweiten Schachts. Die Beschreibungen
  unter den Auswahllisten erklären die aktuell gewählten Einstellungen.
  Die Seitenleiste wurde im Linux-Spiel bei 960 × 540 geprüft.
- Über dem 3D-Querschnitt stehen sechs Kacheln für Arbeiterinnen,
  Zuckervorrat, Brut, Eiweißvorrat, Futterweitergaben und geschlüpfte
  Arbeiterinnen. `nest_3d_game` prüft die Werte und die Position aller
  sechs Kacheln. Die Reihe wurde im Linux-Spiel bei 960 × 540 geprüft.
- Nektar, Honigtau, Insekt und Pheromonspur stehen mit Farbmarken unten
  links unter dem 3D-Querschnitt. Der Schalter für die Spur sitzt direkt
  neben ihrem Legendeneintrag. Der Test `nest_3d_game` prüft Position und
  Funktion. Das Ein- und Ausschalten per Klick wurde im Linux-Spiel
  bei 960 × 540 geprüft.
- Der Standardbau hat 40 × 20 × 10 Domänenzellen bei gleicher Ausdehnung.
  Jede Zelle hat die halbe Kantenlänge des früheren Standardrasters. Sechs
  begehbare Tiefenzellen liegen zwischen Vorder- und Rückwand. Die
  orthografische Kamera zeigt schmale Gänge, höhere Kammern und die
  beschatteten Innenkanten der Öffnungen.
  Die Gräser, Blüten und Blattlauspflanzen der bisherigen Ansicht stehen
  wieder an der Oberfläche. Futtervorräte erscheinen am tatsächlichen
  Sammelort an der Pflanze, als farbiger Tropfen oder als Insektenkörper.
  Ziehen verschiebt den Ausschnitt, Mausrad oder Pinch zoomt.
  **Schacht** und **Brut** öffnen Nahansichten.
- Ein durchgehender, im Querschnitt sichtbarer Gang verbindet den
  unteren Startbereich mit der oberen Ebene und der Oberfläche.
  **Schacht graben** öffnet eine zweite Verbindung zwischen den
  Ebenen in vier einzelnen Schritten. Bestehende Wege bleiben auch nach
  dem Aushub begehbar.
  Die Domäne behält Tiefenbewegung, Kollisionen und lokale
  Diffusion. Die Darstellung unterteilt die Zellflächen in feinere
  Dreiecke und aktualisiert nur die betroffenen Gelände-Meshes.
- Die **Pheromonspur** ist im 3D-Querschnitt standardmäßig sichtbar und
  abschaltbar. Benachbarte Konzentrationswerte gehen weich ineinander
  über. Die Anzeige respektiert die Schnitttiefe. Ein Neustart leert
  die Anzeige. Die 3D-Tests prüfen den Schalter, Helligkeitsunterschiede
  und die Darstellung am Tiefenschnitt. Die Anzeige wurde im laufenden
  Linux-Spiel und im Chromium-Webexport ein- und ausgeschaltet.
- Die Arbeiterinnen folgen zwischen den Wegpunkten gekrümmten Bahnen.
  Laufspuren variieren individuell. Auf kurzen Verbindungen verteilen sich
  die Schritte gleichmäßig über die Ticks. An der Schachtkante zeigen die
  tatsächliche Bewegung und die Körperausrichtung schräge Zwischenwinkel.
  Der Regressionstest prüft diese Winkel, den freien Raum im Schacht und
  das Wiederherstellen einer laufenden Bewegung.
- Das im aktuellen Spielstand gespeicherte Layout bestimmt Raster und
  Geometrie. Das tiefe Testlayout hat weiterhin einen Tiefenregler.
  Im Testmodus öffnet **Neustart** den Testbau mit schmalen Gängen und Kammern.
- Im neuen Startbau erreichten Arbeiterinnen für die Seeds 17, 42 und 73
  ohne Grabung in Tick 196/63/131 zum ersten Mal die Oberfläche. Honigtau
  erreichte den unteren Gang in Tick 255/108/220. Die Tests prüfen den
  Rückweg, Körperfreiheit, das Öffnen einzelner Zellen, die Erdbilanz
  und die Wiederherstellung verschiedener Bauvarianten.
- Bei Einführung des feineren Rasters bestanden 16 Headless-Suiten. Der feinere
  Querschnitt und der ausgegrabene Schacht wurden im laufenden Linux-Spiel
  geprüft. Der Linux-Export startet. In Chromium bestanden Webstart, Grabung,
  Zwei-Finger-Zoom sowie Speichern und Laden.
- Im Headless-Benchmark über 360 Ticks lag p95 bei 8,3 ms für 100 und
  31,4 ms für 1.000 Arbeiterinnen. Der höchste Einzelwert bei 1.000
  Arbeiterinnen lag bei 73,6 ms gegen ein Tickbudget von 50 ms. Mit dem
  vorherigen Raster lag p95 bei 19,0–19,1 ms. Die Simulation verwendet
  Sichtlinien, begehbare Kanten und Nachbarn für die Diffusion bis zur
  nächsten Geländeänderung wieder. Lokale Bewegungsreize werden pro
  Zelle und Tick einmal berechnet.
- Das Linux-Grafikergebnis von 61,5 FPS mit 1.000 Arbeiterinnen auf
  Intel UHD 620 gilt für das vorherige Raster bei 960 × 540. Die Abnahme
  des feineren Baus in Safari auf dem iPhone SE 2020 steht aus.
  [Messaufrufe](TECHNOLOGY.md#prototyp-starten-und-prüfen)

## Archivierter 2D-Stand

Der Git-Tag `last-2d` enthält den bisherigen 2D-Querschnitt, seinen
Techniktest und die biologischen Versuche samt Ergebnissen. 2D-Spielstände
bleiben mit diesem Stand nutzbar. Die aktuelle Fassung startet in der räumlichen
Koloniegründung und speichert in `user://colony-3d.json`.

## Offene Prüfungen

- Safari-Start des 3D-Webexports, Touch, Hintergrundwechsel, lokale
  Persistenz und das Bildratenziel von 1.000 Ameisen bei mindestens 30 FPS
  stehen auf dem physischen iPhone SE 2020 zur Abnahme aus.
- Der räumliche Testbau besitzt eine vorgegebene Grabstelle und vereinfachte
  Bewegungs- und Ernährungsregeln. Die Gründung nutzt ein begrenztes lokales
  Grabmuster. Der neue Ausbau erweitert die untere Ebene in X und Z. Weitere
  Gründungstypen, zusätzliche Ebenen und gezielte Reparaturen bleiben
  offene Erweiterungen.

## Nächster Schritt

Gründung, Grab-Nahansicht und Terrain-Aktualisierung in Safari auf dem
Referenzgerät prüfen. Im Playtest Dauer und Sichtbarkeit der ersten
Arbeiterinnengrabung bewerten. [3D-Entscheidung](adr/0007-volumetric-nest.md)
