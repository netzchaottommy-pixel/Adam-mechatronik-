// ===================================================================
//  ADAM Greifer-Werkstatt – ESP32-S3 (Freenove ESP32-S3-WROOM CAM)
//  Kamera mit Teach-in + Ringlicht, Greifer-Revolver, Teileschlitten, Signalsäule,
//  LCD, Web-HMI und Modbus-TCP-Kopplung zur Siemens LOGO! 8
//
//  Arduino IDE: Board "ESP32S3 Dev Module", PSRAM "OPI PSRAM",
//  Flash 8 MB, Partition "Huge APP"
//  Bibliotheken: modbus-esp8266 (emelianov), AccelStepper,
//  ESP32Servo, Adafruit NeoPixel, LiquidCrystal I2C
// ===================================================================
#include <WiFi.h>
#include <WebServer.h>
#include <Preferences.h>
#include <Wire.h>
#include "esp_camera.h"
#include "img_converters.h"
#include <ModbusIP_ESP8266.h>
#include <AccelStepper.h>
#include <ESP32Servo.h>
#include <Adafruit_NeoPixel.h>
#include <LiquidCrystal_I2C.h>
#include "config.h"
#include "webpage.h"

// ---------------- Teileklassen ----------------
struct PartClass { const char* name; uint8_t tool; bool sensitive; bool swivel; };
const PartClass CLASSES[6] = {
  {"Blechplatte",   0, false, true },
  {"Apfel",         1, true,  false},
  {"Ei",            2, true,  false},
  {"Holzklotz",     3, false, false},
  {"Folie",         4, true,  false},
  {"Gehaeusedeckel",5, false, true },
};
const char* TOOL_NAMES[6] = {"T1 Vakuum", "T2 Fin-Ray", "T3 Soft", "T4 Parallel", "T5 Bernoulli", "T6 Mehrfach"};
struct Features { float r, g, b, area; bool taught; };
Features taught[6];

// ---------------- Objekte ----------------
ModbusIP mb;
WebServer server(80);
Preferences prefs;
AccelStepper stepper(AccelStepper::HALF4WIRE, PIN_STEP_IN1, PIN_STEP_IN3, PIN_STEP_IN2, PIN_STEP_IN4);
Servo trayServo;
Adafruit_NeoPixel leds(NUM_LEDS, PIN_LEDS, NEO_GRB + NEO_KHZ800);
LiquidCrystal_I2C lcd(LCD_ADDR, 16, 2);

// ---------------- Zustand ----------------
uint16_t hrCmd = 0, hrStatus = 0;
bool inputs[16], outputs[6], steps[NUM_STEPS];
bool mbOk = false;
uint32_t lastMbReply = 0;

// Befehlsbits ESP -> LOGO
bool bErkannt = false, bBereit = false, bWechsel = false, bZiel = false, bSchwenk = false, bRevOk = false, bLife = false, bEspErr = false;
bool bVakuum = false;
uint32_t pulseStart = 0, pulseStop = 0, pulseAck = 0;

// Teil / Greifer
int curTool = 0;           // aktuell gekuppelter Greifer (0..5)
int needTool = -1, curClass = -1;
float lastDist = 0, lastArea = 0;
Features live = {0, 0, 0, 0, false};

// Schlitten
enum TrayState { TRAY_LOAD, TRAY_TO_PICK, TRAY_AT_PICK, TRAY_TO_LOAD };
TrayState tray = TRAY_LOAD;
int servoPos = SERVO_LOAD, servoTarget = SERVO_LOAD;
uint32_t servoTick = 0;
int stableCount = 0;

// Revolver
bool homed = false, homing = false, homingPending = false;
int revTargetSlot = -1;

// Hintergrundbild (leerer Schlitten)
uint16_t* bgFrame = nullptr;
bool bgValid = false;
const int FW = 160, FH = 120;

// ---------------- LOGO!-Statusbits ----------------
inline bool st(int bit) { return hrStatus & (1 << (8 + bit)); }   // V2.x im High-Byte
#define S_AUTO    st(0)
#define S_ERR     st(1)
#define S_REQ     st(2)
#define S_REV_OLD st(3)
#define S_REV_NEW st(4)
#define S_TAKEN   st(5)
#define S_CHANGED st(6)

