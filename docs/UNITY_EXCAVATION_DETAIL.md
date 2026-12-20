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
