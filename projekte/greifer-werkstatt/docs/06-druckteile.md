# 06 · Druckteile (Bambu Lab P2S)

Alle Teile, die gedruckt werden, mit Menge, Material, Profil und Etappe (aus [08-inbetriebnahme.md](08-inbetriebnahme.md)). Abhaken in Spalte ☐.

⚠ = Maße hängen von den Führungszylindern (Metal Work CMPG 16/25) bzw. den vorhandenen Zylindern ab und werden nach dem Nachmessen festgelegt.

## Druckprofile

| Profil | Einsatz | Einstellung |
|---|---|---|
| **S** (Struktur) | Halter, Gehäuse, Stationen | PLA, 0,2 mm, 4 Wände, 40 % Gyroid, 5 Decken/Böden |
| **D** (druckdicht) | alles mit Luftkanälen | PLA, 0,12 mm, **100 % Füllung**, Außenwand langsam, +10 °C Düse, Bohrungen nachbohren |
| **F** (fein) | Zahnräder, Kupplungsteile, Gabeln | PLA, 0,12 mm, 4 Wände, 60 % Füllung |
| **T** (TPU) | weiche Teile | TPU 95A, 0,2 mm, 3 Wände, ≤ 40 mm/s, wenig Retraction, Filament trocken |
| **W** (weiß, Licht) | Signalsäule | PLA weiß, 0,2 mm, **2 Wände 0,8 mm**, 0 % Füllung |

Einschmelzmuttern M3 überall, wo verschraubt wird, M5 für Steckverbinder in druckdichten Teilen. Ohne M5: Schlauch direkt einpressen + Klemmhülse (P94).

---

## 1 · Schnellkupplung und Wechsler (Etappe 2, zuerst drucken) ✔ CAD fertig

Details, Druckausrichtung und Montage: [11-kupplung.md](11-kupplung.md) · Dateien: `cad/kupplung/`

| ☐ | Nr | Teil | Menge | Profil | Zubehör |
|---|---|---|---|---|---|
| ☐ | P01 | Kupplungsgehäuse | 1 | D | Einschmelzmuttern 4× M3 oben, 4× M3 ±Y, 2× M3 +X, 1× M5; O-Ring 6 × 1,5; Kit-Taster |
| ☐ | P02 | Entriegelungskolben Ø 10 | 1 (+1 Ersatz) | F | O-Ring 7 × 1,5 |
| ☐ | P03 | Riegelschieber (Schlüsselloch) | 1 (+1 Ersatz) | F | |
| ☐ | P03b | Druckstück für die Feder | 1 | F | Druckfeder Ø 5 × 15 |
| ☐ | P04 | Kolbendeckel mit M5 (V4) | 1 | D | M5-Einschmelzmutter, 2× M3 × 10, Dichtscheibe |
| ☐ | P04b | Federdeckel | 1 | S | 2× M3 × 10 |
| ☐ | P05 | Greiferflansch, Hals Ø 14 SW 12 × 65 mm | 7 (6 + 1 Ersatz) | D | 3× M3 zum Greiferkörper |
| ☐ | P06 | Testflansch mit M5-Prüfanschluss | 1 | D | M5-Einschmelzmutter |
| ☐ | P07 | Taststift | 2 | T | |
| ☐ | P08 | Seitenleiste | 1 | F | 2× M3 × 10 |
| ☐ | P61T | Test-Revolvergabel mit Ständer (nur für den Test) | 1 | S | 2 Holzschrauben |

## 2 · Greifer (T1 in Etappe 2, Rest in Etappe 7)