// ===================================================================
//  Kamera
// ===================================================================
bool initCamera() {
  camera_config_t c = {};
  c.ledc_channel = LEDC_CHANNEL_0; c.ledc_timer = LEDC_TIMER_0;
  c.pin_d0 = 11; c.pin_d1 = 9; c.pin_d2 = 8; c.pin_d3 = 10; c.pin_d4 = 12; c.pin_d5 = 18; c.pin_d6 = 17; c.pin_d7 = 16;
  c.pin_xclk = 15; c.pin_pclk = 13; c.pin_vsync = 6; c.pin_href = 7;
  c.pin_sccb_sda = 4; c.pin_sccb_scl = 5; c.pin_pwdn = -1; c.pin_reset = -1;
  c.xclk_freq_hz = 20000000;
  c.pixel_format = PIXFORMAT_RGB565;
  c.frame_size = FRAMESIZE_QQVGA;          // 160x120 reicht für Farbe + Fläche
  c.fb_count = 1; c.fb_location = CAMERA_FB_IN_PSRAM; c.grab_mode = CAMERA_GRAB_LATEST;
  if (esp_camera_init(&c) != ESP_OK) return false;
  sensor_t* s = esp_camera_sensor_get();
  s->set_whitebal(s, 0);                   // feste Farben für die Erkennung
  s->set_gain_ctrl(s, 0); s->set_exposure_ctrl(s, 0); s->set_aec_value(s, 300);
  return true;
}

inline void px(const uint8_t* buf, int i, int& r, int& g, int& b) {
  uint16_t p = (buf[2 * i] << 8) | buf[2 * i + 1];
  r = ((p >> 11) & 0x1F) << 3; g = ((p >> 5) & 0x3F) << 2; b = (p & 0x1F) << 3;
}

bool captureBackground() {
  camera_fb_t* fb = esp_camera_fb_get();
  if (!fb) return false;
  if (!bgFrame) bgFrame = (uint16_t*)ps_malloc(FW * FH * 2);
  memcpy(bgFrame, fb->buf, FW * FH * 2);
  esp_camera_fb_return(fb);
  bgValid = true;
  return true;
}

// Merkmale: mittlere Farbe der geänderten Pixel + Flächenanteil
bool measure(Features& f) {
  if (!bgValid) return false;
  camera_fb_t* fb = esp_camera_fb_get();
  if (!fb) return false;
  const uint8_t* bg = (const uint8_t*)bgFrame;
  long sr = 0, sg = 0, sb = 0, n = 0, total = 0;
  for (int y = FH / 6; y < FH * 5 / 6; y++)
    for (int x = FW / 6; x < FW * 5 / 6; x++) {
      int i = y * FW + x, r, g, b, r0, g0, b0;
      px(fb->buf, i, r, g, b); px(bg, i, r0, g0, b0);
      total++;
      if (abs(r - r0) + abs(g - g0) + abs(b - b0) > DIFF_THRESHOLD) { sr += r; sg += g; sb += b; n++; }
    }
  esp_camera_fb_return(fb);
  f.area = (float)n / total;
  if (n > 0) { f.r = (float)sr / n; f.g = (float)sg / n; f.b = (float)sb / n; }
  return true;
}

int classify(const Features& f, float& best) {
  int idx = -1; best = 1e9;
  for (int k = 0; k < 6; k++) {
    if (!taught[k].taught) continue;
    float d = fabs(f.r - taught[k].r) + fabs(f.g - taught[k].g) + fabs(f.b - taught[k].b) + fabs(f.area - taught[k].area) * 300;
    if (d < best) { best = d; idx = k; }
  }
  return (best <= MAX_DISTANCE) ? idx : -1;
}

void loadTeach() {
  prefs.begin("greifer", true);
  for (int k = 0; k < 6; k++) {
    char key[6]; snprintf(key, sizeof key, "c%d", k);
    taught[k].taught = prefs.getBytes(key, &taught[k], sizeof(Features)) == sizeof(Features);
  }
  curTool = prefs.getInt("tool", 0);
  prefs.end();
}

void saveTeach(int k) {
  taught[k] = live; taught[k].taught = true;
  prefs.begin("greifer", false);
  char key[6]; snprintf(key, sizeof key, "c%d", k);
  prefs.putBytes(key, &taught[k], sizeof(Features));
  prefs.end();
}

void saveTool() { prefs.begin("greifer", false); prefs.putInt("tool", curTool); prefs.end(); }

