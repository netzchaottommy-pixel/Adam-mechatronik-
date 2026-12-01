# 09 · Maße Führungszylinder (Z-Achse)

Vorhanden: 2× Metal Work **CMPG Ø 16, Hub 25** (W143016C025).
Die Maße stammen aus dem Datenblatt des baugleichen **EMC SGM16/25**. Beide Zylinder folgen derselben Baunorm (kompatibel zu SMC MGP).

**Vor dem Druck bitte zwei Maße mit dem Messschieber gegenprüfen:** das Lochbild der Jochplatte (Q × QL) und das der Gehäuserückseite (R × NN).

## Maße (vollständig, Datenblatt EMC SGM16/25)

| Kürzel | Wert | Bedeutung |
|---|---|---|
| Kolben / Hub | Ø 16 / 25 mm | Ausführung mit Gleitlager |
| G | **M5** | Druckluftanschlüsse ✔ |
| Sensornut | passt | vorhandene Reedschalter ✔ |
| **Belastung** | | |
| Querkraft zul. | **42 N** | an der Jochplatte |
| Drehmoment zul. | **0,94 Nm** | an der Jochplatte (Verdrehung) |
| Gewicht | 420 g | pro Zylinder |
| **Gehäuse** | | |
| C | 33 mm | Gehäuselänge = C + Hub = **58 mm** |
| H | 64 mm | Gehäusehöhe |
| W | 30 mm | Gehäusebreite |
| WA / V / WB | 56 / 38 / 22 mm | Lage der Führungsstangen |
| D / D1 | 10 / 8 mm | Ø Führungsstangen / Ø Kolbenstange |
| J | 19 mm | Mitte Kolben von unten |
| 4× M | **M5**, 10 tief (M1) | Gewinde in der Oberseite, erstes bei K = 17 mm |
| 4× P / T | Ø 4,2 durch, Senkung Ø 8 × 4,5 | Befestigung mit **M4** quer durch das Gehäuse |
| N / NN / R | 5 / 24 / 24 mm | Lochbild der Durchgangsbohrungen: **24 × 24 mm**, erstes 5 mm von der Plattenseite |
| RR | 46 mm | |
| PA / PP / L1 / L2 | Ø 3 (+0,03) / 3,5 / 6 / 3 mm | Passstiftbohrungen |
| GA / GB / GC / GD / GE | 8 / 11 / 10 / 15 / 11 mm | Lage der Anschlüsse |
| **Jochplatte** | | |
| WW × WL | 25 × 62 mm | |
| FA | 8 mm | Plattendicke |
| FB | 13 mm | Platte + Abstand zum Gehäuse |
| E | 0 mm | |
| 4× MM | **M5**, 12 tief (ML) | Lochbild **Q × QL = 16 × 54 mm** |
| **Gesamtlänge** | FB + C + Hub = **71 mm** eingefahren, **96 mm** ausgefahren | |

## Folgerungen für die Konstruktion

- **Adapter P30 (CMPG 1 → Gleitwagen X2):** Befestigung von hinten durch die 4 Durchgangsbohrungen mit **M4-Schrauben**, Senkung im Zylinder vorhanden. Im Druckteil M4-Einschmelzmuttern oder Muttern von hinten.
- **Adapter P29 (Jochplatte CMPG 1 → Gehäuse CMPG 2) als L-Winkel:** Waagerechter Schenkel mit 4× M5 an die Jochplatte (16 × 54). Am senkrechten Schenkel sitzt CMPG 2 mit 4× M4 quer durch sein Gehäuse (24 × 24), Muttern im Winkel eingelassen. CMPG 2 sitzt **mittig unter** der Jochplatte, damit sein Gewicht in Hubrichtung wirkt und nicht als Moment.
- **Gewicht der Z-Achse:** 2 × 420 g + Schwenkeinheit + Greifer ≈ 1,1 kg. Das trägt der Gleitwagen X2. Die Schwalbenschwanz-Führung bekommt deshalb eine breite Auflage (≥ 60 mm Wagenlänge).
- **Schläuche:** 4 × M5 → 4-mm-Steckverbinder (Bestand), T-Stücke für die Parallelschaltung.

## Belastung prüfen

| Last | Abschätzung | Grenze | Bewertung |
|---|---|---|---|
| Gewicht an der Platte von CMPG 1 (CMPG 2 + Schwenk + Greifer + Teil) | ≈ 0,8 kg ≈ 8 N, **in Hubrichtung** | – | ✔ wirkt axial |
| Querkraft beim Bremsen der X-Achse, gedrosselt mit TPU-Puffer (a ≈ 5 m/s²) | ≈ 4 N | 42 N | ✔ |
| Querkraft beim harten Anschlag **ohne Drossel** (a ≈ 50 m/s²) | ≈ 40 N | 42 N | ✘ zu knapp → **Drosseln + Puffer an X1/X2 sind Pflicht** |
| Verdrehmoment beim Schwenken (Greifer 0,2 kg, gedrosselt) | < 0,2 Nm | 0,94 Nm | ✔, wenn die **Schwenkeinheit eigene Anschläge** hat und der Schwenkzylinder gedrosselt ist |

**Fazit:** Die gestapelte Z-Achse ist tragfähig, aber X1, X2 und der Schwenkzylinder müssen **weich gedrosselt** fahren, und alle Endlagen bekommen TPU-Puffer. Das war ohnehin geplant und ist jetzt begründet.
