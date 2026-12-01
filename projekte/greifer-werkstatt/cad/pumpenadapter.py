#!/usr/bin/env python3
"""Pumpenadapter: Fahrrad-Standpumpe (Kopf für Autoventil/Schrader) -> M5-Steckverbinder für 4-mm-Schlauch.
Der Pumpenkopf klemmt auf den glatten Schaft Ø 7,7 (wie ein Autoventil ohne Ventileinsatz).
Unten sitzt eine M5-Einschmelzmutter für einen Steckverbinder."""
import os, cadquery as cq
from kupplung import zyl, EINS_M5
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "kupplung")
schaft = zyl(7.7, 16, z=14).faces(">Z").edges().chamfer(0.6)
koerper = cq.Workplane("XY").polygon(6, 18).extrude(14)          # Sechskant zum Festhalten
a = koerper.union(schaft)
a = a.cut(zyl(EINS_M5[0], EINS_M5[1], z=-0.01))                  # M5-Einschmelzmutter
a = a.cut(zyl(2.5, 31, z=-0.5))                                   # Luftbohrung
cq.exporters.export(a, os.path.join(OUT, "X01_pumpenadapter.stl"), tolerance=0.02, angularTolerance=0.1)
cq.exporters.export(a, os.path.join(OUT, "X01_pumpenadapter.step"))
print("ok", a.val().BoundingBox().zlen)
