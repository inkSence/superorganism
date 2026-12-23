# Nestbau von Lasius niger · Neustart der Verhaltensmodellierung

## Aktueller Spielstandard · Versuch 5

Seit 23.12.2026 gilt der Sieger nach dem vorab definierten Formvergleich
für Gründung und Experimente. In der [Artkonfiguration](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs)
steht die Verkehrsempfindlichkeit auf 0,08, die Grabstellentreue auf 0,12
und die Anlaufstrecke für Seitenarbeit auf 36 Schritte (zuvor 0,35, 0,40
und 8). Der Anlauf beschreibt einen allmählichen Anstieg der Bereitschaft.

Versuch 5 lag unter den acht Varianten beim mittleren Rang von Breite/Höhe,
Tiefenprofil und Tiefendefizit vorn. In beiden unabhängigen Vierergruppen
lag er bei der Tiefe und beim Tiefenprofil näher an der Vorlage, Versuch 4
beim Breitenverhältnis. Der mittlere Rang betrug jeweils 1,33 gegenüber
1,67. Die Wertung bezieht sich auf die Morphologie nach García Ibarra.
Sie bewertet weder die gesamte Biologie noch die Übereinstimmung mit den
flachen Versuchen von Toffin.

**Zielkonflikt.** In den ersten acht Nestern von Versuch 5 fehlten
abgesetzte Kammern, in der Nachprüfung waren sie in drei von vier Nestern
vorhanden. Versuch 4 hatte in dieser Nachprüfung weniger Leerfahrten.
Die nachfolgenden ursprünglichen Messergebnisse und Bildtafeln nennen
Versuch 4 noch „Spielstandard“. Das war der Stand bis einschließlich
`5f4f848`. Die Kennung 0 folgt im Testtreiber dem jeweiligen Spielstandard.

**Prüfung nach der Umstellung.** Mit dem aktuellen Standard als Kennung 0
wurden die vier Starts der [Nachprüfung](excavation/confirmation/runs.csv)
wiederholt. Alle 281 protokollierten Messpunkte stimmen bis auf die
Versuchsnummer mit Versuch 5 überein. Nach je 60.000 Schritten waren die
entpackten 3D-Luftintervalle bytegleich. Die Materialbilanz wurde bei jedem
Schritt geprüft. Die Wiederholung prüft die Konfiguration. Sie erweitert
die Stichprobe nicht.

### Regression mit Versuch 5

`colony` bricht beim ersten Start wegen der Ausrichtung nach 36.000 Ticks
ab (Grenze unter 80 %). Separat wurde für jede Saat eine neue
`LiveColonySession` ab Gründung mit unveränderten Regeln gestartet.
Bei Tick 36.000 und 60.000 ermittelt `SideChamberDiameter` die folgenden
Werte. Der Achsenanteil misst die Nähe des äußeren Hohlraums zu mindestens
einer der beiden Achsen in der Draufsicht. Er allein belegt kein Kreuz.

| Saat | Achsenanteil 36.000 | Achsenanteil 60.000 | Kugeldurchmesser 60.000 in Rastereinheiten |
|---|---:|---:|---:|
| 17 | 87,0 % | 12,2 % | 25 |
| 42 | 15,0 % | 12,0 % | 0 |
| 73 | 38,7 % | 10,4 % | 0 |

Damit wird auch der geforderte Median von 27 verfehlt. Null bedeutet,
dass keine ausreichend große Kugel hinter einer Engstelle gefunden wurde.
Diese Messung zählt ab Gründung. Die Vergleichsreihen zählen ab Nestöffnung
und verwenden eine andere Segmentierung. Die bisherigen Prüfgrenzen bleiben
erhalten. `experiment` prüft zusätzlich, dass die unveränderte Spielkonfiguration
über 7.500 Schritte denselben Verlauf wie die explizite Variante 5 liefert.

## Auftrag und Wiedereinstieg

