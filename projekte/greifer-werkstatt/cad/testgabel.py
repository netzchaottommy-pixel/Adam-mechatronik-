#!/usr/bin/env python3
"""
P61T Test-Revolvergabel: ein einzelner Gabelplatz auf einem Ständer zum Anschrauben.
Gleiche Gabelgeometrie wie später im Revolver (P61):
  - 6 mm dick, Schlitz 12,4 mm für den Hals SW 12 (verdrehsicher)
  - Schlitzende als Bogen R 7,2 um die Halsmitte (Hals Ø 14 liegt am Bogen an = Position)
  - Einführschrägen an der Öffnung
Prüft automatisch: Hals passt, Flansch liegt auf, Verdrehen um 5° ist blockiert.
"""
import os, cadquery as cq
from kupplung import kasten, zyl, greiferflansch, FL_H, HALS_SW, HALS_D, HALS_L, PAD_H, SP

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "kupplung")
GABEL_T = 6.0
SCHLITZ_B = HALS_SW + 2 * SP           # 12,4
BOGEN_R = HALS_D / 2 + SP              # 7,2
STAENDER_H = FL_H + HALS_L + PAD_H + 12   # Hals + Pad hängen frei, 12 mm Luft zum Tisch

def gabel():
    # Gabelplatte: Halsmitte bei (0,0), Öffnung zeigt nach -X
    platte = kasten(-14, 30, -22, 22, -GABEL_T, 0).edges("|Z").fillet(3)
    schlitz = kasten(-20, 0, -SCHLITZ_B / 2, SCHLITZ_B / 2, -GABEL_T - 1, 1)
    bogen = zyl(2 * BOGEN_R, GABEL_T + 2, z=-GABEL_T - 1).intersect(kasten(-10, 10, -SCHLITZ_B / 2, SCHLITZ_B / 2, -GABEL_T - 2, 2))
    platte = platte.cut(schlitz).cut(bogen)
    # Einführschrägen
    for s in (1, -1):
        keil = (cq.Workplane("XY").polyline([(-14.01, s * SCHLITZ_B / 2), (-14.01, s * (SCHLITZ_B / 2 + 3)), (-8, s * SCHLITZ_B / 2)]).close()
                .extrude(GABEL_T + 2).translate((0, 0, -GABEL_T - 1)))
        platte = platte.cut(keil)
    # Ständer: Rückwand bei +X, Fuß mit 2 Schraubenlöchern
    wand = kasten(22, 30, -22, 22, -STAENDER_H, -GABEL_T + 0.01)
    fuss = kasten(-14, 30, -22, 22, -STAENDER_H, -STAENDER_H + 6)
    g = platte.union(wand).union(fuss)
    for y0 in (-22, 18):          # zwei Seitenrippen außerhalb des Halsweges
        rippe = (cq.Workplane("XZ").polyline([(22, -STAENDER_H + 6), (22, -GABEL_T), (-12, -GABEL_T), (-12, -GABEL_T - 4), (8, -STAENDER_H + 6)]).close()
                 .extrude(-4).translate((0, y0, 0)))
        g = g.union(rippe)
    # Fuß-Ausschnitt, damit Pad und Greiferkörper frei hängen
    g = g.cut(kasten(-15, 18, -14, 14, -STAENDER_H - 1, -STAENDER_H + 7))
    for y in (-17, 17):
        g = g.cut(zyl(4.5, 8, -6, y, -STAENDER_H - 1))
    return g

def pruefen(g):
    f = greiferflansch()                    # Flansch: Unterseite bei z = -FL_H -> auf Gabel legen
    f = f.translate((0, 0, FL_H))           # Flanschunterseite auf z = 0 (Gabeloberseite)
    v = g.intersect(f).val().Volume()
    print(f"  Flansch in der Gabel: Überschneidung {v:.3f} mm³ {'✔' if v < 0.01 else '✘'}")
    v5 = g.intersect(f.rotate((0, 0, 0), (0, 0, 1), 5)).val().Volume()
    print(f"  Verdrehen um 5° blockiert: {v5:.2f} mm³ Überdeckung {'✔' if v5 > 0.5 else '✘'}")
    # Herausheben: Hals 50 mm hoch -> Halsabschnitt in der Gabel bleibt SW 12, Körper (Pad) unter der Gabel?
    pad_oben = -HALS_L - PAD_H + 50 + PAD_H
    print(f"  Pad-Oberkante nach 50 mm Heben: {pad_oben:.0f} mm (Gabelunterseite {-GABEL_T:.0f}) {'✔' if pad_oben < -GABEL_T - 3 else '✘'}")

if __name__ == "__main__":
    g = gabel()
    cq.exporters.export(g, os.path.join(OUT, "P61T_testgabel.step"))
    cq.exporters.export(g, os.path.join(OUT, "P61T_testgabel.stl"), tolerance=0.02, angularTolerance=0.1)
    bb = g.val().BoundingBox()
    print(f"P61T_testgabel {bb.xlen:.0f} x {bb.ylen:.0f} x {bb.zlen:.0f} mm, {g.val().Volume()/1000:.1f} cm³")
    pruefen(g)
