# Unity 6 für Superorganism prüfen

**Status · Vorschlag für einen Vergleich, kein beschlossener Enginewechsel.**
[ADR 0001](adr/0001-godot-and-gdscript.md) bleibt gültig. Ziel ist ein
lebendigeres, besser lesbares 3D-Formicarium auf Linux und im Web auf dem
iPhone SE 2020. Eine schönere Desktopaufnahme allein genügt dafür nicht.

Der Versuchsbranch `experiment/unity-6` enthält den Godot-Aufzeichnungstreiber
und die URP-Wiedergabe. Die [Startanleitung](../unity/README.md) beschreibt
den Linux- und Webbuild.

Der Unity-Versuch auf Linux bietet zusätzlich **Kolonie live**. Ein eigener
C#-Kern simuliert die Koloniegründung und verwendet die Wetter- und
Futterquellen des Unity-Oberflächenversuchs. Die Aufzeichnung bleibt für
den Vergleich über **Grabaufnahme** erreichbar. Der Gründungsversuch
liefert reproduzierbare Ergebnisse für drei Seeds. Die Vergleichstests
auf dem iPhone und die Entscheidung zur Engine für das Hauptspiel stehen
weiterhin aus.

## 1. Zuerst die beiden wichtigsten Risiken prüfen

- Aus dem Stand mit diesem Plan einen lokalen Branch `experiment/unity-6`
  erstellen. Godot weiter startfähig halten. Unity unter `unity/` isolieren,
  mit `.gdignore` von Godot fernhalten und beide Exporte auf Fremddateien
  prüfen. Assets samt Metadaten, Paketversionen und Projekteinstellungen
  versionieren. Generierte Caches, lokale Einstellungen und Builds ausschließen.
- Unity 6000.7.0f1 und Web Build Support wurden lokal gefunden. Editorstart,
  Lizenzstatus, Paketauflösung und Builds sind noch offen. Für den Versuch
  die Universal Render Pipeline (URP) mit einer kleinen beleuchteten
  Testszene verwenden. Linux-Player und Webbuild außerhalb des Editors starten.
  In Safari auf dem Referenzgerät Laden, Querformat, Pinch, Verschieben,
  Pause und Rückkehr prüfen. Browser und Betriebssystem protokollieren.
- Parallel zum Plattformvergleich die bestehende Grabdemo mit
  `godot --path . -- --earthworks-demo` und auf Linux zusätzlich mit
  `godot --path . --rendering-method forward_plus -- --earthworks-demo`
  aufnehmen. Prüfen, ob Licht, Schatten, Oberflächen oder die Geometrie die
  Bildwirkung begrenzen. Je Versuch nur einen Faktor ändern.

**Ergebnis:** Startanleitung, Geräteprotokoll und Referenzbilder. Scheitert
Safari, bleibt der Desktopvergleich möglich. Ein Wechsel des Auslieferungswegs
auf natives iOS wäre eine eigene Entscheidung.

## 2. Dieselbe Grabung in beiden Engines zeigen

Einen kleinen Aufzeichnungstreiber als Eingangsadapter für die bestehende
[SimulationSession](../src/application/simulation/simulation_session.gd)
schreiben. Mit `start_earthworks_demo(42)` beginnen und nach jedem `step()`
die öffentliche Sicht abfragen. `read_view()`, `read_geometry(after)` und
`read_ant_observation(id)` nutzen. Fehlende Darstellungsdaten gezielt im
Lesemodell ergänzen. Keine Domänenobjekte an Unity durchreichen.

Die Aufnahme enthält eine Formatkennung, Seed, Tickrate, Achsen und Maßstab,
Startgeometrie, Änderungen je Geometrierevision, Ameisen-ID, Pose, Handlung,
Last und Ablagen. Bildausschnitt und Zoom separat aus dem Kameraadapter
erfassen. Für die kurze Sequenz genügt eine lokale JSON-Datei. Sie ist
weder Spielstand noch dauerhafter Vertrag für eine laufende Simulation.

**Abnahme:** Zwei Aufnahmen desselben Laufs stimmen fachlich überein.
Der Unity-Player kann pausieren, einen Tick weitergehen und neu starten.
Für dieselbe Arbeiterin sind Untersuchen, Abstützen, Lösen, Aufnehmen,
Transport und Ablage in derselben Reihenfolge und an denselben Ticks
sichtbar. Endgeometrie, Last und abgelagerte Masse stimmen mit Godot überein.
Zwischenbilder dürfen Posen glätten, aber keinen Abtrag vorwegnehmen.

## 3. Bildqualität und Kosten getrennt vergleichen

Zunächst dieselben Ausgangsdaten, Modellproportionen, Lichtpositionen,
orthografische Seitenkamera und interne Auflösung verwenden. Anschließend
je Engine eine optimierte Variante mit gleichem Arbeitsbudget erstellen.
Jede Änderung mit Vorher-Nachher-Bild und Framezeiten dokumentieren.

