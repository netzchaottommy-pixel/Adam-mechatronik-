// ===== ADAM Greifer-Werkstatt – Konfiguration =====
#pragma once

// ---- WLAN + LOGO! ----
#define WLAN_SSID     "DEIN_WLAN"
#define WLAN_PASS     "DEIN_PASSWORT"
#define LOGO_IP       IPAddress(192, 168, 178, 50)   // feste IP der LOGO! (LOGO! Soft Comfort)
#define LOGO_PORT     502

// ---- Modbus-Adressen (0-basierte Offsets) ----
// LOGO! 8: VW0 = Holding-Register 1 (Offset 0), Big-Endian: High-Byte = VB0
#define MB_HR_CMD       0      // ESP schreibt VB0/VB1
#define MB_HR_STATUS    1      // LOGO! schreibt VB2 (High-Byte)
#define MB_IN_OFFSET    0      // I1..I16 = Discrete Inputs 1..16
#define MB_Q_OFFSET     8192   // Q1..   = Coils 8193..
#define MB_M_OFFSET     8256   // M1..   = Coils 8257..
#define NUM_STEPS       21     // M1..M21 = S0..S20

// ---- Pins (Freenove ESP32-S3-WROOM CAM) ----
#define PIN_STEP_IN1  38
#define PIN_STEP_IN2  39
#define PIN_STEP_IN3  40
#define PIN_STEP_IN4  14
#define PIN_REV_HOME  1      // Reed/Taster gegen GND
#define PIN_SERVO     47
#define PIN_LEDS      21     // WS2812-8er-Modul aus dem Kit = Kamera-Ringlicht
#define NUM_LEDS      8
#define RING_BRIGHT   180    // konstantes weißes Licht für stabile Farberkennung
#define PIN_LAMP_GREEN  3    // Signalsäule: 5-mm-LEDs aus dem Kit, je mit 220 Ω gegen GND
#define PIN_LAMP_YELLOW 45
#define PIN_LAMP_RED    46
#define PIN_SDA       41
#define PIN_SCL       42
#define PIN_BUZZER    2
#define LCD_ADDR      0x27   // ggf. 0x3F

// ---- Revolver ----
// 28BYJ-48 Halbschritt ≈ 4096 Schritte/Umdrehung, gedrucktes Getriebe 3:1, 6 Plätze
#define REV_GEAR          3
#define REV_STEPS_PER_REV (4096L * REV_GEAR)
#define REV_SLOTS         6
#define REV_STEPS_SLOT    (REV_STEPS_PER_REV / REV_SLOTS)
#define REV_HOME_OFFSET   0      // Schritte vom Referenzschalter bis Platz T1 unter dem Portal
#define REV_SPEED         700
#define REV_ACCEL         500

// ---- Teileschlitten (Servo) ----
#define SERVO_LOAD    20     // Grad: Ladeplatz unter der Kamera
#define SERVO_PICK    160    // Grad: Teileplatz (Pos 0) unter dem Portal
#define SERVO_STEP_MS 12     // langsam fahren: 1 Grad alle 12 ms

// ---- Bildauswertung ----
#define DIFF_THRESHOLD 60    // Summe |dR|+|dG|+|dB| ab der ein Pixel als „Teil“ gilt
#define MIN_AREA       0.02f // Mindestanteil geänderter Pixel = Teil liegt da
#define MAX_DISTANCE   140   // größer = unbekanntes Teil
