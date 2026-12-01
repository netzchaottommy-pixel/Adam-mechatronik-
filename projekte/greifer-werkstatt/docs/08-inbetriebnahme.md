# 08 · Inbetriebnahme in Etappen

Jede Etappe ist für sich ein funktionierendes Ergebnis. Erst weitermachen, wenn die vorige sauber läuft.

## Etappe 1: Ein Zylinder an der LOGO!
- Netzteil (über die schaltbare Steckdosenleiste als Not-Halt), LOGO! und **ein** Ventil verdrahten
- Mini-Programm: Taster I1 → Q1, Reedschalter an I5/I6 im LOGO!-Display beobachten
- Drosseln einstellen
- **Ziel:** Verdrahtung, Polung der Ventile und Not-Halt funktionieren

## Etappe 2: Schnellkupplung + Vakuum-Greifer T1
- Kupplung und T1 drucken, von Hand an Druckluft testen: Hält der Riegel, ist die Kupplung dicht, saugt die Venturi-Düse?
- Danach an V4/V5 anschließen und per Taster schalten
- **Ziel:** Das Herzstück der Anlage ist erprobt

## Etappe 3: Z-Achse + Schwenkeinheit
- Führungszylinder als Z-Achse, Schwenkeinheit und Kupplung montieren
- LOGO!-Programm: „Greifen und anheben“ am Teileplatz (S11–S14 ohne Portal)

## Etappe 4: Portal (binär)
- Holzrahmen, gedruckte Gleitführung (schmieren!), X1/X2, Anschläge
- Positionen einstellen: Anschläge so justieren, dass Pos 0–3 genau über den Stationen stehen
- LOGO!-Kette S11–S20 komplett mit **einem** Greifer

## Etappe 5: ESP32 + Modbus
- Firmware flashen, WLAN und LOGO!-IP eintragen
- Web-HMI öffnen, Ein-/Ausgänge live prüfen
- Teileschlitten und Kamera: Teach-in der 6 Teile

## Etappe 6: Revolver + Greiferwechsel
- Revolver drucken, Referenzfahrt testen
- Gabelhöhe auf die Kupplung abstimmen (Z unten = Flansch sitzt genau in der Gabel)
- Schritte S3–S10 erst im Handbetrieb, dann automatisch

## Etappe 7: Alle 6 Greifer
- Greifer nach und nach drucken und einzeln testen
- Druck für den Soft-Greifer T3 vorsichtig einstellen
- Show-Modus: gemischte Teile, Signalsäule, Display

**Tipp:** Das komplette LOGO!-Programm lässt sich schon in Etappe 1 in LOGO! Soft Comfort am PC simulieren. Das spart viel Zeit beim echten Aufbau.
