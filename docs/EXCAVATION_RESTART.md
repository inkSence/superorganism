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
- [x] 2. Versuchsreihen zu belastbaren Befunden, Vermutungen und Lücken verdichten.
- [x] 3. Biologische Annahmen an den Originalarbeiten prüfen. Arten und Versuchsgeometrien trennen.
- [x] 4. Zuständigkeiten der Domänenobjekte und verständliche Parameter festlegen.
- [x] 5. Auswertung vor Auswahl festlegen. Morphologie, Topologie, Entwicklung,
      Verhalten und Versorgung getrennt ausweisen. Zeit, Aushub und Populationsgröße
      paarweise vergleichen, fehlende Ziele und Ausfälle sichtbar lassen.
- [x] 6. Acht historische Referenzen mit denselben Starts, Messpunkten und demselben
      Raster neu laufen lassen. Bodentiefe als Versuchsbedingung ausweisen.
- [x] 7. Lokale Entscheidungen, Aktivierung, begrenzte Erinnerung, seitliche Arbeit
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

## Befund und Versuchsprotokoll vor der Auswahl

- [Frühe Morphologie](NEST_STUDY.md) und [Freiraum](NEST_CLEARANCE.md) zeigen,
  dass lokale Hemmung das Wachstum bremsen kann. Die Stärke beeinflusst
  die Kammerbildung. Der [Kammerversuch](NEST_CHAMBERS.md) und das [feinere
  Raster](NEST_FINE.md) zeigen eine Abhängigkeit von Messraster und Start.
  8/10 gegen 5/10 abgetrennte Kammern sind kein universeller Rang.
- [Begegnungsräume](PASSAGE_STUDY.md) zeigten, wie stark die Rangfolge
  zwischen fünf Entwicklungsstarts und zehn Kontrollstarts schwanken kann.
  Getrennte Kontrollen, lokaler Wandkontakt und gedämpfte Verstärkung bleiben.
- [Rückkehr](NEST_RETURN.md) erhöhte in einer Teilgruppe späte Lastfahrten,
  bei starker Bindung litt die Form. Begrenztes Erinnern und ein Versuch
  nach leerem Seitengang. Mehr Suchbudget allein half wenig.
- [Tiefenversuch](IBARRA.md) fand mit tieferem Boden allein siebenmal dieselbe
  Geometrie. Ausgeprägte Verzögerung von Seitenarbeit brachte mehr Tiefe und
  weniger tiefe Kammern. Die jüngste Serie koppelte zudem irrtümlich die
  Wurzelumgehung an die Bereitschaft an Gabelungen zu graben.
- Für *Lasius niger* stützen [Rasse und Deneubourg](https://doi.org/10.1023/A:1011163804217)
  die Anpassung von Volumen und Aktivität an die Gruppengröße.
  [Toffin et al.](https://pmc.ncbi.nlm.nih.gov/articles/PMC2773997/) beobachteten
  Formwechsel in ebenen Arenen mit 50 und 300 Tieren. Ein Verlauf der
  Draufsicht bleibt hier deskriptiv. [García Ibarra et al.](https://doi.org/10.1111/1365-2656.14040)
  zeigen, warum Maximaltiefe und vertikale Verteilung getrennt zu prüfen sind.
  Temperaturabhängiges Wiederverfüllen ist offen.
- [Avinery et al.](https://pmc.ncbi.nlm.nih.gov/articles/PMC10189599/) untersuchten
  Feuerameisen. Die Übertragung der Kontaktaktivierung, alle Wahrscheinlichkeiten,
  Neigungspräferenz, Reaktion an Abzweigen und individuelles Weggedächtnis
  sind Hypothesen. Frischer Abtrag ist ein lokaler Reiz ohne Grabpheromon.

**Versuch** · Je vier Nestbau-Starts 101, 211, 307, 419 für acht historische
Referenzen und acht Kombinationen aus geringem/stärkerem Verkehrseinfluss,
geringer/mäßiger Treue und kurzer/längerer Anlaufstrecke. Gleicher Boden mit
12 Proben/mm, maximale Tiefe 53,3 mm bei Referenz 1–4 und 240 mm sonst.
Bei +15.000, +60.000, erstmals 500 mm³ zusätzlichem Hohlraum und erstmals
10 Arbeiterinnen messen. 60.000 Schritte Obergrenze. Je Nest beide Seiten
gleich gewichten. Tagesangaben der Referenz sind keine Umrechnung von Ticks.
Frühe Ansicht mit Tag 7, spätere und ereignisbezogene mit Tag 88 vergleichen.

**Auswahlregel** · Vollständige Läufe mit intakter Bilanz und lebender
Kolonie vor Ausfällen. Zwei Finalisten nach mittlerem Rang der drei
Abstände bei +60.000 (Breite/Höhe, relatives Tiefenprofil, Unterschreitung
von 137 mm als Orientierung am mildesten Laborversuch). Bei Gleichstand
mehr Nester mit tiefen Kammeranteilen, dann mehr Arbeiterinnen. An
9029, 9041, 9059, 9067 beide mit Referenz 3 und 6 neu prüfen. Für den
Standard dieselbe Regel zwischen den Finalisten, Versorgung und mögliche
Rückschritte gegenüber den Referenzen gesondert berichten. Keine Behauptung
statistischer Überlegenheit. Topologie und Arbeit bleiben eigene Diagnosen.
