# 06 · Druckteile (Bambu Lab P2S)

## Allgemeine Einstellungen

| Material | Einsatz | Einstellung |
|---|---|---|
| **PLA, Strukturteile** | Halter, Schlitten, Revolver, Ablagen | 0,2 mm Schicht, **4 Wände**, 40 % Gyroid, 5 Decken-/Bodenschichten |
| **PLA, druckdichte Teile** | Kupplung, Venturi-Düsen, Kolben, Luftkanäle | 0,12 mm Schicht, **100 % Füllung**, langsame Außenwand, nach dem Druck Bohrungen nachbohren |
| **TPU 95A** | Saugnäpfe, Fin-Ray-Finger, PneuNet-Finger, Membran, Puffer | 0,2 mm, 2–3 Wände, langsam (≤ 40 mm/s), Retraction gering, Trocken lagern |

**Druckdicht drucken:** Bei Luftkanälen in PLA helfen 100 % Füllung, eine etwas höhere Düsentemperatur (+10 °C) und Gewindeeinsätze für die Schlauchanschlüsse (M5 oder Steckverbinder mit Gewinde). Kleinste Düsenbohrungen (0,5–0,8 mm) **drucken als 0,4 mm und auf Maß aufbohren**. Undichte Stellen lassen sich mit dünnflüssigem Sekundenkleber abdichten.

## Teileliste

### Portal und Achsen

| Teil | Anz. | Material | Hinweis |
|---|---|---|---|
| Wagenplatte X1 | 1 | PLA | trägt Zylinder X2, Anschraubbild MGN12H |
| Wagenplatte X2 | 1 | PLA | trägt Z-Achse (Führungszylinder) |
| Ausgleichskupplung Kolbenstange | 3 | PLA | schwimmender Stangenkopf, Spiel 0,3 mm |
| Festanschlag mit Stellschraube | 4 | PLA | M5-Stellschraube, TPU-Puffer |
| Puffer | 6 | TPU | auf die Anschläge |
| Zylinderhalter (Fuß/Flansch) | 3 | PLA | Maße nach den Zylindern |
| Energiekette Glieder | ca. 40 | PLA | Steckglieder, für Schläuche + Kabel zur Z-Achse |

### Schwenkeinheit und Kupplung

| Teil | Anz. | Material | Hinweis |
|---|---|---|---|
| Schwenkgehäuse mit Lager 608 | 1 | PLA | an die Jochplatte des Führungszylinders |
| Zahnstange + Ritzel (Modul 1, 20 Z.) | 1+1 | PLA | 90° = 15,7 mm Hub, Zylinderhub ≥ 16 mm + Anschlag |
| Kupplung Portalseite | 1 | PLA 100 % | Zentrierkegel, Riegelkolben, Luftkanal, Reedschalter-Tasche |
| Riegelkolben + Feder | 1 | PLA | Feder aus Kugelschreiber oder Sortiment |
| Greiferflansch (Grundkörper für alle Greifer) | 6 | PLA 100 % | Magnet-Tasche Ø 6×3, Riegelnut, O-Ring-Sitz |

### Greifer

| Teil | Anz. | Material | Hinweis |
|---|---|---|---|
| T1 Venturi-Düse | 1 | PLA 100 % | Treibdüse Ø 0,8 mm, Mischrohr Ø 1,6 mm |
| T1 Saugnapf Ø 20 mm | 2 | TPU | einer als Ersatz |
| T2 Fin-Ray-Finger | 2 | TPU | 3 Wände, keine Füllung in den Stegen |
| T2 Fingerhalter + Kolbenführung | 1 | PLA | Mini-Zylinder aus Bestand |
| T3 PneuNet-Finger | 3 | TPU | Kammern innen, Wandstärke 1,2 mm, Bodenplatte steifer |
| T3 Verteiler + Drossel | 1 | PLA 100 % | Drossel Ø 0,5 mm |
| T4 Greifergehäuse + Keilhaken | 1 | PLA | Mini-Zylinder aus Bestand |
| T4 Backen | 2 | PLA | Gummiauflage TPU |
| T5 Bernoulli-Düse Ø 40 mm | 1 | PLA 100 % | Ringspalt 0,3 mm, fein drucken |
| T6 Kreuzträger + Verteiler | 1 | PLA | 4 Saugnapfaufnahmen |
| T6 Saugnäpfe Ø 15 mm | 4 | TPU | |
| Vakuumschalter-Gehäuse + Membran | 2 | PLA + TPU | Membran 0,6 mm |

### Stationen

| Teil | Anz. | Material | Hinweis |
|---|---|---|---|
| Revolver-Nabe + 6 Gabeln | 1 Satz | PLA | Gabelweite = Flanschhals + 0,4 mm |
| Revolver-Getriebe (Zahnrad 3:1) | 1 | PLA | für den 28BYJ-48 |
| Teileschlitten + Schubstange | 1 | PLA | Servo SG90, Hub ca. 80 mm über Hebel |
| Werkstückträger | 6 | PLA | je Teil eine Höhe, damit die Greifhöhe immer stimmt |
| Kamerahalter ESP32-S3 + Ringlicht | 1 | PLA | Ringlicht: WS2812 aus dem Kit |
| Ablage robust | 1 | PLA | |
| Ablage empfindlich + Wabeneinlage | 1 + 1 | PLA + TPU | |
| Signalsäule (3 Segmente, opal) | 1 | PLA weiß | 0,8 mm Wand, damit es leuchtet |
| Gehäuse LCD + Taster | 1 | PLA | Start/Stopp/Quittieren aus dem Kit oder Industrietaster |

Die CAD-Dateien (STEP + STL) folgen, sobald die Maße der Führungszylinder feststehen. Die Kupplung und der Vakuum-Greifer T1 kommen als Erstes, weil daran alles andere hängt.
