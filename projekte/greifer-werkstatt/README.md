# ADAM Greifer-Werkstatt

Pneumatisches Portal mit **automatischem Greiferwechsel**. Die Kamera erkennt das Teil, das Portal holt sich den passenden gedruckten Greifer aus einem Revolver, greift das Teil und legt es in die richtige Ablage.

- **Steuerung:** Siemens LOGO! 8 24RCE + DM16 24R (Ablauf, Endlagen, Sicherheit)
- **Pneumatik:** 6× Festo VUVG 5/2 monostabil auf VAVE-L1-Anschlussplatten
- **Sensorik/Antriebe:** Freenove ESP32-S3 (Kamera, Revolver, Teileschlitten, Signalsäule, Web-HMI)
- **Mechanik:** Bambu Lab P2S, PLA und TPU

3D-Modell zum Anschauen: [`modell/greifer-werkstatt-3d.html`](modell/greifer-werkstatt-3d.html) (im Browser öffnen)

## Dokumente

| Nr | Dokument | Inhalt |
|---|---|---|
| 01 | [Eingänge & Ausgänge](docs/01-eingaenge-ausgaenge.md) | E/A-Liste LOGO! + DM16, Modbus-Austausch mit dem ESP32 |
| 02 | [Pneumatik](docs/02-pneumatik.md) | Ventilbelegung, Ruhelagen, Schnellkupplung, Greifer-Luftkanal |
| 03 | [Schrittkette](docs/03-schrittkette.md) | Ablauf S0–S20, Weiterschaltbedingungen, Überwachungen |
| 04 | [Verdrahtung](docs/04-verdrahtung.md) | 24-V-Verteilung, Not-Aus, Ventile, Sensoren, ESP32-Pins |
| 05 | [LOGO!-Programm](docs/05-logo-programm.md) | Umsetzung in LOGO! Soft Comfort, Merker, Modbus-Einstellungen |
| 06 | [Druckteile](docs/06-druckteile.md) | 81 Druckteile P01–P98 mit Menge, Profil, Zubehör und Druckreihenfolge |
| 07 | [Stückliste](docs/07-stueckliste.md) | Komplette Stückliste zum Abhaken, **Null-Euro-Variante** (alles aus Bestand, Kit, Drucker, Restholz) |
| 08 | [Inbetriebnahme](docs/08-inbetriebnahme.md) | Reihenfolge vom ersten Zylinder bis zum Automatikbetrieb |
| 09 | [Maße CMPG 16/25](docs/09-masse-cmpg16-25.md) | Datenblattmaße der Führungszylinder für die Adapterteile |
| 10 | [Kollisionsprüfung](docs/10-kollisionspruefung.md) | Alle Positionen nachgerechnet, gefundene Kollisionen und Behebung, Prüfskript in werkzeug/ |
| 11 | [Schnellkupplung](docs/11-kupplung.md) | ✔ CAD fertig (STEP/STL), Druck, Montage, Handtest |
| – | [ESP32-Firmware](firmware/greifer_esp32/) | Kamera mit Teach-in, Revolver, Schlitten, Signalsäule, Web-HMI, Modbus TCP |

## Aufbau in Kürze

```
                Portal (binär positioniert)
   Pos 0            Pos 1            Pos 2            Pos 3
   Teileplatz       Ablage robust    Ablage           Greifer-Revolver
   + Kamera                          empfindlich      (6 Greifer)
     │                │                │                │
   X1 = DSBC-32-80 (80 mm),  X2 = DSBC-32-80 + Hubverdopplung (160 mm)
   Pos = X1 + X2  →  0 / 80 / 160 / 240 mm
```

## Greifer-Bibliothek (alles gedruckt)

| Platz | Greifer | Wirkprinzip | Beispielteil |
|---|---|---|---|
| T1 | Vakuum-Sauger | Venturi-Düse im Greifer, TPU-Saugnapf | Blechplatte |
| T2 | Fin-Ray-Finger | Mini-Zylinder schließt TPU-Finger | Apfel |
| T3 | Soft-Greifer | 3 PneuNet-Finger aus TPU krümmen sich | Ei |
| T4 | Parallelgreifer | Mini-Zylinder + Keilhaken, 2 Backen | Holzklotz |
| T5 | Bernoulli-Greifer | Luftpolster, berührungslos | Folie, Papier |
| T6 | Mehrfach-Sauger | 4 Saugnäpfe an einer Venturi-Düse | Gehäusedeckel |

**Ein Luftkanal für alle:** Die Schnellkupplung führt genau eine Druckluftleitung (von V5) zum Greifer. Jeder Greifer setzt sie selbst in seine Bewegung um.

## Offene Punkte

- [x] **Führungszylinder:** 2× Metal Work **CMPG Ø 16 mm, Hub 25 mm** (W143016C025). Beide werden **übereinander als Z-Achse** montiert und parallel von V3 angesteuert: **50 mm Hub**, voll geführt und verdrehsicher.
- [x] Maße der CMPG vollständig (docs/09) und am Zylinder nachgemessen ✔
- [x] X1 und X2: 2× Festo DSBC-32-80. X2 bekommt eine gedruckte Hubverdopplung (2:1) → 160 mm
- [x] Kompressor und 24-V-DC-Netzteil vorhanden
- [ ] Reedschalter-Typ (2-Draht oder 3-Draht PNP) prüfen
