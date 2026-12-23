# Superorganism in Unity 6

[Installation und Start](../README.md#simulation-starten) ·
[Nestbau](#nestbau-beobachten-und-wiederholen) ·
[Kameras und Beobachtungsstopps](#weitere-ansichten) ·
[Linux-Player](#linux-player-prüfen)

Der Linux-Player startet im Modus **Kolonie live** mit einer einzelnen
Königin. Mit **Start** läuft die Simulation. Pause, Einzeltick und das
Tempo bis 32× steuern denselben festen Takt. **Königin**, **Kammer** und
**Oberfläche** setzen den Kameraausschnitt. Ziehen und Mausrad bewegen
die Kamera frei.

## Nestbau beobachten und wiederholen

Für die Schwarze Wegameise gilt eine [gemeinsame Artkonfiguration](Assets/Simulation/Application/Config/ExcavationSettings.cs).
Die Zahlen im Experiment bezeichnen den Zufallsstart. Unter **Grabverhalten**
wählst du den Parametersatz für die nächste Kolonie. **Bisher** ist der Standard,
**Naturnah A** und **Naturnah B** sind an CT-Aufnahmen echter Nester angepasst.
Ihre Nester werden tiefer, die Kolonien schrumpfen später stärker.
[Vergleich und Parameter](../docs/NEST_MATCH.md). Am Verlauf siehst du die Zahl der Wiederbesuche an erinnerten Stellen,
Umkehraktionen wegen Gedränge und den Aushub für engpassbedingte Verbreiterungen.
Andere Seitenarbeit zählt zum Gesamtabtrag. Mit **M** öffnest du die Draufsicht.

[Messungen und Versuche](../docs/EXCAVATION_RESTART.md) laufen getrennt
vom Spiel. Für zwei Ansichten desselben Zustands startet der Linux- oder
Windows-Player mit `--capture-column VERZEICHNIS SAATWERT TICKS [VERHALTEN]`.
Verhalten ist `Established`, `Lobed` (Naturnah A) oder `Steep` (Naturnah B). Der .NET-Kern und Unity Mono
können trotz gleicher Saat unterschiedliche Verläufe zeigen.

1. Öffne links **Experiment · Gründung**, wähle **Nestbau**, lass den
   Saatwert auf **42** und drücke **Vorbereiten**. Der Vorlauf endet pausiert
   mit Blick in den Bau. Die separate Kamerataste **Nestbau** ändert nur die Ansicht.
2. Beobachte mit **Einzeltick** den ersten Vorstoß oder drücke **Start**.
   Die zusätzliche Tickzahl und der Materialabtrag zählen ab Versuchsbeginn.
3. **Zum Ausgangszustand** setzt sofort auch Wetter, Tiere, Brut, Erde,
   Nahrung, Duftspuren, Gedächtnis und Zufallsfolgen zurück. Ändere jetzt
   eine Bedingung und vergleiche nach derselben Zahl von Ticks.

| Start | Bedingung für das Ende des Vorlaufs |
|---|---|
| Gründung | Eine Königin, Tick 0 |
| Erste Generation | Vier ausgehärtete, einsatzfähige Arbeiterinnen |
| Nestbau | Offener Zugang und erster Ausbauversuch vor dem ersten Abtrag |
| Kleine Kolonie | 20 lebende Arbeiterinnen |
| Wachsende Kolonie | 50 lebende Arbeiterinnen |

Die Simulation erreicht jedes Ziel durch ihre normalen Regeln. Der Nestbau
kann je nach Saatwert mit unterschiedlich vielen Arbeiterinnen einsetzen.
**Neustart** berechnet den gewählten Start mit den aktuellen Einstellungen
neu. Abbruch, Tod der Königin oder ein unerreichtes Ziel nach 60.000 Ticks
lassen den bisherigen Versuch pausiert erhalten.

Im Experimentmenü merkt **Aktuellen Start merken** den bereits vorbereiteten
Start samt Grabverhalten auf diesem Gerät. Es gibt einen Speicherplatz. **Laden** wiederholt
den Vorlauf mit den gemerkten Einstellungen und prüft Tick, Arbeiterinnenzahl
und offenes Bodenvolumen. Bei einer Abweichung bleibt der bisherige Lauf
erhalten. Der vollständige Zustand für das schnelle Zurücksetzen liegt nur
im Arbeitsspeicher. Änderungen an den Regeln und Unterschiede zwischen
Laufzeitumgebungen können den Vorlauf verändern.

**Grabend** zählt Arbeiterinnen beim Lösen von Erde. **Nest** misst das
offene Volumen einschließlich Schacht. **Seitenkammern** ist eine Schätzung
aus zusammenhängenden weiten Innenräumen ohne Gründungskammer. Breite
Verbindungen können zwei Kammern zusammenfassen. Die Messung erfolgt im
laufenden Versuch höchstens alle 120 Ticks und beim Pausieren.

## Weitere Ansichten

**Räumlicher Schnitt** · Wähle **Nestbau** und später **Pause**. Mit **← / →**
drehst du den Schnitt in der Startansicht und bei **Nestbau** um den
Gründungsschacht. Mit **↑ / ↓** gehst du in Blickrichtung vor und zurück.
Nach dem Verschieben oder Ziehen drehst du um die Bildmitte. **Nestbau**
setzt den Drehpunkt wieder auf den Schacht. **Bild ↑ / Bild ↓** machen die sichtbare Schicht dicker oder
dünner. **M** oder **Draufsicht** öffnet die Karte rechts. Türkis zeigt
Blickrichtung und Schnitt, Gold die Königin. Navigation beendet die automatische
Verfolgung. **Königin** oder **Kammer** holt den Bau zurück ins Bild.
[Zielbild, Einstellungen und Tests](../docs/UNITY_SECTION.md)

**Königin** folgt dem Tier und zeigt unten links verfügbare Energie
und Flüssigkeit im Kropf getrennt an. Wähle **Stopp bei Zuckerübergabe**
und **Start** für die nächste Übergabe an die Königin. Bei Saatwert 42
kommt im Wechselwetter zuerst Insektennahrung, danach Zucker.
Mit **Einzeltick** kannst du die langsame Verwertung verfolgen.

**Nestbau** zeigt zuerst die Standortsuche, dann Schacht und Kammern.
Unten stehen der Bodenfeuchteindex (0–1) am Eingang und in der Kammer
sowie die Zahl der Arbeiterinnengriffe nahe Pfahlwurzeln. Vor der
Gründung siehst du die Zahl der geprüften Stellen und die Tiefe der
Königin. Die Kamera passt sich dem Fortschritt an,
bis du selbst zoomst oder die Ansicht verschiebst. Zum Vergleich mit
**Kammer** bei Saatwert 42 und Wechselwetter auf 32× beschleunigen.
Beobachte ab etwa Tick 18000, wo sich Gänge verbreitern. Ob und wann
abgegrenzte Seitenkammern entstehen, hängt vom Verlauf ab.
Mit **Pause** und
**Einzeltick** kannst du die Griffbewegungen bei einer Grabung verfolgen.
`--capture-colony` speichert den späteren Überblick als `galleries.png`.
[Grabverhalten und Messung](../docs/BIOLOGY.md#nestausbau-nach-der-gründung-in-unity)

**Brut folgen** zeigt das Gelege, bevorzugt laufende Kokontransporte
und folgt später der abgelegten Brut. Unten links stehen Kennung,
Länge und Fortschritt im aktuellen Stadium. Bei Larven siehst du die
Versorgung, bei Kokons die daraus folgende Energie beim Schlupf.
Mit **Stopp beim Transport** hält der nächste Kokontransport im
Seitengang an. **Trägerin entfernen** lässt die übrige Kolonie intakt.
Beobachte mit **Einzeltick** oder bei 1×, ob eine andere Arbeiterin
den Kokon findet. Die Kennung bleibt beim Wechsel der Trägerin gleich.

**Duftspur zeigen** blendet die
aktuelle Rekrutierungsspur auf der Erdoberfläche ein.

**Stopp beim Teilen** pausiert beim ersten Schluck des nächsten
Zuckeraustauschs zwischen zwei Arbeiterinnen und zeigt den Kontakt
in Nahaufnahme. Links unten stehen beide Sozialmägen und die jeweilige
Energie. Drücke dreimal **Einzeltick** für die restlichen Schlucke
und dreimal weiter für die Verwertung. Beobachte, wie der Kropf
der Empfängerin sich erst füllt und anschließend ihre Energie steigt.
Beim Rückweg zeigt der gedehnte Hinterleib die Füllung.
Der kleine farbige Tropfen ist beim Trinken und Teilen sichtbar.
**Start** setzt den Lauf fort. Für den nächsten Halt den
Schalter erneut aktivieren. Die Zahl in Klammern zählt die bisherigen
Kontakte mit tatsächlichem Transfer. Die Abgabe an die Königin zählt
separat unter **Übergaben**.

**Oberfläche** zeigt die drei jungen Ackerbohnen. **Blattläuse** vergrößert
die Kolonie am mittleren Stängel. Unten links stehen die Anzahl der
Nymphen und erwachsenen Tiere sowie ihr Honigtauvorrat. Die Nymphen
tragen paarige weiße Flecken. Stell vor dem Start von **Temperiert**
auf **Kühl**, um bei Tag 9 mehr Jungtiere zu sehen (`nymphs.png`).
Der Tag zählt Wachstumszyklen der Pflanzen.
Für die Nahrungssuche lass bei Seed 42 und **Temperiert** zunächst die Arbeiterinnen schlüpfen.
Ab etwa Tick 5400 lohnt sich der Wechsel auf 1×. Die Arbeiterinnen
klettern zu den Läusen und trinken die hellen Tropfen am Hinterleib.
**Blattläuse → Stopp Blatt** wählt mit einem Klick die Oberseite,
mit dem zweiten die Unterseite und mit dem dritten schaltet man den
Halt wieder aus. Lass die Zeit bis zum Halt laufen und beobachte bei 1×
den Rückweg über den Blattstiel. Die Vergleichsbilder heißen
`leaf-walk.png` und `underside.png`.
**Blattläuse → Stopp Laus** hält bei einer Sammlerin an,
die auf derselben Tour schon getrunken hat. Unten links siehst du die
Nummern der beiden Tiere, das Angebot der Laus und die Kropffüllung.
Drücke dreimal **Einzeltick**. Die Laus bietet der tastenden Ameise
jetzt den ganzen Tropfen an. Ein weiterer Schritt zeigt die Aufnahme.
Die Vergleichsbilder heißen `honeydew.png`, `offered.png` und `drunk.png`.
**Blattläuse → Stopp Nektar** hält nach dem ersten Schluck am
Nebenblatt. Beide dunklen Drüsen können getrennt orangefarbene Tropfen
tragen. Drücke dreimal **Einzeltick**, um zu beobachten, wie der Tropfen
schrumpft und der Kropf sich füllt. Bei kleinen Tropfen bleibt die
Sammlerin teilgefüllt. Vergleiche `nectar.png` und `nectar-end.png`.
**Blattläuse → Abstieg** pausiert bei einer hungrigen Sammlerin mit
Zucker auf dem Rückweg am Stängel. Die beiden Zeilen zeigen beim
Weiterschalten mit **Einzeltick** jeweils den Wert beim Stopp und den
aktuellen Wert. Bei Startwert 42 und Wechselwetter entspricht
`descent.png` sechs Schritten nach diesem Stopp.
[Maßstab und Biologie](../docs/BIOLOGY.md#ackerbohne-und-schwarze-bohnenlaus-in-unity)

Für den Vergleich **Läuse als Beute** einschalten und **Neustart**
drücken. Der Schalter bleibt beim Neustart erhalten. Vergleiche bei
Saatwert 42 und Wechselwetter den Bestand und die Fangzahl mit einem
zweiten Lauf ohne Fang. Die ersten Fänge sind am Stängel in der Ansicht
**Blattläuse** zu beobachten. `--capture-colony` erzeugt auch
`fly.png` und `prey.png` in einem separaten Versuch.

**Wurzeln** zeigt die Ackerbohnen vom obersten Blatt bis zur Spitze der
Pfahlwurzel. Unten links stehen Sprosshöhe und Wurzeltiefe der mittleren
Pflanze. Bei **Start** wächst der Bildausschnitt mit, bis du selbst
zoomst oder verschiebst. Ein erneuter Klick auf **Wurzeln** stellt die
Übersicht wieder her. Vergleiche bei gleichem Saatwert **Wechselwetter**
und **Trockenheit** nach 14 Wachstumszyklen (Tick 3360).
Über **Wurzeln → Pflanze 3D** kannst du jede Ackerbohne einzeln drehen.
**Bohne … von 3** wechselt das Exemplar. **Drehen** und **Neigen** bewegen
Spross und Wurzel gemeinsam, auch bei Pause. **Seitenansicht** setzt die
Neigung zurück. Zoom und Verschieben funktionieren wie im Nest.
**Am Stängel** zentriert die Blattlausgruppen. Drehe die Pflanze, um
auch die Tiere auf der Rückseite zu sehen. Bei Pause bleiben Honigtau,
Läuse und Sammlerinnen an derselben Stelle der Bohne. **Ganze Pflanze**
führt zurück zum Überblick.
**Wurzelspitze** folgt der wachsenden Pfahlwurzel, bis du selbst die Kamera
bewegst. **Seitenwurzel** führt zur ersten großen Verzweigung und folgt
ihrer Spitze. Die Lupe zeigt die feinen Wurzelhaare hinter den Spitzen
der Haupt- und Seitenwurzeln. Der Maßstab oben rechts folgt dem Zoom der
Livekamera. **Ganze Pflanze** zeigt das Exemplar wieder in voller Länge.
**Wurzeln** zeigt die Übersicht aller Tiefen. Bei manueller Kamerabewegung
oder Wechsel zur Nestansicht zeigt die Schnittfläche wieder nur Wurzeln
der vordersten sichtbaren Bodenschicht. Unter **Nestbau**
zählen Wurzelproben die abgelehnten Grabansätze an Wurzeln und Abzweige
die unmittelbar danach begonnenen Ausweichgrabungen.
Mit **Nestbau → Stopp Wurzel** hält die Kamera beim nächsten frontalen
Kontakt an. Starte dazu bei pausierter Kolonie mit **Start**. Mit
**Einzeltick** kannst du verfolgen, wie die Arbeiterin die Stelle abtastet
und danach ausweicht oder sich zurückzieht.
[Wachstum und Modellgrenzen](../docs/BIOLOGY.md#wurzelsystem-der-ackerbohne-in-unity)

Mit **Neustart** wiederholst du denselben Saatwert und behältst
Wetter und Temperatur. Über **Seed +1** änderst du den Zufallsstart.
Vergleiche etwa Trockenheit mit feuchten Tagen oder beobachte nach
**Arbeiterinnen entfernen**, wie die Königin bei ausreichender Energie
und vorhandener Larvenbrut wieder selbst füttert.

Mit **Temperiert** schaltest du auf **Kühl**, dann auf **Hitze** und
zurück. Unter Hitze entwickelt sich die Brut schneller. Zusätzlich
zeigt die Zeile der Arbeiterinnen die bisherigen Hitzeverluste an.
Vergleiche bei gleichem Saatwert den ersten Schlupf und die Verluste
bis Tick 18000. [Realitätsprüfung und Modellgrenzen](../docs/UNITY_REALISM.md)

## Linux-Player prüfen

**Esc** beendet den Linux-Player auch bei pausierter Wiedergabe.
Die folgenden Aufrufe gehen vom Repository-Stammverzeichnis und einem
[vorhandenen Build](../README.md#mit-vorhandenem-linux-player) aus.
Der erste erzeugt zwei Ansichten desselben Baus mit Saatwert 42 nach
15.000 zusätzlichen Schritten ab dem Einstieg **Nestbau**.

```bash
./build/unity/linux/Superorganism.x86_64 --capture-column "$PWD/build/unity/reference/column" 42 15000
./build/unity/linux/Superorganism.x86_64 --capture-colony "$PWD/build/unity/reference/live"
```

Diese beiden Langzeittests laufen ohne Fenster. Bekannte Abweichungen
beim aktuellen Grabverhalten stehen im [Entwicklungsstand](../docs/DEVELOPMENT_STATUS.md).

```bash
./build/unity/linux/Superorganism.x86_64 -batchmode -nographics -logFile - --verify-colony
./build/unity/linux/Superorganism.x86_64 -batchmode -nographics -logFile - --verify-niches
```

## Grabaufnahme

**Grabaufnahme** benötigt die Datei `Assets/Resources/Excavation.json`.
Sie fehlt nach dem Klonen. Verwende die Schaltfläche nur mit einer
[erzeugten Aufnahme](#historischer-vergleichsbuild). **Zur Kolonie live**
beginnt eine neue Gründung.

Die Szene spielt die Godot-Grabdemo als räumlichen Querschnitt ab.
Die Aufzeichnung enthält Seed 42, Ticks, Posen der Arbeiterinnen, die
Geländedreiecke je Geometrierevision, Erdladungen und Ablagen.
Die Oberfläche zeigt den beobachteten Handlungsschritt und die insgesamt
abgelagerte Erdmenge. **Abspielen** startet mit Vierteltempo. Über die
Tempoanzeige wechselst du zwischen ⅛×, ¼×, ½× und 1×. Der helle Balken zeigt,
wie weit die Aufnahme abgespielt ist. **Einzeltick**
hält die Wiedergabe an und führt den nächsten aufgezeichneten Schritt aus.
Der Querschnitt folgt dem Tiefenwechsel der Arbeiterin bei Tick 3917.
Die Bewegung zwischen zwei Ticks wird interpoliert. Die Erdmenge wechselt
mit dem aufgezeichneten Tick. **Neustart** stellt die Nahansicht wieder her.
Ziehen verschiebt die Seitenkamera. Acht Mausradschritte verdoppeln oder
halbieren die Vergrößerung. Auf dem Touchscreen zoomst du per Pinch-Geste.

Mit **Oberfläche** öffnest du den Wetterversuch. **Trockener Tag** und
**Regentag** lassen jeweils einen Tag vergehen. Feuchte, Pflanzengröße,
Blattläuse und die Mengen an Nektar, Honigtau und Insektenresten reagieren
auf den Versuch. **Zum Bau** führt zurück zur Grabaufzeichnung.

## Historischer Vergleichsbuild

Nur für die frühere Vergleichsaufnahme erforderlich. Das Skript ruft
zuerst Godot 4.7.2 auf und baut anschließend mit Unity 6000.7.0f1.
Dieser Weg ist aktuell ungeprüft. Vom Repository-Stammverzeichnis ausführen.

```bash
./scripts/build-unity-comparison.sh linux
./build/unity/linux/Superorganism.x86_64
```

Der Build erzeugt eine neue Aufnahme (Format v2 mit Schnitt und Wandrelief) und prüft Ticks, Grabphasen,
Geländerevision und Ablage. Liegen die Programme an anderen Orten,
`GODOT_BIN` und `UNITY_EDITOR` setzen. Das Buildlog liegt unter
`build/unity/linux.log`. Der Build erzeugt die bereits eingecheckte Szene
`Assets/Generated/Excavation.unity` neu.

Der Linux-Player kann die Phasen auch einzeln rendern und speichern.

```bash
./build/unity/linux/Superorganism.x86_64 --capture-excavation "$PWD/build/unity/reference/urp"
```

### Webexport des Vergleichsprojekts

```bash
./scripts/build-unity-comparison.sh web
python3 -m http.server 8000 --bind 127.0.0.1 --directory build/unity/web
```

Am selben Rechner `http://127.0.0.1:8000` öffnen. Für die iPhone-Prüfung
den Build über einen temporären Server im lokalen Netz mit der IP-Adresse
des Rechners aufrufen. Der Versuch verwendet URP und unkomprimierte
Webdateien, damit der einfache Testserver ohne besondere Header genügt.

[Versuchs- und Migrationsplan](../docs/UNITY_MIGRATION.md)

### Godot-Referenzbilder

Mit demselben Seed und Fensterformat lassen sich die sechs Grabphasen
aus dem normalen Godot-Einstieg aufnehmen. Beide Referenzbilder enthalten
die jeweilige Spieloberfläche. Für die Bildbeurteilung den Ausschnitt der
Spielwelt vergleichen.

```bash
for renderer in gl_compatibility forward_plus; do
  godot --path . --rendering-method "$renderer" \
    --script res://src/adapters/inbound/godot/tools/capture_excavation.gd -- \
    "$PWD/build/unity/reference/$renderer"
done
```
