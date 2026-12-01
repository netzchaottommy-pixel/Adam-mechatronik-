#!/usr/bin/env python3
"""
ADAM Greifer-Werkstatt – Schnellkupplung (Werkzeugwechsler), parametrisch mit CadQuery.

Teile:
  P01  Kupplungsgehäuse (Portalseite)
  P02  Entriegelungskolben
  P03  Riegelschieber (Schlüssellochschieber)
  P03b Druckstück für die Riegelfeder
  P04  Kolbendeckel mit M5-Anschluss (V4)
  P04b Federdeckel
  P08  Seitenleiste (verschließt den Schieberkanal, Einbauöffnung)
  P05  Greiferflansch mit Hals (Grundkörper aller Greifer)
  P06  Testflansch (zum Ausprobieren von Hand)
  P07  Taststift für den Kit-Taster (TPU)

Koordinaten: Ursprung = Mitte Kupplungsebene. Z nach oben (Richtung Portal).
Riegel und Kolben liegen in Y-Richtung, damit die Kupplung beim Greiferwechsel
nicht über die Revolvernabe ragt (Kollisionsprüfung, docs/10).

Aufruf:  python3 kupplung.py      -> STEP + STL in ./kupplung/
"""
import os
import cadquery as cq

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "kupplung")
os.makedirs(OUT, exist_ok=True)

# ------------------------------------------------------------------ Parameter
SP = 0.2                 # Druckspiel (Passung) pro Seite
# Zapfen am Greiferflansch
ZAPF_D, ZAPF_H = 14.0, 12.0
KEGEL_D, KEGEL_H = 20.0, 3.0          # Zentrierkegel am Zapfenfuß
NUT_Z0, NUT_Z1, NUT_KERN = 5.8, 9.0, 10.0   # Riegelnut
# Riegelschieber
RIEGEL_T, RIEGEL_B = 3.0, 18.0
RIEGEL_Z0 = 6.0                       # Unterkante Schieber im Gehäuse
LOCH_D, SCHLITZ_B = 15.0, 10.4        # Schlüsselloch: großes Loch / Schlitz
HUB = 6.5                             # Entriegelungsweg
# Gehäuse
G_X, G_Y0, G_Y1, G_H = 46.0, -32.5, 40.0, 24.0
FEDER = (6.16, 17.0)                  # OBI 6,16 x 40,9 x 0,56 auf 17 mm gekürzt; Einbau 13 mm (verriegelt) / 6,5 mm (entriegelt), ca. 2-8 N
FEDER_TASCHE = 7.0                    # Federtasche Ø (Feder 6,16 + Spiel)
BOHR_GRUND = 12.2                     # Grund der Zapfenbohrung
# O-Ringe: OBI-Set 393 214 (enthält 6x1,5 und 7x1,5)
OR_STIRN = (6.0, 1.5)                 # Stirndichtung Luftübergabe: Innen-Ø × Schnur
OR_KOLBEN = (7.0, 1.5)                # Kolbendichtung
# Kolben
KOLB_D, KOLB_L, STANGE_D, STANGE_L = 10.0, 8.0, 5.0, 9.5   # Ø10: 39 N bei 5 bar, Wand unten 2,3 mm
KOLB_Y0 = 22.5                        # Kolbenbohrung beginnt hier (Wand zum Schieberkanal)
# Passstifte (unterschiedlich -> nur eine Lage möglich)
STIFTE = [((15.0, 0.0), 4.0), ((-15.0, 0.0), 5.0)]
STIFT_L = 5.0
# Taster
TAST_POS = (15.0, 10.0)
# Befestigung an der Schwenkeinheit: 4x M3-Einschmelzmutter
BEF = [(-18, -24), (18, -24), (-18, 30), (18, 30)]
EINS_M3 = (4.2, 6.0)                  # Bohrung Ø × Tiefe für M3-Einschmelzmutter (HOLMOL M3 x 5 x Ø5)
EINS_M5 = (6.4, 8.0)                  # Bohrung Ø × Tiefe für M5-Einschmelzmutter (HOLMOL M5 x 6 x Ø7)
# Greiferflansch
FL_D, FL_H = 40.0, 8.0
HALS_D, HALS_SW, HALS_L = 14.0, 12.0, 65.0
PAD_D, PAD_H = 24.0, 6.0
LUFT_D = 3.0