// ===================================================================
//  Modbus
// ===================================================================
bool onReply(Modbus::ResultCode ev, uint16_t, void*) {
  if (ev == Modbus::EX_SUCCESS) { lastMbReply = millis(); mbOk = true; }
  return true;
}

uint16_t buildCmd() {
  uint32_t now = millis();
  uint16_t v = 0;
  auto setHi = [&](int bit, bool on) { if (on) v |= 1 << (8 + bit); };   // VB0 = High-Byte
  auto setLo = [&](int bit, bool on) { if (on) v |= 1 << bit; };         // VB1 = Low-Byte
  setHi(0, bErkannt); setHi(1, bBereit); setHi(2, bWechsel); setHi(3, bZiel);
  setHi(4, bSchwenk); setHi(5, bRevOk); setHi(6, bLife); setHi(7, bEspErr);
  setLo(0, now - pulseStart < 600); setLo(1, now - pulseStop < 600); setLo(2, now - pulseAck < 600);
  setLo(3, bVakuum);
  return v;
}

void modbusCycle() {
  static uint32_t tFast = 0, tSlow = 0, tLife = 0;
  uint32_t now = millis();
  if (now - tLife > 500) { tLife = now; bLife = !bLife; }
  if (!mb.isConnected(LOGO_IP)) { mb.connect(LOGO_IP, LOGO_PORT); mbOk = false; return; }
  if (now - tFast > 100) {
    tFast = now;
    hrCmd = buildCmd();
    mb.writeHreg(LOGO_IP, MB_HR_CMD, hrCmd, onReply);
    mb.readHreg(LOGO_IP, MB_HR_STATUS, &hrStatus, 1, onReply);
    mb.readIsts(LOGO_IP, MB_IN_OFFSET, inputs, 16, onReply);
  }
  if (now - tSlow > 400) {
    tSlow = now;
    mb.readCoil(LOGO_IP, MB_Q_OFFSET, outputs, 6, onReply);
    mb.readCoil(LOGO_IP, MB_M_OFFSET, steps, NUM_STEPS, onReply);
  }
  if (now - lastMbReply > 2000) mbOk = false;
}

int activeStep() { for (int i = 0; i < NUM_STEPS; i++) if (steps[i]) return i; return -1; }

// ===================================================================
//  Revolver
// ===================================================================
// Referenzfahrt wird nur vorgemerkt und startet erst, wenn Drehen sicher ist
void startHoming() { homingPending = true; homed = false; }

// Drehen erlaubt: Z oben (I9) und NICHT (Portal an Pos 3 mit gekuppeltem Greifer)
bool revolverFree() {
  bool zOben = inputs[8], anPos3 = inputs[5] && inputs[7], gekuppelt = inputs[12];
  return mbOk && zOben && !(anPos3 && gekuppelt);
}

void revolverTask() {
  if (homingPending && revolverFree()) {
    homingPending = false; homing = true;
    stepper.setMaxSpeed(REV_SPEED / 2); stepper.move(-REV_STEPS_PER_REV * 1.2);
  }
  if ((homing || stepper.distanceToGo() != 0) && !inputs[8]) { stepper.stop(); }   // Z nicht oben -> sofort anhalten
  if (homing) {
    if (digitalRead(PIN_REV_HOME) == LOW) {
      stepper.setCurrentPosition(-REV_HOME_OFFSET);
      stepper.setMaxSpeed(REV_SPEED);
      stepper.moveTo(0);
      homing = false; homed = true;
    } else if (stepper.distanceToGo() == 0) { homing = false; bEspErr = true; }   // Referenz nicht gefunden
    stepper.run();
    return;
  }
  // Anforderung von der LOGO!: Ablageplatz des aktuellen oder Platz des benötigten Greifers
  int want = -1;
  if (S_REV_OLD) want = curTool;
  else if (S_REV_NEW && needTool >= 0) want = needTool;
  // Die LOGO! fordert nur in S2 (Portal steht nicht an Pos 3) und S7 (an Pos 3 ohne Greifer) an.
  // Zusätzlich prüft der ESP selbst: Z oben und nicht (Pos 3 mit gekuppeltem Greifer).
  if (want >= 0 && homed && revolverFree() && want != revTargetSlot) {
    revTargetSlot = want;
    long target = (long)want * REV_STEPS_SLOT;
    long cur = stepper.currentPosition();
    long diff = (target - cur) % REV_STEPS_PER_REV;     // kürzester Weg
    if (diff > REV_STEPS_PER_REV / 2) diff -= REV_STEPS_PER_REV;
    if (diff < -REV_STEPS_PER_REV / 2) diff += REV_STEPS_PER_REV;
    stepper.move(diff);
  }
  if (want < 0) revTargetSlot = -1;
  bRevOk = (want >= 0 && want == revTargetSlot && stepper.distanceToGo() == 0);
  stepper.run();
}

