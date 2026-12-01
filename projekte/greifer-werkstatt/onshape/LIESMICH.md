# Onshape-FeatureScripts

Zwei eigene Onshape-Features. Alle Maße sind Parameter, die ungeklärten stehen jeweils oben in der Gruppe **„⚠ Offen – bitte einstellen“**.

| Datei | Feature | Inhalt |
|---|---|---|
| `adam_kupplung.fs` | **ADAM Schnellkupplung** | Kupplungsgehäuse P01, Kolben P02, Riegelschieber P03, Druckstück P03b, Deckel P04/P04b, Taststift P07, Seitenleiste P08, Greiferflansch P05. Maßgleich zum CadQuery-Modell `cad/kupplung.py` |
| `adam_anlage.fs` | **ADAM Anlagen-Layout** | Die ganze Anlage, detailliert mit echten Gerätemaßen: Holzportal mit Knotenblechen und Streben, Gleitführung, 2× Festo DSBC-32-80 (Deckel, Kolbenstange, Anschlüsse, Dämpfungsschrauben, Reedschalter), Hubverdopplung mit Zahnstangen und Ritzel, 2× CMPG 16/25 nach Datenblatt (Gehäuse, Jochplatte, Führungsstangen), L-Winkel, Schwenkeinheit, Kupplung, 6 unterschiedliche Greifer, Revolver mit Gabeln, 28BYJ-48 und ULN2003, Teileschlitten mit SG90 und Testteil, Kamera mit Freenove ESP32-S3 und Ringlicht, Rutschen, Ventilinsel mit 6× VUVG und VAVE, LOGO! 8 + DM16 (mit Display, Tasten, Klemmen, LAN), Netzteil, Hutschiene, Bedienpult mit Kit-Tastern und LCD1602, Signalsäule, Steckdosenleiste, Schläuche, Ventilkabel, Energiekette |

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
| Netzteil B × H × T | 54 × 90 × 55 | dein Netzteil nachmessen |
| Ventil Länge / Höhe (VUVG + VAVE) | 92 / 46 | Näherung, bitte nachmessen |
| Ventilinsel X, Schaltschrank X | −230, −310 | Aufstellung nach Wunsch |

Die Gruppen darunter (Achsen, Greifer und Revolver, Stationen) enthalten die festgelegten Werte aus dem Plan. Sie lassen sich ebenfalls ändern.

## Detailgrad und Genauigkeit

- **Nach Datenblatt (von dir geschickt):** CMPG 16/25.
- **Nach typischen Herstellermaßen (nicht nachgemessen, bitte mit dem Messschieber prüfen):** LOGO! 8 / DM16 (71,5 × 90 × 60), DSBC-32 nach ISO 15552 (Profil 45, Stange Ø 12, M10 × 1,25), Freenove-Kit-Teile (ESP32-S3 CAM ca. 63,5 × 25,5, LCD1602 80 × 36, SG90, 28BYJ-48, ULN2003), Hutschiene 35 mm.
- **Näherung (in „⚠ Offen“):** Netzteil, Ventil-Länge und -Höhe. Die VUVG-Breite 14 mm ist fest.
- **Vereinfacht:** Druckteile ohne fertiges CAD (Wagen, Revolver, Rutschen, Greiferkörper) als Blöcke in den geplanten Maßen. Schläuche als gerade Abschnitte.
- Die Greiferlinie liegt bei Y = −42 mm (CMPG 64 mm tief, 6 mm Adapter vor dem Wagen X2). X2 mit Hubverdopplung sitzt über X1, die Energiekette hinten oben. Alle Stationen sind darauf ausgerichtet. Die Feature-Info zeigt den Wert an.

## Kollision prüfen

Im Feature **ADAM Anlagen-Layout** die **Portal-Position** (Pos 0–3) und **„Z-Achse unten“** umschalten. Das Modell fährt mit. In der Feature-Info steht die Höhe des Greifpunkts und der tiefsten Fingerspitze. Überschneidungen sieht man direkt im Modell oder misst sie mit dem Messwerkzeug.

## Stand

- Die Skripte sind **in Onshape noch nicht getestet**, sie wurden hier ohne Onshape geschrieben. Zeigt das Feature Studio einen Fehler, bitte die Meldung (Zeilennummer und Text) schicken, dann korrigiere ich sie.
- Die Kupplung entspricht dem geprüften CadQuery-Modell, ohne Rundungen und Fasen. Das Layout ist bewusst vereinfacht (Blöcke statt Druckteile).
- Alternative ohne Skript: Die STEP-Dateien aus `cad/kupplung/` lassen sich direkt in Onshape importieren (exakt, aber nicht parametrisch).