| ☐ | Nr | Teil | Menge | Profil | Zubehör |
|---|---|---|---|---|---|
| ☐ | P10 | T1 Vakuum: Körper mit Venturi-Düse (Treibdüse Ø 0,8, Mischrohr Ø 1,6) | 1 | D | Bohrer 0,8 / 1,6 |
| ☐ | P11 | T1 Saugnapf Ø 20 mm | 3 | T | |
| ☐ | P12 | T2 Fin-Ray: Halter mit Kolbenführung | 1 | S | Mini-Zylinder C12 |
| ☐ | P13 | T2 Fin-Ray-Finger | 3 (2 + Ersatz) | T | |
| ☐ | P14 | T2 Gelenkbolzen / Hebel | 1 Satz | F | |
| ☐ | P15 | T3 Soft: Verteiler mit Drossel Ø 0,5 | 1 | D | Bohrer 0,5 |
| ☐ | P16 | T3 PneuNet-Finger (Kammern, Wand 1,2 mm) | 4 (3 + Ersatz) | T | |
| ☐ | P17 | T3 Klemmring Finger | 1 | S | |
| ☐ | P18 | T4 Parallel: Gehäuse mit Keilhaken-Führung | 1 | S | Mini-Zylinder C13 |
| ☐ | P19 | T4 Keilhaken | 1 | F | |
| ☐ | P20 | T4 Backen | 2 | S | |
| ☐ | P21 | T4 Backenauflage | 2 | T | |
| ☐ | P22 | T5 Bernoulli-Düse Ø 40 mm (Ringspalt 0,3 mm) | 2 (1 + Probe) | D | |
| ☐ | P23 | T5 Abstandshalter / Teilestopper | 3 | T | |
| ☐ | P24 | T6 Mehrfach: Kreuzträger mit Verteilerkanal + Venturi-Düse | 1 | D | Bohrer 0,8 / 1,6 |
| ☐ | P25 | T6 Saugnapf Ø 15 mm | 5 (4 + Ersatz) | T | |
| ☐ | P26 | Vakuumschalter: Gehäuse (*Ausbaustufe*) | 2 | D | Mikroschalter (Upgrade) |
| ☐ | P27 | Vakuumschalter: Membran 0,6 mm (*Ausbaustufe*) | 3 | T | |

## 3 · Z-Achse und Schwenkeinheit (Etappe 3)

| ☐ | Nr | Teil | Menge | Profil | Zubehör |
|---|---|---|---|---|---|
| ☐ | P30 | Adapterplatte CMPG 1 → Gleitwagen X2 ⚠ | 1 | S | Schrauben laut Lochbild |
| ☐ | P29 | Adapterplatte Jochplatte CMPG 1 → Gehäuse CMPG 2 ⚠ | 1 | S | Schrauben laut Lochbild |
| ☐ | P31 | Schwenkgehäuse mit 2 Gleitbuchsen | 1 | F | Schraube M8/M6 als Achse, Fett |
| ☐ | P32 | Ritzel Modul 1, 20 Zähne, mit Kupplungsaufnahme | 1 | F | |
| ☐ | P33 | Zahnstange Modul 1, 40 mm | 1 | F | |
| ☐ | P34 | Halter Schwenkzylinder ⚠ | 1 | S | |
| ☐ | P35 | Anschlag 0° / 90° mit Stellschraube | 2 | S | M5-Gewindestift D18 |

## 4 · Portal (Etappe 4)

