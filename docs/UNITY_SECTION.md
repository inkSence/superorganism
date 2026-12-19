# Räumliche Kolonie und frei beweglicher Querschnitt

Freigegebener Auftrag für den Modus **Kolonie live** im Unity-Versuch, ausgehend von 88fc63a. Nach einer Kontextübergabe zuerst diesen Plan und den jüngsten Eintrag in [DEVELOPMENT_STATUS.md](DEVELOPMENT_STATUS.md) lesen. Nach jeder Etappe Test und Ergebnis dokumentieren und fokussiert committen. Die aufgezeichnete Referenz bleibt unverändert.

## Zielbild

Die Welt besitzt drei Dimensionen. Nur Oberfläche und Untergrund begrenzen den Bau hart. Unberührter Boden existiert implizit. Das Nest wächst durch reale Grabhandlungen in X, Y und Z. Die bisherige Seitenansicht bleibt der Ausgangspunkt. Der Beobachter bewegt einen senkrechten Schnitt endlicher Dicke durch die Erde. Rotation um die Bildmitte, Vortrieb in aktueller Blickrichtung, Ziehen und Zoom funktionieren auch bei Pause. Fokussieren findet Königin, Brut und Kammer wieder. Eine optionale Draufsicht zeigt den Schnitt im Nest. Die Beobachtung darf niemals Zeit, Zufall, Wegwahl oder Materialbilanz verändern.

## Etappen und Abnahme

1. **Sichtmodell.** Engine-neutrales SectionViewModel mit Mittelpunkt, Orientierung, Blickachsen, Dicke, Zoom, Seitenverhältnis und Verfolgung. Startwerte in der Anwendung. Geometrie, Grenzen und Fokus ohne Unity testen.
2. **Bedienung.** Links/rechts drehen, oben/unten vor und zurück, Mausrad/Pinch und Ziehen in Bildkoordinaten, Schnittdicke einstellbar. Manuelles Steuern löst Verfolgung. Navigation auch bei Pause und Rückkehr zum Fokus prüfen.
3. **Volumen.** Bisher 541 × 320 × 5 Zellen mit 20-facher Tiefenweite. Gleichmäßige räumliche Abtastung, nur berührte Bereiche speichern. Volumen pro Griff, Wiederöffnung, Wurzeln, beidseitige Erweiterbarkeit und Materialbilanz testen.
4. **Nestbau.** Räumliche Grabfronten und begehbare Rückwege, Wurzelkontakt, Arbeitsschutz und lokale Richtungswahl. Natürliche Ausbreitung aus der Gründung, Erhalt der Brut und mehrerer Saatwerte überprüfen.
5. **Oberfläche.** Nahrungssuche, Duftspuren, Pflanzen und Bodenwasser auf der X-Z-Fläche. Fund und Rückkehr, Verfall und lokale Wahrnehmung prüfen.
6. **Darstellung.** Tatsächliche Hohlräume in Schnittkoordinaten abtasten, organische Kontur, Tiefenwirkung, passende Wurzeln und sichtbare Individuen. Optionale Draufsicht mit Königin, Gängen, Blickrichtung und Schnitt. Linux-Player bauen, Bilder verschiedener Winkel und Positionen prüfen, Regressionen und Laufzeit bewerten.

Die Ansicht ist orthografisch. [SectionSettings.cs](../unity/Assets/Simulation/Application/Config/SectionSettings.cs) setzt 10 mm Schnittdicke (2–50 mm), 45°/s und 10 mm/s. [ADR 0008](adr/0008-unity-observation-section.md) beschreibt die Trennung von Welt und Beobachter. Die Darstellung darf zur Glättung feiner abtasten. Änderungen des Blicks erzeugen keine Simulationsdaten.

**Etappe 1** · Geometrie, Fokus, Drehpunkt, Grenzen und bildrelativer Vortrieb im .NET-Test `unity/Tests` bestanden. Weiter mit der Eingabe.

**Etappe 2** · Pfeile, Bild auf und ab, Zoom und Ziehen nutzen das Sichtmodell. Beobachtervergleich über 6.500 Schritte und bestehender Kolonietest bestanden. Die Geländedarstellung folgt in Etappe 6.

**Etappe 3** · Kubische Bodenproben, Wurzelkontakt, Verschluss und Bilanz bestanden. Der Ausweichtest nutzt einen wurzelfreien Standort, weil die reale Wurzel nun in den bisherigen Testplatz ragt.

**Etappe 4** · Beide Tiefenrichtungen, Seitengänge, Wurzeln, Materialbilanz und Brut bei drei Seeds geprüft. Von den zugelassenen Aufbrüchen gehen im Modell rund 15 % quer oder diagonal. Diese Abstimmung lässt bei den drei geprüften Saatwerten auch Platz für seitliche Brutnischen. Die Verteilung ist eine Spielannahme.

