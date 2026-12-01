# 03 · Schrittkette

Eine Schrittkette mit 21 Schritten (S0–S20). Immer ist genau ein Schritt aktiv. Jeder Schritt ist ein Merker in der LOGO! (M1 = S0 … M21 = S20).

## Betriebsarten

| Betriebsart | Bedingung | Verhalten |
|---|---|---|
| **Aus / Grundstellung** | nach Einschalten, nach Quittieren | Schrittkette steht in S0 |
| **Automatik** | Automatik gewählt (Taster I4 schaltet um), Start (I1 oder HMI) | Kette läuft, nach S20 wieder S1 |
| **Stopp am Zyklusende** | Stopp (I2 oder HMI) | aktueller Durchlauf wird zu Ende gefahren, Halt in S1 |
| **Hand** | Hand gewählt, Kette in S0 oder S1 | Einzelbewegung per HMI (Tippbetrieb), Verriegelungen bleiben aktiv |
| **Störung** | Zeitüberwachung, Not-Aus, Kommunikation | alle Ausgänge aus, Kette zurück nach S0, Quittieren nötig |

## Ablauf

| Schritt | Aktion (Ausgänge) | Weiter, wenn … |
|---|---|---|
| **S0** Grundstellung | alle aus | Z oben (I9) ∧ X1 hinten (I5) ∧ X2 hinten (I7) ∧ Schwenk 0° (I11) ∧ gekuppelt (I13) ∧ Automatik ∧ Start |
| **S1** Teil anfordern | V2.2 „Teil anfordern“ | Teil erkannt (V0.0) ∧ bereitgestellt (V0.1) ∧ Teil da (I16) ∧ kein Stopp |
| **S2** Greifer prüfen, Revolver vorbereiten | V2.3 „Revolver → Ablageplatz“, falls Wechsel nötig. **Portal bleibt stehen.** | Wechsel nötig (V0.2) ∧ Revolver in Position (V0.5) → **S3**; kein Wechsel → **S11** |
| **S3** zum Revolver | Q1, Q2, V2.3 (Revolver bleibt in Position) | X1 vorn (I6) ∧ X2 vorn (I8) |
| **S4** Z senken | Q1, Q2, Q3 | Z unten (I10) |
| **S5** Wechsler lösen | Q1, Q2, Q3, Q4 | Zeit 0,4 s |
| **S6** Z heben ohne Greifer | Q1, Q2, Q4 | Z oben (I9) ∧ **nicht** gekuppelt (I13 = 0) |
| **S7** Revolver auf neuen Greifer | Q1, Q2, Q4, V2.4 „Revolver → benötigter Greifer“ | Revolver in Position (V0.5), nachdem es zuerst abgefallen war |
| **S8** Z senken | Q1, Q2, Q3, Q4 | Z unten (I10) |
| **S9** verriegeln | Q1, Q2, Q3 (Q4 aus) | Zeit 0,4 s ∧ gekuppelt (I13) |
| **S10** Z heben mit Greifer | Q1, Q2, V2.6 „Wechsel fertig“ | Z oben (I9) |
| **S11** zum Teileplatz | – (alles aus = Pos 0) | X1 hinten (I5) ∧ X2 hinten (I7) |
| **S12** Z senken | Q3 | Z unten (I10) |
| **S13** greifen | Q3, Q5 | Zeit 0,5 s (Vakuumgreifer: 0,8 s) |
| **S14** Z heben | Q5 | Z oben (I9) |
| **S15** schwenken | Q5, Q6 falls „Schwenken“ (V0.4), V2.5 „Teil übernommen“ (erst jetzt, wenn Z sicher oben ist, darf der Schlitten zurück) | Schwenk 90° (I12) oder kein Schwenken |
| **S16** zur Ablage | Q5, Q6*, Q1 bei Ablage robust **oder** Q2 bei Ablage empfindlich | Ablage robust: X1 vorn (I6) ∧ X2 hinten (I7) / Ablage empfindlich: X1 hinten (I5) ∧ X2 vorn (I8) |
| **S17** Z senken | wie S16 + Q3 | Z unten (I10) |
| **S18** loslassen | wie S16 + Q3, ohne Q5 | Zeit 0,4 s |
| **S19** Z heben | Q1/Q2 wie S16, Q6* | Z oben (I9) |
| **S20** zurückschwenken, zählen | Zähler +1 (Q6 aus) | Schwenk 0° (I11) → **S1** |

