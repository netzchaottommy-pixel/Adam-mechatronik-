# 01 · Eingänge & Ausgänge

LOGO! 8 24RCE (Grundgerät): I1–I8, Q1–Q4 (Relais 10 A)
DM16 24R (Erweiterung): I9–I16, Q5–Q12 (Relais 5 A)

## Ausgänge (Ventile)

| Ausgang | Ventil | Funktion | Bestromt | Stromlos (Ruhelage) |
|---|---|---|---|---|
| Q1 | V1 | Portal X1 (Hub 80 mm) | X1 fährt aus | X1 hinten |
| Q2 | V2 | Portal X2 (Hub 160 mm) | X2 fährt aus | X2 hinten |
| Q3 | V3 | Z-Achse | Z senkt | **Z oben** |
| Q4 | V4 | Werkzeugwechsler | **entriegelt** | **verriegelt** (Greifer bleibt sicher dran) |
| Q5 | V5 | Greifen (Luftkanal zum Greifer) | Greifer greift / saugt | Greifer offen |
| Q6 | V6 | Schwenkeinheit | 90° | 0° |
| Q7–Q12 | – | Reserve | | |

Alle Ventile sind monostabil. Bei Not-Aus oder Stromausfall fallen alle ab, und die Anlage geht in eine sichere Lage: Z fährt hoch, der Wechsler bleibt verriegelt. **Einzige Ausnahme:** Ein Teil am Vakuum- oder Bernoulli-Greifer fällt ab. Bei Teilen dieser Größe ist das vertretbar.

## Eingänge

| Eingang | Gerät | Signal | Typ |
|---|---|---|---|
| I1 | LOGO! | Taster **Start** | Schließer (Kit-Taster) |
| I2 | LOGO! | Taster **Stopp** | Schließer (Kit-Taster) |
| I3 | LOGO! | Taster **Quittieren** | Schließer (Kit-Taster) |
| I4 | LOGO! | Taster **Automatik/Hand umschalten** (Stromstoßrelais in der LOGO!) | Schließer |
| I5 | LOGO! | X1 hinten | Reedschalter |
| I6 | LOGO! | X1 vorn | Reedschalter |
| I7 | LOGO! | X2 hinten | Reedschalter |
| I8 | LOGO! | X2 vorn | Reedschalter |
| I9 | DM16 | Z oben | Reedschalter |
| I10 | DM16 | Z unten | Reedschalter |
| I11 | DM16 | Schwenk 0° | Reedschalter |
| I12 | DM16 | Schwenk 90° | Reedschalter |
| I13 | DM16 | **Greifer gekuppelt** | Kit-Taster in der Kupplung, vom Greiferflansch betätigt |
| I14 | DM16 | Reserve (später: Vakuumschalter) | |
| I15 | DM16 | Reserve (später: echter Not-Aus) | |
| I16 | DM16 | **Teil da** (Schlitten an Pos 0) | Kit-Taster als Endschalter |

Der Referenzpunkt des Revolvers geht direkt an den ESP32 (GPIO 1). Die LOGO! bekommt „Revolver in Position“ per Modbus.

## Datenaustausch LOGO! ⇄ ESP32 (Modbus TCP)

Die LOGO! ist **Modbus-TCP-Server** (Port 502). Der ESP32 ist Client und verbindet sich per WLAN über den Router mit der LOGO!. Die LOGO! hängt per LAN-Kabel am Router.

Der Austausch läuft über den **VM-Bereich** (V-Speicher) der LOGO!. In der LOGO! werden die Werte mit **Netzwerkeingängen (NI)** gelesen und mit **Netzwerkausgängen (NQ)** geschrieben.

Zuordnung: Holding-Register *n* = VW(2·(n−1)). Siemens speichert Big-Endian, **das High-Byte eines Registers ist also das niedrigere VB**.
Beispiel: Register 1 (Offset 0) = VB0 (High-Byte) + VB1 (Low-Byte), also V0.0 = Bit 8 und V1.0 = Bit 0.

### ESP32 → LOGO! (ESP schreibt VB0/VB1 = Holding-Register 1)

| Bit | Bedeutung |
|---|---|
| V0.0 | Teil erkannt (Klassifizierung gültig) |
| V0.1 | Teil bereitgestellt (Schlitten an Pos 0) |
| V0.2 | **Greiferwechsel nötig** (benötigter ≠ aktueller Greifer) |
| V0.3 | Ziel = Ablage empfindlich (0 = robust) |
| V0.4 | Schwenken 90° nötig |
| V0.5 | **Revolver in Position** (angeforderter Platz erreicht) |
| V0.6 | Lebensbit (wechselt alle 500 ms) |
| V0.7 | Kamera-/ESP-Störung |
| V1.0 | HMI Start |
| V1.1 | HMI Stopp |
| V1.2 | HMI Quittieren |

### LOGO! → ESP32 (LOGO! schreibt VB2 = Holding-Register 2, High-Byte)

| Bit | Bedeutung |
|---|---|
| V2.0 | Automatik aktiv |
| V2.1 | Störung |
| V2.2 | **Neues Teil anfordern** |
| V2.3 | **Revolver → Ablageplatz** des aktuellen Greifers |
| V2.4 | **Revolver → Platz des benötigten Greifers** |
| V2.5 | Teil übernommen (Schlitten darf zurück) |
| V2.6 | Greiferwechsel abgeschlossen (ESP übernimmt neuen Greifer als „aktuell“) |
| V2.7 | Lebensbit-Echo |

**Prinzip:** Die LOGO! arbeitet nur mit Bits. Alles mit Zahlen (welcher Greifer, welcher Revolverplatz, welche Teileklasse) rechnet der ESP32. So bleibt das LOGO!-Programm schlank.

Zusätzlich liest der ESP32 für das Web-HMI direkt mit:
- Eingänge I1–I16 (Discrete Inputs, Offset 0–15)
- Ausgänge Q1–Q6 (Coils ab Offset 8192)
- Schrittmerker M1–M21 (Coils ab Offset 8256)

Die Adresszuordnung bitte in LOGO! Soft Comfort unter *Werkzeuge → Ethernet-Verbindungen → Modbus-Server* gegenprüfen. Sie ist in der Firmware zentral als Konstante hinterlegt.
