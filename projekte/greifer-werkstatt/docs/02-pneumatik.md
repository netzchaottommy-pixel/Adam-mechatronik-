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
| V1 | Q1 | 2 → Kolbenseite, 4 → Stangenseite | X1: Festo DSBC-32-80 | 2× Abluftdrosselung + Endlagendämpfung einstellen |
| V2 | Q2 | 2 → Kolbenseite, 4 → Stangenseite | X2: Festo DSBC-32-80 mit Hubverdopplung 2:1 | 2× Abluftdrosselung + Endlagendämpfung einstellen |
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

**Konstruktionsregeln für alle Greifer** (nachgerechnet in [10-kollisionspruefung.md](10-kollisionspruefung.md)):
1. **Hals Ø 14 × 65 mm** unter dem 8-mm-Flansch. Der Hals muss länger sein als der Z-Hub (50 mm) plus Gabeldicke. Nur dann fährt der Greifer bei Z oben waagerecht in die Gabel und beim Herausheben rutscht kein Greiferkörper durch die Gabel.
2. **Einheitliche Greifebene 130 mm unter der Kupplungsebene** für alle Greifer (Saugnapf-Unterkante, Fingermitte, Bernoulli-Düse). So stimmen alle Stationshöhen für jeden Greifer.
3. **Finger und Backen** reichen höchstens **12 mm** unter die Greifebene.
4. **Greiferbreite** höchstens **50 mm** (Revolver-Teilung).
5. **Teile** ragen höchstens **25 mm** über den Greifpunkt (z. B. Apfel max. Ø 50 mm, Ei passt).

## X-Achse: zwei Festo DSBC-32-80 und eine Hubverdopplung

Vorhanden sind 2× **Festo DSBC-32-80-PPVA-N3** (ISO 15552, Ø 32, Hub 80, einstellbare pneumatische Endlagendämpfung PPVA, Anschlüsse G1/8, Kolbenstange M10 × 1,25, Befestigung 4× M6 im Quadrat 32,5 mm). Einen Zylinder mit 160 mm Hub gibt es nicht. Deshalb bekommt X2 eine **gedruckte Hubverdopplung**:

```
  bewegte Zahnstange ══════════════════►  an Gleitwagen X2   (fährt 160 mm)
                         ( Ritzel )  ◄── Achse am Kolbenstangenkopf X2 (fährt 80 mm)
  feste Zahnstange   ════════════════     auf Gleitwagen X1
```

Das Ritzel sitzt am Kopf der Kolbenstange und rollt auf der festen Zahnstange ab. Die obere Zahnstange bewegt sich dadurch **doppelt so weit** wie die Kolbenstange. Die Kraft halbiert sich (bei 5 bar ca. 400 N → 200 N), das ist immer noch viel mehr als nötig.

- **Positionen bleiben wie geplant:** X1 = 80 mm, X2 = 2 × 80 = 160 mm → **0 / 80 / 160 / 240 mm**
- **Endlagen:** X1 und X2 fahren auf die **internen Endlagen der Zylinder** (bei 5 bar drücken sie mit ca. 400 N, das hält kein gedruckter Anschlag dauerhaft aus). Die Positionen sind damit fest 0 / 80 / 160 / 240 mm. **Die Stationen werden auf diese Positionen eingemessen** und haben dafür Langlöcher. Das Zahnspiel der Hubverdopplung bringt etwa ±0,3 mm, das ist für die Greifer egal.
- **Zahnrad:** Modul 2, 20 Zähne, 20 mm breit, druckfein (Profil F). Rechnerisch reicht PLA mit Reserve.
- **Dämpfung:** Die eingebaute Endlagendämpfung (PPVA) mit den Stellschrauben an den Zylinderdeckeln so einstellen, dass der Wagen weich einfährt. Das schützt die Führungszylinder der Z-Achse (siehe Belastung in docs/09).
- **Reedschalter:** Festo-Nut, die vorhandenen SME/SMT-8-Schalter passen.
- **Länge:** Damit der Träger nicht zu lang wird, liegen beide DSBC **seitlich neben** der Führung, nicht in Verlängerung. Träger ca. 600 mm.
