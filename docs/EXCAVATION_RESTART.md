# Nestbau von Lasius niger · Neustart der Verhaltensmodellierung

## Auftrag und Wiedereinstieg

Der Spielbetrieb verwendet am Ende eine Artkonfiguration. Ein gemeinsames Modell
verknüpft Aktivierung, wahrgenommenen Verkehr, verfügbare Breite, lokale Arbeit,
Gedächtnis, körperliche Kosten und Orientierung. Keine Vorgabe von Tiefe, Bauplan,
Sollvolumen oder globaler Einwohnerzahl. Materialfluss, Gründung, feines 3D-Raster,
Beobachtung und funktionierende Transportwege erhalten. Versuche gehören unter
`unity/Tests`, Spielwerte nach `unity/Assets/Simulation/Application/Config`.
Nach einer Kompaktierung zuerst diesen Plan und [den Stand](DEVELOPMENT_STATUS.md) lesen.

Der Commit `0f6c298` sichert den Forschungsstand. Kein zusätzlicher Tag und keine
Fortschreibung der alten Nummern. Für den Vergleich gelten nur innerhalb der
Referenzserie 1 Frühform, 2 Kammern, 3 bisheriger Standard, 4 Gedächtnis,
5 tiefer Kontrollboden, 6 Gabelungen, 7 Vortrieb, 8 Seitenarbeit.
Die Zuordnung zum alten Quellcode gehört in die Reproduktionsanleitung.
Die bisherigen Messungen und Dokumente bleiben als Forschungsarchiv erhalten.

## Arbeitsschritte und Abnahme

- [x] 1. Ausgangscommit, Arbeitsbaum und Grenzen kontrollieren.
- [ ] 2. Versuchsreihen zu belastbaren Befunden, Vermutungen und Lücken verdichten.
- [ ] 3. Biologische Annahmen an den Originalarbeiten prüfen. Arten und Versuchsgeometrien trennen.
- [ ] 4. Zuständigkeiten der Domänenobjekte und verständliche Parameter festlegen.
- [ ] 5. Auswertung vor Auswahl festlegen. Morphologie, Topologie, Entwicklung,
      Verhalten und Versorgung getrennt ausweisen. Zeit, Aushub und Populationsgröße
      paarweise vergleichen, fehlende Ziele und Ausfälle sichtbar lassen.
- [ ] 6. Acht historische Referenzen mit denselben Starts, Messpunkten und demselben
      Raster neu laufen lassen. Bodentiefe als Versuchsbedingung ausweisen.
- [ ] 7. Lokale Entscheidungen, Aktivierung, begrenzte Erinnerung, seitliche Arbeit
      und Vortrieb in ein Modell integrieren. Bestehende Invarianten prüfen.
- [ ] 8. Einzelwirkungen, Vergessen, Freiraum, Erschöpfung und Materialbilanz testen.
- [ ] 9. Mechanismen systematisch kombinieren und mit Kontrollen vergleichen.
- [ ] 10. Vorausgewählte Kandidaten mit bislang unbenutzten Starts validieren.
- [ ] 11. Spielstandard nach dokumentierten Kriterien auswählen. Grenzen offenlegen.
- [ ] 12. Nummernkatalog, Auswahl und tote Varianten aus dem Spiel entfernen.
      Start, Zurücksetzen, Tests, Unity-Build, Bedienung und Dokumentation prüfen.

## Bewertungsrahmen

García Ibarra liefert räumliche Tiefenprofile und Dicken, Toffin die Entwicklung
der Form in flachen Versuchen, Rasse und Deneubourg die Regulation der Aktivität.
Eine größere Grabmenge allein ist kein Erfolg. Paarweise gleiche Ausgangslage pro
Seed, Bilanz in jedem Schritt, Versionsstand und Parameter mit den Läufen sichern.
Keine nachträgliche Optimierung auf den Validierungsstarts. Ergebnisse und offene
Fragen hier verlinken. Die bisherige Anwendung bleibt bis zum Wechsel startbar.
