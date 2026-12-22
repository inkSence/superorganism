# ADR 0008 – Beweglicher Schnitt im Unity-Versuch

**Status** · Für „Kolonie live“ angenommen. Ergänzt [ADR 0007](0007-volumetric-nest.md). Die Entscheidung über die Engine des Hauptprojekts bleibt offen.

**Fortschreibung** · Seit [ADR 0010](0010-unity-excavation-studies.md) gilt die 240 mm tiefe Bodensäule auch im Spiel. Die folgenden Grenzen dokumentieren den früheren Stand.

## Anlass

Das bisherige Nest hatte fünf breite Tiefenschichten und eine feste Front. Eine Kameradrehung allein hätte das begrenzte Volumen und die auf eine Linie projizierten Duftmarken beibehalten.

## Entscheidung

Die Domäne speichert Luft in kubischen Bodenproben. X und Z dürfen sich in beide Richtungen ausdehnen. Oben liegt die Oberfläche, in der Standardwelt endet das Graben unten nach `320 × Detail` Proben. Bei Detail 2 entspricht das 640 Proben oder rund 53,3 mm. Für die [Versuche mit tiefem Boden](../IBARRA.md) ab Regel 675 stehen `1440 × Detail` Proben oder 240 mm zur Verfügung. Die Projektion legt volle Zeilen erst für angeschnittene Hohlräume an. Die Textur der Öffnungen wächst bei Bedarf. Ein 32-Bit-Wort fasst benachbarte Z-Proben derselben Spalte und Höhe zusammen. Unberührter Boden belegt keinen Eintrag. Griffe, Körperfreiheit und Transport verwenden dasselbe Volumen.

Die Anwendung liefert zusammenhängende Luftintervalle, Positionen und Messwerte. Das engine-neutrale `SectionViewModel` der Präsentation besitzt die Lage und Größe des sichtbaren Ausschnitts. Der Unity-Adapter übersetzt Eingaben und baut das Gelände in den lokalen Achsen dieses Ausschnitts auf. Die optionale Karte nutzt dieselben Daten. Die Kamera kann bei eingefrorener Simulation navigieren. Kein Blickwechsel löst einen Simulationsschritt aus.

## Konsequenzen

Im Querschnitt sieht man die Vereinigung der Öffnungen innerhalb einer Schicht. In der Draufsicht überlagern sich alle Höhen. Zwei scheinbar verbundene Öffnungen können räumlich getrennt sein. Über die tatsächliche Begehbarkeit entscheidet allein die Domäne. Eine dünne Schicht und eine Drehung helfen beim Untersuchen.

Die Projektion liest bei einem neuen Schnitt die vorhandenen Luftintervalle. Bei stark wachsenden Bauten sind die Kosten erneut zu messen. Die lokale Darstellung und die biologische Reichweite eines einzelnen Ausflugs sind unabhängig von der Ausdehnung des Bodens.

[Plan, Bedienung und Abnahme](../UNITY_SECTION.md)
