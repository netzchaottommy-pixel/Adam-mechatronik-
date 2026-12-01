#!/usr/bin/env python3
"""Kollisionsprüfung ADAM Greifer-Werkstatt.
Koordinaten in mm: X = Portalrichtung (Pos 0 bei X=0), Y = Tiefe (-Y = Bedienerseite), Z = Höhe über Grundplatte.
Aufruf: python3 kollision.py"""
import math

# ---------------- Festlegungen ----------------
POS = [0, 80, 160, 240]          # X1 = 80 (DSBC direkt), X2 = 160 (DSBC + Hubverdopplung)
Z_HUB = 50                       # 2x CMPG 16/25 parallel
C_DN = 200                       # Kupplungsebene bei Z unten
C_UP = C_DN + Z_HUB              # Kupplungsebene bei Z oben
FLANSCH, HALS = 8, 65            # Greiferflansch, schlanker Hals Ø14
GREIFPUNKT = 130                 # einheitliche Greifebene unter Kupplungsebene (alle Greifer)
GREIF_DN = C_DN - GREIFPUNKT     # = 70
GREIF_UP = C_UP - GREIFPUNKT     # = 120
FINGER_UEBERSTAND = 12           # Finger/Backen max. unter Greifebene
GABEL_DICKE = 6
GABEL_OBEN = C_DN - FLANSCH      # Flansch liegt auf der Gabel
REV_R, REV_X = 65, 240 + 65      # Revolver: Radius, Mitte (Platz 180° liegt unter Pos 3)
GREIFER_MAX_R = 25               # max. halbe Breite eines Greifers
ABLAGE_HALB = 35                 # Ablagen/Schlitten: 70 mm breit in X
SCHWENK_R = 36                   # größtes Teil beim Schwenken: Blech 60x40 -> halbe Diagonale
KAMERA_Y, KAMERA_RING_R = -100, 25
CMPG_Y_VORN = -34                # Vorderkante Z-Achse (CMPG 64 mm tief, Träger bei Y=+30)
STUETZE_R_X, STUETZE_Y = 430, 50 # rechte Portalstütze (40 x 40)

# Teile: Höhe über Greifpunkt (oben), unter Greifpunkt (unten), Ablage
TEILE = {  # name: (oben, unten, ablage, greifer)
    "Blechplatte":   (0,    1,  1, "T1"),
    "Apfel Ø50":     (25,  25,  2, "T2"),
    "Ei 45":         (22.5, 22.5, 2, "T3"),
    "Holzklotz 30":  (15,  15,  1, "T4"),
    "Folie":         (0,   0.1, 2, "T5"),
    "Gehäusedeckel": (0,    5,  1, "T6"),
}
ABLAGE_BODEN = {1: 50, 2: 35}    # Abwurfstelle (Rutsche beginnt hier und fällt zur Bedienerseite)
ABLAGE_WAND = {1: 70, 2: 65}
SCHLITTEN_OBEN = 25

ok_all = True
def check(name, wert, grenze, einheit="mm"):
    global ok_all
    ok = wert >= grenze
    ok_all &= ok
    print(f"  {'✔' if ok else '✘'} {name}: {wert:.1f} {einheit} (mind. {grenze})")

print("1  Höhen")
print(f"   Kupplung unten/oben {C_DN}/{C_UP}, Greifebene unten/oben {GREIF_DN}/{GREIF_UP}, Gabel oben {GABEL_OBEN}")
tiefster_greifer_oben = GREIF_UP - FINGER_UEBERSTAND

print("2  Teileplatz: Portal kommt waagerecht über das liegende Teil (S11) / Schlitten fährt unter den Greifer (S1)")
for n, (o, u, a, g) in TEILE.items():
    check(f"{n}: Fingerspitze über Teil-Oberkante", tiefster_greifer_oben - (GREIF_DN + o), 10)

print("3  Fahrt mit Teil über die Ablage robust (Teile für Ablage empfindlich fahren über Pos 1)")
for n, (o, u, a, g) in TEILE.items():
    if a == 2:
        check(f"{n}: Unterkante über Wand Ablage robust", GREIF_UP - u - ABLAGE_WAND[1], 10)

print("4  Ablegen: Abwurfhöhe und Finger über dem Rutschenboden")
for n, (o, u, a, g) in TEILE.items():
    fall = GREIF_DN - u - ABLAGE_BODEN[a]
    check(f"{n}: Teil über Boden (Fallhöhe {fall:.0f} mm, max. 45)", fall, 0)
    if g in ("T2", "T3", "T4"):
        check(f"{n}: Fingerspitze über Boden", GREIF_DN - FINGER_UEBERSTAND - ABLAGE_BODEN[a], 5)

print("5  Greiferwechsel: Hals in der Gabel")
hals_unten_oben = C_UP - FLANSCH - HALS
check("Greiferkörper unter Gabel-Unterseite bei Z oben (waagerecht einfahren)", (GABEL_OBEN - GABEL_DICKE) - hals_unten_oben, 5)
check("Kupplung über abgelegten Flanschen beim Drehen (S7)", C_UP - (GABEL_OBEN + FLANSCH), 40)

print("6  Revolver-Drehbereich")
dreh_min_x = REV_X - REV_R - GREIFER_MAX_R
check("Ablage empfindlich (Pos 2) bis Drehbereich", dreh_min_x - (POS[2] + ABLAGE_HALB), 10)
nachbar = 2 * REV_R * math.sin(math.radians(30))
check("Abstand Nachbargreifer im Revolver", nachbar - 2 * GREIFER_MAX_R, 10)
y = STUETZE_Y - 20
dx = math.sqrt(max(0, (REV_R + GREIFER_MAX_R) ** 2 - y ** 2))
check("rechte Stütze bis Drehbereich", (STUETZE_R_X - 20) - (REV_X + dx), 10)
check("Greifer an Pos 2 bis Drehbereich (Revolver darf drehen, während Portal an Pos 2 steht)", dreh_min_x - (POS[2] + GREIFER_MAX_R), 10)
print("   ✘→ Regel: Portal darf erst nach 'Revolver in Position' nach Pos 3 fahren (Greifer an Pos 3 läge im Drehbereich)")

print("7  Schwenken und Kamera")
check("Schwenkkreis an Pos 0 bis Ablage robust", (POS[1] - ABLAGE_HALB) - SCHWENK_R, 5)
check("Z-Achse bis Kamera-Ringlicht (Y)", (CMPG_Y_VORN) - (KAMERA_Y + KAMERA_RING_R), 20)
check("Schwenkkreis bis Kamera-Ringlicht (Y)", (-SCHWENK_R) - (KAMERA_Y + KAMERA_RING_R), 20)

print("8  Stationen nebeneinander")
check("Lücke Schlitten Pos 0 / Ablage Pos 1", POS[1] - 2 * ABLAGE_HALB, 8)
check("Lücke Ablage Pos 1 / Ablage Pos 2", POS[2] - POS[1] - 2 * ABLAGE_HALB, 8)

print("\nERGEBNIS:", "alles frei ✔" if ok_all else "Kollisionen ✘")
