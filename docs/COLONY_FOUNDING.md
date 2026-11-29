# Koloniegründung

**Status** · Der erste durchgehende Spielablauf ist umgesetzt. Feldwerte,
Verhaltensschwellen und Tempo bleiben kalibrierbare Spielparameter.

## Spielerlebnis

Ein neuer Spielstand beginnt mit einer einzelnen begatteten Königin an der
Erdoberfläche. Ein kurzer optionaler Auftakt zum Hochzeitsflug bleibt eine Perspektive.
Die erste spielbare Handlung ist das Beobachten der Nestsuche. Die Königin
entscheidet selbst, wo sie gräbt. Der Spieler kann pausieren, beschleunigen,
die Kamera führen und später wie bisher Körperbau und Verhaltensschwerpunkte
der Kolonie beeinflussen. Die wichtigste Veränderung ist am Tier zu sehen:
Zuerst versorgt die Königin das Gelege selbst. Später kommt eine Arbeiterin
mit einem Tropfen zurück und füttert sie.

| Was passiert | Was der Spieler sieht |
| --- | --- |
| Die Königin findet einen Platz. | Die Kamera folgt ihr dicht über den Boden. Sie tastet die Erde mit den Antennen ab und hält am Rand eines geschützten Bereichs inne. |
| Die Königin gräbt sich ein. | Sie löst ein kleines Stück Erde, trägt es sichtbar an den Mandibeln und legt es ab. Ein kurzer Gang und eine Kammer entstehen an genau diesen Stellen. Zuletzt schließt ein sichtbarer Erdpfropf den Eingang. |
| Die Königin zieht Brut auf. | Das erste Ei erscheint am Ablageort. Antennenkontakt, Reinigung, Fütterung und Bruttransport sind unterscheidbar. Aus Eiern werden sichtbare Larven und anschließend Kokons. Die Königin ruht zwischen den Handlungen. |
| Die erste Arbeiterin schlüpft. | Am Platz des Kokons erscheint eine kleine, helle Arbeiterin mit derselben fachlichen Identität. Sie härtet aus und beginnt erst danach zu laufen. Schlupf und erste Aktivität sind zwei beobachtbare Momente. |
| Arbeiterinnen öffnen das Nest. | Eine Arbeiterin räumt den Pfropf von innen ab. Die Kamera kann nun Kammer, Eingang und den ersten Ausflug gemeinsam zeigen. |
| Die erste Nahrung kommt an. | Am Kopf einer zurückkehrenden Arbeiterin ist ein Honigtau- oder Nektartropfen zu erkennen. Beim tatsächlichen Transfer begegnen sich Arbeiterin und Königin. Weitere Arbeiterinnen kümmern sich zunehmend um die Brut. |
| Der Bau wächst. | Weitere Lieferungen versorgen das nächste Gelege. Die Kolonie zieht mehr Brut auf, während einzelne Arbeiterinnen zwischen Versorgung und Ausbau wechseln. Der Bildausschnitt lässt sich auf Oberfläche und Nest erweitern. Die heutigen Kennzahlen, Pheromonansicht und Kolonieeinstellungen werden mit dem wachsenden Bau relevant. |

## Frontend

- **Querschnitt und Kamera.** Den vorhandenen orthografischen 3D-Schnitt, die
  Pflanzen und das stufenlose Zoomen weiterverwenden. Am Anfang gibt es eine
  Nahansicht der Königin, danach eine Kammeransicht und später eine Übersicht
  mit Futterwegen. Manuelles Verschieben und Zoomen setzt die automatische
  Verfolgung aus. Ein Fingertipp auf **Königin**, **Brut** oder **Bau** setzt
  für den jeweiligen Ausschnitt den Fokus. Die Kammer bleibt auch bei
  geschlossenem Eingang sichtbar.
