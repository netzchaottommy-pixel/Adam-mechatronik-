# 04 · Verdrahtung

> Arbeiten nur spannungsfrei und drucklos. Das 24-V-Netzteil hängt an 230 V. Den 230-V-Anschluss nur in einem geschlossenen Gehäuse oder Hutschienen-Verteiler auflegen.

## 24-V-Verteilung

```
230 V ──► Netzteil 24 V DC (≥ 2,5 A)
             │ +24 V                          0 V │
             ├──► F1 Sicherung 2 A ─► Steuerspannung +24 V (L+)
             │       ├─► LOGO! L1          LOGO! N  ◄─┤
             │       ├─► DM16 L+           DM16 M   ◄─┤
             │       ├─► Taster, Reedschalter, Sensoren (+)
             │       └─► Not-Aus (2 Öffner)
             │              ├─ Kanal 1 ─► +24 V Ventile (L+V) ─► Relaiskontakte Q1–Q6, Klemme 1
             │              └─ Kanal 2 ─► I15 „Not-Aus OK“
             └────────────────────────────────────── 0 V (M) ─► Ventile (−), Sensoren (−)
```

- Die LOGO! 24RCE wird mit 24 V an **L1 / N** versorgt (sie kann AC/DC).
- **Not-Aus** schaltet die **Lastspannung der Ventile** ab. Die LOGO! bleibt an, damit sie die Störung anzeigt. Zusätzlich lässt das Handventil die Luft ab.

## Ventile (Festo VAVE-L1 mit Kabel)

Jedes Ventil hat sein eigenes Kabel. Die Adernbelegung (+ / −) steht auf dem Beipackzettel der VAVE-L1-1K8-LR. Bitte vor dem Anklemmen nachsehen. Die Spulen haben meist eine Schutzbeschaltung mit LED. Sie sind dann **gepolt**, + und − also nicht vertauschen.

| Ventil | + an | − an |
|---|---|---|
| V1 | LOGO! Q1 Klemme 2 | 0 V |
| V2 | LOGO! Q2 Klemme 2 | 0 V |
| V3 | LOGO! Q3 Klemme 2 | 0 V |
| V4 | LOGO! Q4 Klemme 2 | 0 V |
| V5 | DM16 Q5 Klemme 2 | 0 V |
| V6 | DM16 Q6 Klemme 2 | 0 V |

Klemme 1 aller Relaisausgänge: **+24 V Ventile** (hinter dem Not-Aus), als Brücke von Ausgang zu Ausgang.

## Sensoren

**Reedschalter 3-Draht PNP** (z. B. Festo SMT-8M): braun = +24 V, blau = 0 V, schwarz = Eingang.
**Reedschalter 2-Draht** (z. B. Festo SME-8): eine Ader an +24 V, die andere an den Eingang (die LED im Schalter verträgt das).

| Eingang | Klemme | Anschluss |
|---|---|---|
| I1–I4 | LOGO! I1–I4 | Taster/Schalter von +24 V |
| I5–I8 | LOGO! I5–I8 | Reedschalter X1, X2 |
| I9–I12 | DM16 I1–I4 (= I9–I12) | Reedschalter Z, Schwenk |
| I13 | DM16 I5 | Reedschalter Kupplung (Schleppkabel zur Z-Achse) |
| I14 | DM16 I6 | Vakuumschalter (Federkontakte in der Kupplung) |
| I15 | DM16 I7 | Not-Aus Kanal 2 |
| I16 | DM16 I8 | Endschalter Teileschlitten Pos 0 |

**Kabel zur bewegten Z-Achse** (Reedschalter Z, Schwenk, Kupplung, Vakuum sowie die Schläuche V3–V6) in einer gedruckten **Energiekette** entlang des Portalbalkens führen.

## ESP32-S3 (Freenove ESP32-S3-WROOM CAM)

Die Kamera belegt GPIO 4–13, 15–18. Die PSRAM-Pins 35–37 und USB 19/20 sind tabu.

| Funktion | GPIO | Bauteil aus dem Kit |
|---|---|---|
| Revolver-Schrittmotor IN1 | 38 | ULN2003-Treiberplatine |
| Revolver-Schrittmotor IN2 | 39 | |
| Revolver-Schrittmotor IN3 | 40 | |
| Revolver-Schrittmotor IN4 | 14 | |
| Revolver Referenz (Reed/Taster gegen GND) | 1 | Taster oder Reedschalter, interner Pull-up |
| Servo Teileschlitten (Signal) | 47 | SG90 |
| Signalsäule WS2812 (DIN) | 21 | 8er-RGB-LED-Modul |
| Kamera-Ringlicht WS2812 | an DOUT des 8er-Moduls | WS2812-Ring 12 LEDs (E02), in Reihe hinter der Signalsäule |
| LCD1602 I²C SDA | 41 | LCD1602 mit I²C-Adapter |
| LCD1602 I²C SCL | 42 | |
| Buzzer (aktiv) | 2 | über Transistor S8050 aus dem Kit |

**Stromversorgung ESP-Seite:** ESP32 über USB (5-V-Steckernetzteil). **Servo, Schrittmotor und LEDs** an ein zweites 5-V-USB-Netzteil (≥ 2 A), GND mit dem ESP verbinden. Sonst bricht beim Anlaufen die Spannung ein und der ESP startet neu.

Zwischen ESP32 und LOGO! gibt es **keine Drähte**, nur WLAN/LAN. Die 24-V- und die 5-V-Welt bleiben dadurch sauber getrennt.
