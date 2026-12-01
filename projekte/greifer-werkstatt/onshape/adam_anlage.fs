// =====================================================================
//  ADAM Greifer-Werkstatt – Anlagen-Layout (ganze Anlage, vereinfacht)
//  Onshape FeatureScript. Koordinaten wie docs/10 (Kollisionsprüfung):
//  X = Portalrichtung (Pos 0 bei X = 0), Y = Tiefe (−Y = Bedienerseite),
//  Z = Höhe über der Grundplatte. Alle Maße in mm.
//
//  Zweck: Alle Baugruppen maßstäblich als Blöcke platzieren, offene Maße
//  einstellen und mit "Portal-Position" / "Z unten" die Bewegungen auf
//  Kollision prüfen. Die Druckteile selbst entstehen als eigene Features.
//
//  EINFÜGEN: neues Feature Studio, die ersten zwei Zeilen von Onshape
//  stehen lassen, alles ab "AB HIER EINFÜGEN" darunter einfügen.
// =====================================================================

// ===== AB HIER EINFÜGEN =====

export enum AdamPos
{
    annotation { "Name" : "Pos 0 · Teileplatz (X = 0)" }
    P0,
    annotation { "Name" : "Pos 1 · Ablage robust (X1)" }
    P1,
    annotation { "Name" : "Pos 2 · Ablage empfindlich (X2)" }
    P2,
    annotation { "Name" : "Pos 3 · Revolver (X1 + X2)" }
    P3
}