| Ausschnitt | Technischer Versuch | Sichtbare Abnahme |
| --- | --- | --- |
| Mandibeln an der Wand | Gelenkbewegung aus Handlung und Wegstrecke, Ladung am Kopf verankern | Erdportion bleibt bis zur Ablage erkennbar, Beine gleiten nicht in Ruhe |
| Gang und Kammer | Konturen aus Teilabtrag glätten, Körnung im Weltraum verankern, Kontaktverschattung testen | Wand weicht am Arbeitsort zurück, offene Wege bleiben sichtbar |
| Gesamter Bau | Instanzierte Tiere und Pflanzen, Detailstufen nach Bildschirmgröße, Schattenreichweite variieren | Tiere heben sich vom Boden ab, Zoom lässt keine Fracht verschwinden |

Bildpaare ohne Enginebezeichnung beurteilen. Festhalten, welche Handlungen
ohne Legende erkennbar sind und welche Variante der Projektverantwortliche
bevorzugt. Auf Linux Compatibility, Forward+ und URP vergleichen, im Web
beide tatsächlichen Webbuilds. Unterschiede bei Assets separat kennzeichnen.

Für 100 und 1.000 sichtbare Tiere identische Standbilder und bewegte
Aufzeichnungen verwenden. Nach [Messprotokoll](ROADMAP.md#messprotokoll)
30 Sekunden aufwärmen, dreimal 60 Sekunden messen. FPS, p95 der Bildzeiten,
Ladezeit, Downloadgröße und soweit messbar Speicherbedarf erfassen.
Dekodierung getrennt ausweisen. Die bisherigen 12 FPS bei 1.000 Tieren
stammen aus einem kurzen integrierten Linux-Lauf und sind kein Vergleichswert
für eine Wiedergabe.

**Entscheidung vor der Portierung:** Bei vergleichbarer Bildwirkung Godot
behalten und gelungene Verbesserungen übernehmen. Bei erkennbarem Vorteil
von Unity und tragfähigem Geräteversuch Aufwand, offene Risiken und Bildpaare
vorlegen. Ohne Geräteprüfung bleibt die Plattformfrage offen. Erst nach
Zustimmung Engine und Kernsprache per ADR festlegen und AGENTS.md anpassen.

## 4. Bei Freigabe zuerst einen vollständigen Spielablauf portieren

Als Ausgangspunkt einen engineunabhängigen C#-Kern mit separaten Tests
prüfen. Go bleibt eine Option, wenn ein kleiner Versuch dieselben gebündelten
Lesedaten auf Linux und im Web mit vertretbaren Laufzeit- und Buildkosten
überträgt. Keine zweite vollständige Simulation zum Sprachvergleich bauen.

1. Referenzfälle aus Godot mit Eingaben, Seeds und erwarteten Invarianten
   sichern. Für Positionen Toleranzen begründen, für Materialmengen exakte
   Bilanz prüfen. Zufallsfolge und Aktualisierungsreihenfolge dokumentieren.
2. Nest, Ameise und Materialzyklus für einen lokal ausgelösten Grabvorgang
   übertragen. Domain schützt die Bilanz, Application koordiniert 20 Hz,
   Unity liest Zustände und übermittelt Eingaben. Konkrete Adapter nur
   beim Start verdrahten. Spielparameter bleiben in der Application-Schicht.
3. Wiedergabe durch laufende Simulation ersetzen. Abbruch, konkurrierende
   Arbeiterinnen, Tod sowie Speichern und Laden mit Ladung testen.
   Bestehende JSON-v4-Beispiele über einen eigenen Speicheradapter prüfen.
   Teststände getrennt schreiben und Originale unverändert lassen.

**Abnahme:** Der Grabzyklus läuft ohne Aufzeichnung headless und im Player.
Identische Testfälle bestehen auf beiden Kernen. Den integrierten Benchmark
einschließlich Tickrückstand wiederholen, bevor weitere Systeme portiert werden.

## 5. Funktionsumfang und Übergang absichern

- Nahrung, Gedächtnis, Pheromone und Trophallaxis anhand der vorhandenen
  Mehrseedversuche vergleichen. Danach Gründung bis zur ersten Versorgung,
  Brutpflege und reversible Spezialisierung der Königin prüfen.
- Verhalten und Körperbau, Analyseansichten, Legende, Touchkamera, Zeitraffer
  und Rückkehr aus der Demo jeweils mit dem zugehörigen Spielablauf abnehmen.
- Auf Linux und Safari vollständige Builds mit aktiver Simulation prüfen.
  Vorläufiges Ziel bleiben 1.000 individuell simulierte Ameisen bei mindestens
  30 FPS und 20 Ticks pro Sekunde ohne wachsenden Rückstand. Bei Verfehlung
  Engpass und erreichbare Last dokumentieren und Zieländerungen abstimmen.
- Godot bis zur ausdrücklichen Abnahme spielbar halten. Vor der Umschaltung
  letzten geprüften Stand markieren, Wiederherstellung testen und Start-,
  Test- und Exportanleitungen aktualisieren. Entfernung des bisherigen Codes
  separat entscheiden.
