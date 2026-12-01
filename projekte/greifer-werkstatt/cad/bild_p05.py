import matplotlib; matplotlib.use("Agg"); import matplotlib.pyplot as plt
from matplotlib.patches import PathPatch
from kupplung import TEILE
from render import zeichne
from schnitte_kupplung import schnitt
P = TEILE["P05_greiferflansch_hals65"]
fig = plt.figure(figsize=(13, 7), dpi=110)
ax = fig.add_subplot(1, 3, 1, projection="3d"); zeichne(ax, [(P, "#e07a2f")], elev=20, azim=-55, titel="P05 Greiferflansch, von schräg oben")
ax = fig.add_subplot(1, 3, 2, projection="3d"); zeichne(ax, [(P, "#e07a2f")], elev=-25, azim=-35, titel="von unten (Pad für den Greiferkörper)")
ax = fig.add_subplot(1, 3, 3)
for p in schnitt(P, "YZ", 0.0): ax.add_patch(PathPatch(p, facecolor="#f0a868", edgecolor="#222", lw=0.6))
ax.set_aspect("equal"); ax.set_xlim(-25, 25); ax.set_ylim(-85, 15); ax.grid(alpha=.3); ax.set_title("Schnitt (Maße in mm)")
for z, t in [(12, "Zapfen Ø14 mit Riegelnut"), (0, "Kupplungsebene / Flansch Ø40"), (-8, "Flansch-Unterseite\n(liegt auf der Revolvergabel)"),
             (-40, "Hals Ø14, Schlüsselfläche SW12\n65 mm lang, Luftkanal Ø3"), (-76, "Pad Ø24, 3× M3\n→ Greiferkörper")]:
    ax.annotate(t, xy=(7 if z > -70 else 12, z), xytext=(17, z), fontsize=8, va="center", arrowprops=dict(arrowstyle="-", lw=.5))
ax.set_xlim(-25, 60)
plt.tight_layout(); plt.savefig("kupplung/P05_ansicht.png"); print("ok")