- **Darstellung aus dem Zustand.** Die Darstellung erhält Position und
  Blickrichtung, Aktion samt Fortschritt, gegebenenfalls Interaktionspartner
  und Fracht. Jeder Brutkörper hat einen stabilen Bezug zur simulierten
  Position. Bei Transport folgt er den Mandibeln. Beim Füttern zeigt die
  Animation den Kontakt zwischen den beteiligten Individuen. Farben und
  geometrische Glättung liegen im Darstellungsadapter. Die feineren Meshes
  verändern die Begehbarkeit im Kern nicht.
- **Verständliche Rückmeldung.** In der Gründung reichen **Reserven**,
  **Brut** mit Entwicklungsstufen und **Arbeiterinnen**. Ein kurzer Hinweis
  kann erklären, warum die Königin gerade pflegt oder ruht. Die bestehende
  Seitenleiste zeigt beobachtete Schritte wie **Kammer geschlossen** oder
  **Erste Futterübergabe**. Ein optionaler Detailblick zeigt Wasserhaushalt
  und wer zuletzt Brut gepflegt hat. Zucker- und Eiweißvorrat gewinnen ab
  der externen Versorgung an Bedeutung.
- **Zeitraffer.** Pause, Normaltempo und Zeitraffer verwenden denselben
  festen Simulationstakt. Der Zeitraffer darf bis zum nächsten beobachteten
  Meilenstein laufen, bleibt jederzeit abbrechbar und fällt bei Schlupf,
  Nestöffnung oder erster Futterübergabe auf Normaltempo zurück. Vorläufiges
  Playtest-Ziel sind wenige Minuten bis zum Schlupf bei Nutzung des
  Zeitraffers. Die Wartezeit wird anhand des sichtbaren Verlaufs kalibriert.
  Pro Bild bekommt der Zeitraffer ein begrenztes Rechenbudget, damit die
  Bedienung auch auf dem iPhone reagiert. Die Beschleunigung überspringt
  keine Simulationsschritte.

## Backend

### Ausgangspunkt

Der frühere Startbau mit 22 Arbeiterinnen und vorgegrabenen Gängen bleibt
als Testszenario verfügbar. Dort hat die gezeichnete Königin eine feste Pose.
Die Brutkammer verwaltet in diesem Szenario
Königinnenenergie, Vorräte sowie Aufzucht und erzeugt reife Arbeiterinnen am
Depot. Das Gelände kann Zellen öffnen, seine Revision zählt Öffnungen.
Weiter nutzbar sind das 3D-Raster, die Bewegungs- und Kontaktabfragen, der
Mesh-Neuaufbau pro Änderungsblock, Futterquellen, Fracht, Pheromone und der
typisierte Speicherport. Der aktuelle Bau eignet sich als Testszene für
Nahrungssuche und Leistung. [Weltmodell](../src/domain/simulation/nest_world.gd) ·
[Brutkammer](../src/domain/colony/nursery.gd) ·
[Darstellung](../src/adapters/inbound/godot/nest_3d/nest_scene.gd) ·
[Gelände](../src/domain/nest/volume_terrain.gd)

### Fachliche Zuständigkeiten

