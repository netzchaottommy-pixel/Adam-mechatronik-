# 05 · LOGO!-Programm (LOGO! Soft Comfort 8.3)

## Projekt anlegen

1. Neues Projekt → Gerät **LOGO! 8.3**, Grundgerät **6ED1052-1HB08-0BA1 (24RCE)**, Erweiterung **DM16 24R**.
2. *Werkzeuge → Ethernet-Verbindungen*:
   - Feste IP für die LOGO!, z. B. **192.168.178.50** (an dein Heimnetz anpassen, außerhalb des DHCP-Bereichs des Routers)
   - **Modbus-Server zulassen** (Port 502), Zugriff auf **VM** freigeben
3. Programm in **FUP** schreiben, am PC simulieren (F3), dann per LAN übertragen.

## Merkerbelegung

| Merker | Bedeutung |
|---|---|
| M1–M21 | Schritte S0–S20 |
| M22 | Automatik gewählt (Stromstoßrelais an I4 bzw. HMI) |
| M23 | Störung (gespeichert) |
| M24 | Ziel „Ablage empfindlich“ gespeichert |
| M25 | „Schwenken“ gespeichert |
| M26 | Stopp angefordert (Halt nach Zyklusende) |
| M27 | Vakuumgreifer aktiv (ESP-Bit, in S1 gespeichert) |

## Netzwerk-Bausteine

| Baustein | Adresse | Signal |
|---|---|---|
| NI1–NI8 | V0.0–V0.7 | vom ESP: erkannt, bereit, Wechsel, Ziel, Schwenken, Revolver OK, Lebensbit, ESP-Störung |
| NI9–NI11 | V1.0–V1.2 | vom ESP: HMI Start, Stopp, Quittieren |
| NQ1–NQ8 | V2.0–V2.7 | zum ESP: Automatik, Störung, Teil anfordern, Revolver → Ablage, Revolver → Ziel, Teil übernommen, Wechsel fertig, Echo |

Für „Vakuumgreifer aktiv“ (M27) schickt der ESP zusätzlich **V1.3** (NI12): 1, wenn der benötigte Greifer T1 oder T6 ist.

## Aufbau einer Schrittkette in FUP

Jeder Schritt ist ein **RS-Glied (Selbsthaltung)**:

```
          ┌───────┐
  S(n-1) ─┤       │
  & Bed.  │ S   Q ├──► M(n)  = Schritt n aktiv
          │       │
  M(n+1) ─┤ R     │   (Rücksetzen durch Folgeschritt)
  Störung─┤ (OR)  │
          └───────┘
```

- **Setzen:** vorheriger Schritt **UND** Weiterschaltbedingung (aus [03-schrittkette.md](03-schrittkette.md))
- **Rücksetzen:** nächster Schritt **ODER** Störung
- S0 (M1) wird beim Anlauf (Anlaufmerker M8) und beim Quittieren gesetzt
- Verzweigung in S2: S3 setzen mit „S2 UND Wechsel nötig UND Revolver in Position“, S11 setzen mit „S2 UND NICHT Wechsel nötig“. Rücksetzen von S2 mit S3 ODER S11. In S2 wird V2.3 nur bei „Wechsel nötig“ gesetzt.
- S11 hat zwei Vorgänger: S2 (kein Wechsel) **oder** S10 (nach dem Wechsel)
- Nach S20 wird S1 gesetzt (Kreislauf), außer wenn Stopp angefordert war: Dann bleibt S1 stehen und wartet auf Start.

## Zeitbausteine

| Funktion | Baustein | Zeit |
|---|---|---|
| Wartezeit S5, S9, S18 | Einschaltverzögerung | 0,4 s |
| Greifzeit S13 | Einschaltverzögerung | 0,5 s |
| Zeitüberwachung pro Schritt | Einschaltverzögerung an ODER aller Bewegungsschritte | 3 s |
| Zeitüberwachung Revolver (S2, S7) | Einschaltverzögerung | 8 s |
| Lebensbit-Überwachung | 2 Flankenauswertungen + Einschaltverzögerung, die bei jeder Flanke neu startet | 2 s |

Ein gemeinsamer 3-s-Überwachungstimer reicht, wenn er bei jedem Schrittwechsel neu startet. Dazu wird die **Flanke jedes Schrittmerkers** auf den Rücksetzeingang gelegt (Baustein „Flankengetriggertes Wischrelais“ oder ein „Selbsthaltendes Relais“ mit Flanken).

## Ausgänge

Die Ausgänge sind ODER-Verknüpfungen der Schrittmerker, genau wie in der Tabelle „Ausgänge als Summe der Schritte“ in [03-schrittkette.md](03-schrittkette.md). Vor jeden Ausgang kommt **UND „keine Störung“**.

## Zähler und Anzeige

- **Vor-/Rückwärtszähler** zählt in S20 die Teile.
- **Meldetexte** auf dem LOGO!-Display: aktueller Schritt, Störungstext mit Code, Stückzahl. Das ist praktisch für die Inbetriebnahme ohne Handy.

## Testen ohne Hardware

LOGO! Soft Comfort simuliert das Programm am PC. Die Eingänge (Reedschalter) werden per Mausklick geschaltet. So lässt sich die komplette Kette durchspielen, bevor ein Schlauch angeschlossen ist. Die NI-Bits vom ESP lassen sich in der Simulation ebenfalls setzen.
