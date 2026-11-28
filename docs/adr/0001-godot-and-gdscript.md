# ADR 0001 – Godot 4 und typisiertes GDScript

**Status** · Akzeptiert gemäß bereitgestellter Projektkonzeption

## Kontext

Superorganism wird auf Linux entwickelt. iOS ist das Plattformziel und ein
früher Webexport soll Messungen am iPhone ermöglichen. Die Simulation und die
Darstellung sollen unabhängig geprüft werden können.

## Entscheidung

Godot 4 und typisiertes GDScript bilden die technische Basis. Linux ist die
Entwicklungsumgebung. Die genaue Patchversion wird mit den passenden
Exportvorlagen vor dem technischen Prototyp festgelegt.

## Folgen

Headless-Ausführung, Desktop-Build und Webexport können mit der Godot-Toolchain
geprüft werden. Der native iOS-Export benötigt macOS und Xcode. Die Eignung von
GDScript für die geplanten Populationsgrößen wird durch Messungen bewertet.
Ein Plattform- oder Sprachwechsel wäre eine eigenständige Entscheidung.
[Godot: Kommandozeile](https://docs.godotengine.org/en/stable/tutorials/editor/command_line_tutorial.html) · [Godot: iOS-Export](https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_ios.html)