annotation { "Feature Type Name" : "ADAM Anlagen-Layout", "Feature Type Description" : "Ganze Greifer-Werkstatt als maßstäbliches Layout mit einstellbaren offenen Maßen" }
export const adamAnlage = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Portal-Position" }
        definition.pos is AdamPos;
        annotation { "Name" : "Z-Achse unten" }
        definition.zUnten is boolean;

        annotation { "Group Name" : "⚠ Offen – bitte einstellen (Holz / Aufstellung)", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Grundplatte Länge (X)" }
            isLength(definition.plL, { (millimeter) : [500, 800, 1500] } as LengthBoundSpec);
            annotation { "Name" : "Grundplatte Tiefe (Y)" }
            isLength(definition.plB, { (millimeter) : [400, 600, 1200] } as LengthBoundSpec);
            annotation { "Name" : "Grundplatte Dicke" }
            isLength(definition.plT, { (millimeter) : [8, 18, 40] } as LengthBoundSpec);
            annotation { "Name" : "Holz-Querschnitt (quadratisch)" }
            isLength(definition.holz, { (millimeter) : [20, 40, 100] } as LengthBoundSpec);
            annotation { "Name" : "Träger Unterkante (Höhe)" }
            isLength(definition.beamZ, { (millimeter) : [300, 410, 800] } as LengthBoundSpec);
            annotation { "Name" : "Stütze links X" }
            isLength(definition.colL, { (millimeter) : [-600, -260, 0] } as LengthBoundSpec);
            annotation { "Name" : "Stütze rechts X (≥ 430 wegen Revolver)" }
            isLength(definition.colR, { (millimeter) : [300, 430, 900] } as LengthBoundSpec);
            annotation { "Name" : "Ventilinsel X" }
            isLength(definition.vX, { (millimeter) : [-600, -200, 400] } as LengthBoundSpec);
            annotation { "Name" : "Ventilinsel Y" }
            isLength(definition.vY, { (millimeter) : [-300, 170, 300] } as LengthBoundSpec);
            annotation { "Name" : "Schaltschrank X" }
            isLength(definition.eX, { (millimeter) : [-600, -300, 400] } as LengthBoundSpec);
        }
        annotation { "Group Name" : "Achsen (aus Datenblättern)", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Hub X1 (DSBC-32-80)" }
            isLength(definition.hubX1, { (millimeter) : [20, 80, 300] } as LengthBoundSpec);
            annotation { "Name" : "Hub X2 (DSBC + Hubverdopplung)" }
            isLength(definition.hubX2, { (millimeter) : [40, 160, 600] } as LengthBoundSpec);
            annotation { "Name" : "Hub Z (2× CMPG 16/25)" }
            isLength(definition.hubZ, { (millimeter) : [20, 50, 200] } as LengthBoundSpec);
            annotation { "Name" : "DSBC Gehäuselänge" }
            isLength(definition.dsbcL, { (millimeter) : [80, 174, 400] } as LengthBoundSpec);
            annotation { "Name" : "DSBC Profilbreite" }
            isLength(definition.dsbcB, { (millimeter) : [30, 45, 80] } as LengthBoundSpec);
            annotation { "Name" : "Kupplungsebene bei Z oben" }
            isLength(definition.cUp, { (millimeter) : [150, 250, 500] } as LengthBoundSpec);
        }
        annotation { "Group Name" : "Greifer und Revolver", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Greifpunkt unter Kupplungsebene" }
            isLength(definition.greifL, { (millimeter) : [60, 130, 250] } as LengthBoundSpec);
            annotation { "Name" : "Hals-Länge" }
            isLength(definition.halsL, { (millimeter) : [20, 65, 150] } as LengthBoundSpec);
            annotation { "Name" : "Revolver Teilkreis-Radius" }
            isLength(definition.revR, { (millimeter) : [40, 65, 150] } as LengthBoundSpec);
            annotation { "Name" : "Anzahl Greifer" }
            isInteger(definition.nTools, { (unitless) : [2, 6, 12] } as IntegerBoundSpec);
            annotation { "Name" : "Greifer max. Ø" }
            isLength(definition.toolD, { (millimeter) : [20, 50, 100] } as LengthBoundSpec);
        }
        annotation { "Group Name" : "Stationen", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Schlitten Oberkante" }
            isLength(definition.schlZ, { (millimeter) : [10, 25, 100] } as LengthBoundSpec);
            annotation { "Name" : "Ablage robust: Abwurfhöhe" }
            isLength(definition.abl1Z, { (millimeter) : [10, 50, 150] } as LengthBoundSpec);
            annotation { "Name" : "Ablage empfindlich: Abwurfhöhe" }
            isLength(definition.abl2Z, { (millimeter) : [10, 35, 150] } as LengthBoundSpec);
            annotation { "Name" : "Stationsbreite (X)" }
            isLength(definition.statB, { (millimeter) : [30, 70, 150] } as LengthBoundSpec);
            annotation { "Name" : "Kamera Y" }
            isLength(definition.camY, { (millimeter) : [-300, -100, 0] } as LengthBoundSpec);
        }
    }
    {
        const mm = millimeter;
        const h = definition.holz;
        const bz = definition.beamZ;
        const beamY = 50 * mm;
        const posX = [0 * mm, definition.hubX1, definition.hubX2, definition.hubX1 + definition.hubX2];
        const pi = definition.pos == AdamPos.P0 ? 0 : (definition.pos == AdamPos.P1 ? 1 : (definition.pos == AdamPos.P2 ? 2 : 3));
        const x = posX[pi];
        const x1on = (pi == 1 || pi == 3) ? 1 : 0;
        const zs = definition.zUnten ? definition.hubZ : 0 * mm;
        const c = definition.cUp - zs;                    // aktuelle Kupplungsebene
        const revX = posX[3] + definition.revR;

        // ---- Grundplatte, Portal ----
        const xMin = definition.colL - 60 * mm;
        nameIt(context, box(context, id, "platte", xMin, xMin + definition.plL, -definition.plB / 2, definition.plB / 2, -definition.plT, 0 * mm), "Grundplatte", color(0.69, 0.54, 0.33));
        nameIt(context, box(context, id, "stL", definition.colL - h / 2, definition.colL + h / 2, beamY - h / 2, beamY + h / 2, 0 * mm, bz + h), "Stütze links", color(0.79, 0.64, 0.42));
        nameIt(context, box(context, id, "stR", definition.colR - h / 2, definition.colR + h / 2, beamY - h / 2, beamY + h / 2, 0 * mm, bz + h), "Stütze rechts", color(0.79, 0.64, 0.42));
        nameIt(context, box(context, id, "traeger", definition.colL - h / 2 - 20 * mm, definition.colR + h / 2 + 10 * mm, beamY - h / 2, beamY + h / 2, bz, bz + h), "Träger", color(0.79, 0.64, 0.42));
        nameIt(context, box(context, id, "fuehrung", -230 * mm, posX[3] + 50 * mm, beamY - h / 2 - 8 * mm, beamY - h / 2, bz + 4 * mm, bz + h - 4 * mm), "P52 Gleitführung", color(0.91, 0.71, 0.55));

        // ---- X1: Zylinder fest am Träger, Wagen X1 ----
        const dB = definition.dsbcB;
        nameIt(context, box(context, id, "dsbc1", -275 * mm, -275 * mm + definition.dsbcL, beamY - dB / 2, beamY + dB / 2, bz + h, bz + h + dB), "DSBC X1", color(0.76, 0.79, 0.81));
        const w1x = -130 * mm + x1on * definition.hubX1;
        nameIt(context, box(context, id, "wagen1", w1x - 90 * mm, w1x + 90 * mm, beamY - h / 2 - 34 * mm, beamY - h / 2 - 8 * mm, bz - 6 * mm, bz + h), "P40 Wagen X1", color(0.91, 0.71, 0.55));
        nameIt(context, box(context, id, "dsbc2", w1x - 85 * mm, w1x - 85 * mm + definition.dsbcL, -28 * mm - dB / 2, -28 * mm + dB / 2, bz - 10 * mm, bz - 10 * mm + dB), "DSBC X2 (mit Hubverdopplung)", color(0.76, 0.79, 0.81));

        // ---- Wagen X2 und Z-Achse ----
        nameIt(context, box(context, id, "wagen2", x - 32 * mm, x + 32 * mm, beamY - h / 2 - 34 * mm, beamY - h / 2 - 8 * mm, bz - 6 * mm, bz + h), "P41 Wagen X2", color(0.91, 0.71, 0.55));
        const cTop = definition.cUp;                       // Bezug Z oben
        nameIt(context, box(context, id, "cmpg1", x - 15 * mm, x + 15 * mm, -34 * mm, 30 * mm, cTop + 116 * mm, cTop + 187 * mm), "CMPG 1 (fest)", color(0.76, 0.79, 0.81));
        nameIt(context, box(context, id, "cmpg2", x - 15 * mm, x + 15 * mm, -34 * mm, 30 * mm, cTop + 35 * mm - zs / 2, cTop + 116 * mm - zs / 2), "CMPG 2 + L-Winkel", color(0.76, 0.79, 0.81));
        nameIt(context, box(context, id, "schwenk", x - 25 * mm, x + 25 * mm, -25 * mm, 25 * mm, c + 24 * mm, c + 59 * mm), "Schwenkeinheit", color(0.91, 0.71, 0.55));
        nameIt(context, box(context, id, "kupplung", x - 23 * mm, x + 23 * mm, -32.5 * mm, 40 * mm, c, c + 24 * mm), "Kupplung (Detail: Feature ADAM Schnellkupplung)", color(0.85, 0.41, 0.16));
        tool(context, id, "tool", vector(x, 0 * mm, c), definition, "Greifer (gekuppelt)");

        // ---- Revolver ----
        const gabel = definition.cUp - definition.hubZ - 8 * mm;   // Gabeloberkante
        nameIt(context, cyl(context, id, "revS", vector(revX, 0 * mm, 0 * mm), vector(revX, 0 * mm, gabel - 6 * mm), 9 * mm), "Revolversäule", color(0.91, 0.71, 0.55));
        nameIt(context, cyl(context, id, "revN", vector(revX, 0 * mm, gabel - 6 * mm), vector(revX, 0 * mm, gabel), definition.revR + 8 * mm), "Revolverscheibe (vereinfacht)", color(0.91, 0.71, 0.55));
        nameIt(context, box(context, id, "revM", revX - 20 * mm, revX + 20 * mm, -14 * mm, 14 * mm, gabel + 6 * mm, gabel + 40 * mm), "Revolvermotor", color(0.17, 0.19, 0.21));
        for (var i = 1; i < definition.nTools; i += 1)
        {
            const a = 180 * degree + i * 360 * degree / definition.nTools;
            tool(context, id, "rt" ~ i, vector(revX + definition.revR * cos(a), definition.revR * sin(a), definition.cUp - definition.hubZ), definition, "Greifer im Revolver " ~ (i + 1));
        }

        // ---- Stationen ----
        const sb = definition.statB / 2;
        nameIt(context, box(context, id, "schlittenF", -20 * mm, 20 * mm, definition.camY - 50 * mm, 45 * mm, 0 * mm, definition.schlZ - 11 * mm), "P68 Schlittenführung", color(0.91, 0.71, 0.55));
        nameIt(context, box(context, id, "schlitten", -sb / 2 - 17.5 * mm, sb / 2 + 17.5 * mm, -35 * mm, 35 * mm, definition.schlZ - 11 * mm, definition.schlZ), "P67 Teileschlitten (an Pos 0)", color(0.91, 0.71, 0.55));
        nameIt(context, box(context, id, "kamS", -6 * mm, 6 * mm, definition.camY - 60 * mm, definition.camY - 48 * mm, 0 * mm, 234 * mm), "P72 Kamerasäule", color(0.91, 0.71, 0.55));
        nameIt(context, box(context, id, "kamA", -14 * mm, 14 * mm, definition.camY - 60 * mm, definition.camY + 14 * mm, 214 * mm, 234 * mm), "P73 Kameraarm + ESP32-S3", color(0.91, 0.71, 0.55));
        nameIt(context, box(context, id, "abl1", posX[1] - sb, posX[1] + sb, -150 * mm, 20 * mm, 0 * mm, definition.abl1Z), "P75 Ablage robust (Rutsche, vereinfacht)", color(0.91, 0.71, 0.55));
        nameIt(context, box(context, id, "abl2", posX[2] - sb, posX[2] + sb, -150 * mm, 20 * mm, 0 * mm, definition.abl2Z), "P76 Ablage empfindlich (Rutsche, vereinfacht)", color(0.91, 0.71, 0.55));

        // ---- Pneumatik, Elektrik ----
        nameIt(context, box(context, id, "insel", definition.vX, definition.vX + 110 * mm, definition.vY - 25 * mm, definition.vY + 25 * mm, 0 * mm, 52 * mm), "Ventilinsel 6× VUVG", color(0.29, 0.34, 0.39));
        nameIt(context, box(context, id, "logo", definition.eX, definition.eX + 150 * mm, 200 * mm, 245 * mm, 0 * mm, 110 * mm), "LOGO! + DM16 + Netzteil", color(0.60, 0.65, 0.70));
        nameIt(context, box(context, id, "pult", definition.eX, definition.eX + 80 * mm, -definition.plB / 2 + 10 * mm, -definition.plB / 2 + 60 * mm, 0 * mm, 34 * mm), "P80 Bedienpult", color(0.91, 0.71, 0.55));
        nameIt(context, cyl(context, id, "saeule", vector(definition.colR - 30 * mm, -definition.plB / 2 + 40 * mm, 0 * mm), vector(definition.colR - 30 * mm, -definition.plB / 2 + 40 * mm, 190 * mm), 11 * mm), "Signalsäule", color(0.95, 0.75, 0.15));

        // ---- Hinweis zu den wichtigsten Abständen ----
        const lowest = c - definition.greifL - 12 * mm;
        reportFeatureInfo(context, id, "Pos " ~ pi ~ (definition.zUnten ? ", Z unten" : ", Z oben") ~ " · Greifpunkt auf " ~ roundToPrecision((c - definition.greifL) / mm, 1) ~ " mm, tiefste Fingerspitze " ~ roundToPrecision(lowest / mm, 1) ~ " mm");
    });