| ☐ | Nr | Teil | Menge | Profil | Zubehör |
|---|---|---|---|---|---|
| ☐ | P40 | Gleitwagen X1 mit Schwalbenschwanz (trägt Zylinder X2) ⚠ | 1 | F | Fett |
| ☐ | P41 | Gleitwagen X2 mit Schwalbenschwanz (trägt Z-Achse) ⚠ | 1 | F | Fett |
| ☐ | P42 | Fußhalter DSBC-32 X1 am Holzträger (ISO-Lochbild 32,5 × 32,5, M6) | 2 | S | M6-Schrauben, Holzschrauben |
| ☐ | P53 | Fußhalter DSBC-32 X2 auf Gleitwagen X1 | 2 | S | M6-Schrauben |
| ☐ | P54 | **Hubverdopplung:** Ritzel Modul 2, 20 Zähne, Breite 20 mm, mit Achse am Stangenkopf (M10 × 1,25) | 1 | F | M10×1,25-Mutter oder Gewinde der Kolbenstange, M5-Schraube als Achse |
| ☐ | P55 | Hubverdopplung: feste Zahnstange (auf Gleitwagen X1), Modul 2, 120 mm | 1 | F | |
| ☐ | P56 | Hubverdopplung: bewegte Zahnstange (an Gleitwagen X2), Modul 2, 200 mm | 1 | F | |
| ☐ | P57 | Führung Ritzelachse | 1 | F | |
| ☐ | P43 | Ausgleichskupplung Kolbenstange M10 × 1,25 (Gabel + Stangenkopf) | 1 | F | Mutter M10 × 1,25 (Kolbenstange X1) |
| ☐ | P44 | Anschlagpuffer-Halter (nur Dämpfung, X1/X2 fahren auf die Zylinder-Endlagen) | 4 | S | |
| ☐ | P45 | Puffer für Anschläge | 8 | T | |
| ☐ | P46 | Fußplatte Portal-Stütze | 2 | S | Holzschrauben |
| ☐ | P47 | Eckverbinder Stütze/Träger (Knotenblech) | 4 | S | Holzschrauben |
| ☐ | P48 | Energiekette: Glieder | 45 | S | |
| ☐ | P49 | Energiekette: Endstücke | 2 | S | |
| ☐ | P50 | Ablagerinne Energiekette | 1 (in 2 Teilen) | S | |
| ☐ | P51 | Schlauch-/Kabelclips zum Anschrauben | 20 | S | |
| ☐ | P52 | **Führungsschiene Portal, Schwalbenschwanz**, 2 Segmente à 280 mm, mit Verbindungszapfen | 2 | F | Holzschrauben, Fett |

## 5 · Stationen (Etappe 5–6)

| ☐ | Nr | Teil | Menge | Profil | Zubehör |
|---|---|---|---|---|---|
| ☐ | P60 | Revolver-Nabe mit 2 Gleitbuchsen, **Teilkreis R = 65 mm**, Gabeloberkante 192 mm über der Platte | 1 | F | Schraube M8/M6 als Achse, Fett |
| ☐ | P61 | Revolver-Gabel, **radial nach außen offen**, 6 mm dick, für Hals Ø 14 | 6 + 1 Ersatz | F | |
| ☐ | P62 | Revolver-Zahnkranz (großes Rad, 3:1) | 1 | F | |
| ☐ | P63 | Ritzel 28BYJ-48 | 1 | F | |
| ☐ | P64 | Motorhalter 28BYJ-48 **oberhalb der Nabe** + Revolversäule (2 Teile). Unter der Scheibe ist der Platz der hängenden Greifer | 1 | S | |
| ☐ | P65 | Halter Referenztaster | 1 | S | Kit-Taster |
| ☐ | P66 | Platznummern T1–T6 (zum Einclipsen) | 6 | S | |
| ☐ | P67 | Teileschlitten: Gleitschlitten mit Schwalbenschwanz | 1 | F | Fett |
| ☐ | P68 | **Führungsschiene Schlitten, Schwalbenschwanz**, 200 mm | 1 | F | |
| ☐ | P69 | Servohalter + Hebel + Schubstange | 1 Satz | S | Servo SG90 |
| ☐ | P70 | Halter Endtaster Schlitten (I16) | 1 | S | Kit-Taster |
| ☐ | P71 | Werkstückträger: Höhe so, dass der Greifpunkt jedes Teils bei **70 mm** über der Platte liegt (Schlitten-Oberkante 25 mm) | 6 | S | |
| ☐ | P72 | Kamerasäule | 1 | S | |
| ☐ | P73 | Kameraarm + Gehäuse ESP32-S3 | 1 | S | |
| ☐ | P74 | Ringlicht-Halter für das 8er-WS2812-Modul | 1 | S | Kit |
| ☐ | P75 | Ablage „robust“ als **Rutsche 15°** zur Bedienerseite, Abwurfstelle 50 mm hoch, Wände max. 70 mm, Langlöcher | 1 | S | |
| ☐ | P76 | Ablage „empfindlich“ als **flache Rutsche 10°**, Abwurfstelle 35 mm hoch, Wände max. 65 mm, Langlöcher | 1 | S | |
| ☐ | P77 | Wabeneinlage für Ablage „empfindlich“ | 1 | T | |
| ☐ | P78 | Ständer für die Ablagen | 2 | S | |

