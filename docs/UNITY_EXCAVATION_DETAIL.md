# Feiner Boden und räumlicher Gründungsschacht · Unity

## Ziel und Vergleichsbasis

Der Spieler soll einzelne Griffe am Boden verfolgen können. Beim Drehen sollen Verlauf und Wandkrümmung des Schachts erkennbar bleiben. Die räumliche Auflösung soll die fachlichen Größen möglichst wenig beeinflussen. Die Versuchsparameter sind keine biologischen Messwerte.

Ausgangsstand `9b74b48`, Saatwert 42, Standardschnitt 10 mm, Schachtänderungen bis Zeile 379 vor dem Verschluss, ohne Zeitraffer. Von 661 Änderungen veränderten bei 0° nur 97 die Silhouette, bei 45° 361 und bei 90° 225. Bei 0° entstanden 30 exakt 16 × 16 Proben große Quadrate. Die Frontansicht zeigt die Wirkung der Gruppierung besonders deutlich. Eine Änderung der Tiefeninformation zählt separat.

## Arbeitspakete und Abnahme

1. **Mandibelkontakt.** Feste Gruppen von 1,333 bzw. 1 mm durch lokale zusammenhängende Griffe ersetzen. Versuchsgrößen 0,25–0,45 mm für die Königin, 0,12–0,30 mm für Arbeiterinnen, Wegprüfung 0,08–0,12 mm statt 0,222 mm. Körper, Ausrichtung, freiliegende Oberfläche und Boden beeinflussen den Griff. Mehrere Griffe ergeben eine Ladung. Abtrag, Bewegung und Animation zeitlich koppeln. Quadratsprünge und Dauer der Gründung vergleichen.
2. **FoundingShaft.** Eigene räumliche Mittellinie, gerundeter variabler Querschnitt mit lokalem Bodenwiderstand, Wurzelkontakt, Körperfreiheit und gleitendem Kammeranschluss. Verschluss und Öffnung am realen Schacht prüfen. Breiten bei mehreren Blickwinkeln und Saatwerten vergleichen.
3. **Partieller Abtrag.** Restmengen nur für angearbeitete Grenzproben speichern. Volle und leere Zellen kompakt halten. Kontur aus der Füllung ableiten. Kein vorzeitiges Durchqueren. Bilanz über Wand, gelöstes und getragenes Material und Ablage einschließlich Unterbrechung und Kopie prüfen.
4. **Räumlicher Schnitt.** Tatsächliche Tiefe, Rückwände, Seitenkrümmung, Licht und lokale Vertiefungen auch bei unveränderter Silhouette zeigen. Zoomabhängige Details und dünnere Schichten prüfen. Voll- und Teilprojektion sowie pausierte Bilder bei gleichen Kameralagen vergleichen. Präsentation besitzt die visuellen Modelle gemäß ADR 0009.
5. **Auflösungsversuch.** Verhaltensregeln, physische Größe eines Griffs und Raster getrennt einstellen. Detail 2 (12 Proben/mm) gegen 4 (24 Proben/mm) testen. Menge, Zeit und Aufwand bei gleichem Maßstab und verschiedenen Richtungen vergleichen. Speicher, Ticks, Gründung, Teilaktualisierung und Rotation messen. Player bei Zoom und 1× bis 32× prüfen, soweit die Umgebung es erlaubt. Standard anhand der Ergebnisse wählen.

## Fortschritt

Die Vergleichswerte bleiben als Referenz erhalten. Nach jedem Inkrement folgen Messergebnisse, Abweichungen und offene Prüfungen.

### Schritte 1 bis 3 · Physisches Modell

Die festen Gruppen sind entfernt. `MandibleGrip` wächst ab dem Kontakt über Flächennachbarn. Eine zeitlich komprimierte Bewegung verbindet mehrere Kontakte in Reichweite. Ein Tick kann damit eine deutlich größere Fläche ändern als der Durchmesser eines einzelnen Griffs. Die Körperhaltung folgt dem Startkontakt des Ticks. Ein separater Animationsframe je Teilgriff wäre bei der aktuellen Spielzeit unrealistisch teuer.