| Besitzer | Verhalten und Invarianten |
| --- | --- |
| **Königin** | Individuum mit Position, Bewegung, aktueller Handlung und Fortpflanzungsfähigkeit. Ihre Entscheidungen verwenden lokale Wahrnehmung und eigene Reserven. Nach dem Einschluss führt Hunger zu Reserveverbrauch und gegebenenfalls zu weniger Brut, nicht zur Nahrungssuche an der Oberfläche. |
| **Physiologie der Königin** | Kurzfristige Energie, endliche Energiereserve, abbaubare Flugmuskulatur, verfügbare Baustoffe und Wasser. Histolyse verschiebt Reserven über die Zeit in nutzbare Mengen. Stoffwechsel, Graben, Eier und Fütterung buchen Kosten beim jeweiligen Vorgang. Reserven werden erst beim bestätigten Vorgang abgezogen. Nestfeuchte beeinflusst den Wasserverlust. Eine Wasserversorgung aus der Umgebung braucht eine explizite Quelle im Modell. |
| **Brut und Entwicklung** | Ei, Larve, Puppe und junges Imago tragen eine stabile Identität und Position. Fütterung, Pflege und Temperatur beeinflussen den Entwicklungsfortschritt. Ein frisch geschlüpftes Tier kann erst nach der Aushärtung arbeiten. Körperentwurf und tatsächlich aufgenommene Nährstoffe bestimmen den Phänotyp. Kleine erste Arbeiterinnen können aus dem knappen Budget entstehen. |
| **Arbeiterin** | Bewegung, lokaler Kontakt und Fracht bleiben wiederverwendbar. Bewegungsfähige Arbeiterinnen reagieren auf erreichbare Brut, Nahrung, den Pfropf und Bedarf der Königin. Nahrungsübergabe überträgt nur eine vorhandene, vom Empfänger aufnehmbare Menge. |
| **Gelände** | Fachliche Operationen lösen Erde, setzen sie ab oder schließen eine Zelle. Der Erdtransport erhält die Materialbilanz. Das Verschließen ist nur möglich, wenn Königin und Brut auf der vorgesehenen Seite bleiben und die Zielzelle frei ist. Beide Richtungen der Änderung aktualisieren Begehbarkeit, Sichtkontakt und Mesh-Blöcke. |

Die Welt koordiniert lokale Interaktionen und den Simulationsschritt. Bestehende
Bewegungs- und Aktionsmechanismen werden dort gemeinsam genutzt, wo Königin
und Arbeiterinnen dieselbe Fähigkeit haben. Eine neue allgemeine
Verhaltenssprache ist für diesen Ausbau nicht erforderlich.

### Vom ersten Gang zur Arbeitsteilung

1. **Nistplatz und Kammer.** Die Königin bewertet wenige lokal erreichbare
   Stellen anhand von Deckung, Nestfeuchte und bearbeitbarem Boden. Ein
   kleines Grabmuster begrenzt den ersten Bau, sobald sie sich für einen
   Platz entschieden hat. Erdreich wird schrittweise abgetragen, getragen
   und abgelegt. Ein Teil schließt den Zugang von innen. Das ist ein
   begrenztes Baumuster für die erste Umsetzung und später erweiterbar.
2. **Pflege und Fortpflanzung.** Die Königin wählt nach Bedarf eine
   zeitlich ausgedehnte Handlung. Unversorgte Larven erhöhen den Vorrang
   von Füttern oder Pflegen. Eiablage setzt verfügbare Energie, Baustoffe
   und ausreichende Erholung voraus. Dadurch können Pflege und Eiablage
   im selben Entwicklungsabschnitt stattfinden. Bruttransport hat eine
   konkrete Zielzelle und einen Grund, etwa eine geeignetere Position.
3. **Lokale soziale Rückkopplung.** Der Pflegebedarf und die von der
   Königin wahrgenommene Unterstützung sind zwei Größen. Kürzliche Kontakte
   mit aktiven Arbeiterinnen an der Brut und beobachtete Pflege können die
   Unterstützung erhöhen. Ohne solche Signale fällt sie wieder ab.
   Als erster Ansatz kann der Pflegevorrang mit
   `Pflegebedarf / (1 + k × Unterstützung)` sinken. Die Gewichte sind
   Spielparameter. Hoher unmittelbarer Pflegebedarf kann weiterhin zur
   Pflege führen. Eine Arbeiterin hinter Erde, außerhalb der Kammer oder
   ohne Aktivität zählt nicht als lokale Hilfe. Geht die Hilfe verloren,
   kann die Königin bei vorhandener Brut wieder selbst pflegen. Der globale
   Lebensabschnitt wird aus Ereignissen abgeleitet und dient der Anzeige.
