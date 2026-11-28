# Offene Fragen

Für grundlegende Architektur- und Designentscheidungen gilt die Freigabe durch
den Benutzer. Die [Anforderungen](REQUIREMENTS.md) halten die bereits geltenden
Vorgaben fest.

## Geräteabnahme des technischen Prototyps

| Offener Punkt | Nächster Schritt |
| --- | --- |
| Testumgebung | Erreichbare Testadresse und iOS-Version des Referenzgeräts erfassen. Der Web-Build liegt lokal unter `build/web/`. |
| Geräteprüfung | Start, Touch, Vordergrundwechsel und die drei Messfenster für 100 und 1.000 Ameisen in Safari prüfen. [Messprotokoll](ROADMAP.md#messprotokoll) |

## Vor dem spielbaren Prototyp

- Wann wird ein neuer Körperentwurf wirksam, und wie wird diese Wirkung
  verständlich? Nachfolgende Individuen sind eine bisherige Präferenz.
- Welche eine Körpereigenschaft ändert welche tatsächliche Fähigkeit oder
  welchen Bedarf? Welche wenigen Sensoren, Bedingungen und Aktionen braucht
  das erste Szenario?
- Wie werden Regeln dargestellt und ausgeführt, sobald Spieler sie verändern?
  Programmiersprache, Datenrepräsentation und Ausführungsarchitektur sind offen.
- Welche minimalen Entwicklungsschritte und Energiebedingungen machen
  Fortpflanzung, Koloniewachstum und nachhaltige Versorgung überprüfbar?
- Welche Aggregatgrenzen ergeben sich aus den tatsächlich benötigten
  fachlichen Invarianten?

## Bei konkretem Bedarf

Erzählerische Rolle des Spielers, reale Referenzart, Konkurrenzkolonien,
Zeitbeschleunigung, Offline-Fortschritt und Speicherstände bleiben offen.
Ob plattformübergreifende Übereinstimmung für Replays nötig ist und welche
Last jenseits von 1.000 Ameisen sinnvoll ist, wird anhand konkreter
Anwendungsfälle und erster Messungen beurteilt.
