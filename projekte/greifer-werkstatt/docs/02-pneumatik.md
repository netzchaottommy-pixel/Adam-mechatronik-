# 02 · Pneumatik

## Versorgung

```
Kompressor (mit Kessel)
   └─► Wartungseinheit: Filter + Druckregler (Manometer) — Arbeitsdruck 5 bar
         └─► Einschaltventil (Handventil, entlüftend) ─► Ventilinsel P (1)
                                                       Abluft 3/5 ─► Schalldämpfer
```

- **Arbeitsdruck 5 bar.** Die VUVG brauchen laut Etikett mindestens 2,5–3 bar Steuerdruck.
- **Luftverbrauch:** Venturi- und Bernoulli-Greifer brauchen deutlich mehr Luft als die Zylinder. Ein Kompressor **mit Kessel** ist Pflicht.
- **Handventil vor der Insel:** Damit wird die Anlage bei Arbeiten drucklos gemacht. Es muss entlüften (3/2), nicht nur sperren.

## Ventilbelegung

| Ventil | Ausgang | Arbeitsanschluss | Verbraucher | Drosseln |
|---|---|---|---|---|
| V1 | Q1 | 2 → Kolbenseite, 4 → Stangenseite | X1 (doppeltwirkend) | 2× Abluftdrosselung |
| V2 | Q2 | 2 → Kolbenseite, 4 → Stangenseite | X2 (doppeltwirkend) | 2× Abluftdrosselung |
| V3 | Q3 | 2 → Kolbenseite (senken), 4 → Stangenseite (heben) | Z (Führungszylinder) | 2× Abluftdrosselung |
| V4 | Q4 | 2 → Entriegelungskolben, 4 → verschließen | Wechsler (Federriegel) | – |
| V5 | Q5 | 2 → Luftkanal der Kupplung, 4 → verschließen | aktiver Greifer | Zuluftdrossel zum Einstellen |
| V6 | Q6 | 2 → 90°, 4 → 0° | Schwenkzylinder (Zahnstange) | 2× Abluftdrosselung |

**Anschluss 4 verschließen:** Bei V4 und V5 wird nur eine Richtung gebraucht. Der 5/2-Ventil arbeitet dann als 3/2-Ventil. Anschluss 4 bekommt einen Blindstopfen.

**Achtung Z-Achse:** Ruhelage „Z oben“ heißt: stromlos liegt Druck an 4 (Stangenseite) an. Den Zylinder entsprechend anschließen, sodass er im Ruhezustand oben gehalten wird.

**Drosseln:** Abluftdrosselung (Drosselrückschlagventil auf Abluft wirkend) an jedem Zylinder. So fährt er weich und knallt nicht in die Endlagen, und die Druckteile halten länger. Falls keine Drosseln vorhanden sind: Die Insel hat oft Abluft-Drosselplatten, oder man drosselt über Schalldämpfer mit Stellschraube.

## Schnellkupplung (Werkzeugwechsler)

```
     Portalseite (Z-Achse)                     Greiferseite
  ┌──────────────────────────┐
  │  Druckluft von V5  ──┐   │
  │  Druckluft von V4 ─┐ │   │
  │                    ▼ │   │
  │  [Entriegelungs-   ] │   │        ┌────────────────────┐
  │  [kolben, drückt   ] │   │        │  Flansch Ø 26 mm   │
  │  [Riegel zurück    ] │   │        │  + Magnet (I13)    │
  │   ▲ Feder: verriegelt│   │        │  + Riegelnut       │
  │  Reedschalter (I13)  ▼   │        │  O-Ring-Sitz       │
  │  Zentrierkegel + Luftdüse ═══════►│  Luftkanal → Greifer│
  └──────────────────────────┘        └────────────────────┘
```

- **Zentrierung:** Kegel mit 2 Passstiften. Der Greifer kann nur in einer Lage ankoppeln (verdrehsicher).
- **Verriegelung:** gefederter Riegel bzw. 2 Kugeln, die in eine Nut am Greiferflansch fallen. **Stromlos = verriegelt.** Nur wenn V4 Druck gibt, drückt ein kleiner gedruckter Kolben den Riegel gegen die Feder zurück.
- **Luftübergabe:** zentraler Kanal Ø 3 mm mit **O-Ring** (am besten gekauft, gedruckte TPU-Dichtung als Notlösung).
- **Erkennung:** Neodym-Magnet im Greiferflansch, Reedschalter in der Kupplung → I13 „gekuppelt“. Ohne Magnet: ein Mikrotaster wird vom Flansch betätigt.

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
Er sitzt **im Greifer T1/T6** und meldet über zwei Federkontakte in der Kupplung. Einfachere Alternative für den Anfang: I14 nur zeitbasiert prüfen und den Schalter später nachrüsten.