## 6 · Bedienung, Elektrik, Signalsäule (Etappe 1 und 5)

| ☐ | Nr | Teil | Menge | Profil | Zubehör |
|---|---|---|---|---|---|
| ☐ | P80 | Bedienpult für 4 Kit-Taster mit Kappen + LCD1602 | 1 | S | Kit |
| ☐ | P81 | Halter für die schaltbare Steckdosenleiste (Not-Halt) an der Tischkante | 1 | S | |
| ☐ | P82 | **Hutschiene gedruckt** (35 mm), 2 × 200 mm | 2 | F | Holzschrauben |
| ☐ | P83 | Halter Ventilinsel | 1 | S | |
| ☐ | P84 | Halter Wartungseinheit + Handventil | 1 | S | |
| ☐ | P85 | Gehäuse ESP-Verteilerplatine (ULN2003, Anschlüsse) | 1 | S | |
| ☐ | P86 | Signalsäule: Fuß mit Rohr | 1 | S | |
| ☐ | P87 | Signalsäule: Segment grün / gelb / rot (opal) | 3 | W | je 1 LED 5 mm + 220 Ω (Kit) |
| ☐ | P88 | Signalsäule: Deckel | 1 | S | |
| ☐ | P89 | Kabelkanal-Clips für die Grundplatte | 20 | S | |

## 7 · Ersatzteile für die Null-Euro-Variante

| ☐ | Nr | Teil | Menge | Profil | Zubehör |
|---|---|---|---|---|---|
| ☐ | P92 | Gerätefüße für die Grundplatte | 4 | T | Holzschrauben |
| ☐ | P93 | Drosselschraube (Nadeldrossel) mit O-Ring, falls zu wenige Drosseln im Bestand | bis 8 | D | M3-Schraube als Nadel, O-Ring |
| ☐ | P94 | Klemmhülse für eingepressten 4-mm-Schlauch | 20 | F | |
| ☐ | P95 | Schalldämpfer (Labyrinth) für die Insel-Abluft | 2 | S | |
| ☐ | P96 | Abdeckung Netzteilklemmen 230 V (nur bei offenen Klemmen) | 1 | S | |
| ☐ | P97 | Schaltnocken Revolver-Referenz | 1 | F | |
| ☐ | P98 | Dichtscheibe für M5-Blindstopfen | 4 | T | |

## 8 · Optional

| ☐ | Nr | Teil | Menge | Profil |
|---|---|---|---|---|
| ☐ | P90 | Gedruckte Testteile (Apfel, Ei-Attrappe, Deckel) | 3 | S |
| ☐ | P91 | Schilder: „ADAM Greifer-Werkstatt“, Positionsnummern 0–3 | 1 Satz | S |

---

## Übersicht

| | Teile gesamt | davon TPU |
|---|---|---|
| Positionen | 91 | 12 |
| Stückzahl (inkl. Ersatz, Energiekette, Clips) | ca. 260 | ca. 40 |
| Filament | **ca. 1,6 kg PLA + 0,3 kg TPU + 0,1 kg PLA weiß** | |

## Druckreihenfolge

1. **P06, P01–P05, P10, P11:** Kupplung + Vakuum-Greifer. Damit testest du das Herzstück, bevor alles andere gedruckt ist.
2. P80–P84, P92–P98: Bedienpult, gedruckte Hutschiene, Halter und Ersatzteile (Etappe 1)
3. P30–P35: Z-Achse und Schwenkeinheit ⚠
4. P40–P52: Portal mit Gleitführung ⚠
5. P60–P78: Stationen
6. P12–P27: restliche Greifer
7. P85–P91: Rest

Die CAD-Dateien (STEP + STL) entstehen in dieser Reihenfolge. Die ⚠-Teile folgen, sobald die Typenschilder der Führungszylinder da sind.
