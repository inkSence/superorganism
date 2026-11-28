# ADR 0002 – Früher Test auf dem iPhone

**Status** · Webexport für den technischen Prototyp akzeptiert. Die konkrete Exportkonfiguration ist vorgeschlagen.

## Kontext

Die Simulation soll früh auf dem iPhone SE (2. Generation) überprüft werden.
Die lokale Umgebung ist Linux. Native iOS-Exporte benötigen macOS und Xcode.
[Godot: iOS-Export](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_ios.html)

## Entscheidung

Den technischen Prototyp unter Linux und als Godot-Webexport in Safari auf dem
iPhone SE 2020 ausführen. Als Startkonfiguration sind der Compatibility-Renderer,
ein Export ohne Threads und eine statische HTTPS-Testadresse vorgesehen. Native
Builds bleiben eine unverbindliche Perspektive.

## Alternativen und Folgen

| Pfad | Konsequenz |
| --- | --- |
| Webexport zuerst | Gerätefeedback unter Linux. WebGL, Touch und Browser-Lebenszyklus werden am iPhone geprüft. |
| Nativer Build über macOS-CI | Früher nativer Nachweis. Signierung, Geräteinstallation und CI-Zugang kommen hinzu. |
| Nativer Build auf einem zugänglichen Mac | Direkterer Build- und Debug-Zyklus. Ein geeigneter Mac mit Xcode muss verfügbar sein. |

Der Webpfad wird anhand der [Prototypmessungen](../ROADMAP.md#minimaler-technischer-prototyp)
bewertet. Die Ergebnisse gelten für den gemessenen Safari-Build.
[Godot: Webexport](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_web.html)
