import cadquery as cq, numpy as np, matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import PathPatch
from matplotlib.path import Path
from kupplung import TEILE, HUB, kasten, RIEGEL_Z0, RIEGEL_T

def schnitt(shape, ebene, wert=0.0):
    """Schnittflächen eines Körpers mit einer Ebene -> Liste von Pfaden (Außen + Löcher)."""
    d = 0.002
    if ebene == "YZ": slab = kasten(wert - d, wert + d, -200, 200, -200, 200); sel = "<X"; ij = (1, 2)
    else:             slab = kasten(-200, 200, -200, 200, wert - d, wert + d); sel = "<Z"; ij = (0, 1)
    try:
        s = shape.intersect(slab)
        faces = s.faces(sel).vals()
    except Exception:
        return []
    pfade = []
    for f in faces:
        verts, codes = [], []
        for w in [f.outerWire()] + f.innerWires():
            from OCP.BRepTools import BRepTools_WireExplorer
            ex = BRepTools_WireExplorer(w.wrapped)
            pts = []
            while ex.More():
                e = cq.Edge(ex.Current())
                n = max(2, int(e.Length() / 0.4))
                seq = [e.positionAt(t / n) for t in range(n + 1)]
                # Orientierung der Kante im Draht beachten
                from OCP.TopAbs import TopAbs_REVERSED
                if ex.Current().Orientation() == TopAbs_REVERSED:
                    seq = seq[::-1]
                pts += seq[:-1]
                ex.Next()
            pts = [(p.toTuple()[ij[0]], p.toTuple()[ij[1]]) for p in pts]
            verts += pts + [pts[0]]; codes += [Path.MOVETO] + [Path.LINETO] * (len(pts) - 1) + [Path.CLOSEPOLY]
        pfade.append(Path(verts, codes))
    return pfade

def zeichne(ax, teile, ebene, wert, titel):
    for shape, farbe, name in teile:
        for p in schnitt(shape, ebene, wert):
            ax.add_patch(PathPatch(p, facecolor=farbe, edgecolor="#222", lw=0.6))
    ax.set_aspect("equal"); ax.autoscale(); ax.set_title(titel, fontsize=11)
    ax.grid(alpha=0.25); ax.set_xlabel("Y [mm]" if ebene == "YZ" else "X [mm]"); ax.set_ylabel("Z [mm]" if ebene == "YZ" else "Y [mm]")

T = TEILE
o, w, b, g, d, t = "#f0a868", "#f4f4f0", "#7fb6ea", "#c9cfd6", "#555b62", "#333"
def lage(entr):
    s = (0, -HUB, 0) if entr else (0, 0, 0)
    return [(T["P01_kupplungsgehaeuse"], o, "Gehäuse"), (T["P03_riegelschieber"].translate(s), w, "Schieber"),
            (T["P02_entriegelungskolben"].translate(s), b, "Kolben"), (T["P03b_druckstueck_feder"].translate(s), w, "Druckstück"),
            (T["P04_kolbendeckel_M5"], d, "Deckel"), (T["P04b_federdeckel"], d, "Federdeckel"),
            (T["P05_greiferflansch_hals65"].cut(kasten(-40, 40, -40, 40, -120, -20)), "#e0c08a", "Flansch"),
            (T["P07_taststift_TPU"], t, "Taststift"), (T["P08_seitenleiste"], g, "Seitenleiste")]
fig, axs = plt.subplots(2, 2, figsize=(15, 10), dpi=110)
zeichne(axs[0, 0], lage(False), "YZ", 0.0, "Längsschnitt X=0 · VERRIEGELT (Feder drückt Schieber nach +Y in die Nut)")
zeichne(axs[0, 1], lage(True), "YZ", 0.0, "Längsschnitt X=0 · ENTRIEGELT (V4: Kolben schiebt Schieber 6,5 mm nach −Y)")
zm = RIEGEL_Z0 + RIEGEL_T / 2
zeichne(axs[1, 0], lage(False), "XY", zm, f"Draufsicht-Schnitt Z={zm} · VERRIEGELT: Schlitz umgreift Nutkern Ø10")
zeichne(axs[1, 1], lage(True), "XY", zm, f"Draufsicht-Schnitt Z={zm} · ENTRIEGELT: großes Loch Ø15 über Zapfen Ø14")
for ax in axs[0]: ax.set_xlim(-36, 44); ax.set_ylim(-22, 30)
for ax in axs[1]: ax.set_xlim(-26, 26); ax.set_ylim(-36, 44)
plt.tight_layout(); plt.savefig("kupplung/schnitte_kupplung.png"); print("ok")