`FoundingShaft` beschreibt die bei der Platzwahl festgelegte Arbeitsfolge der Königin mit gekrümmter Achse, 16 interpolierten Umfangsrichtungen und lokalem Widerstand. Wurzelgewebe wird ausgespart. Ein vollständig blockierter Standort erfordert künftig eine erneute Platzwahl. Die Kammerform der Gründerin bleibt parametrisch. Die Arbeiterinnen arbeiten weiter mit lokalen Regeln. Die Zwischenprüfung an diagonalen Wegen ist vom Abstand der Verhaltensentscheidungen getrennt. Das erste Experiment mit doppelt so vielen Entscheidungen verlängerte einzelne Ausflüge über 1.200 Ticks.

`SoilBoundary` speichert abgelöste Teile an der Wand bis zur Aufnahme. Die kleinste transportierte Einheit bleibt eine ganze Bodenprobe. Eine angearbeitete Probe bleibt auch nach Abbruch gesperrt. Der Schachtverschluss übernimmt alle Luftintervalle am Hals. Die kompakte Luftmaske bleibt erhalten. Die Arbeitsfläche verwendet während des Grabens eine temporäre lokale Belegung.

| Saat | Verschluss bei Tick | Änderungen | Kontur 0° / 45° / 90° | Nur Tiefengrenzen bei gleicher Kontur | Größte neue Fläche in Proben | Quadrate 16 × 16 |
|---|---:|---:|---|---|---|---:|
| 42 | 4544 | 601 | 301 / 290 / 309 | 218 / 220 / 206 | 181 / 190 / 179 | 0 |
| 17 | 4779 | 619 | 310 / 312 / 316 | 234 / 219 / 231 | 173 / 184 / 205 | 0 |
| 73 | 4502 | 591 | 285 / 291 / 315 | 230 / 212 / 194 | 184 / 188 / 192 | 0 |

Gemessen mit `shaft-study`. Eine Änderung der vorderen oder hinteren Tiefengrenze bedeutet einen messbaren Unterschied im Darstellungsmodell. Sichtbarkeit im fertigen Bild hängt zusätzlich von Zoom, Blickwinkel und Wiedergabegeschwindigkeit ab.

### Schritt 4 · Kontur, Tiefe und Schichtdicke

[SectionSettings](../unity/Assets/Simulation/Application/Config/SectionSettings.cs) erlaubt 0,5 bis 50 mm mit **Bild ↓** und **Bild ↑**. Der Startwert bleibt 10 mm. Für den Vergleich bei pausierter Welt die Kammer fokussieren und mit **←** und **→** drehen. Eine dünne Schicht kann den gekrümmten Schacht teilweise verlassen.

- Die Präsentation speichert in `CavityProfile` je Bildprobe die erste und letzte Öffnung in Sechzehnteln des Probenabstands, betroffene Tiefenbereiche und den höchsten gelösten Anteil. Der Unity-Adapter überträgt Öffnung, komprimierte Rückwandtiefe, Spanne bis ca. 8 mm und Anbruch in vier Texturkanälen.
- Der Shader schätzt aus benachbarten Tiefenwerten die Neigung der Wand. Der Bildmaßstab bestimmt die Filterstufe. Die Geometrieauflösung bleibt konstant. Bei reinem Tiefenwechsel genügt ein Texturupdate, soweit die Tiefenbereiche für das Konturmodell gleich bleiben.
- Die Darstellung umfasst die äußeren Grenzen. Getrennte Hohlräume auf demselben Sichtstrahl können im dicken Schnitt zusammenfallen. In der Simulation bleiben sie getrennt. Für deren Untersuchung die Schicht verschmälern.

Bei Saat 42, Tick 6.500, 14 Winkeln und 360 Höhen beträgt das kleinste Verhältnis der schmalsten zur breitesten Ansicht auf derselben Höhe **91,1 %**. Die engste Stelle misst 38 Proben, etwa 3,17 mm. Alle Ränder stimmen mit einem breiten Referenzschnitt überein. Das ist eine Messung des Schachts außerhalb der Kammer. Der Test verlangt mehr als 75 % als technische Abgrenzung zu einem quadratischen Querschnitt. Voll- und Teilprojektion stimmen auch nach Anbruch, Abbruch, Wiederaufnahme, Verschluss und Öffnung überein. Der Vergleich umfasst die Tiefenwerte und die Konturgeometrie.