\* Q6 bleibt von S15 bis S19 an, wenn geschwenkt wird.

**Ausgänge als Summe der Schritte** (genau so wird es in der LOGO! verdrahtet):

| Ausgang | aktiv in Schritt |
|---|---|
| Q1 X1 | S3–S10, sowie S16–S19 wenn Ablage robust |
| Q2 X2 | S3–S10, sowie S16–S19 wenn Ablage empfindlich |
| Q3 Z senken | S4, S5, S8, S9, S12, S13, S17, S18 |
| Q4 Wechsler lösen | S5, S6, S7, S8 |
| Q5 greifen | S13–S17 |
| Q6 schwenken | S15–S19 wenn „Schwenken“ |

**Wichtig:** Die Bits „Ziel“ und „Schwenken“ vom ESP werden in **S1 beim Weiterschalten gespeichert** (RS-Glieder). Sie dürfen sich während des Durchlaufs nicht ändern, auch wenn der ESP schon das nächste Teil auswertet.

## Überwachungen (Störungen)

| Störung | Erkennung | Code |
|---|---|---|
| Endlage nicht erreicht | Jeder Bewegungsschritt hat eine Zeitüberwachung: Schritt aktiv länger als **3 s** (Revolver: 8 s) | 1 |
| Greifer nicht gekuppelt | S9: nach 1 s kein I13 | 2 |
| Greifer klebt fest | S6: I13 bleibt 1 | 3 |
| Kein Vakuum / Teil verloren | erst mit Vakuumschalter an I14 (Ausbaustufe) | 4, 5 |
| Not-Halt | Steckdosenleiste aus: LOGO! startet neu in S0 | 6 |
| Kommunikation ESP | Lebensbit V0.6 wechselt 2 s lang nicht | 7 |
| Kamera-Störung | V0.7 = 1 | 8 |

Bei Störung: alle Schrittmerker zurücksetzen, Störmerker setzen, V2.1 an den ESP (Signalsäule rot). Nach Beheben **Quittieren** (I3 oder HMI). Danach steht die Kette in S0, die Anlage fährt in Grundstellung (alle Ventile aus = Ruhelagen) und wartet auf Start.

**Hinweis Greifer nach Störung:** Wird während eines Greiferwechsels quittiert, kann der Greifer im Revolver liegen statt an der Kupplung. Dann ist S0 nicht erfüllt (I13 = 0). Die Grundstellungsfahrt holt ihn per HMI-Taste „Greifer holen“ im Handbetrieb wieder ab.

## Verriegelungen gegen Kollision (immer aktiv, auch im Handbetrieb)

| Bewegung | nur erlaubt, wenn … | Grund |
|---|---|---|
| X1 / X2 fahren | Z oben (I9) | Greifer hängt sonst in Stationen |
| Portal nach Pos 3 | Revolver steht in Position (V0.5) | ein Greifer an Pos 3 liegt im Drehbereich des Revolvers |
| Revolver drehen (ESP) | Z oben (I9) **und** (Portal nicht an Pos 3 **oder** kein Greifer gekuppelt) | drehende Greifer würden den gekuppelten Greifer treffen |
| Schwenken | Z oben (I9) **und** Portal an Pos 0 | Schwenkkreis Ø 72 mm ist nur an Pos 0 frei |
| Greiferwechsel | Schwenk 0° (I11) | Hals und Passstifte passen nur in 0°-Lage in die Gabel |
| Teileschlitten fahren | Portal nicht an Pos 0 **oder** Z oben | Schlitten fährt sonst gegen den abgesenkten Greifer |

Die Prüfrechnung dazu steht in [10-kollisionspruefung.md](10-kollisionspruefung.md).
