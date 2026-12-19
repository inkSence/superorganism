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

Startvorschlag 10 mm Dicke (2–50 mm), 45°/s, 10 mm/s, orthografisch. Änderungen anhand der Versuche hier begründen. Größere Gestaltungsentscheidungen als ADR festhalten. Die Darstellung darf zur Glättung feiner abtasten. Änderungen des Blicks erzeugen keine Simulationsdaten.

**Etappe 1** · Geometrie, Fokus, Drehpunkt, Grenzen und bildrelativer Vortrieb im .NET-Test unity／Tests bestanden. Weiter mit der Eingabe.

**Etappe 2** · Pfeile, Bild auf und ab, Zoom und Ziehen nutzen das Sichtmodell. Beobachtervergleich über 6.500 Schritte und bestehender Kolonietest bestanden. Die Geländedarstellung folgt in Etappe 6.

**Etappe 3** · Kubische Bodenproben, Wurzelkontakt, Verschluss und Bilanz bestanden. Der Ausweichtest nutzt einen wurzelfreien Standort, weil die reale Wurzel nun in den bisherigen Testplatz ragt.

**Etappe 4** · Beide Tiefenrichtungen, Seitengänge, Wurzeln, Materialbilanz und Brut bei drei Seeds geprüft. 12 von 81 erfolgreichen Zufallsanteilen erproben die Querachse.

**Etappe 5** · Räumliche Nahrungssuche, Duftmarken und Bodenwasser integriert. Tests für Fund, Rückkehr, Verfall und Erneuerung sowie drei Kolonien bestanden.