4. **Versorgung von außen.** Erste Arbeiterinnen bleiben in der Nähe der
   Brut, bis sie aktiv werden, und wählen danach lokale Aufgaben. Eine
   Arbeiterin kann den Pfropf öffnen und Nahrung suchen. Die erste
   Futterübergabe zählt beim tatsächlichen Transfer an die Königin. Neue
   Individuen entstehen ausschließlich aus entwickelter Brut. Wiederholte
   Futterlieferungen und eine weitere aufgezogene Generation zeigen, ob die
   Versorgung dauerhaft trägt. Die erste Lieferung allein ist ein Meilenstein.

### Anwendung, Lesedaten und Spielstand

- Die Anwendung koordiniert Sitzung, Takt und Zeitraffer. Sie stellt ein
  eigenes typisiertes Lesemodell für Königin, Brut, Grabvorgänge und
  Meilensteine bereit. Sichtbare Spielereignisse ergeben sich aus den
  bestätigten Ergebnissen der Simulation. Kamera, Farben, Eingabe und
  Animation bleiben beim Godot-Adapter.
- Der 3D-Schnitt braucht eine Geländerevision, die bei Öffnen **und**
  Schließen wächst. Der Fortschritt des bisherigen Testschachts wird
  gesondert aus seinen Zellen ermittelt. Sonst würde ein verschlossener
  Eingang fälschlich als Fortschritt am zweiten Schacht gelten.
