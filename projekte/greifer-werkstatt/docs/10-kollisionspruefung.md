# 10 · Kollisionsprüfung

Alle Positionen und Bewegungen wurden mit festen Koordinaten nachgerechnet. Das Prüfskript liegt in [`werkzeug/kollision.py`](../werkzeug/kollision.py). Bei jeder Maßänderung einfach neu laufen lassen: `python3 werkzeug/kollision.py`.

**Koordinaten:** X = Portalrichtung (Pos 0 bei X = 0), Y = Tiefe (−Y = Bedienerseite), Z = Höhe über der Grundplatte, alles in mm.

## Festgelegte Maße

| Größe | Wert |
|---|---|
| Portal-Positionen | 0 / 80 / 160 / 240 (X1 = DSBC 80, X2 = DSBC 80 mit Hubverdopplung) |
| Z-Hub | 50 (2× CMPG 16/25 parallel) |
| Kupplungsebene unten / oben | 200 / 250 |
| **Greifebene** unten / oben | **70 / 120** (alle Greifer 130 mm unter der Kupplungsebene) |
| Greiferflansch / Hals | 8 mm / **Ø 14 × 65 mm** |
| Revolver | Teilkreis R = 65, Mitte X = 305, Y = 0. Der Platz bei 180° liegt unter Pos 3. Gabeloberkante 192 |
| Teileschlitten | Oberkante 25, fährt in Y zwischen Kamera (Y = −100) und Pos 0 (Y = 0) |
| Ablage robust (Pos 1) | Rutsche 15°, Abwurfstelle 50 hoch, Wand max. 70 |
| Ablage empfindlich (Pos 2) | Rutsche 10° mit TPU-Waben, Abwurfstelle 35 hoch, Wand max. 65 |
| Stationsbreite in X | 70 (Lücke 10 mm) |
| Portal-Stützen | links X ≈ −260, rechts X = 430, Träger 740 lang, Unterkante ca. 400 |
| Grundplatte | 800 × 600 |

## Ergebnis der Prüfung (alles frei ✔)

| Nr | Situation | kleinster Abstand |
|---|---|---|
| 2 | Portal fährt bei Z oben waagerecht über das liegende Teil / Schlitten fährt unter den Greifer | 13 mm (Apfel Ø 50) |
| 3 | Fahrt mit Teil über die Wand der Ablage robust | 25 mm |
| 4 | Ablegen: Fallhöhe der Teile | 5–35 mm (Folie schwebt herunter) |
| 4 | Finger über dem Rutschenboden | 8 mm (Parallelgreifer) |
| 5 | Greiferkörper unter der Gabel beim waagerechten Einfahren | 9 mm |
| 5 | Kupplung über den abgelegten Greifern beim Drehen | 50 mm |
| 6 | Drehbereich Revolver ↔ Ablage empfindlich | 20 mm |
| 6 | Nachbargreifer im Revolver | 15 mm |
| 6 | Drehbereich ↔ rechte Portalstütze | 20 mm |
| 7 | Schwenkkreis Ø 72 an Pos 0 ↔ Ablage robust | 9 mm |
| 7 | Z-Achse und Schwenkkreis ↔ Kamera-Ringlicht | 39 mm |
| 8 | Stationen nebeneinander | 10 mm |

## Gefundene Kollisionen im bisherigen Plan und ihre Behebung

| ✘ Problem | Folge | ✔ Behebung |
|---|---|---|
| **Revolver drehte, während das Portal schon nach Pos 3 fuhr (S3)** | Ein drehender Greifer trifft den gekuppelten Greifer | S2 positioniert zuerst den Revolver, **erst dann** fährt das Portal (S3). ESP verriegelt zusätzlich. |
| **Hals nur 30 mm lang** | Beim Anheben aus der Gabel muss der Greiferkörper durch die Gabel, beim Einfahren stößt er an | **Hals 65 mm** (länger als Z-Hub + Gabel) |
| **Teile in der Ablage auf einem Haufen** | Das zweite Teil landet auf dem ersten, der Greifer drückt hinein | Ablagen als **Rutschen**, die Abwurfstelle bleibt frei |
| **Jeder Greifer anders lang** | Stationshöhen passen nicht für alle Greifer | **Einheitliche Greifebene** 130 mm unter der Kupplung |
| **Hohe Teile** (z. B. großer Apfel Ø 70) | Finger streifen das Teil beim Anfahren | Regel: Teil max. **25 mm** über dem Greifpunkt, Finger max. **12 mm** unter der Greifebene |
| **Revolver zu groß, Stütze im Drehbereich** | Greifer treffen die rechte Stütze | Revolver R = 65, Stütze bei X = 430, Träger 740 mm, Grundplatte 800 × 600 |
| **Gedruckte Festanschläge gegen DSBC-32** | 400 N drücken die Anschläge weg | X1/X2 fahren auf die **Zylinder-Endlagen**, die Stationen werden mit Langlöchern eingemessen |
| **Schlitten fuhr zurück, während Z noch hochfuhr** (V2.5 in S14) | Backen des Parallelgreifers streifen den Werkstückträger (3 mm) | V2.5 „Teil übernommen“ erst in **S15**, wenn Z oben ist |
| **Referenzfahrt beim Einschalten** | Wenn das Portal mit Greifer an Pos 3 steht, schlägt der Revolver gegen den Greifer | Referenzfahrt startet erst, wenn **Z oben und nicht (Pos 3 mit Greifer)** gilt |
| **Schrittmotor unter der Revolverscheibe** | Er läge im Bereich der hängenden Greifer | Motor **oberhalb** der Nabe |
| Motor unter Z-Bewegung | Revolver dreht weiter, wenn Z absinkt | ESP stoppt den Revolver sofort, wenn „Z oben“ wegfällt |

## Nachtrag Kupplung (aus dem CAD)

| Situation | Abstand |
|---|---|
| Kupplungsgehäuse (Z unten am Revolver) ↔ Zapfen des Nachbargreifers | 8,9 mm ✔ |
| Seitenleiste der Kupplung (+X) ↔ Revolvermotor über der Nabe | ca. 14 mm ✔ |

Voraussetzung: Die lange Seite der Kupplung (Riegel/Kolben) liegt in Y, und der Greiferwechsel läuft nur bei Schwenk 0°.

## Verriegelungen

Die Liste der Verriegelungen, die immer aktiv sind (auch im Handbetrieb), steht in [03-schrittkette.md](03-schrittkette.md#verriegelungen-gegen-kollision-immer-aktiv-auch-im-handbetrieb).

## Was beim Aufbau noch zu prüfen ist

- **Echte Teilegrößen** gegen die Regeln halten: Apfel max. Ø 50, Teile max. 25 mm über dem Greifpunkt, Greifer max. 50 mm breit.
- **Hubverdopplung:** Spiel messen, dann die Stationen genau einmessen.
- **Energiekette:** Schleife lang genug für 240 mm X und 50 mm Z, und sie darf nicht in den Revolver hängen.
