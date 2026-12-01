// =====================================================================
//  ADAM Greifer-Werkstatt – Schnellkupplung (Werkzeugwechsler)
//  Onshape FeatureScript. Maßgleich zum CadQuery-Modell cad/kupplung.py.
//
//  EINFÜGEN: In Onshape ein neues "Feature Studio" anlegen. Die ersten
//  beiden Zeilen, die Onshape dort automatisch einträgt (FeatureScript-
//  Version und import "onshape/std/common.fs"), STEHEN LASSEN und alles
//  ab der Zeile "// ===== AB HIER EINFÜGEN =====" darunter einfügen.
//
//  Koordinaten: Ursprung = Mitte Kupplungsebene, Z nach oben (Portal).
//  Riegel und Kolben liegen in Y-Richtung.
// =====================================================================

// ===== AB HIER EINFÜGEN =====

annotation { "Feature Type Name" : "ADAM Schnellkupplung", "Feature Type Description" : "Kupplung P01 bis P08 und Greiferflansch P05 der ADAM Greifer-Werkstatt" }
export const adamKupplung = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Group Name" : "! Offen - bitte einstellen (Bestand / Drucker)", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Druckspiel pro Seite" }
            isLength(definition.sp, { (millimeter) : [0, 0.2, 1] } as LengthBoundSpec);
            annotation { "Name" : "O-Ring Stirn: Innen-D" }
            isLength(definition.orStirnD, { (millimeter) : [2, 6, 20] } as LengthBoundSpec);
            annotation { "Name" : "O-Ring Stirn: Schnur" }
            isLength(definition.orStirnS, { (millimeter) : [0.5, 1.5, 4] } as LengthBoundSpec);
            annotation { "Name" : "O-Ring Kolben: Innen-D" }
            isLength(definition.orKolbD, { (millimeter) : [2, 7, 20] } as LengthBoundSpec);
            annotation { "Name" : "O-Ring Kolben: Schnur" }
            isLength(definition.orKolbS, { (millimeter) : [0.5, 1.5, 4] } as LengthBoundSpec);
            annotation { "Name" : "Federtasche D (Feder-D + Spiel)" }
            isLength(definition.federTasche, { (millimeter) : [3, 7, 12] } as LengthBoundSpec);
            annotation { "Name" : "Bohrung Einschmelzmutter M3" }
            isLength(definition.einsM3, { (millimeter) : [3, 4.2, 6] } as LengthBoundSpec);
            annotation { "Name" : "Bohrung Einschmelzmutter M5" }
            isLength(definition.einsM5, { (millimeter) : [5, 6.4, 9] } as LengthBoundSpec);
        }
        annotation { "Group Name" : "Zapfen und Riegel", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Zapfen D" }
            isLength(definition.zapfD, { (millimeter) : [8, 14, 30] } as LengthBoundSpec);
            annotation { "Name" : "Zapfen Hoehe" }
            isLength(definition.zapfH, { (millimeter) : [8, 12, 30] } as LengthBoundSpec);
            annotation { "Name" : "Zentrierkegel D unten" }
            isLength(definition.kegelD, { (millimeter) : [10, 20, 40] } as LengthBoundSpec);
            annotation { "Name" : "Riegelnut Kern-D" }
            isLength(definition.nutKern, { (millimeter) : [5, 10, 25] } as LengthBoundSpec);
            annotation { "Name" : "Riegeldicke" }
            isLength(definition.riegelT, { (millimeter) : [1.5, 3, 6] } as LengthBoundSpec);
            annotation { "Name" : "Entriegelungsweg" }
            isLength(definition.hub, { (millimeter) : [3, 6.5, 15] } as LengthBoundSpec);
            annotation { "Name" : "Kolben D" }
            isLength(definition.kolbD, { (millimeter) : [6, 10, 20] } as LengthBoundSpec);
        }
        annotation { "Group Name" : "Greiferflansch P05", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Flansch D" }
            isLength(definition.flD, { (millimeter) : [25, 40, 80] } as LengthBoundSpec);
            annotation { "Name" : "Flansch Dicke" }
            isLength(definition.flH, { (millimeter) : [4, 8, 20] } as LengthBoundSpec);
            annotation { "Name" : "Hals Laenge (> Z-Hub + Gabel)" }
            isLength(definition.halsL, { (millimeter) : [20, 65, 150] } as LengthBoundSpec);
            annotation { "Name" : "Hals Schluesselweite" }
            isLength(definition.halsSW, { (millimeter) : [6, 12, 30] } as LengthBoundSpec);
        }
        annotation { "Name" : "Explosionsansicht (Teile auseinander)" }
        definition.explode is boolean;
        annotation { "Name" : "Riegel in Entriegelt-Stellung zeigen" }
        definition.entriegelt is boolean;
    }
    {
        const sp = definition.sp;
        const zapfD = definition.zapfD;
        const zapfH = definition.zapfH;
        const kegelD = definition.kegelD;
        const kegelH = 3 * millimeter;
        const nutZ0 = 5.8 * millimeter;
        const nutZ1 = 9.0 * millimeter;
        const rT = definition.riegelT;
        const rB = 18 * millimeter;
        const rZ0 = 6.0 * millimeter;
        const zm = rZ0 + rT / 2;
        const hub = definition.hub;
        const gX = 46 * millimeter;
        const gY0 = -32.5 * millimeter;
        const gY1 = 40 * millimeter;
        const gH = 24 * millimeter;
        const bohrGrund = zapfH + 0.2 * millimeter;
        const kolbD = definition.kolbD;
        const kolbY0 = 22.5 * millimeter;
        const stangeD = 5 * millimeter;
        const luft = 3 * millimeter;
        const flD = definition.flD;
        const flH = definition.flH;
        const halsD = 14 * millimeter;
        const halsSW = definition.halsSW;
        const halsL = definition.halsL;
        const padD = 24 * millimeter;
        const padH = 6 * millimeter;
        const einsM3 = definition.einsM3;
        const einsM5 = definition.einsM5;
        const shift = definition.entriegelt ? -hub : 0 * millimeter;

        // ---------------- P05 Greiferflansch ----------------
        const flansch = cyl(context, id, "fl", vector(0, 0, -1) * flH, vector(0, 0, 0) * millimeter, flD / 2);
        fCone(context, id + "kegel", { "bottomCenter" : vector(0, 0, 0) * millimeter, "topCenter" : vector(0 * millimeter, 0 * millimeter, kegelH), "bottomRadius" : kegelD / 2, "topRadius" : zapfD / 2 });
        const z1 = cyl(context, id, "z1", vector(0 * millimeter, 0 * millimeter, kegelH), vector(0 * millimeter, 0 * millimeter, nutZ0), zapfD / 2);
        const z2 = cyl(context, id, "z2", vector(0 * millimeter, 0 * millimeter, nutZ0), vector(0 * millimeter, 0 * millimeter, nutZ1), definition.nutKern / 2);
        const z3 = cyl(context, id, "z3", vector(0 * millimeter, 0 * millimeter, nutZ1), vector(0 * millimeter, 0 * millimeter, zapfH), zapfD / 2);
        const hals = cyl(context, id, "hals", vector(0 * millimeter, 0 * millimeter, -flH - halsL), vector(0 * millimeter, 0 * millimeter, -flH), halsD / 2);
        const pad = cyl(context, id, "pad", vector(0 * millimeter, 0 * millimeter, -flH - halsL - padH), vector(0 * millimeter, 0 * millimeter, -flH - halsL), padD / 2);
        const p05 = qUnion([flansch, qCreatedBy(id + "kegel", EntityType.BODY), z1, z2, z3, hals, pad]);
        opBoolean(context, id + "p05u", { "tools" : p05, "operationType" : BooleanOperationType.UNION });
        // Schlüsselflächen am Hals
        const f1 = kbox(context, id, "sw1", -halsD, halsD, halsSW / 2, halsD, -flH - halsL, -flH);
        const f2 = kbox(context, id, "sw2", -halsD, halsD, -halsD, -halsSW / 2, -flH - halsL, -flH);
        // Passstift-Löcher (Ø4 bei +X, Ø5 bei -X), Luftkanal, 3x M3 im Pad
        const s1 = cyl(context, id, "s1", vector(15 * millimeter, 0 * millimeter, -6 * millimeter), vector(15 * millimeter, 0 * millimeter, 0.01 * millimeter), (4 * millimeter + 2 * sp + 0.1 * millimeter) / 2);
        const s2 = cyl(context, id, "s2", vector(-15 * millimeter, 0 * millimeter, -6 * millimeter), vector(-15 * millimeter, 0 * millimeter, 0.01 * millimeter), (5 * millimeter + 2 * sp + 0.1 * millimeter) / 2);
        const lk = cyl(context, id, "lk", vector(0 * millimeter, 0 * millimeter, -flH - halsL - padH - 1 * millimeter), vector(0 * millimeter, 0 * millimeter, zapfH + 1 * millimeter), luft / 2);
        var tools05 = [f1, f2, s1, s2, lk];
        for (var i = 0; i < 3; i += 1)
        {
            const a = (90 + i * 120) * degree;
            tools05 = append(tools05, cyl(context, id, "pm" ~ i, vector(8.5 * cos(a), 8.5 * sin(a), 0) * millimeter + vector(0 * millimeter, 0 * millimeter, -flH - halsL - padH - 0.5 * millimeter),
                        vector(8.5 * cos(a), 8.5 * sin(a), 0) * millimeter + vector(0 * millimeter, 0 * millimeter, -flH - halsL + 0.5 * millimeter), 1.7 * millimeter));
        }
        opBoolean(context, id + "p05c", { "tools" : qUnion(tools05), "targets" : p05, "operationType" : BooleanOperationType.SUBTRACTION });
        nameIt(context, p05, "P05 Greiferflansch", color(0.78, 0.53, 0.25));

        // ---------------- P01 Kupplungsgehäuse ----------------
        const g = kbox(context, id, "g", -gX / 2, gX / 2, gY0, gY1, 0 * millimeter, gH);
        var gTools = [];
        fCone(context, id + "gk", { "bottomCenter" : vector(0, 0, -0.01) * millimeter, "topCenter" : vector(0 * millimeter, 0 * millimeter, kegelH), "bottomRadius" : kegelD / 2 + sp, "topRadius" : zapfD / 2 + sp });
        gTools = append(gTools, qCreatedBy(id + "gk", EntityType.BODY));
        gTools = append(gTools, cyl(context, id, "gb", vector(0 * millimeter, 0 * millimeter, kegelH - 0.01 * millimeter), vector(0 * millimeter, 0 * millimeter, bohrGrund), zapfD / 2 + sp));
        // Nut für Stirn-O-Ring (1,0 tief) als Ringwerkzeug
        const ra = cyl(context, id, "ra", vector(0 * millimeter, 0 * millimeter, bohrGrund - 0.01 * millimeter), vector(0 * millimeter, 0 * millimeter, bohrGrund + 1 * millimeter), (definition.orStirnD + 2 * definition.orStirnS + 0.2 * millimeter) / 2);
        const ri = cyl(context, id, "ri", vector(0 * millimeter, 0 * millimeter, bohrGrund - 0.1 * millimeter), vector(0 * millimeter, 0 * millimeter, bohrGrund + 1.1 * millimeter), (definition.orStirnD - 0.2 * millimeter) / 2);
        opBoolean(context, id + "ring", { "tools" : ri, "targets" : ra, "operationType" : BooleanOperationType.SUBTRACTION });
        gTools = append(gTools, ra);
        // Luftkanal V5: hoch, dann zur Seite -X, M5-Einschmelzmutter
        gTools = append(gTools, cyl(context, id, "l1", vector(0 * millimeter, 0 * millimeter, bohrGrund - 0.01 * millimeter), vector(0, 0, 19.5) * millimeter, luft / 2));
        gTools = append(gTools, cyl(context, id, "l2", vector(-gX / 2 - 0.5 * millimeter, 0 * millimeter, 18 * millimeter), vector(0, 0, 18) * millimeter, luft / 2));
        gTools = append(gTools, cyl(context, id, "l3", vector(-gX / 2 - 0.01 * millimeter, 0 * millimeter, 18 * millimeter), vector(-gX / 2 + 8 * millimeter, 0 * millimeter, 18 * millimeter), einsM5 / 2));
        // Schieberkanal, zur Seite +X offen
        gTools = append(gTools, kbox(context, id, "kan", -rB / 2 - 2 * sp, gX / 2 + 0.1 * millimeter, -16.8 * millimeter, 20.3 * millimeter, rZ0, rZ0 + rT + 0.4 * millimeter));
        // Federtasche -Y, Stangenführung und Kolbenbohrung +Y
        gTools = append(gTools, cyl(context, id, "ft", vector(0 * millimeter, gY0 - 0.5 * millimeter, zm), vector(0 * millimeter, -16.3 * millimeter, zm), definition.federTasche / 2));
        gTools = append(gTools, cyl(context, id, "st", vector(0 * millimeter, 12 * millimeter, zm), vector(0 * millimeter, kolbY0 + 0.2 * millimeter, zm), (stangeD + 0.6 * millimeter) / 2));
        gTools = append(gTools, cyl(context, id, "kb", vector(0 * millimeter, kolbY0, zm), vector(0 * millimeter, gY1 + 0.5 * millimeter, zm), kolbD / 2 + sp));
        // Einschmelzmuttern Deckel (±Y), Seitenleiste (+X), oben (Schwenkeinheit)
        for (var x in [-13, 13])
        {
            gTools = append(gTools, cyl(context, id, "dp" ~ (x + 20), vector(x * millimeter, gY1 - 6 * millimeter, zm), vector(x * millimeter, gY1 + 0.01 * millimeter, zm), einsM3 / 2));
            gTools = append(gTools, cyl(context, id, "dm" ~ (x + 20), vector(x * millimeter, gY0 - 0.01 * millimeter, zm), vector(x * millimeter, gY0 + 6 * millimeter, zm), einsM3 / 2));
        }
        for (var y in [-12, 24])
        {
            gTools = append(gTools, cyl(context, id, "sl" ~ (y + 20), vector(gX / 2 - 6 * millimeter, y * millimeter, 16 * millimeter), vector(gX / 2 + 0.01 * millimeter, y * millimeter, 16 * millimeter), einsM3 / 2));
        }
        var k = 0;
        for (var p in [[-18, -24], [18, -24], [-18, 30], [18, 30]])
        {
            gTools = append(gTools, cyl(context, id, "bf" ~ k, vector(p[0], p[1], 0) * millimeter + vector(0 * millimeter, 0 * millimeter, gH - 6 * millimeter), vector(p[0], p[1], 0) * millimeter + vector(0 * millimeter, 0 * millimeter, gH + 0.01 * millimeter), einsM3 / 2));
            k += 1;
        }
        // Taster: Stiftbohrung, Tasche 6,6 x 6,6, Kabelnut
        gTools = append(gTools, cyl(context, id, "tb", vector(15, 10, -0.5) * millimeter, vector(15, 10, 16.5) * millimeter, 1.7 * millimeter));
        gTools = append(gTools, kbox(context, id, "tt", 11.7 * millimeter, 18.3 * millimeter, 6.7 * millimeter, 13.3 * millimeter, 16 * millimeter, gH + 0.1 * millimeter));
        gTools = append(gTools, kbox(context, id, "tn", 13.5 * millimeter, gX / 2 + 0.1 * millimeter, 8.5 * millimeter, 11.5 * millimeter, gH - 2.5 * millimeter, gH + 0.1 * millimeter));
        opBoolean(context, id + "gc", { "tools" : qUnion(gTools), "targets" : g, "operationType" : BooleanOperationType.SUBTRACTION });
        // Passstifte angeformt
        const pa = cyl(context, id, "pa", vector(15, 0, -5) * millimeter, vector(15, 0, 0.01) * millimeter, 2 * millimeter);
        const pb = cyl(context, id, "pb", vector(-15, 0, -5) * millimeter, vector(-15, 0, 0.01) * millimeter, 2.5 * millimeter);
        const p01 = qUnion([g, pa, pb]);
        opBoolean(context, id + "gu", { "tools" : p01, "operationType" : BooleanOperationType.UNION });
        nameIt(context, p01, "P01 Kupplungsgehaeuse", color(0.85, 0.41, 0.16));

        // ---------------- P03 Riegelschieber (Schlüsselloch) ----------------
        const r = kbox(context, id, "r", -rB / 2, rB / 2, -9.5 * millimeter + shift, 19.5 * millimeter + shift, rZ0, rZ0 + rT);
        const schlitzEnde = hub - 7.1 * millimeter;
        const rl = cyl(context, id, "rl", vector(0 * millimeter, hub + shift, rZ0 - 0.5 * millimeter), vector(0 * millimeter, hub + shift, rZ0 + rT + 0.5 * millimeter), 7.5 * millimeter);
        const rs = kbox(context, id, "rs", -5.2 * millimeter, 5.2 * millimeter, schlitzEnde + shift, hub + shift, rZ0 - 0.5 * millimeter, rZ0 + rT + 0.5 * millimeter);
        const re = cyl(context, id, "re", vector(0 * millimeter, schlitzEnde + shift, rZ0 - 0.5 * millimeter), vector(0 * millimeter, schlitzEnde + shift, rZ0 + rT + 0.5 * millimeter), 5.2 * millimeter);
        opBoolean(context, id + "rc", { "tools" : qUnion([rl, rs, re]), "targets" : r, "operationType" : BooleanOperationType.SUBTRACTION });
        nameIt(context, r, "P03 Riegelschieber", color(0.95, 0.94, 0.92));

        // ---------------- P02 Entriegelungskolben ----------------
        const kk = cyl(context, id, "kk", vector(0 * millimeter, 29 * millimeter + shift, zm), vector(0 * millimeter, 37 * millimeter + shift, zm), (kolbD - 0.2 * millimeter) / 2);
        const ks = cyl(context, id, "ks", vector(0 * millimeter, 19.5 * millimeter + shift, zm), vector(0 * millimeter, 29.01 * millimeter + shift, zm), stangeD / 2);
        const p02 = qUnion([kk, ks]);
        opBoolean(context, id + "ku", { "tools" : p02, "operationType" : BooleanOperationType.UNION });
        const s = definition.orKolbS;
        const na = cyl(context, id, "na", vector(0 * millimeter, 33 * millimeter + shift - s * 0.65, zm), vector(0 * millimeter, 33 * millimeter + shift + s * 0.65, zm), kolbD);
        const ni = cyl(context, id, "ni", vector(0 * millimeter, 33 * millimeter + shift - s, zm), vector(0 * millimeter, 33 * millimeter + shift + s, zm), (definition.orKolbD + 0.4 * millimeter) / 2);
        opBoolean(context, id + "nr", { "tools" : ni, "targets" : na, "operationType" : BooleanOperationType.SUBTRACTION });
        opBoolean(context, id + "kc", { "tools" : na, "targets" : p02, "operationType" : BooleanOperationType.SUBTRACTION });
        nameIt(context, p02, "P02 Entriegelungskolben", color(0.24, 0.53, 0.82));

        // ---------------- P03b Druckstück ----------------
        const dz = kbox(context, id, "dz", -2 * millimeter, 2 * millimeter, -17.3 * millimeter + shift, -9.5 * millimeter + shift, rZ0 + 0.3 * millimeter, rZ0 + rT - 0.3 * millimeter);
        const dc = cyl(context, id, "dc", vector(0 * millimeter, -19.3 * millimeter + shift, zm), vector(0 * millimeter, -17.29 * millimeter + shift, zm), (definition.federTasche - 0.6 * millimeter) / 2);
        const dn = cyl(context, id, "dn", vector(0 * millimeter, -21.3 * millimeter + shift, zm), vector(0 * millimeter, -19.29 * millimeter + shift, zm), 1.9 * millimeter);
        const p03b = qUnion([dz, dc, dn]);
        opBoolean(context, id + "du", { "tools" : p03b, "operationType" : BooleanOperationType.UNION });
        nameIt(context, p03b, "P03b Druckstueck", color(0.95, 0.94, 0.92));

        // ---------------- P04 Kolbendeckel, P04b Federdeckel ----------------
        const kd = kbox(context, id, "kd", -gX / 2 + 2 * millimeter, gX / 2 - 2 * millimeter, gY1, gY1 + 4 * millimeter, zm - 7 * millimeter, zm + 7 * millimeter);
        const kdz = cyl(context, id, "kdz", vector(0 * millimeter, gY1 - 1.5 * millimeter, zm), vector(0 * millimeter, gY1 + 0.01 * millimeter, zm), (kolbD - 0.1 * millimeter) / 2);
        const p04 = qUnion([kd, kdz]);
        opBoolean(context, id + "kdu", { "tools" : p04, "operationType" : BooleanOperationType.UNION });
        opBoolean(context, id + "kdc", { "tools" : qUnion([
                        cyl(context, id, "kdl", vector(0 * millimeter, gY1 - 2 * millimeter, zm), vector(0 * millimeter, gY1 + 4.1 * millimeter, zm), luft / 2),
                        cyl(context, id, "kdm", vector(0 * millimeter, gY1 + 0.1 * millimeter, zm), vector(0 * millimeter, gY1 + 4.1 * millimeter, zm), einsM5 / 2),
                        cyl(context, id, "kd1", vector(-13 * millimeter, gY1 - 0.1 * millimeter, zm), vector(-13 * millimeter, gY1 + 4.1 * millimeter, zm), 1.7 * millimeter),
                        cyl(context, id, "kd2", vector(13 * millimeter, gY1 - 0.1 * millimeter, zm), vector(13 * millimeter, gY1 + 4.1 * millimeter, zm), 1.7 * millimeter)]),
                    "targets" : p04, "operationType" : BooleanOperationType.SUBTRACTION });
        nameIt(context, p04, "P04 Kolbendeckel M5", color(0.23, 0.25, 0.28));
        const fd = kbox(context, id, "fd", -gX / 2 + 2 * millimeter, gX / 2 - 2 * millimeter, gY0 - 4 * millimeter, gY0, zm - 7 * millimeter, zm + 7 * millimeter);
        const fdn = cyl(context, id, "fdn", vector(0 * millimeter, gY0 - 0.01 * millimeter, zm), vector(0 * millimeter, gY0 + 2 * millimeter, zm), 1.9 * millimeter);
        const p04b = qUnion([fd, fdn]);
        opBoolean(context, id + "fdu", { "tools" : p04b, "operationType" : BooleanOperationType.UNION });
        opBoolean(context, id + "fdc", { "tools" : qUnion([
                        cyl(context, id, "fd1", vector(-13 * millimeter, gY0 - 4.1 * millimeter, zm), vector(-13 * millimeter, gY0 + 0.1 * millimeter, zm), 1.7 * millimeter),
                        cyl(context, id, "fd2", vector(13 * millimeter, gY0 - 4.1 * millimeter, zm), vector(13 * millimeter, gY0 + 0.1 * millimeter, zm), 1.7 * millimeter)]),
                    "targets" : p04b, "operationType" : BooleanOperationType.SUBTRACTION });
        nameIt(context, p04b, "P04b Federdeckel", color(0.23, 0.25, 0.28));

        // ---------------- P07 Taststift (TPU), P08 Seitenleiste ----------------
        const ts = cyl(context, id, "ts", vector(15, 10, 0) * millimeter, vector(15, 10, 16) * millimeter, 1.5 * millimeter);
        const tk = cyl(context, id, "tk", vector(15, 10, 15.99) * millimeter, vector(15, 10, 17) * millimeter, 2.5 * millimeter);
        const p07 = qUnion([ts, tk]);
        opBoolean(context, id + "tsu", { "tools" : p07, "operationType" : BooleanOperationType.UNION });
        nameIt(context, p07, "P07 Taststift TPU", color(0.14, 0.15, 0.17));
        const x0 = rB / 2 + 2 * sp + 0.2 * millimeter;
        const le = kbox(context, id, "le", x0, gX / 2 + 0.01 * millimeter, -16.6 * millimeter, 20.1 * millimeter, rZ0 + 0.1 * millimeter, rZ0 + rT + 0.3 * millimeter);
        const lk2 = kbox(context, id, "lk2", gX / 2, gX / 2 + 3 * millimeter, -20 * millimeter, 28 * millimeter, 3 * millimeter, 20 * millimeter);
        const p08 = qUnion([le, lk2]);
        opBoolean(context, id + "leu", { "tools" : p08, "operationType" : BooleanOperationType.UNION });
        opBoolean(context, id + "lec", { "tools" : qUnion([
                        cyl(context, id, "le1", vector(gX / 2 - 0.5 * millimeter, -12 * millimeter, 16 * millimeter), vector(gX / 2 + 3.5 * millimeter, -12 * millimeter, 16 * millimeter), 1.7 * millimeter),
                        cyl(context, id, "le2", vector(gX / 2 - 0.5 * millimeter, 24 * millimeter, 16 * millimeter), vector(gX / 2 + 3.5 * millimeter, 24 * millimeter, 16 * millimeter), 1.7 * millimeter),
                        cyl(context, id, "le3", vector(15, 10, 2) * millimeter, vector(15, 10, 12) * millimeter, 1.8 * millimeter)]),
                    "targets" : p08, "operationType" : BooleanOperationType.SUBTRACTION });
        nameIt(context, p08, "P08 Seitenleiste", color(0.66, 0.70, 0.73));

        // ---------------- Explosionsansicht ----------------
        if (definition.explode)
        {
            versetze(context, id, "e1", p05, vector(0, 0, -60) * millimeter);
            versetze(context, id, "e2", r, vector(70, 0, 0) * millimeter);
            versetze(context, id, "e3", p08, vector(110, 0, 0) * millimeter);
            versetze(context, id, "e4", p02, vector(0, 50, 0) * millimeter);
            versetze(context, id, "e5", p04, vector(0, 80, 0) * millimeter);
            versetze(context, id, "e6", p03b, vector(0, -45, 0) * millimeter);
            versetze(context, id, "e7", p04b, vector(0, -70, 0) * millimeter);
            versetze(context, id, "e8", p07, vector(0, 0, 45) * millimeter);
        }
    });

// ---------------- Hilfsfunktionen ----------------
function kbox(context is Context, id is Id, name is string, x0, x1, y0, y1, z0, z1) returns Query
{
    fCuboid(context, id + name, { "corner1" : vector(x0, y0, z0), "corner2" : vector(x1, y1, z1) });
    return qCreatedBy(id + name, EntityType.BODY);
}

function cyl(context is Context, id is Id, name is string, p0 is Vector, p1 is Vector, radius) returns Query
{
    fCylinder(context, id + name, { "bottomCenter" : p0, "topCenter" : p1, "radius" : radius });
    return qCreatedBy(id + name, EntityType.BODY);
}

function versetze(context is Context, id is Id, name is string, bodies is Query, offset is Vector)
{
    opTransform(context, id + name, { "bodies" : bodies, "transform" : transform(offset) });
}

function nameIt(context is Context, bodies is Query, name is string, c is Color)
{
    setProperty(context, { "entities" : bodies, "propertyType" : PropertyType.NAME, "value" : name });
    setProperty(context, { "entities" : bodies, "propertyType" : PropertyType.APPEARANCE, "value" : c });
}
