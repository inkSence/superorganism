# Nestbau im Unity-Versuch · Begegnungsräume

## Ausprobieren

**Experiment · Gründung → Nestbau → Vorbereiten**. Beim pausierten Start
**Neu** drücken. Das wählt Regel 108 und zeigt die acht Schalter. Ein Klick
wechselt die jeweilige Stufe und aktualisiert die Regelnummer. Alternativ
eine Nummer eintippen und **Setzen** drücken. Mit **Start** beginnen, mit
**M** die Draufsicht öffnen. **Zum Ausgangszustand** setzt alle Reaktionen
auf die ursprüngliche Kontrolle zurück. Die Regel kann nur vor dem ersten
Schritt gewählt werden. Ein Lesezeichen merkt den Start ohne Versuchsregel.

**Seitlich** zählt das Volumen, das durch die neue Reaktion auf seitliche
Enge gelöst wurde. Im bisherigen Modell gibt es schon andere seitliche
Griffe. **Ausgewichen** zählt Umkehraktionen wegen Gedränge im niedrigen
Gang. Beide Anzeigen beginnen bei null.

## Hypothese und Parameter

Arbeiterinnen könnten über wiederholte Begegnungen und seitlich begrenzten
Raum zur lokalen Erweiterung von Engstellen beitragen. Dieselbe Reaktion
könnte die Ausbildung getrennter Kammern auch behindern, wenn schon die
Verbindungsgänge breit werden. Die [biologische Einordnung](BIOLOGY.md#nestausbau-nach-der-gründung-in-unity)
trennt die Befunde bei *Lasius niger* von den Modellannahmen.

Alle Varianten übernehmen die sieben bisherigen Parameter von
[Regel 79](NEST_STUDY.md). Die neue ID ist 108 plus die Summe der Werte
in der letzten Spalte für die jeweils hohe Stufe.
[Konfiguration](../unity/Assets/Simulation/Application/Config/ExcavationSettings.cs)

| Schalter | Gering | Hoch | Wert |
|---|---:|---:|---:|
| Breite in individuellen Durchmessern | 1,65 | 2,50 | 1 |
| Treue zur Wegpräferenz nach Erfolg | 48 % | 90 % | 2 |
| Kontaktgewicht | 0,35 | 1,20 | 4 |
| Geradeaus, gesamte Winkelstreuung in rad | 0,85 | 0,30 | 8 |
| Frische, anfängliches Gewicht | 0,20 | 0,85 | 16 |
| Spurdauer, Halbwertszeit in Ticks | 240 | 1.200 | 32 |
| Weiten, Gewicht der Seitenreaktion | 0,16 | 0,65 | 64 |
| Toleranz, Umkehr ab so vielen nahen Tieren | 2 | 4 | 128 |

Die Weite ergibt sich aus den freien Rasterproben links und rechts
einschließlich der Mitte. Gemessen wird senkrecht zur horizontalen
Laufrichtung bis 25 Proben je Seite. Der Durchmesser ist die doppelte
individuelle Radiusangabe des Grabmodells plus eine Probe. Unterhalb
der eingestellten Breite multipliziert die Arbeiterin den fehlenden
Breitenanteil mit dem Gewicht fürs Weiten und der Summe aus gewichteter
Aktivierung und lokaler Frische. Das Ergebnis, auf 0 bis 1 begrenzt,
ist die Versuchswahrscheinlichkeit. Eine tatsächliche Abtragung
erfordert die normale Freigabe der Grabstelle und verfügbare Erde.