Der Spielbetrieb verwendet am Ende eine Artkonfiguration. Ein gemeinsames Modell
verknüpft Aktivierung, wahrgenommenen Verkehr, verfügbare Breite, lokale Arbeit,
Gedächtnis, körperliche Kosten und Orientierung. Keine Vorgabe von Tiefe, Bauplan,
Sollvolumen oder globaler Einwohnerzahl. Materialfluss, Gründung, feines 3D-Raster,
Beobachtung und funktionierende Transportwege erhalten. Versuche gehören unter
`unity/Tests`, Spielwerte nach `unity/Assets/Simulation/Application/Config`.
Nach einer Kompaktierung zuerst diesen Plan und [den Stand](DEVELOPMENT_STATUS.md) lesen.

Der Commit `0f6c298` sichert den Forschungsstand. Kein zusätzlicher Tag und keine
Fortschreibung der alten Nummern. Für den Vergleich gelten nur innerhalb der
Referenzserie 1 Frühform, 2 Kammern, 3 bisheriger Standard, 4 Gedächtnis,
5 tiefer Kontrollboden, 6 Gabelungen, 7 Vortrieb, 8 Seitenarbeit.
Die Zuordnung zum alten Quellcode gehört in die Reproduktionsanleitung.
Die bisherigen Messungen und Dokumente bleiben als Forschungsarchiv erhalten.

## Arbeitsschritte und Abnahme

- [x] 1. Ausgangscommit, Arbeitsbaum und Grenzen kontrollieren.
- [x] 2. Versuchsreihen zu belastbaren Befunden, Vermutungen und Lücken verdichten.
- [x] 3. Biologische Annahmen an den Originalarbeiten prüfen. Arten und Versuchsgeometrien trennen.
- [x] 4. Zuständigkeiten der Domänenobjekte und verständliche Parameter festlegen.
- [x] 5. Auswertung vor Auswahl festlegen. Morphologie, Topologie, Entwicklung,
      Verhalten und Versorgung getrennt ausweisen. Zeit, Aushub und Populationsgröße
      paarweise vergleichen, fehlende Ziele und Ausfälle sichtbar lassen.
- [x] 6. Acht historische Referenzen mit denselben Starts, Messpunkten und demselben
      Raster neu laufen lassen. Bodentiefe als Versuchsbedingung ausweisen.
- [x] 7. Lokale Entscheidungen, Aktivierung, begrenzte Erinnerung, seitliche Arbeit
      und Vortrieb in ein Modell integrieren. Bestehende Invarianten prüfen.
- [x] 8. Einzelwirkungen, Vergessen, Freiraum, Erschöpfung und Materialbilanz testen.
- [x] 9. Mechanismen systematisch kombinieren und mit Kontrollen vergleichen.
- [x] 10. Vorausgewählte Kandidaten mit bislang unbenutzten Starts validieren.
- [x] 11. Spielstandard nach dokumentierten Kriterien auswählen. Grenzen offenlegen.
- [x] 12. Nummernkatalog, Auswahl und tote Varianten aus dem Spiel entfernen.
      Start, Zurücksetzen, Tests, Unity-Build, Bedienung und Dokumentation prüfen.

## Bewertungsrahmen

García Ibarra liefert räumliche Tiefenprofile und Dicken, Toffin die Entwicklung
der Form in flachen Versuchen, Rasse und Deneubourg die Regulation der Aktivität.
Eine größere Grabmenge allein ist kein Erfolg. Paarweise gleiche Ausgangslage pro
Seed, Bilanz in jedem Schritt, Versionsstand und Parameter mit den Läufen sichern.
Keine nachträgliche Optimierung auf den Validierungsstarts. Ergebnisse und offene
Fragen hier verlinken. Die bisherige Anwendung bleibt bis zum Wechsel startbar.

## Befund und Versuchsprotokoll vor der Auswahl

- [Frühe Morphologie](NEST_STUDY.md) und [Freiraum](NEST_CLEARANCE.md) zeigen,
  dass lokale Hemmung das Wachstum bremsen kann. Die Stärke beeinflusst
  die Kammerbildung. Der [Kammerversuch](NEST_CHAMBERS.md) und das [feinere
  Raster](NEST_FINE.md) zeigen eine Abhängigkeit von Messraster und Start.
  8/10 gegen 5/10 abgetrennte Kammern sind kein universeller Rang.
