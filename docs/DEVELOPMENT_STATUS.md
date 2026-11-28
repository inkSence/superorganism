# Entwicklungsstand

## Aktuell

Neue Kolonien verbinden lokale Nahrungssuche, individuelles Weggedächtnis und
Trophallaxis mit Königin, Brutpflege und begrenztem Nestbau. Im Formicarium sieht
man Larvenfütterung, Bruttransport, Graben und Erdablagerung aus dem
Simulationszustand. Altspielstände behalten ihre bisherigen Szenarien.
[Spielregeln](GAME_DESIGN.md) · [Biologiemodell](BIOLOGY.md)

## Verifikation

- Zehn Headless-Suiten unter Godot 4.7.2 prüfen Simulation, Ansichten, lokale
  Biologie, Geometrie, Spielstand und Hauptszene. Der Integrationstest prüft
  die Erdbilanz je Tick und speichert während Bruttransport, Graben und
  Erdtransport. Nach dem Laden läuft der Zustand wie im Original weiter.
- Strenge biologische Experimente über 2.400 Ticks mit den Seeds 17, 42 und
  73 bestanden. Erste Futteraufnahme bei Tick 78, 75 und 75. Nach Erschöpfung
  der nahen Quelle wurde an der entfernten Quelle an 106, 97 und 79 Ticks ein
  Bestandsrückgang gemessen. Die Läufe zählten 122, 107 und 96
  Futterübergaben und erreichten das Versorgungsziel.
- Im Kontrollversuch brauchten erfahrene Tiere fünf Ticks für den richtigen
  Abzweig. Unerfahrene erreichten ihn im Fenster von 80 Ticks nicht. Volle
  Sozialmägen lösten im direkten Vergleich keinen Abmarsch aus, leere drei.
- In den 2.000-Tick-Läufen der drei Seeds schlüpften 14, 11 und 9
  Arbeiterinnen. Die Kolonien öffneten je zwei Zellen und legten ebenso
  viele Erdteilchen ab. Der unabhängige Review verglich außerdem 1.994
  Zwischenstände aus sechs Seeds mit dem fortlaufenden Spiel und prüfte die
  Migration eines Spielstands aus der vorherigen Naturversion. Ein
  Altspielstand aus der Zeit vor der Versorgungskrise lieferte nach
  120 weiteren Ticks die unveränderten Vergleichswerte.
- Neue Naturspielstände kennzeichnen ihre Nestdaten mit einer internen
  Version. Fehlende Nestdaten bei Grabung, Pflege oder Transport werden
  abgewiesen. Für die Migration wurde ein echter Spielstand aus der
  Naturversion vor Königin und Nestbau erneut geladen. Die Larve behielt
  Identität und Alter.
- Der Linux-Release wurde mit der normalen Spielszene grafisch gestartet.
  Im lokalen Chromium ließen sich Zwei-Finger-Zoom, simulierte
  Hintergrundwechsel, IndexedDB-Speicherung und Laden nach dem Neuladen
  der Seite bis zum sichtbaren Kolonieziel prüfen. Der ursprüngliche Linux-Techniktest
  erreichte 59,2 FPS bei 1.000 Ameisen im Kurzlauf.
  [Benchmark-Protokoll](ROADMAP.md#messprotokoll)

## Vergleich der Spielereingriffe

Ein Wechsel von **Ausgewogen** zu **Spur folgen** direkt nach dem Versiegen
erhöhte im Vergleich bei Tick 2.400 die Zahl der Arbeiterinnen von
30/26/21 auf 31/28/24. **Heimgebracht** stieg von 121/106/91 auf
129/113/100 (Seeds 17, 42 und 73). Ein dauerhafter Wechsel zu
**Erkunden** oder ein Wechsel zur **Trägerin** zum selben Zeitpunkt
verbesserte in diesen Läufen die Zahl der Arbeiterinnen nicht. Der
Vergleich prüft drei feste Seeds mit denselben Startbedingungen je
Intervention. Ob Spielende die Signale intuitiv deuten, bleibt offen.

## Offene Prüfungen

- Auf dem physischen iPhone SE 2020 fehlen Safari-Start, Touch,
  Hintergrundwechsel, lokale Persistenz und der Techniktest mit 1.000 Ameisen
  bei mindestens 30 FPS.

## Nächster Schritt

Die überarbeitete Kolonie im iPhone-Querformat prüfen und getrennt davon
die Leistung des Techniktests auf dem Referenzgerät messen.