// ===================================================================
//  Teileschlitten + Erkennung
// ===================================================================
void servoTask() {
  if (millis() - servoTick < SERVO_STEP_MS) return;
  servoTick = millis();
  if (servoPos < servoTarget) servoPos++; else if (servoPos > servoTarget) servoPos--;
  trayServo.write(servoPos);
}

void trayTask() {
  static uint32_t tMeasure = 0;
  switch (tray) {
    case TRAY_LOAD:
      bBereit = false;
      if (millis() - tMeasure > 300) {
        tMeasure = millis();
        if (measure(live)) {
          lastArea = live.area;
          if (live.area > MIN_AREA) {
            int k = classify(live, lastDist);
            if (k >= 0 && k == curClass) stableCount++; else stableCount = 0;
            curClass = k;
          } else { curClass = -1; stableCount = 0; }
        }
      }
      // Teil stabil erkannt und LOGO! fordert an -> Daten setzen und Schlitten vorfahren
      if (S_REQ && curClass >= 0 && stableCount >= 3) {
        const PartClass& p = CLASSES[curClass];
        needTool = p.tool; bWechsel = (needTool != curTool);
        bZiel = p.sensitive; bSchwenk = p.swivel; bVakuum = (needTool == 0 || needTool == 5);
        bErkannt = true;
        tray = TRAY_TO_PICK; servoTarget = SERVO_PICK;
      }
      break;
    case TRAY_TO_PICK:
      if (servoPos == SERVO_PICK) { tray = TRAY_AT_PICK; bBereit = true; }
      break;
    case TRAY_AT_PICK:
      if (S_TAKEN) { bErkannt = false; bBereit = false; tray = TRAY_TO_LOAD; servoTarget = SERVO_LOAD; }
      break;
    case TRAY_TO_LOAD:
      if (servoPos == SERVO_LOAD) { tray = TRAY_LOAD; curClass = -1; stableCount = 0; }
      break;
  }
  // Greiferwechsel abgeschlossen -> neuen Greifer merken (Flanke)
  static bool lastChanged = false;
  if (S_CHANGED && !lastChanged && needTool >= 0) { curTool = needTool; bWechsel = false; saveTool(); }
  lastChanged = S_CHANGED;
}

// ===================================================================
//  Signalsäule, LCD, Buzzer
// ===================================================================
void towerTask() {
  static uint32_t t = 0;
  if (millis() - t < 100) return;
  t = millis();
  bool blink = (millis() / 250) % 2;
  bool err = S_ERR || !mbOk || bEspErr;
  bool change = S_REV_OLD || S_REV_NEW || (activeStep() >= 3 && activeStep() <= 10);
  bool g = S_AUTO && !err && !change, y = (!S_AUTO && !err) || (change && blink), r = err && blink;
  digitalWrite(PIN_LAMP_GREEN, g);
  digitalWrite(PIN_LAMP_YELLOW, y);
  digitalWrite(PIN_LAMP_RED, r);
  digitalWrite(PIN_BUZZER, err && blink && S_ERR);
}

void lcdTask() {
  static uint32_t t = 0;
  if (millis() - t < 500) return;
  t = millis();
  char l1[17], l2[17];
  int s = activeStep();
  snprintf(l1, sizeof l1, "%-4s S%-2d %s", mbOk ? (S_AUTO ? "AUTO" : "BEREIT") : "MB?", s < 0 ? 0 : s, S_ERR ? "STOER" : "    ");
  snprintf(l2, sizeof l2, "%-16s", curClass >= 0 ? CLASSES[curClass].name : TOOL_NAMES[curTool]);
  lcd.setCursor(0, 0); lcd.print(l1);
  lcd.setCursor(0, 1); lcd.print(l2);
}