def zyl(d, h, x=0, y=0, z=0):
    return cq.Workplane("XY").circle(d / 2).extrude(h).translate((x, y, z))

def zyl_y(d, l, x=0, y=0, z=0):
    """Zylinder entlang +Y ab (x, y, z)."""
    return cq.Workplane("XZ").circle(d / 2).extrude(-l).translate((x, y, z))

def zyl_x(d, l, x=0, y=0, z=0):
    return cq.Workplane("YZ").circle(d / 2).extrude(l).translate((x, y, z))

def kasten(x0, x1, y0, y1, z0, z1):
    return cq.Workplane("XY").box(x1 - x0, y1 - y0, z1 - z0).translate(((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2))

# ------------------------------------------------------------------ P05 Greiferflansch
def zapfen():
    """Zentrierkegel + Zapfen mit Riegelnut, steht auf z=0."""
    k = cq.Workplane("XY").circle(KEGEL_D / 2).workplane(offset=KEGEL_H).circle(ZAPF_D / 2).loft()
    z = zyl(ZAPF_D, ZAPF_H - KEGEL_H, z=KEGEL_H).faces(">Z").edges().chamfer(1.0)
    p = k.union(z)
    nut = zyl(ZAPF_D + 2, NUT_Z1 - NUT_Z0, z=NUT_Z0).cut(zyl(NUT_KERN, NUT_Z1 - NUT_Z0, z=NUT_Z0))
    return p.cut(nut)

def greiferflansch(hals=True, test=False):
    f = zyl(FL_D, FL_H, z=-FL_H).edges("<Z").chamfer(1.0)
    f = f.union(zapfen())
    for (x, y), d in STIFTE:
        f = f.cut(zyl(d + 2 * SP + 0.1, STIFT_L + 1, x, y, -STIFT_L - 1 + 0.001))
    if hals and not test:
        h = (cq.Workplane("XY").circle(HALS_D / 2).extrude(HALS_L)
             .intersect(cq.Workplane("XY").rect(HALS_D + 2, HALS_SW).extrude(HALS_L))
             .translate((0, 0, -FL_H - HALS_L)))
        f = f.union(h)
        pad = zyl(PAD_D, PAD_H, z=-FL_H - HALS_L - PAD_H)
        for i in range(3):
            import math
            a = math.radians(90 + i * 120)
            pad = pad.cut(zyl(3.4, PAD_H + 1, 8.5 * math.cos(a), 8.5 * math.sin(a), -FL_H - HALS_L - PAD_H - 0.5))
        f = f.union(pad)
        unten = -FL_H - HALS_L - PAD_H
    else:
        stub = zyl(HALS_D + 6, 15, z=-FL_H - 15)
        f = f.union(stub)
        unten = -FL_H - 15
        f = f.cut(zyl(EINS_M5[0], EINS_M5[1], z=unten - 0.001))   # M5-Einschmelzmutter für Prüfanschluss
    f = f.cut(zyl(LUFT_D, ZAPF_H - unten + 2, z=unten - 1))       # Luftkanal durchgehend
    return f

# ------------------------------------------------------------------ P01 Kupplungsgehäuse
def gehaeuse():
    g = kasten(-G_X / 2, G_X / 2, G_Y0, G_Y1, 0, G_H).edges("|Z").fillet(3)
    # Zapfenbohrung mit Einlaufkegel
    kegel = cq.Workplane("XY").circle(KEGEL_D / 2 + SP).workplane(offset=KEGEL_H).circle(ZAPF_D / 2 + SP).loft()
    g = g.cut(kegel.translate((0, 0, -0.001)))
    g = g.cut(zyl(ZAPF_D + 2 * SP, BOHR_GRUND - KEGEL_H + 0.002, z=KEGEL_H - 0.001))
    # Nut für Stirn-O-Ring im Bohrungsgrund (1,0 tief, O-Ring steht 0,5 vor)
    di, s = OR_STIRN
    ring = zyl(di + 2 * s + 0.2, 1.0, z=BOHR_GRUND).cut(zyl(di - 0.2, 1.0, z=BOHR_GRUND))
    g = g.cut(ring)
    # Luftkanal V5: Bohrungsgrund -> hoch -> Seite -X mit M5-Einschmelzmutter
    g = g.cut(zyl(LUFT_D, 18 - BOHR_GRUND + 1.5, z=BOHR_GRUND - 0.001))
    g = g.cut(zyl_x(LUFT_D, G_X / 2 + 1, x=-G_X / 2 - 0.5, z=18))
    g = g.cut(zyl_x(EINS_M5[0], EINS_M5[1], x=-G_X / 2 - 0.001, z=18))
    # Schieberkanal (quer durch die Bohrung, in Y)
    g = g.cut(kasten(-RIEGEL_B / 2 - SP * 2, G_X / 2 + 0.1, -16.8, 20.3, RIEGEL_Z0, RIEGEL_Z0 + RIEGEL_T + 0.4))   # zur Seite +X offen: Einbau des Schiebers
    for y in (-12.0, 24.0):
        g = g.cut(zyl_x(EINS_M3[0], EINS_M3[1], x=G_X / 2 - EINS_M3[1] + 0.001, y=y, z=16.0))   # Seitenleiste
    zm = RIEGEL_Z0 + RIEGEL_T / 2
    # Federtasche -Y
    g = g.cut(zyl_y(FEDER_TASCHE, -G_Y0 - 16.8 + 1, y=G_Y0 - 0.5, z=zm))
    # Kolbenbohrung +Y und Stangendurchführung
    g = g.cut(zyl_y(STANGE_D + 0.6, KOLB_Y0 - 12.0 + 0.2, y=12.0, z=zm))   # Stangenführung, auch im Schieberkanal (Stange ist höher als der Kanal)
    g = g.cut(zyl_y(KOLB_D + 2 * SP, G_Y1 - KOLB_Y0 + 0.5, y=KOLB_Y0, z=zm))
    # Deckel-Schrauben (M3-Einschmelzmuttern) an +Y und -Y
    for x in (-13, 13):
        g = g.cut(zyl_y(EINS_M3[0], EINS_M3[1], x=x, y=G_Y1 - EINS_M3[1] + 0.001, z=zm))
        g = g.cut(zyl_y(EINS_M3[0], EINS_M3[1], x=x, y=G_Y0 - 0.001, z=zm))
    # Passstifte (angeformt, mit Einführschräge)
    for (x, y), d in STIFTE:
        s_ = zyl(d, STIFT_L, x, y, -STIFT_L).faces("<Z").edges().chamfer(0.8)
        g = g.union(s_)
    # Taster: Stiftbohrung + Tasche für 6x6-Kit-Taster (von oben) + Kabelnut
    tx, ty = TAST_POS
    g = g.cut(zyl(3.4, 16.5, tx, ty, -0.5))
    g = g.cut(kasten(tx - 3.3, tx + 3.3, ty - 3.3, ty + 3.3, 16, G_H + 0.1))
    g = g.cut(kasten(tx - 1.5, G_X / 2 + 0.1, ty - 1.5, ty + 1.5, G_H - 2.5, G_H + 0.1))
    # Befestigung oben
    for x, y in BEF:
        g = g.cut(zyl(EINS_M3[0], EINS_M3[1], x, y, G_H - EINS_M3[1] + 0.001))
    return g

# ------------------------------------------------------------------ P03 Riegelschieber
def riegel():
    """In Verriegelungslage: großes Loch bei y=+HUB, Schlitz umgreift den Nutkern bei y=0."""
    r = kasten(-RIEGEL_B / 2, RIEGEL_B / 2, -9.5, 19.5, 0, RIEGEL_T)
    r = r.cut(zyl(LOCH_D, RIEGEL_T + 1, 0, HUB, -0.5))
    schlitz_ende = HUB - 7.1
    r = r.cut(kasten(-SCHLITZ_B / 2, SCHLITZ_B / 2, schlitz_ende, HUB, -0.5, RIEGEL_T + 0.5))
    r = r.cut(zyl(SCHLITZ_B, RIEGEL_T + 1, 0, schlitz_ende, -0.5))
    return r.edges("|Z").fillet(0.6).translate((0, 0, RIEGEL_Z0))

# ------------------------------------------------------------------ P02 Kolben, P03b, P04, P04b, P07
def kolben():
    zm = RIEGEL_Z0 + RIEGEL_T / 2
    di, s = OR_KOLBEN
    kern = di + 0.4                                   # Nutgrund
    k = zyl_y(KOLB_D - 0.2, KOLB_L, y=0)
    k = k.cut(zyl_y(KOLB_D + 1, s * 1.3, y=KOLB_L / 2 - s * 0.65).cut(zyl_y(kern, s * 1.3, y=KOLB_L / 2 - s * 0.65)))
    st = zyl_y(STANGE_D, STANGE_L, y=-STANGE_L)
    return k.union(st).translate((0, 19.5 + STANGE_L, zm))   # Verriegelungslage

def druckstueck():
    """Zylinder läuft in der Federtasche, flache Zunge reicht durch den Schieberkanal bis zum Schieber."""
    zm = RIEGEL_Z0 + RIEGEL_T / 2
    zunge = kasten(-2, 2, -17.3, -9.5, RIEGEL_Z0 + 0.3, RIEGEL_Z0 + RIEGEL_T - 0.3)   # passt in Kanal und Federtasche Ø 6,6
    zylinder = zyl_y(FEDER_TASCHE - 0.6, 2.0, y=-19.3, z=zm)
    nase = zyl_y(3.8, 2.0, y=-21.3, z=zm)          # Feder sitzt auf der Nase
    return zunge.union(zylinder).union(nase)

def deckel(m5=True):
    zm = RIEGEL_Z0 + RIEGEL_T / 2
    d = kasten(-G_X / 2 + 2, G_X / 2 - 2, 0, 4, zm - 7, zm + 7).edges("|Y").fillet(2)
    for x in (-13, 13):
        d = d.cut(zyl_y(3.4, 6, x=x, y=-1, z=zm))
    if m5:
        d = d.cut(zyl_y(EINS_M5[0], 4.2, y=-0.1, z=zm))
        d = d.union(zyl_y(KOLB_D - 0.1, 1.5, y=-1.5, z=zm).cut(zyl_y(LUFT_D, 2, y=-1.6, z=zm)))
    else:
        d = d.union(zyl_y(3.8, 2.0, y=-2.0, z=zm))  # Nase zentriert die Feder
    return d

def seitenleiste():
    """Füllt den Schieberkanal von x = 9,6 bis zur Außenseite und führt den Schieber seitlich."""
    x0 = RIEGEL_B / 2 + SP * 2 + 0.2
    leiste = kasten(x0, G_X / 2, -16.6, 20.1, RIEGEL_Z0 + 0.1, RIEGEL_Z0 + RIEGEL_T + 0.3)
    kopf = kasten(G_X / 2, G_X / 2 + 3, -20, 28, 3, 20).edges("|X").fillet(2)
    l = leiste.union(kopf)
    for y in (-12.0, 24.0):
        l = l.cut(zyl_x(3.4, 4, x=G_X / 2 - 0.5, y=y, z=16.0))
    tx, ty = TAST_POS
    l = l.cut(zyl(3.6, 10, tx, ty, 2))           # Durchgang Taststift
    return l

def taststift():
    """Eingebaute Lage bei gekuppeltem Greifer: Stift steht auf dem Flansch (z=0), Kopf in der Tastertasche.
    Ohne Greifer fällt er 1 mm heraus (Kopf liegt auf dem Taschenboden)."""
    return zyl(3.0, 16.0, z=0.0).union(zyl(5.0, 1.0, z=16.0))

# ------------------------------------------------------------------ Export
TEILE = {
    "P01_kupplungsgehaeuse": gehaeuse(),
    "P02_entriegelungskolben": kolben(),
    "P03_riegelschieber": riegel(),
    "P03b_druckstueck_feder": druckstueck(),
    "P04_kolbendeckel_M5": deckel(True).translate((0, G_Y1, 0)),
    "P04b_federdeckel": deckel(False).mirror("XZ").translate((0, G_Y0, 0)),
    "P05_greiferflansch_hals65": greiferflansch(),
    "P06_testflansch": greiferflansch(hals=False, test=True),
    "P07_taststift_TPU": taststift().translate((TAST_POS[0], TAST_POS[1], 0)),
    "P08_seitenleiste": seitenleiste(),
}

def pruefen():
    """Überschneidungen in verriegelter und entriegelter Lage (Volumen in mm³)."""
    import itertools
    G = TEILE["P01_kupplungsgehaeuse"]
    F = TEILE["P05_greiferflansch_hals65"]
    lagen = {
        "verriegelt": {k: v for k, v in TEILE.items() if k != "P06_testflansch"},
        "entriegelt": {**{k: v for k, v in TEILE.items() if k != "P06_testflansch"},
                       "P03_riegelschieber": TEILE["P03_riegelschieber"].translate((0, -HUB, 0)),
                       "P03b_druckstueck_feder": TEILE["P03b_druckstueck_feder"].translate((0, -HUB, 0)),
                       "P02_entriegelungskolben": TEILE["P02_entriegelungskolben"].translate((0, -HUB, 0))},
    }
    ok = True
    for lage, teile in lagen.items():
        for (a, A), (b, B) in itertools.combinations(teile.items(), 2):
            if {a, b} == {"P02_entriegelungskolben", "P03_riegelschieber"} or {a, b} == {"P03_riegelschieber", "P03b_druckstueck_feder"}:
                continue  # berühren sich gewollt (Stirnflächen)
            try:
                v = A.intersect(B).val().Volume()
            except Exception:
                v = 0.0
            if v > 0.01:
                ok = False
                print(f"  ✘ {lage}: {a} ∩ {b} = {v:.2f} mm³")
    # Positivprüfung: verriegelter Schieber muss einen Zapfen ohne Nut schneiden (= er greift in die Nut)
    voll = zyl(ZAPF_D, ZAPF_H - KEGEL_H, z=KEGEL_H)
    v_eingriff = TEILE["P03_riegelschieber"].intersect(voll).val().Volume()
    v_frei = TEILE["P03_riegelschieber"].translate((0, -HUB, 0)).intersect(voll).val().Volume()
    print(f"  Riegeleingriff in die Nut (verriegelt): {v_eingriff:.1f} mm³ {'✔' if v_eingriff > 5 else '✘'}")
    print(f"  Zapfen frei (entriegelt): {v_frei:.2f} mm³ {'✔' if v_frei < 0.01 else '✘'}")
    ok = ok and v_eingriff > 5 and v_frei < 0.01
    print("Prüfung:", "keine Überschneidungen, Riegel greift ✔" if ok else "Fehler ✘")
    return ok

if __name__ == "__main__":
    asm = cq.Assembly()
    for name, teil in TEILE.items():
        cq.exporters.export(teil, os.path.join(OUT, name + ".step"))
        cq.exporters.export(teil, os.path.join(OUT, name + ".stl"), tolerance=0.02, angularTolerance=0.1)
        if name != "P06_testflansch":
            asm.add(teil, name=name)
        bb = teil.val().BoundingBox()
        print(f"{name:32s} {bb.xlen:6.1f} x {bb.ylen:6.1f} x {bb.zlen:6.1f} mm  Volumen {teil.val().Volume()/1000:6.2f} cm³")
    asm.save(os.path.join(OUT, "Z_baugruppe_kupplung.step"))
    print("gespeichert in", OUT)
    pruefen()
