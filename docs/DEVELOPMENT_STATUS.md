# Entwicklungsstand

## Aktuell

Neue Kolonien nutzen kontinuierliche Bewegung, individuelle Wegerinnerung und
lokale Futterübergaben. Die Formicarium-Ansicht zeigt Körpergliederung, Beine,
Antennen, Kontakte und Trinken aus dem jeweiligen Simulationszustand.
Altspielstände behalten ihr Szenario. [Spielregeln](GAME_DESIGN.md)

## Validiertes Inkrement

- Sieben Headless-Suiten mit Godot 4.7.2 bestanden, einschließlich
  Naturarbeiter, Spielstand, Ansicht und Hauptszene.
- Strenge biologische Experimente über je 2.400 Ticks mit den Seeds 17, 42
  und 73 bestanden. Erste Futteraufnahme bei Tick 76, 75 und 75. Nach
  Erschöpfung der nahen Quelle wurde an der entfernten Quelle an 87, 93
  bzw. 69 Ticks ein Bestandsrückgang gemessen. Die Läufe zählten 92, 116
  und 89 Futterübergaben und erreichten alle das Versorgungsziel.
- Im gepaarten Kontrollversuch brauchten erfahrene Tiere je fünf Ticks für
  den richtigen Abzweig. Unerfahrene erreichten ihn im Fenster von 80 Ticks
  nicht. Volle Sozialmägen lösten im direkten Vergleich keinen Abmarsch aus,
  leere drei. Ein gespeicherter Naturspielstand lief 80 Ticks identisch weiter.
- Der unabhängige Review reproduzierte einen Anzeigesprung nach dem Anhalten
  und abweichende Kontaktzeiten. Die Ansicht verwendet pro Ruhetick die
  aktuelle Position, beide Kontaktpartnerinnen werden gemeinsam weitergetaktet.
  Die Regressionstests bestehen.

## Offene Prüfungen

- Der frühere Wechsel zu **Erkunden** nach dem Versiegen hat für das neue
  Szenario keinen nachgewiesenen Vorteil. Der Nutzen der gezielten
  Spielereingriffe ist weiter zu prüfen.
- Die Grafikausgabe der Formicarium-Ansicht lief unter Linux mit vorgegebenen
  Zuständen bei 960 × 540 und 5,2-fachem Zoom. Die physische Safari-Abnahme am
  iPhone SE 2020 steht aus. Linux- und Chromium-Ergebnisse ersetzen die
  Prüfung von Touch, Web-Persistenz und 1.000 Ameisen bei 30 FPS nicht.

## Nächster Schritt

Königin, individuelle Brutpflege und lokalen Nestbau in derselben spielbaren
Kolonie verbinden und reproduzierbar prüfen.
