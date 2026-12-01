# 02 · Pneumatik

## Versorgung

```
Kompressor (mit Kessel, eingebauter Druckregler + Manometer) — Arbeitsdruck 5 bar
   └─► Schnellkupplung (abziehen = Anlage drucklos) ─► Ventilinsel P (1)
                                                       Abluft 3/5 ─► Schalldämpfer
```

- **Arbeitsdruck 5 bar.** Die VUVG brauchen laut Etikett mindestens 2,5–3 bar Steuerdruck.
- **Luftverbrauch:** Venturi- und Bernoulli-Greifer brauchen deutlich mehr Luft als die Zylinder. Ein Kompressor **mit Kessel** ist Pflicht.
- **Drucklos machen:** Schnellkupplung am Kompressor abziehen. Wenn du eine Wartungseinheit oder ein entlüftendes Handventil im Bestand hast: davorsetzen, das ist komfortabler.

## Ventilbelegung

| Ventil | Ausgang | Arbeitsanschluss | Verbraucher | Drosseln |
|---|---|---|---|---|
| V1 | Q1 | 2 → Kolbenseite, 4 → Stangenseite | X1 (doppeltwirkend) | 2× Abluftdrosselung |
| V2 | Q2 | 2 → Kolbenseite, 4 → Stangenseite | X2 (doppeltwirkend) | 2× Abluftdrosselung |
| V3 | Q3 | 2 → Kolbenseite (senken), 4 → Stangenseite (heben) | Z: **2× CMPG 16/25 übereinander, pneumatisch parallel** (zusammen 50 mm) | 2× Abluftdrosselung (in der gemeinsamen Leitung) |
| V4 | Q4 | 2 → Entriegelungskolben, 4 → verschließen | Wechsler (Federriegel) | – |
| V5 | Q5 | 2 → Luftkanal der Kupplung, 4 → verschließen | aktiver Greifer | Zuluftdrossel zum Einstellen |
| V6 | Q6 | 2 → 90°, 4 → 0° | Schwenkzylinder (Zahnstange) | 2× Abluftdrosselung |

**Anschluss 4 verschließen:** Bei V4 und V5 wird nur eine Richtung gebraucht. Der 5/2-Ventil arbeitet dann als 3/2-Ventil. Anschluss 4 bekommt einen Blindstopfen.

**Achtung Z-Achse:** Ruhelage „Z oben“ heißt: stromlos liegt Druck an 4 (Stangenseite) an. Den Zylinder entsprechend anschließen, sodass er im Ruhezustand oben gehalten wird.

**Drosseln:** Abluftdrosselung (Drosselrückschlagventil auf Abluft wirkend) an jedem Zylinder. So fährt er weich und knallt nicht in die Endlagen, und die Druckteile halten länger. Falls zu wenige Drosseln im Bestand sind: Schalldämpfer mit Stellschraube auf die Abluft der Insel setzen, oder mit **gedruckten Drosselschrauben** (P93) arbeiten.

## Schnellkupplung (Werkzeugwechsler)

```
     Portalseite (Z-Achse)                     Greiferseite
  ┌──────────────────────────┐
  │  Druckluft von V5  ──┐   │
  │  Druckluft von V4 ─┐ │   │
  │                    ▼ │   │
  │  [Entriegelungs-   ] │   │        ┌────────────────────┐
  │  [kolben, drückt   ] │   │        │  Flansch Ø 26 mm   │
  │  [Riegel zurück    ] │   │        │  + Nocken (I13)    │
  │   ▲ Feder: verriegelt│   │        │  + Riegelnut       │
  │  Kit-Taster (I13)    ▼   │        │  O-Ring-Sitz       │
  │  Zentrierkegel + Luftdüse ═══════►│  Luftkanal → Greifer│
  └──────────────────────────┘        └────────────────────┘
```

- **Zentrierung:** Kegel mit 2 Passstiften. Der Greifer kann nur in einer Lage ankoppeln (verdrehsicher).
- **Verriegelung:** gefederter Riegel bzw. 2 Kugeln, die in eine Nut am Greiferflansch fallen. **Stromlos = verriegelt.** Nur wenn V4 Druck gibt, drückt ein kleiner gedruckter Kolben den Riegel gegen die Feder zurück.
- **Luftübergabe:** zentraler Kanal Ø 3 mm mit **O-Ring** aus dem Bestand.
- **Erkennung:** Ein Kit-Taster in der Kupplung wird vom Greiferflansch gedrückt → I13 „gekuppelt“.