// ---------------- Greifer (vereinfacht: Flansch, Hals, Körper bis Greifpunkt) ----------------
function tool(context is Context, id is Id, name is string, top is Vector, definition is map, label is string)
{
    const mm = millimeter;
    const fl = cyl(context, id, name ~ "f", top + vector(0, 0, -8) * mm, top, 20 * mm);
    const ha = cyl(context, id, name ~ "h", top + vector(0 * mm, 0 * mm, -8 * mm - definition.halsL), top + vector(0, 0, -8) * mm, 7 * mm);
    const ko = cyl(context, id, name ~ "k", top + vector(0 * mm, 0 * mm, -definition.greifL), top + vector(0 * mm, 0 * mm, -8 * mm - definition.halsL), definition.toolD / 2);
    const all = qUnion([fl, ha, ko]);
    opBoolean(context, id + (name ~ "u"), { "tools" : all, "operationType" : BooleanOperationType.UNION });
    nameIt(context, all, label, color(0.85, 0.41, 0.16));
}

// ---------------- Hilfsfunktionen ----------------
function box(context is Context, id is Id, name is string, x0, x1, y0, y1, z0, z1) returns Query
{
    fCuboid(context, id + name, { "corner1" : vector(x0, y0, z0), "corner2" : vector(x1, y1, z1) });
    return qCreatedBy(id + name, EntityType.BODY);
}

function cyl(context is Context, id is Id, name is string, p0 is Vector, p1 is Vector, radius) returns Query
{
    fCylinder(context, id + name, { "bottomCenter" : p0, "topCenter" : p1, "radius" : radius });
    return qCreatedBy(id + name, EntityType.BODY);
}

function nameIt(context is Context, bodies is Query, name is string, c is Color)
{
    setProperty(context, { "entities" : bodies, "propertyType" : PropertyType.NAME, "value" : name });
    setProperty(context, { "entities" : bodies, "propertyType" : PropertyType.APPEARANCE, "value" : c });
}
