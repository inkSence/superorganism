# ADR 0003 – Hexagonale Architektur

**Status** · Akzeptiert

## Kontext

Superorganism soll dieselben biologischen Regeln unter Godot und in
reproduzierbaren Headless-Läufen ausführen können. Die erste Konzeption ließ die
Abhängigkeitsrichtung und die Grenze zwischen Spielregeln und Ablauf offen.

## Entscheidung

Domain, Application und technische Adapter bilden getrennte Bereiche.
Abhängigkeiten zeigen nach innen. Die Domain ist unabhängig von UI, Rendering,
Persistenz, konkreten Adaptern und dem Godot-Szenenbaum. Application Services
koordinieren Anwendungsfälle und delegieren fachliche Regeln an die Domain.
An relevanten technischen Grenzen definiert die benötigende innere Schicht die
Ports. Adapter implementieren die technischen Verträge. Eine explizite
Composition Root stellt die Komponenten zusammen und injiziert sie.

## Folgen

Godot-Szenen, Renderer, Speicheradapter und Headless-Treiber lassen sich an der
Anwendungsgrenze austauschen. Die Entscheidung betrifft Abhängigkeiten im Code.
Ein modularer Monolith bleibt als Auslieferungsform möglich. Ports entstehen
dort, wo ein relevanter Übergang zu einem Anwendungsfall oder einer technischen
Abhängigkeit existiert.