// ===================================================================
//  Web-HMI
// ===================================================================
void handleStatus() {
  String j = "{";
  j += "\"mb\":" + String(mbOk) + ",\"auto\":" + String(S_AUTO) + ",\"err\":" + String(S_ERR || bEspErr);
  j += ",\"step\":" + String(activeStep());
  j += ",\"tool\":" + String(curTool) + ",\"need\":" + String(needTool) + ",\"cls\":" + String(curClass);
  j += ",\"dist\":" + String(lastDist, 0) + ",\"area\":" + String(lastArea, 3);
  j += ",\"tray\":" + String((int)tray) + ",\"homed\":" + String(homed) + ",\"bg\":" + String(bgValid);
  j += ",\"rgb\":[" + String(live.r, 0) + "," + String(live.g, 0) + "," + String(live.b, 0) + "]";
  j += ",\"taught\":["; for (int k = 0; k < 6; k++) { j += String(taught[k].taught); if (k < 5) j += ","; } j += "]";
  j += ",\"I\":["; for (int i = 0; i < 16; i++) { j += String(inputs[i]); if (i < 15) j += ","; } j += "]";
  j += ",\"Q\":["; for (int i = 0; i < 6; i++) { j += String(outputs[i]); if (i < 5) j += ","; } j += "]";
  j += "}";
  server.send(200, "application/json", j);
}

void handleCmd() {
  String c = server.arg("c");
  if (c == "start") pulseStart = millis();
  else if (c == "stop") pulseStop = millis();
  else if (c == "ack") { pulseAck = millis(); bEspErr = false; }
  else if (c == "bg") captureBackground();
  else if (c == "home") startHoming();
  else if (c == "teach") { int k = server.arg("k").toInt(); if (k >= 0 && k < 6 && live.area > MIN_AREA) saveTeach(k); }
  else if (c == "tool") { int k = server.arg("k").toInt(); if (k >= 0 && k < 6) { curTool = k; saveTool(); } }
  server.send(200, "text/plain", "ok");
}

void handleSnap() {
  camera_fb_t* fb = esp_camera_fb_get();
  if (!fb) { server.send(503, "text/plain", "Kamera"); return; }
  uint8_t* jpg = nullptr; size_t len = 0;
  bool ok = frame2jpg(fb, 70, &jpg, &len);
  esp_camera_fb_return(fb);
  if (!ok) { server.send(500, "text/plain", "JPEG"); return; }
  server.sendHeader("Cache-Control", "no-store");
  server.send_P(200, "image/jpeg", (const char*)jpg, len);
  free(jpg);
}

// ===================================================================
//  Setup / Loop
// ===================================================================
void setup() {
  Serial.begin(115200);
  pinMode(PIN_REV_HOME, INPUT_PULLUP);
  pinMode(PIN_BUZZER, OUTPUT);
  pinMode(PIN_LAMP_GREEN, OUTPUT); pinMode(PIN_LAMP_YELLOW, OUTPUT); pinMode(PIN_LAMP_RED, OUTPUT);
  leds.begin();
  for (int i = 0; i < NUM_LEDS; i++) leds.setPixelColor(i, leds.Color(RING_BRIGHT, RING_BRIGHT, RING_BRIGHT));
  leds.show();   // Ringlicht dauerhaft an, damit Hintergrund und Teile gleich beleuchtet sind
  Wire.begin(PIN_SDA, PIN_SCL);
  lcd.init(); lcd.backlight(); lcd.print("ADAM Greifer"); lcd.setCursor(0, 1); lcd.print("Start ...");
  trayServo.attach(PIN_SERVO); trayServo.write(SERVO_LOAD);
  stepper.setMaxSpeed(REV_SPEED); stepper.setAcceleration(REV_ACCEL);
  loadTeach();
  if (!initCamera()) { bEspErr = true; Serial.println("Kamera-Fehler"); }

  WiFi.mode(WIFI_STA); WiFi.setSleep(false);
  WiFi.begin(WLAN_SSID, WLAN_PASS);
  while (WiFi.status() != WL_CONNECTED) { delay(300); Serial.print('.'); }
  Serial.printf("\nHMI: http://%s\n", WiFi.localIP().toString().c_str());
  lcd.clear(); lcd.print(WiFi.localIP());

  mb.client();
  server.on("/", [] { server.send_P(200, "text/html", PAGE); });
  server.on("/status", handleStatus);
  server.on("/cmd", handleCmd);
  server.on("/snap", handleSnap);
  server.begin();

  delay(1500);
  captureBackground();       // Schlitten muss beim Start leer sein
  startHoming();
}

void loop() {
  mb.task();
  modbusCycle();
  revolverTask();
  servoTask();
  trayTask();
  towerTask();
  lcdTask();
  server.handleClient();
}
