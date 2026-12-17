# Offene Fragen

Für grundlegende Architektur- und Designentscheidungen gilt die Freigabe durch
den Benutzer. Die [Anforderungen](REQUIREMENTS.md) halten die bereits geltenden
Vorgaben fest.

## Geräteabnahme des technischen Prototyps

| Offener Punkt | Nächster Schritt |
| --- | --- |
| Testumgebung | Erreichbare Testadresse und iOS-Version des Referenzgeräts erfassen. Der Web-Build liegt lokal unter `build/web/`. |
| Geräteprüfung | Start, Touch, Vordergrundwechsel und die drei Messfenster für 100 und 1.000 Ameisen in Safari prüfen. [Messprotokoll](ROADMAP.md#messprotokoll) |

## Weitere Spielentscheidungen

- Wie stark soll das Betasten einer Laus die Abgabe von Honigtau
  beeinflussen? Im [Unity-Versuch](BIOLOGY.md#ackerbohne-und-schwarze-bohnenlaus-in-unity)
  erzeugt jede Laus ihre Portion beim Saugen unabhängig vom Besuch.

- Wie soll eine frei kombinierbare Regel dargestellt und ausgeführt werden,
  falls die drei Verhaltensoptionen für weitere Szenarien zu wenig Ausdruck bieten?
- Welche Körpermerkmale und Entwicklungsstadien werden für weitere
  Spielsituationen gebraucht?
- Soll ein späteres Szenario die Spielerin vor eine Versorgungskrise oder einen
  Engpass stellen, der gezielte Änderungen an der Kolonie erfordert?

## Bei konkretem Bedarf

Erzählerische Rolle des Spielers, reale Referenzart, Konkurrenzkolonien,
Zeitbeschleunigung, Offline-Fortschritt und mehrere Speicherplätze bleiben offen.
Ob plattformübergreifende Übereinstimmung für Replays nötig ist und welche
Last jenseits von 1.000 Ameisen sinnvoll ist, wird anhand konkreter
Anwendungsfälle und erster Messungen beurteilt.
