# ADR 0010 · Nestbau und Versuchsreihen in Unity trennen

**Status** · Angenommen. Fortschreibung des Versuchsaufbaus aus [ADR 0008](0008-unity-observation-section.md).

## Anlass

Die bisherigen Nummern wählten teils andere Wahrnehmungsregeln, teils einen anderen
Boden und teils bloß Parameter. Die Spieloberfläche musste den Aufbau der jeweiligen
Parameterstudie kennen. Eine Versionsnummer des Modells ließ sich daraus nicht ableiten.

## Entscheidung

Die Anwendung erzeugt eine unveränderliche Artkonfiguration in
[ExcavationSettings](../../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs).
Ein Boden von 240 mm Tiefe gilt für den Unity-Versuch, unabhängig vom
Verhalten. Wie bisher bleibt das Raster nur an bearbeiteten Stellen belegt.
Die Domäne kennt lokale Reize, Reaktionen und physische Grenzen.
`NestExpansion` bleibt Besitzer des individuellen Arbeitswegs und der Erdladung.
`ExcavationActivity` merkt sich Begegnungen, `ExcavationPerception` prüft die
lokale Erreichbarkeit, `ExcavationMemory` bewertet die letzte produktive Route
und `ExcavationRules` die Reaktionsstärken. Die Grabfront bleibt bei `SoilFace`.

Nur der Testtreiber erzeugt Varianten für Kopien einer Kolonie. Nummern haben
ausschließlich innerhalb einer dokumentierten Serie Bedeutung. Die
Messung verwendet die beobachteten Luftintervalle und Tätigkeitszähler.
Kein Rückkanal von Laborprofilen oder Messwerten zu den Arbeiterinnen.

## Folgen

Die experimentelle Ansicht zeigt den Verlauf der Arbeit. Für alte Versuche
bleiben der damalige Commit und die zugehörigen Berichte verfügbar. Wer neue
Werte übernimmt, ändert die Artkonfiguration und prüft das Verhalten mit
separaten Ausgangskolonien. Ein historisches Lesezeichen kann nach einem
Modellwechsel an der Prüfung des vorbereiteten Zustands scheitern.
[Plan und Messergebnisse](../EXCAVATION_RESTART.md)
