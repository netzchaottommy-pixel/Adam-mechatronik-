#!/usr/bin/env python3
"""Legt alle PLA-Teile von Testpaket 1 in Druckausrichtung auf eine Platte (Bambu P2S, 256 x 256 mm)
und speichert sie als 3MF (einzelne Objekte) und als Vorschau-PNG. Das TPU-Teil P07 kommt nicht mit."""
import os, numpy as np, trimesh
from trimesh.transformations import rotation_matrix as R
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), "kupplung")
X, Y = [1, 0, 0], [0, 1, 0]
TEILE = [  # Datei, Drehung(en), Hinweis
    ("P01_kupplungsgehaeuse", [R(np.pi, X)], "auf dem Kopf"),
    ("P61T_testgabel", [R(np.pi / 2, Y)], "auf der Rückwand"),
    ("P05_greiferflansch_hals65", [], "stehend, Stützen unter dem Flansch"),
    ("P06_testflansch", [], "stehend"),
    ("P08_seitenleiste", [R(np.pi / 2, Y)], "auf der Kopfplatte"),
    ("P04_kolbendeckel_M5", [R(-np.pi / 2, X)], "flach, Zapfen oben"),
    ("P04b_federdeckel", [R(np.pi / 2, X)], "flach, Nase oben"),
    ("P02_entriegelungskolben", [R(-np.pi / 2, X)], "stehend, Stange oben"),
    ("P03_riegelschieber", [], "flach"),
    ("P03b_druckstueck_feder", [R(-np.pi / 2, X)], "stehend"),
    ("X01_pumpenadapter", [], "stehend"),
]
BETT, ABST, RAND = 256.0, 8.0, 12.0
meshes, x, y, zeile_h = [], RAND, RAND, 0.0
for name, rots, _ in TEILE:
    m = trimesh.load(os.path.join(D, name + ".stl"))
    for r in rots: m.apply_transform(r)
    lo, hi = m.bounds; m.apply_translation(-lo)        # auf z = 0, Ecke in den Ursprung
    w, d = m.extents[0], m.extents[1]
    if x + w > BETT - RAND:                            # neue Reihe
        x, y, zeile_h = RAND, y + zeile_h + ABST, 0.0
    m.apply_translation([x, y, 0]); m.metadata["name"] = name
    meshes.append((name, m)); x += w + ABST; zeile_h = max(zeile_h, d)
assert y + zeile_h <= BETT - RAND + 0.1, "passt nicht auf die Platte"
scene = trimesh.Scene()
for name, m in meshes: scene.add_geometry(m, node_name=name, geom_name=name)
scene.export(os.path.join(D, "testpaket1_platte_PLA.3mf"))
# Vorschau von oben
import matplotlib; matplotlib.use("Agg"); import matplotlib.pyplot as plt
from matplotlib.patches import Rectangle
fig, ax = plt.subplots(figsize=(8, 8), dpi=110)
ax.add_patch(Rectangle((0, 0), BETT, BETT, fill=False, lw=2))
for (name, m), (_, _, hinweis) in zip(meshes, TEILE):
    from scipy.spatial import ConvexHull
    pts = m.vertices[:, :2]; h = pts[ConvexHull(pts).vertices]
    ax.fill(h[:, 0], h[:, 1], color="#e07a2f", alpha=0.85, ec="#333", lw=0.6)
    c = h.mean(0); ax.text(c[0], c[1], name.split("_")[0], ha="center", va="center", fontsize=8, weight="bold")
ax.set_xlim(-5, BETT + 5); ax.set_ylim(-5, BETT + 5); ax.set_aspect("equal")
ax.set_title("Testpaket 1 · alle PLA-Teile auf einer Platte (256 × 256 mm)")
plt.savefig(os.path.join(D, "testpaket1_platte_PLA.png"), bbox_inches="tight")
for name, m in meshes: print(f"{name:28s} Höhe {m.extents[2]:5.1f} mm")
print("Plattenbelegung bis y =", round(y + zeile_h, 1))
