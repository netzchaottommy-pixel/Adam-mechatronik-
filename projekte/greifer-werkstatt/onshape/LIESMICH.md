# Onshape-FeatureScripts

Zwei eigene Onshape-Features. Alle Maße sind Parameter, die ungeklärten stehen jeweils oben in der Gruppe **„⚠ Offen – bitte einstellen“**.

| Datei | Feature | Inhalt |
|---|---|---|
| `adam_kupplung.fs` | **ADAM Schnellkupplung** | Kupplungsgehäuse P01, Kolben P02, Riegelschieber P03, Druckstück P03b, Deckel P04/P04b, Taststift P07, Seitenleiste P08, Greiferflansch P05. Maßgleich zum CadQuery-Modell `cad/kupplung.py` |
| `adam_anlage.fs` | **ADAM Anlagen-Layout** | Die ganze Anlage als maßstäbliche Blöcke: Grundplatte, Holzportal, Gleitführung, X1/X2-Zylinder, Wagen, Z-Achse, Schwenk, Kupplung, Greifer, Revolver mit Greifern, Schlitten, Kamera, Ablagen, Ventilinsel, Schaltschrank, Bedienpult, Signalsäule |

## So kommen sie nach Onshape

1. In deinem Onshape-Dokument unten auf **+** → **Feature Studio erstellen**, Name z. B. „ADAM Kupplung“.
2. Onshape trägt oben automatisch zwei Zeilen ein (`FeatureScript …;` und `import(path : "onshape/std/common.fs" …);`). **Diese beiden Zeilen stehen lassen.**
3. Den Inhalt von `adam_kupplung.fs` ab der Zeile `// ===== AB HIER EINFÜGEN =====` darunter einfügen und speichern (Strg+S). Rechts erscheinen eventuelle Fehler.
4. Für `adam_anlage.fs` ein **zweites, eigenes** Feature Studio anlegen. Nicht beide in dasselbe Studio, sonst sind die Hilfsfunktionen doppelt.
5. Ins **Part Studio** wechseln. In der Werkzeugleiste ganz rechts erscheinen die neuen Features (sonst über „Custom features“ einfügen). Feature einfügen, Parameter einstellen, fertig.

## Offene Maße

**ADAM Schnellkupplung**
| Parameter | Vorgabe | Woran es hängt |
|---|---|---|
| Druckspiel pro Seite | 0,2 mm | dein Drucker: klemmt es, größer stellen |
| O-Ring Stirn: Innen-Ø × Schnur | 6 × 1,5 | OBI-Set 393 214 |
| O-Ring Kolben: Innen-Ø × Schnur | 7 × 1,5 | OBI-Set 393 214 |
| Federtasche Ø | 7,0 | Feder 6,16 mm + Spiel |
| Bohrung Einschmelzmutter M3 / M5 | 4,2 / 6,4 | HOLMOL-Set, nach dem ersten Probedruck anpassen |

**ADAM Anlagen-Layout**
| Parameter | Vorgabe | Woran es hängt |
|---|---|---|
| Grundplatte L × B × Dicke | 800 × 600 × 18 | dein Restholz |
| Holz-Querschnitt | 40 mm | dein Kantholz |
| Träger Unterkante | 410 mm | ergibt sich aus Holz und Z-Achse |
| Stütze links / rechts X | −260 / 430 | rechts mindestens 430 (Revolver) |
| Ventilinsel X/Y, Schaltschrank X | −200/170, −300 | Aufstellung nach Wunsch |

Die Gruppen darunter (Achsen, Greifer und Revolver, Stationen) enthalten die festgelegten Werte aus dem Plan. Sie lassen sich ebenfalls ändern.

## Kollision prüfen

Im Feature **ADAM Anlagen-Layout** die **Portal-Position** (Pos 0–3) und **„Z-Achse unten“** umschalten. Das Modell fährt mit. In der Feature-Info steht die Höhe des Greifpunkts und der tiefsten Fingerspitze. Überschneidungen sieht man direkt im Modell oder misst sie mit dem Messwerkzeug.

## Stand

- Die Skripte sind **in Onshape noch nicht getestet**, sie wurden hier ohne Onshape geschrieben. Zeigt das Feature Studio einen Fehler, bitte die Meldung (Zeilennummer und Text) schicken, dann korrigiere ich sie.
- Die Kupplung entspricht dem geprüften CadQuery-Modell, ohne Rundungen und Fasen. Das Layout ist bewusst vereinfacht (Blöcke statt Druckteile).
- Alternative ohne Skript: Die STEP-Dateien aus `cad/kupplung/` lassen sich direkt in Onshape importieren (exakt, aber nicht parametrisch).
