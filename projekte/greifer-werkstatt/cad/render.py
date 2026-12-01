#!/usr/bin/env python3
"""Einfache Vorschaubilder (PNG) aus CadQuery-Teilen mit matplotlib."""
import sys, numpy as np, matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from mpl_toolkits.mplot3d.art3d import Poly3DCollection

def mesh(shape, tol=0.15):
    v, t = shape.val().tessellate(tol, 0.3)
    v = np.array([(p.x, p.y, p.z) for p in v]); return v[np.array(t)]

def zeichne(ax, teile, elev=25, azim=-60, titel=""):
    licht = np.array([0.4, -0.5, 0.8]); licht /= np.linalg.norm(licht)
    allp = []
    for shape, farbe in teile:
        tri = mesh(shape)
        n = np.cross(tri[:, 1] - tri[:, 0], tri[:, 2] - tri[:, 0])
        n /= (np.linalg.norm(n, axis=1)[:, None] + 1e-9)
        h = 0.45 + 0.55 * np.clip(n @ licht, 0, 1)
        c = np.array(matplotlib.colors.to_rgb(farbe))[None, :] * h[:, None]
        ax.add_collection3d(Poly3DCollection(tri, facecolors=np.clip(c, 0, 1), edgecolor="none"))
        allp.append(tri.reshape(-1, 3))
    p = np.vstack(allp); mn, mx = p.min(0), p.max(0); m = (mn + mx) / 2; r = (mx - mn).max() / 2
    ax.set_xlim(m[0]-r, m[0]+r); ax.set_ylim(m[1]-r, m[1]+r); ax.set_zlim(m[2]-r, m[2]+r)
    ax.set_box_aspect((1, 1, 1)); ax.view_init(elev, azim); ax.set_axis_off(); ax.set_title(titel, fontsize=11)