- Der inkrementelle Aufbau erweitert den versionierten JSON-Spielstand um
  Königin, individuelle Brut, laufende Handlungen, relevantes
  Unterstützungsgedächtnis und Terrainzustand. Die Anwendung speichert die
  Simulationsdaten getrennt vom Lesemodell. Das JSON-Format ab Version 2 kann Gründungszustände speichern. JSON v1
  bleibt für den bisherigen Testbau lesbar. Der Zeitraffer kehrt beim
  Laden zu Normaltempo zurück. Laufende Aktionen setzen am gesicherten
  Tick fort. [Technologiegrenze](adr/0003-hexagonal-architecture.md) ·
  [Spielstandformat](adr/0005-model-boundaries.md#spielstandformat)

## Wissenschaftliche Grundlage und Grenzen des Modells

- **Belegt für *Lasius niger*.** Eine claustral gründende Königin kann die
  erste Generation ohne Nahrungssuche aufziehen. Begrenzte Reserven können
  die Zahl der aufgezogenen Individuen beschränken. Der Abbau der
  Flugmuskulatur ist histologisch dokumentiert. [Szabó et al.](https://doi.org/10.1093/biolinnean/blad149) ·
  [Matte & Billen, 2021](https://www.antwiki.org/wiki/images/9/97/Matte%2C_A.%2C_Billen%2C_J._2012._Flight_muscle_histolysis_in_Lasius_niger_queens_%2810.20362%40am.013003%29.pdf)
- **Belegt für *Lasius niger*.** Schon eine Arbeiterin kann die
  Brutpflegeaktivität der Königin senken. Der Effekt nimmt mit weiteren
  Arbeiterinnen zu und kann sich nach ihrer Entfernung umkehren. Die
  Studie beobachtete bei Gründerinnen zudem eine Hemmung der Eiproduktion
  durch Larven. Die Spielvariable für Unterstützung ist eine Annäherung
  an den beobachteten Effekt. Ein konkreter Vermittlungsmechanismus lässt
  sich daraus nicht ableiten. [Majidifar et al., 2024](https://doi.org/10.1111/1365-2435.14536) ·
  [Walsh et al., 2018](https://doi.org/10.1002/ece3.4475)
- **Zeitliche Orientierung.** Im angegebenen Laborversuch wurden ab
  Sammlung der Königinnen erstmals an Tag 18 Larven, an Tag 25 eine Puppe,
  an Tag 32 eine frisch geschlüpfte und an Tag 42 eine laufende
  Arbeiterin beobachtet. Diese ersten Beobachtungen sind keine Mittelwerte.
  Für das Spiel leiten wir daraus die Reihenfolge und die sichtbare
  Aushärtung ab. [Primärstudie mit Entwicklungsbeobachtungen](https://pmc.ncbi.nlm.nih.gov/articles/PMC10087202/)
- **Modellannahmen.** Das Grabmuster, die lokalen Standortreize, die
  Wasserbilanz und die Kennlinie zwischen Ernährung und Körpergröße sind
  Spielmodelle. Die Studie zum Ernährungsbudget stützt eine Wirkung auf
  die Zahl der aufgezogenen Puppen und Arbeiterinnen. Eine kalibrierte
  Größenkurve lässt sich daraus nicht ableiten. [Szabó et al.](https://doi.org/10.1093/biolinnean/blad149)
- **Spätere Vertiefung.** Krankheit und Wiederverwertung von Brut,
  Nestgründung durch mehrere Königinnen, Fressfeinde und der komplette
  Hochzeitsflug bleiben mögliche Erweiterungen. [Pull et al., 2024](https://doi.org/10.1016/j.cub.2024.07.062)

## Inkremente und Abnahme

| Inkrement | Beobachtbares Ergebnis | Prüfkriterium |
| --- | --- | --- |
| 1. Königin baut | Eine Königin startet allein an der Oberfläche und gräbt, trägt Erde ab und schließt ihre Kammer im sichtbaren 3D-Schnitt. | Anfangs null Arbeiterinnen und keine Kammer. Bei festen Seeds ist ein geeigneter Platz erreichbar. Anschließend besteht keine begehbare Verbindung nach außen. Aushub, transportierte und abgelegte Erde sind bilanziert. Die Darstellung zeigt Öffnung wie Verschluss. |
| 2. Erste Brut | Die Königin legt Eier, bewegt und füttert Brut aus den eigenen Reserven. Das erste Imago erscheint am Kokon und wird erst nach dem Aushärten aktiv. | Ohne externe Reservenzufuhr entsteht bei passenden Bedingungen mindestens eine Arbeiterin aus einem konkreten Ei. Ausflüge der eingeschlossenen Königin bleiben bei null. Gemessene Reserven sinken durch Stoffwechsel, Eier und Fütterung. Ein gepaartes Szenario mit geringeren Reserven zeigt Wachstumsverzögerung, kleinere Tiere oder weniger Schlupf. |
| 3. Übergabe und Versorgung | Die Arbeiterinnen pflegen Brut, öffnen den Pfropf und bringen eine erste Nahrungslieferung zur Königin. | Gleiche Ausgangszustände mit keiner, einer und mehreren tatsächlich unterstützenden Arbeiterinnen zeigen abnehmende Pflegeanteile der Königin. Hinter einer Wand getrennte Arbeiterinnen liefern keine Unterstützung. Nach Entfernung nimmt die Königin bei gleicher verfügbarer Brut und ausreichenden Reserven wieder Pflege auf. Bei der ersten Futterlieferung stimmen Entnahme, Fracht und Übergabe überein. |
| 4. Spielbarer Einstieg | Der Verlauf ist mit Kamera, Meilensteinen und Zeitraffer gut beobachtbar und lässt sich unterwegs speichern. | Speichern und Laden mitten in einer Handlung erhält Ziel, Fortschritt, Fracht und deterministische Fortsetzung. Normaltempo und Zeitraffer ergeben beim Vergleich desselben Ticks den gleichen fachlichen Zustand. Linux und Web werden geprüft. Lesbarkeit, Touch und Zeitraffer werden auf dem iPhone SE 2020 erprobt. |

Für die reproduzierbaren Experimente eignen sich zunächst die bestehenden
Seeds 17, 42 und 73. Erfasst werden simulierter Zeitpunkt je Meilenstein,
Anzahl und Größe geschlüpfter Tiere, Pflegezeit je Individuum in einem
festen Fenster, Nährstoffflüsse und Erdmenge. Vor dem ersten Playtest sind
keine absoluten Pflegequoten oder Entwicklungsdauern festgelegt.

Nach der Öffnung führt der lokale [Nestbau](NEST_CONSTRUCTION.md) die Entwicklung weiter.