## Ein Luftkanal: wie jeder Greifer die Luft nutzt

| Greifer | Was in ihm passiert, wenn V5 Druck gibt | Rückstellung bei V5 aus |
|---|---|---|
| T1 Vakuum-Sauger | Venturi-Düse (Ø 0,8 mm) erzeugt Vakuum am Saugnapf | Vakuum bricht zusammen, Teil fällt ab |
| T2 Fin-Ray | einfachwirkender Mini-Zylinder schließt die Finger | Feder bzw. TPU-Spannung öffnet |
| T3 Soft-Greifer | Druck bläht die PneuNet-Kammern, Finger krümmen sich | Finger entspannen sich selbst |
| T4 Parallelgreifer | einfachwirkender Mini-Zylinder treibt den Keilhaken, Backen schließen | Feder öffnet |
| T5 Bernoulli | Ringspalt-Düse erzeugt Unterdruckpolster, Teil schwebt | Teil fällt ab |
| T6 Mehrfach-Sauger | eine Venturi-Düse, 4 Saugnäpfe über Verteiler | wie T1 |

**Druck für die Soft-Greifer:** PneuNet-Finger aus TPU vertragen etwa 0,5–1,5 bar, nicht 5 bar. T3 bekommt deshalb im Greifer selbst eine **feste Drossel (Ø 0,5 mm) + Überdruck-Abblasloch**, oder er wird an einem Greiferplatz mit eigenem Druckminderer betrieben. Das wird beim ersten Test eingestellt. Mit wenig Druck beginnen.

## Vakuumschalter (gedruckt) für I14

TPU-Membran (0,6 mm) über einer Kammer, die am Vakuumkanal hängt. Bei Vakuum zieht die Membran nach innen und betätigt einen Mikrotaster (24-V-Kreis zur LOGO!). Die Schaltschwelle wird über eine Stellschraube am Tasterhalter eingestellt.
**Ausbaustufe:** Zunächst wird das Vakuum nur zeitbasiert geprüft (I14 = Reserve). Der Schalter kommt später, dann mit zwei Federkontakten durch die Kupplung.

## Schläuche an Druckteile anschließen (ohne Steckverbinder)

Wenn nicht genug Steckverbinder mit passendem Gewinde da sind: den 4-mm-Schlauch **direkt einpressen**. Die Bohrung im Druckteil ist 3,9 mm, 10 mm tief, mit einer kleinen Fase. Den Schlauch eindrücken und von außen mit einer gedruckten Klemmhülse sichern. Bei 5 bar hält das zuverlässig. Alternativ einen Einschmelz-Gewindeeinsatz M5 setzen und einen Steckverbinder einschrauben.

## Z-Achse aus zwei Führungszylindern

Vorhanden sind 2× **Metal Work CMPG, Ø 16 mm, Hub 25 mm**. Ein Zylinder allein hätte zu wenig Hub. Deshalb:

```
   Gleitwagen X2
   └─ CMPG 1 (Gehäuse fest am Wagen)
        └─ Jochplatte 1 ─► CMPG 2 (Gehäuse an Jochplatte 1)
                              └─ Jochplatte 2 ─► Schwenkeinheit ─► Kupplung ─► Greifer
```

- Beide Zylinder hängen mit **T-Stücken parallel** an V3. Sie fahren gleichzeitig, zusammen also **50 mm**.
- Reedschalter: „Z oben“ an CMPG 1 eingefahren, „Z unten“ an CMPG 2 ausgefahren. So wird gemeldet, dass wirklich beide in der Endlage sind. Für die eindeutige Meldung „ganz oben“ zusätzlich den zweiten Schalter an CMPG 2 eingefahren in Reihe schalten (beide oben = I9).
- Kraft bei 5 bar: ca. 100 N pro Zylinder, mehr als genug für Greifer und Teil.

**Konstruktionsregel für alle Greifer:** Die ersten 30 mm unter dem Flansch sind ein **schlanker Hals (Ø ≤ 14 mm)**. Die Revolvergabeln sind radial nach außen offen. Damit fährt der Greifer beim Ablegen waagerecht in die Gabel, und es stört kein Greiferkörper.