**Etappe 5** · Räumliche Nahrungssuche, Duftmarken und Bodenwasser integriert. Tests für Fund, Rückkehr, Verfall und Erneuerung sowie drei Kolonien bestanden.

**Etappe 6** · Frei beweglicher Querschnitt und optionale Draufsicht im Linux-Player geprüft. Erdreich, Wurzeln, Aushub, Ameisen und Brut folgen dem Schnitt.

## Ausprobieren

Im [Linux-Player](../unity/README.md) **Start** und **Nestbau** wählen. Zum Vergleich verschiedener Blickwinkel den Bau zuerst mit 32× wachsen lassen und dann pausieren. Die früheste Gründung besteht nur aus Schacht und kleiner Kammer. Die Quergänge entstehen erst durch die Arbeiterinnen.

| Bedienung | Wirkung |
|---|---|
| ← / → | Senkrechten Schnitt um die Bildmitte drehen |
| ↑ / ↓ | In aktueller Blickrichtung vor oder zurück gehen |
| Bild ↑ / Bild ↓ | Dickere oder dünnere Schicht zeigen |
| Ziehen, Mausrad oder Pinch | In der Bildebene verschieben oder zoomen |
| M oder Draufsicht | Übersicht einblenden. Oben liegt +Z. Türkis zeigt Blick und Schnitt, Gold die Königin. |
| Kammer, Königin, Nestbau | Zurück zum jeweiligen Motiv springen |

Navigation löst die Verfolgung. Beim Blick in unverletzte Erde ist ein Bild ohne Gang korrekt. In der separaten Ansicht **Pflanze 3D** gilt weiter die Objektsteuerung. Der Fokus auf das gesamte Wurzelsystem zeigt zunächst alle Wurzeltiefen. Nach manueller Navigation gilt wieder die gewählte Schnittdicke.

## Reproduzieren

Aus dem Projektverzeichnis mit .NET 10 und gebautem Linux-Player ausführen. Die beiden Bildserien benötigen eine grafische Sitzung.

```bash
dotnet run -c Release --project unity/Tests -- colony
player=./build/unity/linux/Superorganism.x86_64
"$player" -batchmode -nographics -logFile - --verify-colony
"$player" -batchmode -nographics -logFile - --verify-niches
"$player" -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 --capture-section "$PWD/build/unity/reference/section"
"$player" -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 --capture-colony "$PWD/build/unity/reference/colony"
```

## Messungen und Grenzen

- Der .NET-Test vergleicht zwei Kolonien mit und ohne Kamerabewegung über 6.500 Schritte, prüft 360 Drehwinkel, positive und negative Blockgrenzen im Boden, Erneuerung und Verfall von Duftmarken sowie die Tiefenlage fallender und abgelegter Kokons.
- Beim Linux-Lauf bis Schritt 36.000 lagen die äußersten offenen Z-Proben bei −138 bis +185 (Saatwert 17), −138 bis +111 (42) und −162 bis +129 (73). Eine Probe misst 1/6 mm in jeder Achse. Die alte feste Grenze entfällt. .NET und Unity können bei gleichem Saatwert abweichende Geometrien liefern. Beide müssen die Ausbreitung in beide Richtungen und die Materialbilanz erfüllen.
- Zwölf Ansichten desselben pausierten Baus einschließlich 45°, 60°, 90°, Vortrieb, dünnem Schnitt, Fokus und Wurzeln geprüft. Die Rundfahrt blieb bei Schritt 36.000. Normierte Wurzel des mittleren quadratischen Fehlers (RMSE) zwischen Front und Rückkehr rund 0,000027. Die weitere Bildserie erzeugte 61 Aufnahmen von der Gründung bis zum Ausbau. Die Aufnahmen rufen die Navigationsfunktionen im Player direkt auf.
- Für 48 aufeinanderfolgende Drehungen bei laufenden Regressionstests wurden im Mittel 32,37 ms je Aktualisierung gemessen. Dieser Wert umfasst den CPU-Aufruf der Darstellung ohne GUI und Bildausgabe. Er ist keine Bildratenmessung. Mobile Hardware ist ungeprüft.
- Die Gründung nutzt weiterhin Griffe über 20 Tiefenproben. Daher können Schacht und Kammer im Querblick kantiger als von vorn wirken. Die ersten Ruheplätze und Brutnischen orientieren sich bevorzugt entlang X. Bei großen Bauten die Kosten der Projektion erneut prüfen. In dicken Schnitten können getrennte Gänge optisch zusammenfallen.
- Der Langzeittest im Linux-Player bestätigte die Bilanz und 255 abgestützte Kokons in zwölf Kolonien bis Schritt 60.000.