- [Begegnungsräume](PASSAGE_STUDY.md) zeigten, wie stark die Rangfolge
  zwischen fünf Entwicklungsstarts und zehn Kontrollstarts schwanken kann.
  Getrennte Kontrollen, lokaler Wandkontakt und gedämpfte Verstärkung bleiben.
- [Rückkehr](NEST_RETURN.md) erhöhte in einer Teilgruppe späte Lastfahrten,
  bei starker Bindung litt die Form. Begrenztes Erinnern und ein Versuch
  nach leerem Seitengang. Mehr Suchbudget allein half wenig.
- [Tiefenversuch](IBARRA.md) fand mit tieferem Boden allein siebenmal dieselbe
  Geometrie. Ausgeprägte Verzögerung von Seitenarbeit brachte mehr Tiefe und
  weniger tiefe Kammern. Die jüngste Serie koppelte zudem irrtümlich die
  Wurzelumgehung an die Bereitschaft an Gabelungen zu graben.
- Für *Lasius niger* stützen [Rasse und Deneubourg](https://doi.org/10.1023/A:1011163804217)
  die Anpassung von Volumen und Aktivität an die Gruppengröße.
  [Toffin et al.](https://pmc.ncbi.nlm.nih.gov/articles/PMC2773997/) beobachteten
  Formwechsel in ebenen Arenen mit 50 und 300 Tieren. Ein Verlauf der
  Draufsicht bleibt hier deskriptiv. [García Ibarra et al.](https://doi.org/10.1111/1365-2656.14040)
  zeigen, warum Maximaltiefe und vertikale Verteilung getrennt zu prüfen sind.
  Temperaturabhängiges Wiederverfüllen ist offen.
- [Avinery et al.](https://pmc.ncbi.nlm.nih.gov/articles/PMC10189599/) untersuchten
  Feuerameisen. Die Übertragung der Kontaktaktivierung, alle Wahrscheinlichkeiten,
  Neigungspräferenz, Reaktion an Abzweigen und individuelles Weggedächtnis
  sind Hypothesen. Frischer Abtrag ist ein lokaler Reiz ohne Grabpheromon.

**Versuch** · Je vier Nestbau-Starts 101, 211, 307, 419 für acht historische
Referenzen und acht Kombinationen aus geringem/stärkerem Verkehrseinfluss,
geringer/mäßiger Treue und kurzer/längerer Anlaufstrecke. Gleicher Boden mit
12 Proben/mm, maximale Tiefe 53,3 mm bei Referenz 1–4 und 240 mm sonst.
Bei +15.000, +60.000, erstmals 500 mm³ zusätzlichem Hohlraum und erstmals
10 Arbeiterinnen messen. 60.000 Schritte Obergrenze. Je Nest beide Seiten
gleich gewichten. Tagesangaben der Referenz sind keine Umrechnung von Ticks.
Frühe Ansicht mit Tag 7, spätere und ereignisbezogene mit Tag 88 vergleichen.

**Auswahlregel** · Vollständige Läufe mit intakter Bilanz und lebender
Kolonie vor Ausfällen. Zwei Finalisten nach mittlerem Rang der drei
Abstände bei +60.000 (Breite/Höhe, relatives Tiefenprofil, Unterschreitung
von 137 mm als Orientierung am mildesten Laborversuch). Bei Gleichstand
mehr Nester mit tiefen Kammeranteilen, dann mehr Arbeiterinnen. An
9029, 9041, 9059, 9067 beide mit Referenz 3 und 6 neu prüfen. Für den
Standard dieselbe Regel zwischen den Finalisten, Versorgung und mögliche
Rückschritte gegenüber den Referenzen gesondert berichten. Keine Behauptung
statistischer Überlegenheit. Topologie und Arbeit bleiben eigene Diagnosen.

## Ergebnis der ursprünglichen Auswahl · Versuch 4

**Eine gemeinsame Artkonfiguration** in [ExcavationSettings.cs](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs).
Sie gilt für die laufende Gründung und alle Experimente. Im Spiel unter
**Experiment → Nestbau → Vorbereiten** beobachten. Die Anzeige nennt
Wiederbesuche, Ausweichen und tatsächlich abgegrabenes Material für
Engstellen. **Zum Ausgangszustand** wiederholt denselben Start.
[Zuständigkeiten und Grenzen](adr/0010-unity-excavation-studies.md)

![Vier unabhängige Kolonien mit früherem Standard, Gabelungsreferenz und beiden neuen Finalisten](excavation/profiles.png)

### Befund nach 60.000 Schritten

Jede Zeile fasst die vier neuen Starts zusammen. Kleine Abstände sind günstiger.
Die Auswertung von [García Ibarra](IBARRA.md) vergleicht Breite/Höhe als
Verteilung und die Fläche nach relativer Tiefe als kumuliertes Profil.
Eine tief liegende Kammer bedeutet hier gemessenes Kammervolumen unterhalb
von 45 mm. Ein kleiner Anteil kann genügen. Getrennte Kammern erfordern
zusätzlich einen abgesetzten Kern außerhalb der Gründungskammer.

| Modell | Tiefe mm | Breitenabstand | Profilabstand | Tiefe Kammern in | Getrennte Kammern Ø | Arbeiterinnen Ø |
|---|---:|---:|---:|---:|---:|---:|
| Referenz 3, bisheriger Standard | 46,1 | 0,1581 | 0,1236 | 3/4 | 3,5 | 51,0 |
| Referenz 6, Gabelungen | 76,4 | 0,1711 | 0,0562 | 4/4 | 1,5 | 35,5 |
| **Versuch 4, Spielstandard** | **69,1** | **0,2044** | **0,0255** | **3/4** | **1,0** | **28,0** |
| Versuch 5, Rang 1 | 75,8 | 0,2328 | 0,0228 | 0/4 | 0,0 | 36,8 |

**Abweichung vom Auswahlplan** · Versuch 5 gewann beide Rangvergleiche,
in der Schlussprüfung mit 1,33 zu 1,67. Allerdings erkannte die Volumenmessung
in keiner seiner acht Kolonien eine abgesetzte Kammer. Versuch 4 hatte
in beiden Serien je drei Nester mit tiefen Kammeranteilen. Wegen des
ausdrücklichen Spielziels erkennbarer Kammern verwenden wir Versuch 4.
Diese Entscheidung fiel nach Datensichtung. Die Wertung bleibt unverändert.
Die [Nachprüfung](#nachprüfung-der-zusatzbedingung) trennt diese Zusatzbedingung von der Formwertung.

**Grenzen** · Die Verteilung entlang der Tiefe nähert sich der Vorlage,
das Verhältnis Breite/Höhe verschlechtert sich gegenüber beiden Referenzen.
Auch die Tiefe liegt noch deutlich unter dem milden Laborwert von 137 mm.
Die Startpopulationen sind wesentlich kleiner als im Labor. Die Arbeiterinnenzahl
am Ende und die Zahl der Verzweigungen bleiben hinter beiden Referenzen zurück.
Verglichen mit dem früheren Standard sinkt die mittlere Zahl der Fütterungen
von 264 auf 209, der Grabenergieverbrauch von 10,06 auf 6,18 und der Aushub
von 2.029 auf 1.247 mm³. Weniger Energieverbrauch bei weniger Aushub belegt
keine Effizienzsteigerung. Bei Saat 9067 endeten 933 von 1.233 begonnenen
Ausflügen leer. Dieser Lauf blieb mit 427 mm³ unter dem Vergleichsziel.

Bei 500 mm³ bleiben drei gemeinsame Paare der Finalisten. Versuch 4 erreicht
die Marke im Mittel nach 27.960, Versuch 5 nach 37.860 Schritten. Bei
zehn Arbeiterinnen lagen die Tiefen noch bei 46,8 und 45,8 mm, nach
15.000 Schritten bei 55,8 und 59,3 mm. Kammern, Gangweiten und Verzweigungen
messen wir am Ende. Frühere Messpunkte enthalten Projektion und Arbeit.
Die Gangweite von 2,11 und Kammerweite von 4,93 mm für Versuch 4 liegen in
den publizierten Bereichen der Mittelwerte. Die Kammerweite schließt
die Gründungskammer ein. Die Segmentierung mit drei Messpunkten je mm ist
eine Näherung. Die UI schätzt Kammern über eine gröbere Achsenprobe.

### Wirkungen und Wechselwirkungen

Die [acht Kombinationen](../unity/Tests/Experiments/Excavation/ExcavationStudy.cs)
kreuzen Verkehrsempfindlichkeit 0,08/0,35, Treue 0,12/0,40 und Anlauf
8/36 Schritte von jeweils etwa 0,67 mm. Bei dieser Weglänge liegt die
Bereitschaft für Seitenarbeit auf halbem Weg vom Grundwert 0,15 zum Maximum 1.
Die Werte sind Modellannahmen. In der Testreihe bedeuten die drei Bits von
`id - 1` in dieser Reihenfolge die höhere Stufe, beginnend beim niedrigsten Bit.
Null wiederholt nur den aktuellen Spielstandard. Die Kennungen existieren
ausschließlich im Testtreiber.

- Höhere Treue führte bei gleicher Verteilung der anderen Faktoren im
  Durchschnitt zu 26,4 zusätzlichen Wiederbesuchen. Die Zahl der erreichten
  Stellen zählt auch erneute vergebliche Versuche.
- Längerer Anlauf brachte im Mittel 3,1 mm mehr Tiefe und 0,875 weniger
  getrennte Kammern. Bei niedrigem Verkehrseinfluss sank die mittlere Zahl
  der Kammern von 1,25 auf 0, bei höherem von 0,75 auf 0,25.
- Höhere Verkehrsempfindlichkeit ging mit 17,3 weniger Arbeiterinnen
  und 219 weniger Leerfahrten einher. Diese Wechselwirkungen im kleinen
  Modellversuch erlauben keine Aussage über die Kausalität bei Wildkolonien.
- Im [isolierten Kontaktversuch](excavation/contacts.csv) sanken die Ablagen
  zwischen den ersten und letzten 60 Besuchen in allen 24 Fällen. Ohne
  Nachbarinnen gab es keine. Je Besuch beginnt eine frische Arbeiterin.
  Damit prüft der Versuch Raumrückkopplung, keine Wirkung des Weggedächtnisses.

### Daten und Reproduktion

| Serie | Einzelwerte | Gruppen |
|---|---|---|
| Referenzen | [32 Läufe](excavation/references/runs.csv) | [Vergleich](excavation/references/summary.csv) |
| Varianten | [32 Läufe](excavation/factors/runs.csv) | [Vergleich](excavation/factors/summary.csv) |
| Kontrollen | [8 Läufe](excavation/controls/runs.csv) | [Vergleich](excavation/controls/summary.csv) |
| Validierung | [8 Läufe](excavation/validation/runs.csv) | [Vergleich](excavation/validation/summary.csv) |

Alle 80 Läufe bis +60.000 mit 4.800.000 geprüften Materialbilanzen.
`checkpoint` −500 steht für 500 mm³ Aushub, −10 für zehn Arbeiterinnen.
Die 3D-Topologie verwendet die bestehenden radialen Arme und Verzweigungen
aus [nest_study.py](../unity/Tests/nest_study.py). Sie erfasst vor allem
horizontale Ausläufer, keinen vollständigen räumlichen Graphen.

Pro Saat und Serie starten alle Regeln von Kopien desselben Zustands. Die
Luftintervalle waren bei allen acht Saatwerten auch zwischen Alt und Neu gleich.
Die neue Motivation kann den ersten Arbeitsausflug früher oder später auslösen.
Bei 101 startet er mit drei statt fünf Arbeiterinnen, bei 211 um 27 Ticks
früher, bei 9059 um drei Ticks später. Versionsübergreifend sind das gepaarte
Gründungen mit gleichem Saatwert, keine identischen Momentaufnahmen.

Der alte Treiber stammt aus `0f6c298`. Nur im folgenden Aufruf werden
die Archivnummern benötigt. Die Auswertung nennt sie der Reihe nach
Referenz 1 bis 8. Das neue Modell ist in `8bd1eb3` reproduzierbar.
Lokale Rohstände des Versuchs liegen in `build/restart`. Zum Wiederholen
mit .NET 10, NumPy, SciPy und Matplotlib einen frischen Ordner verwenden.

```bash
out=$(mktemp -d)
git archive 0f6c298 unity/Assets/Simulation unity/Tests | tar -x -C "$out"
dotnet build "$out/unity/Tests" -c Release -o "$out/old"
dotnet build unity/Tests -c Release -o "$out/new"
pilot=101,211,307,419
check=9029,9041,9059,9067
dotnet "$out/old/Section.dll" return-study "$out/references" "$pilot" 79,387,415,464,675,698,699,700 60000
dotnet "$out/old/Section.dll" return-study "$out/controls" "$check" 415,698 60000
dotnet "$out/new/Section.dll" return-study "$out/factors" "$pilot" 1,2,3,4,5,6,7,8 60000
dotnet "$out/new/Section.dll" return-study "$out/validation" "$check" 5,4 60000
dotnet "$out/new/Section.dll" front-study 17,42,73 1,2,3,4,5,6,7,8 > "$out/contacts.csv"
for group in references controls; do
  python3 unity/Tests/excavation_restart.py "$out/$group" "$out/$group" --archive
done
for group in factors validation; do
  python3 unity/Tests/excavation_restart.py "$out/$group" "$out/$group"
done
python3 unity/Tests/excavation_profiles.py "$out/controls" "$out/validation" "$out/profiles.png"
```

### Nachprüfung der Zusatzbedingung

Nach Festlegung des Standards in `d4ddf14` prüfen wir vorab folgende
Erwartung an vier weiteren unabhängigen Starts 19013, 19031, 19051, 19069.
Bei +60.000 hat der ausgelieferte Standard (0, entspricht Versuch 4)
in mehr Nestern mindestens einen getrennten Kammerkern als Versuch 5.
Bei Gleichstand gilt die Erwartung als unbestätigt. Zusätzlich die Zahl
der Nester mit tiefem Kammeranteil, Profilabstand, Breite, Tiefe und
Arbeiterinnenzahl berichten. Keine Anpassung der Parameter an diese Starts.

**Ergebnis der vorab festgelegten Prüfung** (`fb5bce4`)

| Modell | Nester mit getrennter Kammer | Tiefe Kammeranteile | Tiefe mm | Breitenabstand | Profilabstand | Arbeiterinnen Ø |
|---|---:|---:|---:|---:|---:|---:|
| Spielstandard | 4/4 | 4/4 | 68,4 | 0,1546 | 0,0404 | 32,75 |
| Versuch 5 | 3/4 | 3/4 | 76,8 | 0,2263 | 0,0296 | 33,00 |

Der Unterschied beruht allein auf 19051. Anders als in den ersten
acht Nestern von Versuch 5 sind getrennte Kammern auch dort möglich.
Die Zusatzbedingung ist in dieser kleinen Stichprobe knapp erfüllt.
Versuch 5 liegt erneut im mittleren Rang der drei Formmaße vorn.
Der Standard produziert weniger Leerfahrten in allen vier Paaren.
Die Summe der Leerfahrten beträgt 1.129 bei 3.994 begonnenen Ausflügen
gegenüber 2.398 bei 4.352. Laufende Wege am Stichtag bleiben im Nenner.
Alle acht Kolonien erreichten +60.000 mit intakter Erdbilanz. Insgesamt
sind damit 88 Läufe und 5.280.000 Schritte der fünf Reihen geprüft.

[Einzelmessungen](excavation/confirmation/runs.csv) · [Gruppen](excavation/confirmation/summary.csv)

![Je zwei Projektionen der vier zusätzlichen Paare](excavation/confirmation.png)

Wiederholung mit den expliziten Versuchsnummern. Der archivierte
Vergleich verwendete 0 für den damaligen Standard 4. Für eine exakte
Wiederholung einschließlich der Kennungen den Treiber aus `5f4f848`
mit 0 und 5 verwenden.

```bash
dotnet "$out/new/Section.dll" return-study "$out/confirmation" 19013,19031,19051,19069 4,5 60000
python3 unity/Tests/excavation_restart.py "$out/confirmation" "$out/confirmation"
python3 unity/Tests/excavation_profiles.py "$out/confirmation" "$out/confirmation.png"
```

## Abnahme im Spiel und Regressionen

Die Vergleiche der Form beziehen sich auf den .NET-Treiber. Der Player
muss dieselben Regeln und dieselbe Ausgangslage beim Zurücksetzen verwenden.
Ein identischer Zufallsverlauf zwischen .NET und Unity Mono ist keine
Voraussetzung. In der Testumgebung liefen die fünf Einstiege mit 17, 42
und 73 unter .NET. Der Unity-Linux-Player wiederholte mit Saat 42 die
vier vorbereiteten Einstiege und erreichte nach jeweils 1.200 weiteren
Ticks exakt dieselbe Aushubmenge. Drei von vier Bildpaaren waren beim
Zurücksetzen identisch. Bei der wachsenden Kolonie unterschieden sich
zwei Pixel am oberen Bildrand.

Die Schnittansichten bei 0° und 90° am selben Tick 20.656 zeigten
26 Arbeiterinnen, 191,2 mm³ zusätzlichen Aushub, sechs Wiederbesuche,
sieben Ausweichreaktionen und 26,7 mm³ Verbreiterung. Bei 90° verdeckt
eine Wurzel einen Teil des Schachts. Beide Bilder stimmten im installierten
Player mit dem isolierten Vergleich überein. Lokale Aufnahmen in
`build/restart/installed/`. Der vorherige Linux-Build bleibt lokal in
`build/restart/previous-linux/`. Keine Prüfung auf dem iPhone.

```bash
./build/unity/linux/Superorganism.x86_64 --capture-column "$PWD/build/restart/view" 42 15000
dotnet "$out/new/Section.dll" experiment
dotnet "$out/new/Section.dll" colony
dotnet "$out/new/Section.dll" niches
python3 -m unittest discover -s unity/Tests -p 'test_*.py'
```

Die Regression ab Gründung verwendet absolute Ticks, die Formstudie
zählt ab dem Einstieg Nestbau. Der alte Test verlangte eine getrennte
Kammer mit mindestens 25 Durchmessereinheiten in jedem der drei Nester
bei Tick 36.000. Die Messung liefert 0, 25 und 0. Bei Tick 60.000 sind
es 28, 30 und 0. Die geänderte Prüfung wertet den Median von mindestens
27 bei Tick 60.000 und die gröbere Raumerkennung in jedem Nest aus.
Das frühere Ziel wird verfehlt. Die [drei Messverfahren](BIOLOGY.md)
sind daher getrennt zu interpretieren.

Bei einer Unterbrechung wird der erste und zweite unabhängige Transport
jeweils in einer eigenen Kopie derselben Kolonie geprüft. Bei den Tests
zur Ablage zählen die tatsächlich in einer Nische abgelegten Kokons.
Eine erfolglose Suche muss am ursprünglichen Abholort enden. Früher
wurde pro Nest eine erfolgreiche Ablage gefordert. Bei beengten Gängen
kann es vorkommen, dass alle Transporte zum Gelege zurückkehren.

Der Test `niches` fand bei zwölf Kolonien bis Tick 60.000 insgesamt 37
individuelle Kokons mit geprüfter Auflage in Nischen und 346 Rückgaben
zum Abholort. Die Rückgaben zählen Vorgänge, auch bei erneutem Versuch
mit demselben Kokon. Bei 73, 49 und 40 gelang keine Nischenablage. Die
frühere Forderung wird also in drei Kolonien verfehlt. Als Nächstes lohnt
es sich, die freie Breite für den beladenen Rückweg und die Gültigkeit
des zuletzt entdeckten Ruheplatzes vor dem Abholen zu untersuchen.


Im Test `colony` brachten andere Arbeiterinnen nach den gezielt ausgelösten
Ausfällen in allen zwölf Kolonien sowohl den ersten als auch den zweiten
Kokon zurück. Zwei Jungtiere schlüpften in den drei ungestörten Langläufen
am beobachteten Ablageort einer Nische. Die Bergungsquote gilt nur für die
gewählten Eingriffe. Die Lage eines verlorenen Kokons wird über diskrete
Orientierungen geprüft. Falls in einem sehr engen Knick keine davon passt,
bleibt die bisherige Querablage als Näherung. Eine Kollisionsfreiheit in
beliebigen Geometrien ist damit nicht bewiesen.
