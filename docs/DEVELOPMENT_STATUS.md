# Entwicklungsstand

## Aktuell

Der technische Godot-Prototyp steht. Die erste spielbare Kolonie erhält eine
eigene Domäne und einen lokalen Speicherport. Architekturvorgaben und
Delegationsprozess stehen in [AGENTS.md](../AGENTS.md).

## Erreichte Meilensteine

- Technischer Prototyp mit individuellen Ameisen, lokalem Pheromonfeld,
  Touch-Kamera, deterministischen Headless-Tests und Messmodus.
- Release-Exporte für Linux und Web. Grafischer Linux-Start und Start des
  Webexports in Chromium wurden in der vorherigen Iteration verifiziert.
- Der integrierte Linux-Kurzlauf mit 1.000 sichtbaren Ameisen erreichte
  59,2 FPS bei 80 Ticks in rund vier Sekunden ohne Rückstand.
- Der Kolonienkern verbindet Nahrungstransport, individuellen Energieverbrauch,
  Pheromonspuren und Nachwuchs. Verhaltensänderungen wirken sofort, Körperbau
  wirkt ab neu begonnener Brut. Der deterministische Standardlauf (Seed 42)
  erreicht das Versorgungs- und Wachstumsziel bei Tick 647.
- Domänen- und Speichertests bestanden mit Godot 4.7.2. Der Speichertest prüft
  Wiederherstellung, deterministische Fortsetzung, Ablehnung ungültiger Versionen
  und Erhalt des gültigen Spielstands bei übergroßen Daten. Ein unabhängiger
  Linux-Test bestätigte den Erhalt bei erzwungenem Schreibabbruch.

## Offene Aufgaben und Risiken

- Darstellung und Einstieg der spielbaren Kolonie integrieren und den
  Browser-Spielstand prüfen.
- iPhone SE 2020 ist aus der Sitzung nicht erreichbar. Physische Touch- und
  Safari-Performancemessung stehen aus.

## Nächster Schritt

Spielbare Szene und Techniktest verbinden und die Linux- und Web-Builds prüfen.
