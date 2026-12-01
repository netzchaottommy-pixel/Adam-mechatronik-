# 04 · Verdrahtung

> Arbeiten nur spannungsfrei und drucklos. Das 24-V-Netzteil hängt an 230 V. Den 230-V-Anschluss nur in einem geschlossenen Gehäuse oder Hutschienen-Verteiler auflegen.

## 24-V-Verteilung

```
230 V ──► schaltbare Steckdosenleiste (= NOT-HALT, griffbereit) ──► Netzteil 24 V DC (≥ 2,5 A)
             │ +24 V                          0 V │
             ├──► Steuerspannung +24 V (L+)   (Netzteil mit Kurzschlussschutz, keine extra Sicherung)
             │       ├─► LOGO! L1          LOGO! N  ◄─┤
             │       ├─► DM16 L+           DM16 M   ◄─┤
             │       ├─► Taster, Reedschalter, Sensoren (+)
             │       └─► +24 V Ventile ─► Relaiskontakte Q1–Q6, Klemme 1
             └────────────────────────────────────── 0 V (M) ─► Ventile (−), Sensoren (−)
```

- Die LOGO! 24RCE wird mit 24 V an **L1 / N** versorgt (sie kann AC/DC).
- **Not-Halt ohne Zukauf:** Die schaltbare Steckdosenleiste vor dem Netzteil schaltet alles ab. Weil alle Ventile monostabil sind, fährt die Anlage dann in die sichere Ruhelage: Z oben, Wechsler verriegelt. Die Luft lässt du am Kompressor ab (Schnellkupplung ziehen).
- **Ehrlicher Hinweis:** Für den Tisch zu Hause ist das in Ordnung. Sobald die Anlage auf einer Messe, beim Kunden oder vor fremden Leuten läuft, gehört ein **echter Not-Aus-Taster** dazu (ca. 12 €).
- **Verteilung +24 V / 0 V:** auf einer Lochrasterplatine aus dem Kit (verlötete Sammelschiene) oder mit Wago-/Lüsterklemmen aus dem Bestand.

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
| I1–I4 | LOGO! I1–I4 | Kit-Taster (grün Start, rot Stopp, blau Quittieren, gelb Auto/Hand) von +24 V. Die kleinen Taster vertragen die paar mA der LOGO!-Eingänge problemlos |
| I5–I8 | LOGO! I5–I8 | Reedschalter X1, X2 |
| I9–I12 | DM16 I1–I4 (= I9–I12) | Reedschalter Z, Schwenk |
| I13 | DM16 I5 | Kit-Taster in der Kupplung, wird vom Greiferflansch gedrückt (Kabel durch die Energiekette) |
| I14 | DM16 I6 | Reserve (Vakuum wird zunächst zeitbasiert geprüft) |
| I15 | DM16 I7 | Reserve |
| I16 | DM16 I8 | Kit-Taster am Ende der Schlittenführung (Teil da, Pos 0) |

**Kabel zur bewegten Z-Achse** (Reedschalter Z, Schwenk, Kupplung, Vakuum sowie die Schläuche V3–V6) in einer gedruckten **Energiekette** entlang des Portalbalkens führen.

## ESP32-S3 (Freenove ESP32-S3-WROOM CAM)

Die Kamera belegt GPIO 4–13, 15–18. Die PSRAM-Pins 35–37 und USB 19/20 sind tabu.

| Funktion | GPIO | Bauteil aus dem Kit |
|---|---|---|
| Revolver-Schrittmotor IN1 | 38 | ULN2003-Treiberplatine |
| Revolver-Schrittmotor IN2 | 39 | |
| Revolver-Schrittmotor IN3 | 40 | |
| Revolver-Schrittmotor IN4 | 14 | |
| Revolver Referenz (Taster gegen GND) | 1 | Kit-Taster, betätigt von einem Nocken am Revolver, interner Pull-up |
| Servo Teileschlitten (Signal) | 47 | SG90 |
| Kamera-Ringlicht WS2812 (DIN) | 21 | 8er-RGB-LED-Modul aus dem Kit, leuchtet konstant weiß |
| Signalsäule grün | 3 | 5-mm-LED grün + 220 Ω (Kit) gegen GND |
| Signalsäule gelb | 45 | 5-mm-LED gelb + 220 Ω (Kit) gegen GND |
| Signalsäule rot | 46 | 5-mm-LED rot + 220 Ω (Kit) gegen GND |
| LCD1602 I²C SDA | 41 | LCD1602 mit I²C-Adapter |
| LCD1602 I²C SCL | 42 | |
| Buzzer (aktiv) | 2 | über Transistor S8050 aus dem Kit |

**Stromversorgung ESP-Seite:** ESP32 über USB (5-V-Steckernetzteil). **Servo, Schrittmotor und LEDs** an ein zweites 5-V-USB-Netzteil (≥ 2 A), GND mit dem ESP verbinden. Sonst bricht beim Anlaufen die Spannung ein und der ESP startet neu.

Zwischen ESP32 und LOGO! gibt es **keine Drähte**, nur WLAN/LAN. Die 24-V- und die 5-V-Welt bleiben dadurch sauber getrennt.
