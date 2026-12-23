# Superorganism

Wie entsteht aus einer einzelnen Königin ein arbeitsteiliger Ameisenstaat?
**Superorganism** ist eine 3D-Simulation der Schwarzen Wegameise (*Lasius niger*).
Beobachte, wie die Königin eine Gründungskammer gräbt und die erste Brut
aus eigenen Reserven aufzieht. Später öffnen Arbeiterinnen den Zugang,
sammeln Honigtau bei Blattläusen und erweitern den Bau Stück für Stück.

Die Ameisen handeln selbstständig. Du kannst einen Versuch wiederholen,
etwa das Wetter ändern und beobachten, wie sich die Kolonie unter anderen
Bedingungen entwickelt. Die aktuelle Entwicklung läuft mit **Unity 6, C# und
der Universal Render Pipeline (URP)** auf Linux.

![Unity-Simulation im Erdquerschnitt mit Gründungsschacht, Königinnenkammer und tieferem Gang zwischen den Wurzeln](docs/excavation/34d9da4-nestbau.png)

*Experiment Nestbau mit Saatwert 42, 15.000 Schritte nach dem ersten
Ausbauversuch. Der Schnitt zeigt den Bau von der Erdoberfläche bis zur
Grabfront.*

## Simulation starten

### Nach dem Klonen

1. Öffne in Unity Hub den Ordner [`unity/`](unity/) mit
   [Unity 6000.7.0f1](unity/ProjectSettings/ProjectVersion.txt).
2. Öffne im Projektfenster die Szene
   [`Assets/Generated/Excavation.unity`](unity/Assets/Generated/Excavation.unity).
3. Drücke im Editor **Play**. Die Ansicht **Kolonie live** beginnt pausiert.
   Mit **Start** läuft die Gründung.

Die Szene liegt im Repository. Für die Live-Simulation brauchst du weder
Godot noch eine Grabaufnahme. Zum Erstellen eines eigenen Linux-Players
wählst du im Editor unter **File → Build Profiles** das Ziel **Linux** und
baust die eingetragene Szene mit **Build**.

### Mit vorhandenem Linux-Player

Wenn der Player bereits lokal gebaut wurde, kannst du ihn aus dem
Repository-Stammverzeichnis direkt starten. Das Verzeichnis `build/` ist
nicht im Repository enthalten.

```bash
./build/unity/linux/Superorganism.x86_64
```

## Den Nestbau beobachten

1. Öffne **Experiment · Gründung**, wähle **Nestbau** und lasse den
   Saatwert auf **42**. Klicke **Vorbereiten**. Die Simulation läuft bis zum
   ersten Ausbauversuch der Arbeiterinnen und hält vor dem ersten Abtrag an.
2. Verfolge mit **Einzeltick** einen Griff ins Erdreich oder beschleunige
   mit **Start** und der Tempoanzeige den Ausbau. Die separate Kamerataste
   **Nestbau** bringt den Schacht wieder ins Bild.
3. Pausiere und drehe den Schnitt. So erkennst du, ob zwei Gänge verbunden
   sind oder nur in der aktuellen Blickrichtung übereinanderliegen.
4. Mit **Zum Ausgangszustand** kehrst du zur vorbereiteten Kolonie zurück.
   Vergleiche zum Beispiel **Wechselwetter** und **Trockenheit** nach
   derselben Zahl zusätzlicher Schritte.

| Bedienung | Wirkung |
| --- | --- |
| Ziehen / Mausrad | Ansicht verschieben / zoomen |
| ← / → | Schnitt durch den Bau drehen |
| ↑ / ↓ | In Blickrichtung vorwärts / rückwärts gehen |
| Bild ↑ / Bild ↓ | Sichtbare Schicht dicker / dünner machen |
| M | Draufsicht mit Position und Richtung des Schnitts einblenden |
| Esc | Linux-Player beenden |

Die [ausführliche Anleitung](unity/README.md) beschreibt alle fünf
Einstiege, die Kameras und Beobachtungsstopps für Bruttransport,
Honigtauaufnahme und Nahrungsaustausch.

## Modell und Tests

Die Form des Nestes entsteht aus lokalen Entscheidungen der Arbeiterinnen.
Begegnungen, Platz, Bodenbeschaffenheit und Erinnerungen an frühere
Grabstellen beeinflussen ihre Arbeit. Die [Artkonfiguration](unity/Assets/Simulation/Application/Config/ExcavationSettings.cs)
entspricht Versuch 5 der [aktuellen Nestbaustudie](docs/EXCAVATION_RESTART.md).
Im Experimentmenü sind zwei weitere Sätze wählbar, die [echten Nestern näher kommen](docs/NEST_MATCH.md).
Die Form der Seitenkammern und die zeitweise Ausrichtung der Gänge an den
Weltachsen bleiben offene Probleme.

Der C#-Kern lässt sich mit dem **.NET 10 SDK** unabhängig vom Unity-Editor
prüfen. Dieser Aufruf testet unter anderem die fünf Versuchseinstiege und
das Zurücksetzen der Kolonie mit drei Saatwerten.

```bash
dotnet run --project unity/Tests -c Release -- experiment
```

Falls `dotnet` unter Linux fehlt, kannst du bei einer Standardinstallation
über Unity Hub das mitgelieferte SDK für das aktuelle Terminal verwenden.
Führe vor dem Test folgenden Befehl aus.

```bash
export PATH="$HOME/Unity/Hub/Editor/6000.7.0f1/Editor/Data/DotNetSdk:$PATH"
```

| Bereich | Einstieg |
| --- | --- |
| Biologie und Grenzen des Modells | [Biologische Grundlagen](docs/BIOLOGY.md) · [Realitätsprüfung](docs/UNITY_REALISM.md) |
| Simulationskern | [Domäne](unity/Assets/Simulation/Domain/) · [Anwendung](unity/Assets/Simulation/Application/) · [Darstellungsmodelle](unity/Assets/Simulation/Presentation/) |
| 3D-Ansicht | [Räumlicher Schnitt](docs/UNITY_SECTION.md) · [Unity-Adapter](unity/Assets/Adapters/Unity/) · [Performance](docs/UNITY_PERFORMANCE_RESULTS.md) |
| Projektstand | [Entwicklungsstand und offene Tests](docs/DEVELOPMENT_STATUS.md) · [Architekturentscheidungen](docs/adr/) · [Spielvision](docs/VISION.md) |

## Früherer Godot-Prototyp

`project.godot`, `src/` und `tests/` gehören zum früheren Prototyp.
Seine aktuelle Lauffähigkeit ist ungeprüft. Das
[Vergleichsskript](scripts/build-unity-comparison.sh) verwendet Godot
weiterhin, um die historische **Grabaufnahme** für Unity zu erzeugen.
Diese Funktion benötigt die [separat erzeugte Aufnahme](unity/README.md#historischer-vergleichsbuild).
