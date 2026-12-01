# ESP32-S3-Firmware

## Einrichten (Arduino IDE)

1. Boardverwalter: **esp32 von Espressif** installieren
2. Board: **ESP32S3 Dev Module**, PSRAM: **OPI PSRAM**, Flash: 8 MB, Partition: **Huge APP**, USB CDC On Boot: Enabled
3. Bibliotheken (Bibliotheksverwalter):
   - **modbus-esp8266** (Alexander Emelianov), läuft auch auf dem ESP32
   - **AccelStepper**
   - **ESP32Servo**
   - **Adafruit NeoPixel**
   - **LiquidCrystal I2C** (Frank de Brabander)
4. In `config.h` WLAN-Daten und die IP der LOGO! eintragen
5. Hochladen, seriellen Monitor öffnen (115200). Dort steht die Adresse des Web-HMI.

## Erster Start

1. Der Schlitten muss beim Einschalten **leer** sein. Das Hintergrundbild wird automatisch gelernt (neu lernen: „Leeren Schlitten lernen“).
2. Der Revolver fährt eine **Referenzfahrt** auf den Referenzschalter. `REV_HOME_OFFSET` so einstellen, dass danach Platz T1 genau unter dem Portal steht.
3. **Teach-in:** Jedes der 6 Teile einmal auf den Schlitten legen und im HMI die passende Klasse drücken.
4. Unter „Aktuellen Greifer setzen“ angeben, welcher Greifer gerade an der Kupplung hängt.

## Was die Firmware macht

| Aufgabe | Ablauf |
|---|---|
| Erkennung | Vergleich mit dem leeren Schlitten, mittlere Farbe + Fläche des Teils, nächste gelernte Klasse |
| Teil bereitstellen | LOGO! fordert an (V2.2) → Teil 3× stabil erkannt → Bits setzen → Servo fährt zum Teileplatz → „bereitgestellt“ |
| Revolver | LOGO! fordert Ablageplatz (V2.3) oder Zielgreifer (V2.4) → Schrittmotor fährt den kürzesten Weg → „in Position“ (V0.5). **Dreht nur, wenn I9 „Z oben“ meldet.** |
| Greiferwechsel | Bei „Wechsel fertig“ (V2.6) wird der neue Greifer als aktuell gespeichert (bleibt auch nach Neustart erhalten) |
| Signalsäule (5-mm-LEDs) | grün = Automatik, gelb = bereit / Greiferwechsel (blinkt), rot blinkend = Störung oder keine Verbindung zur LOGO! |
| Web-HMI | Start/Stopp/Quittieren, Kamerabild, Teach-in, alle E/A live |

## Hinweise

- Die Kamera arbeitet mit **fester Belichtung und festem Weißabgleich**, damit die Farben stabil bleiben. Das 8er-WS2812-Modul leuchtet dauerhaft weiß als Ringlicht.
- Die Folie ist durchsichtig und schlecht zu erkennen. Ein farbiger Werkstückträger oder ein Aufkleber löst das.
- Kommt keine Verbindung zur LOGO! zustande: Modbus-Server in LOGO! Soft Comfort aktiviert? IP richtig? LOGO! und ESP im selben Netz?
- Stimmen die Bits nicht, ist meist die Byte-Reihenfolge schuld (siehe `buildCmd()` und `st()`). Im HMI sieht man sofort, ob die Eingänge der LOGO! ankommen.
