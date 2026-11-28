# ADR 0004 – Rich Domain Model und taktisches DDD

**Status** · Akzeptiert

## Kontext

Individuen entwickeln sich und besitzen eigene biologische Zustände. Der frühe
ECS-Entwurf hätte fachliche Regeln leicht in allgemeine Systeme verschoben und
die zugehörigen Entitäten zu Datencontainern gemacht.

## Entscheidung

Fachliches Verhalten liegt möglichst bei den zuständigen Entities, Value Objects
und Aggregates. Entitäten schützen ihre eigenen Invarianten. Fachliche Methoden
drücken die beabsichtigte Handlung im Sinne von Tell, Don't Ask aus. Wir
vermeiden unnötige Getter und Setter und bevorzugen Komposition. Domain Services
übernehmen ausschließlich fachliche Regeln ohne passenden Besitzer.

Aggregate, Domain Events, Factories und Repositories kommen gezielt zum Einsatz.
Sie dienen gemeinsamen Invarianten, der Benennung fachlicher Ereignisse, gültiger
Erzeugung oder dem fachlichen Zugriff auf Aggregate. Application Services
koordinieren den Ablauf eines Anwendungsfalls.

## Folgen

Tests können Fachregeln am zuständigen Modell auslösen und gültige und ungültige
Übergänge prüfen. Aggregatgrenzen ergeben sich aus konkreten Regeln. Der frühe
ECS-Vorschlag wird durch diese Entscheidung und die
[Performance-Leitplanken](0006-simulation-performance.md) ersetzt.
