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

Godot bleibt die aktuelle Plattform gemäß [ADR 0001](0001-godot-and-gdscript.md).
Ein Engine-Wechsel soll die fachlichen Regeln und Anwendungsfälle erhalten
können. Neue Verträge von Domain und Application verwenden engine-neutrale
Daten. Engine-spezifische APIs und Typen liegen in Adaptern und Composition
Root. Die Adapter übersetzen an der Grenze zwischen Engine und Kern.

## Folgen

Godot-Szenen, Renderer, Speicheradapter und Headless-Treiber lassen sich an der
Anwendungsgrenze austauschen. Die Entscheidung betrifft Abhängigkeiten im Code.
Ein modularer Monolith bleibt als Auslieferungsform möglich. Ports entstehen
dort, wo ein relevanter Übergang zu einem Anwendungsfall oder einer technischen
Abhängigkeit existiert.

Die [Quellstruktur](../ARCHITECTURE.md#quellstruktur) macht die fachlichen Pakete
innerhalb der Domäne und die Godot-Adapter außerhalb des Kerns sichtbar. Der
Bootstrap injiziert die Anwendung in die Spielansicht. Die Definitionen der
Lesemodelle liegen bei der Anwendung.

Der bestehende Kern verwendet GDScript und Godot-Basistypen, etwa
`Vector3i` für Rasterkoordinaten. Diese Kopplung wird schrittweise abgebaut.
Die Regeln sollen sich ohne fachliche Neuentwicklung auf eine andere
Laufzeit übertragen lassen. Bei einem Wechsel kann eine Portierung des
GDScript-Codes erforderlich sein.
