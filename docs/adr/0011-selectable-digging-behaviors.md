# ADR 0011 · Grabverhalten als benannte Parametersätze auswählen

**Status** · Vorgeschlagen. Ergänzt [ADR 0010](0010-unity-excavation-studies.md).

## Anlass

Zwei an CT-Aufnahmen angepasste Parametersätze sollen im Experimentmodus neben
dem bisherigen Verhalten wählbar sein. ADR 0010 hält Varianten vollständig im
Testtreiber, weil die Spieloberfläche keine Studien kennen soll.

## Entscheidung

Die Anwendung bietet mit `DiggingBehavior` benannte, geprüfte Sätze an. Ihre
Werte stehen in `ExcavationSettings`. Studiennummern und Suchbereiche bleiben
im Testtreiber. Eine Kolonie behält ihr Verhalten für ihre ganze Lebensdauer,
auch beim Zurücksetzen. Das Lesezeichen speichert die Wahl. Ältere Lesezeichen
gelten als `Established`.

Alle Sätze verwenden dasselbe Regelwerk. Die Kammerregeln sind im bisherigen
Satz abgeschaltet und ziehen dort keine Zufallszahlen. Seine Verläufe bleiben
damit unverändert.

## Folgen

Die Oberfläche kennt Namen und kurze Beschreibungen, keine Parameter. Ein neuer
Satz braucht eine dokumentierte Prüfung auf unbenutzten Starts. Zahlenwerte der
Aufzählung dürfen sich wegen gespeicherter Lesezeichen nicht ändern.
[Messung und Auswahl](../NEST_MATCH.md)
