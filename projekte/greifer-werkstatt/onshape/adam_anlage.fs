// =====================================================================
//  ADAM Greifer-Werkstatt – Anlagen-Layout, detailliert
//  Onshape FeatureScript.
//
//  Koordinaten (wie docs/10): X = Portalrichtung (Pos 0 bei X = 0),
//  Y = Tiefe (−Y = Bedienerseite), Z = Höhe über der Grundplatte, mm.
//  Die Z-Achse (Greiferlinie) liegt bei Y = "yZ" direkt vor dem Wagen;
//  alle Stationen sind auf diese Linie ausgerichtet.
//
//  Gerätemaße: Siemens LOGO! 8 / DM16 (71,5 × 90 × 60), Festo VUVG-B14
//  (14 mm breit), Festo DSBC-32-80 (ISO 15552), Metal Work CMPG 16/25
//  (Datenblatt), Freenove-Kit (ESP32-S3 CAM, LCD1602 I²C, SG90,
//  28BYJ-48 + ULN2003, Taster 12 × 12, LEDs 5 mm). Werte, die nicht
//  sicher bekannt sind, stehen in der Gruppe "⚠ Offen".
//
//  EINFÜGEN: neues Feature Studio, die ersten zwei Zeilen von Onshape
//  stehen lassen, alles ab "AB HIER EINFÜGEN" darunter einfügen.
// =====================================================================

// ===== AB HIER EINFÜGEN =====

export enum AdamPos
{
    annotation { "Name" : "Pos 0 - Teileplatz" }
    P0,
    annotation { "Name" : "Pos 1 - Ablage robust" }
    P1,
    annotation { "Name" : "Pos 2 - Ablage empfindlich" }
    P2,
    annotation { "Name" : "Pos 3 - Revolver" }
    P3
}

annotation { "Feature Type Name" : "ADAM Anlagen-Layout", "Feature Type Description" : "Ganze Greifer-Werkstatt, detailliert, mit einstellbaren offenen Massen und Portal-Position" }
export const adamAnlage = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Portal-Position" }
        definition.pos is AdamPos;
        annotation { "Name" : "Z-Achse unten" }
        definition.zUnten is boolean;
        annotation { "Name" : "Schlaeuche und Kabel ausblenden" }
        definition.ohneLeitungen is boolean;

        annotation { "Group Name" : "! Offen - Holz und Aufstellung", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Grundplatte Laenge (X)" }
            isLength(definition.plL, { (millimeter) : [500, 800, 1500] } as LengthBoundSpec);
            annotation { "Name" : "Grundplatte Tiefe (Y)" }
            isLength(definition.plB, { (millimeter) : [400, 600, 1200] } as LengthBoundSpec);
            annotation { "Name" : "Grundplatte Dicke" }
            isLength(definition.plT, { (millimeter) : [8, 18, 40] } as LengthBoundSpec);
            annotation { "Name" : "Holz-Querschnitt (quadratisch)" }
            isLength(definition.holz, { (millimeter) : [20, 40, 100] } as LengthBoundSpec);
            annotation { "Name" : "Traeger Unterkante" }
            isLength(definition.beamZ, { (millimeter) : [300, 410, 800] } as LengthBoundSpec);
            annotation { "Name" : "Stuetze links X" }
            isLength(definition.colL, { (millimeter) : [-600, -260, -150] } as LengthBoundSpec);
            annotation { "Name" : "Stuetze rechts X (>= 430 wegen Revolver)" }
            isLength(definition.colR, { (millimeter) : [300, 430, 900] } as LengthBoundSpec);
        }
        annotation { "Group Name" : "! Offen - Geraete (bitte nachmessen)", "Collapsed By Default" : false }
        {
            annotation { "Name" : "Netzteil 24 V Breite" }
            isLength(definition.psuB, { (millimeter) : [20, 54, 200] } as LengthBoundSpec);
            annotation { "Name" : "Netzteil 24 V Hoehe" }
            isLength(definition.psuH, { (millimeter) : [40, 90, 200] } as LengthBoundSpec);
            annotation { "Name" : "Netzteil 24 V Tiefe" }
            isLength(definition.psuT, { (millimeter) : [20, 55, 200] } as LengthBoundSpec);
            annotation { "Name" : "Ventil Laenge (VUVG + VAVE-Platte)" }
            isLength(definition.vL, { (millimeter) : [40, 92, 160] } as LengthBoundSpec);
            annotation { "Name" : "Ventil Hoehe" }
            isLength(definition.vH, { (millimeter) : [20, 46, 100] } as LengthBoundSpec);
            annotation { "Name" : "Ventilinsel X" }
            isLength(definition.vX, { (millimeter) : [-600, -230, 400] } as LengthBoundSpec);
            annotation { "Name" : "Schaltschrank X" }
            isLength(definition.eX, { (millimeter) : [-600, -310, 400] } as LengthBoundSpec);
        }
        annotation { "Group Name" : "Achsen", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Hub X1 (DSBC-32-80)" }
            isLength(definition.hubX1, { (millimeter) : [20, 80, 300] } as LengthBoundSpec);
            annotation { "Name" : "Hub X2 (DSBC + Hubverdopplung)" }
            isLength(definition.hubX2, { (millimeter) : [40, 160, 600] } as LengthBoundSpec);
            annotation { "Name" : "Hub Z (2x CMPG 16/25)" }
            isLength(definition.hubZ, { (millimeter) : [20, 50, 200] } as LengthBoundSpec);
            annotation { "Name" : "DSBC Grundlaenge ohne Hub (L8)" }
            isLength(definition.dsbcL8, { (millimeter) : [60, 94, 200] } as LengthBoundSpec);
            annotation { "Name" : "DSBC Profilbreite" }
            isLength(definition.dsbcB, { (millimeter) : [30, 45, 80] } as LengthBoundSpec);
            annotation { "Name" : "Kupplungsebene bei Z oben" }
            isLength(definition.cUp, { (millimeter) : [150, 250, 500] } as LengthBoundSpec);
        }
        annotation { "Group Name" : "Greifer und Revolver", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Greifpunkt unter Kupplungsebene" }
            isLength(definition.greifL, { (millimeter) : [80, 130, 250] } as LengthBoundSpec);
            annotation { "Name" : "Hals-Laenge" }
            isLength(definition.halsL, { (millimeter) : [20, 65, 150] } as LengthBoundSpec);
            annotation { "Name" : "Revolver Teilkreis-Radius" }
            isLength(definition.revR, { (millimeter) : [40, 65, 150] } as LengthBoundSpec);
        }
        annotation { "Group Name" : "Stationen", "Collapsed By Default" : true }
        {
            annotation { "Name" : "Schlitten Oberkante" }
            isLength(definition.schlZ, { (millimeter) : [10, 25, 100] } as LengthBoundSpec);
            annotation { "Name" : "Ablage robust: Abwurfhoehe" }
            isLength(definition.abl1Z, { (millimeter) : [10, 50, 150] } as LengthBoundSpec);
            annotation { "Name" : "Ablage empfindlich: Abwurfhoehe" }
            isLength(definition.abl2Z, { (millimeter) : [10, 35, 150] } as LengthBoundSpec);
            annotation { "Name" : "Kamera-Abstand vor der Greiferlinie" }
            isLength(definition.camDY, { (millimeter) : [50, 100, 300] } as LengthBoundSpec);
        }
    }
    {
        const ctx = context;
        // ---- alle Längen in mm-Zahlen ----
        const h = definition.holz / millimeter;
        const bz = definition.beamZ / millimeter;
        const colL = definition.colL / millimeter;
        const colR = definition.colR / millimeter;
        const plL = definition.plL / millimeter;
        const plB = definition.plB / millimeter;
        const plT = definition.plT / millimeter;
        const hx1 = definition.hubX1 / millimeter;
        const hx2 = definition.hubX2 / millimeter;
        const hz = definition.hubZ / millimeter;
        const L8 = definition.dsbcL8 / millimeter;
        const dB = definition.dsbcB / millimeter;
        const cUp = definition.cUp / millimeter;
        const greifL = definition.greifL / millimeter;
        const halsL = definition.halsL / millimeter;
        const revR = definition.revR / millimeter;
        const vX = definition.vX / millimeter;
        const eX = definition.eX / millimeter;

        const pi = definition.pos == AdamPos.P0 ? 0 : (definition.pos == AdamPos.P1 ? 1 : (definition.pos == AdamPos.P2 ? 2 : 3));
        const posX = [0, hx1, hx2, hx1 + hx2];
        const x = posX[pi];
        const e1 = (pi == 1 || pi == 3) ? 1 : 0;      // X1 ausgefahren
        const e2 = (pi >= 2) ? 1 : 0;                 // X2 ausgefahren
        const zs = definition.zUnten ? hz : 0;
        const c = cUp - zs;                           // aktuelle Kupplungsebene

        const beamY = 50;
        const railF = beamY - h / 2 - 8;              // Vorderkante Gleitführung
        const wagF = railF - 26;                      // Vorderkante Wagen
        const yZ = wagF - 6 - 32;                     // Greiferlinie: 6 mm Adapter P30 + halbe CMPG-Tiefe (64/2)
        const revX = posX[3] + revR;
        const xMin = colL - 60;

        // =============== Grundplatte und Holzportal ===============
        nm(ctx, B(ctx, id, "platte", xMin, xMin + plL, -plB / 2, plB / 2, -plT, 0), "Grundplatte", HOLZ_D);
        for (var p in [[xMin + 30, -plB / 2 + 30], [xMin + plL - 30, -plB / 2 + 30], [xMin + 30, plB / 2 - 30], [xMin + plL - 30, plB / 2 - 30]])
            nm(ctx, Cz(ctx, id, "fuss" ~ round(p[0] + 1000) ~ round(p[1] + 1000), p[0], p[1], -plT - 12, -plT, 14), "P92 TPU-Fuss", TPU);
        for (var s in [[colL, "L"], [colR, "R"]])
        {
            nm(ctx, B(ctx, id, "st" ~ s[1], s[0] - h / 2, s[0] + h / 2, beamY - h / 2, beamY + h / 2, 0, bz + h), "Portalstuetze " ~ s[1], HOLZ);
            nm(ctx, B(ctx, id, "sf" ~ s[1], s[0] - h / 2 - 15, s[0] + h / 2 + 15, beamY - h / 2 - 15, beamY + h / 2 + 15, 0, 5), "P46 Fussplatte", PLA);
            nm(ctx, B(ctx, id, "kn" ~ s[1], s[0] - 45, s[0] + 45, beamY - h / 2 - 4, beamY - h / 2, bz - 40, bz + h), "P47 Knotenblech", PLA);
            const dir = s[0] < 0 ? 1 : -1;
            const strebe = B(ctx, id, "sb" ~ s[1], s[0] - 10, s[0] + 10, beamY + h / 2, beamY + h / 2 + 20, 0, 250);
            rot(ctx, id, "sbr" ~ s[1], strebe, vector(s[0], beamY + h / 2, 250), vector(0, 1, 0), dir * -38);
            nm(ctx, strebe, "Schraegstrebe " ~ s[1], HOLZ);
        }
        nm(ctx, B(ctx, id, "traeger", colL - h / 2 - 20, colR + h / 2 + 10, beamY - h / 2, beamY + h / 2, bz, bz + h), "Portaltraeger", HOLZ);

        // =============== Gleitführung (Schwalbenschwanz P52) ===============
        nm(ctx, B(ctx, id, "fu1", -235, posX[3] + 50, railF, beamY - h / 2, bz + 6, bz + h - 6), "P52 Gleitfuehrung", PLA);
        nm(ctx, B(ctx, id, "fu2", -235, posX[3] + 50, railF - 3, railF, bz + 10, bz + h - 10), "P52 Schwalbenschwanz", PLA);

        // =============== X1: DSBC fest auf dem Träger, Wagen X1 ===============
        const x1End = -101;                                 // Deckel Stangenseite
        dsbc(ctx, id, "x1", x1End - L8 - 80, beamY, bz + h + 6 + dB / 2, L8 + 80, dB, 26 + 80 * e1, "DSBC-32-80 X1");
        for (var fx in [x1End - L8 - 80 + 10, x1End - 10])
            nm(ctx, B(ctx, id, "x1f" ~ round(fx + 1000), fx - 10, fx + 10, beamY - dB / 2 - 5, beamY + dB / 2 + 5, bz + h, bz + h + 6), "P42 Fusshalter X1", PLA);
        const w1 = -130 + hx1 * e1;                         // Mitte Wagen X1
        nm(ctx, B(ctx, id, "w1", w1 - 90, w1 + 90, wagF, railF - 3, bz - 6, bz + h), "P40 Gleitwagen X1", PLA);
        nm(ctx, B(ctx, id, "w1b", w1 + 55, w1 + 85, wagF, beamY, bz + h, bz + h + 6 + dB), "P40 Mitnehmer X1", PLA);
        nm(ctx, Cx(ctx, id, "akup", beamY, bz + h + 6 + dB / 2, w1 + 48, w1 + 58, 9), "P43 Ausgleichskupplung", PLA);

        // =============== X2: DSBC ueber X1, auf Wagen X1; Hubverdopplung seitlich ===============
        const x2Y = beamY;
        const x2Z = bz + h + 6 + dB + 8 + dB / 2;            // ueber dem Zylinder X1
        const zsY = beamY + dB / 2 + 12;                     // Ebene der Zahnstangen (neben X2)
        dsbc(ctx, id, "x2", w1 - 90, x2Y, x2Z, L8 + 80, dB, 26 + 80 * e2, "DSBC-32-80 X2");
        nm(ctx, B(ctx, id, "x2b", w1 - 85, w1 + 50, wagF, wagF + 6, bz + h, x2Z - dB / 2), "P53 Halter X2 (Steg)", PLA);
        nm(ctx, B(ctx, id, "x2pl", w1 - 85, w1 + 50, wagF, zsY + 12, x2Z - dB / 2 - 6, x2Z - dB / 2), "P53 Halter X2 (Platte)", PLA);
        const pinX = w1 - 90 + L8 + 80 + 26 + 80 * e2 + 6;  // Ritzel am Stangenkopf
        nm(ctx, Cy(ctx, id, "rachse", pinX, x2Z, x2Y, zsY + 10, 3), "P57 Ritzelachse", STAHL);
        nm(ctx, Cy(ctx, id, "ritzel", pinX, x2Z, zsY - 10, zsY + 10, 20), "P54 Ritzel m2 z20", PLA);
        nm(ctx, B(ctx, id, "zsf", w1 - 60, w1 + 130, zsY - 10, zsY + 10, x2Z - 28, x2Z - 20), "P55 Zahnstange fest", PLA);
        nm(ctx, B(ctx, id, "zsfh", w1 + 40, w1 + 50, zsY - 10, zsY + 10, x2Z - dB / 2 - 0.01, x2Z - 27.99), "P55 Halter", PLA);
        for (var t = 0; t < 30; t += 1)
            nm(ctx, B(ctx, id, "zf" ~ t, w1 - 58 + t * 6.28, w1 - 55 + t * 6.28, zsY - 10, zsY + 10, x2Z - 20, x2Z - 18), "P55 Zahn", PLA);
        nm(ctx, B(ctx, id, "zsb", x - 232, x - 32, zsY - 10, zsY + 10, x2Z + 20, x2Z + 28), "P56 Zahnstange bewegt", PLA);

        // =============== Wagen X2 und Z-Achse (2× CMPG 16/25) ===============
        nm(ctx, B(ctx, id, "w2", x - 32, x + 32, wagF, railF - 3, bz - 6, bz + h), "P41 Gleitwagen X2", PLA);
        nm(ctx, B(ctx, id, "w2a", x - 32, x - 26, wagF, wagF + 6, bz + h, x2Z + 34), "P41 Mitnehmer (Steg)", PLA);
        nm(ctx, B(ctx, id, "w2b", x - 40, x - 26, wagF, zsY + 10, x2Z + 28, x2Z + 34), "P41 Mitnehmer (Arm zur Zahnstange)", PLA);
        const k1 = cUp + 153;                                // Unterkante Gehäuse CMPG 1
        cmpg(ctx, id, "cm1", x, yZ, k1, 25 * (zs / hz), "CMPG 16/25 (1)");
        nm(ctx, B(ctx, id, "adP30", x - 32, x + 32, wagF - 6, wagF, k1, bz + h), "P30 Adapter CMPG 1", PLA);
        const lOk = cUp + 140 - zs / 2;                      // L-Winkel unter Platte CMPG 1
        nm(ctx, B(ctx, id, "lw", x - 20, x + 20, yZ - 34, yZ + 34, lOk - 10, lOk), "P29 L-Winkel", PLA);
        cmpg(ctx, id, "cm2", x, yZ, cUp + 72 - zs / 2, 25 * (zs / hz), "CMPG 16/25 (2)");

        // =============== Schwenkeinheit und Kupplung ===============
        nm(ctx, B(ctx, id, "sw", x - 25, x + 25, yZ - 25, yZ + 25, c + 24, c + 59), "P31 Schwenkgehaeuse", PLA);
        nm(ctx, Cx(ctx, id, "swz", yZ + 34, c + 44, x - 40, x + 20, 8), "Schwenkzylinder Hub 25", ALU);
        nm(ctx, B(ctx, id, "swr", x - 28, x + 22, yZ + 24, yZ + 30, c + 30, c + 36), "P33 Zahnstange", PLA);
        kupplung(ctx, id, "kup", x, yZ, c);
        greifer(ctx, id, "gk", x, yZ, c, 0, greifL, halsL, "T1 Vakuum-Sauger (gekuppelt)");

        // =============== Revolver ===============
        const F = cUp - hz - 8;                              // Gabeloberkante
        nm(ctx, B(ctx, id, "rvF", revX - 35, revX + 35, yZ - 35, yZ + 35, 0, 8), "P64 Revolverfuss", PLA);
        nm(ctx, Cz(ctx, id, "rvS", revX, yZ, 8, F - 6, 10), "P64 Revolversaeule", PLA);
        nm(ctx, Cz(ctx, id, "rvN", revX, yZ, F - 6, F, 26), "P60 Nabe", PLA);
        nm(ctx, Cz(ctx, id, "rvG", revX, yZ, F, F + 26, 28), "P62 Getriebegehaeuse 3:1", PLA);
        motor28(ctx, id, "rvM", revX, yZ, F + 26);
        for (var i = 0; i < 6; i += 1)
        {
            const a = (180 + i * 60) * degree;
            const ca = cos(a);
            const sa = sin(a);
            const arm = B(ctx, id, "arm" ~ i, revX + 20, revX + revR - 8, yZ - 5, yZ + 5, F - 6, F);
            const z1 = B(ctx, id, "gz1" ~ i, revX + revR - 8, revX + revR + 12, yZ + 6.2, yZ + 13, F - 6, F);
            const z2 = B(ctx, id, "gz2" ~ i, revX + revR - 8, revX + revR + 12, yZ - 13, yZ - 6.2, F - 6, F);
            const z3 = B(ctx, id, "gz3" ~ i, revX + revR - 13, revX + revR - 8, yZ - 13, yZ + 13, F - 6, F);
            rot(ctx, id, "gr" ~ i, qUnion([arm, z1, z2, z3]), vector(revX, yZ, 0), vector(0, 0, 1), i * 60 + 180);
            nm(ctx, qUnion([arm, z1, z2, z3]), "P61 Revolvergabel " ~ (i + 1), PLA);
            if (i > 0)
                greifer(ctx, id, "rt" ~ i, revX + revR * ca, yZ + revR * sa, cUp - hz, i, greifL, halsL, "T" ~ (i + 1) ~ " im Revolver");
        }
        taster6(ctx, id, "rvRef", revX + 32, yZ - 32, F + 4, "Referenztaster Revolver");
        uln(ctx, id, "uln", revX + 45, yZ + 60, 8);

        // =============== Teileschlitten und Kamera ===============
        const sZ = definition.schlZ / millimeter;
        const yCam = yZ - definition.camDY / millimeter;
        nm(ctx, B(ctx, id, "sfu", -22, 22, yCam - 60, yZ + 45, 0, sZ - 11), "P68 Schlittenfuehrung", PLA);
        nm(ctx, B(ctx, id, "sch", -35, 35, yZ - 35, yZ + 35, sZ - 11, sZ), "P67 Teileschlitten (an Pos 0)", PLA);
        nm(ctx, B(ctx, id, "wst", -14, 14, yZ - 14, yZ + 14, sZ, 55), "P71 Werkstuecktraeger", PLA_WEISS);
        nm(ctx, B(ctx, id, "klotz", -15, 15, yZ - 15, yZ + 15, 55, 85), "Testteil Holzklotz 30", HOLZ);
        sg90(ctx, id, "servo", -55, yCam - 40, 0);
        nm(ctx, B(ctx, id, "hebel", -48, -6, yCam - 44, yCam - 38, 30, 33), "P69 Servohebel", PLA);
        taster6(ctx, id, "endT", 0, yZ + 48, 2, "Endtaster Teil da (I16)");
        nm(ctx, B(ctx, id, "kS", -6, 6, yCam - 62, yCam - 50, 0, 236), "P72 Kamerasaeule", PLA);
        nm(ctx, B(ctx, id, "kA", -16, 16, yCam - 62, yCam + 14, 224, 236), "P73 Kameraarm", PLA);
        esp32cam(ctx, id, "esp", 0, yCam, 222);
        nm(ctx, Cz(ctx, id, "ring", 0, yCam, 214, 216, 16), "WS2812-Modul (Ringlicht)", PCB);

        // =============== Ablagen (Rutschen) ===============
        rutsche(ctx, id, "ab1", posX[1], yZ, definition.abl1Z / millimeter, 15, "P75 Ablage robust");
        rutsche(ctx, id, "ab2", posX[2], yZ, definition.abl2Z / millimeter, 10, "P76 Ablage empfindlich");

        // =============== Pneumatik ===============
        const vY = plB / 2 - 80;
        const vL = definition.vL / millimeter;
        const vH = definition.vH / millimeter;
        nm(ctx, B(ctx, id, "insG", vX, vX + 14 * 6 + 24, vY - vL / 2, vY + vL / 2, 0, 18), "Ventilinsel Grundplatte", ALU);
        for (var i = 0; i < 6; i += 1)
        {
            const vx = vX + 12 + i * 14;
            nm(ctx, B(ctx, id, "vk" ~ i, vx + 0.5, vx + 13.5, vY - vL / 2 + 4, vY + vL / 2 - 22, 18, 18 + vH), "Festo VUVG V" ~ (i + 1), VENTIL);
            nm(ctx, B(ctx, id, "vs" ~ i, vx + 1, vx + 13, vY + vL / 2 - 22, vY + vL / 2 - 2, 18, 18 + vH - 6), "VAVE-L1 Anschluss V" ~ (i + 1), DUNKEL);
            nm(ctx, Cz(ctx, id, "vl" ~ i, vx + 7, vY + vL / 2 - 10, 18 + vH - 6, 18 + vH - 4, 2.5), "LED V" ~ (i + 1), LED_GELB);
            nm(ctx, Cy(ctx, id, "va" ~ i, vx + 7, 10, vY - vL / 2 - 10, vY - vL / 2, 4), "Steckverbinder V" ~ (i + 1), DUNKEL);
        }
        nm(ctx, Cx(ctx, id, "schd", vY, 9, vX - 18, vX, 6), "Schalldaempfer", DUNKEL);

        // =============== Schaltschrank: Hutschiene, LOGO!, DM16, Netzteil ===============
        const eY = plB / 2 - 30;
        nm(ctx, B(ctx, id, "rw", eX, eX + 260, eY, eY + 6, 0, 140), "Montagewand", HOLZ);
        nm(ctx, B(ctx, id, "hs", eX + 5, eX + 255, eY - 7.5, eY, 60, 95), "P82 Hutschiene 35 mm", PLA);
        logo(ctx, id, "logo", eX + 10, eY - 7.5, 32.5, true, "Siemens LOGO! 8 24RCE");
        logo(ctx, id, "dm16", eX + 84, eY - 7.5, 32.5, false, "Siemens LOGO! DM16 24R");
        nm(ctx, B(ctx, id, "psu", eX + 160, eX + 160 + definition.psuB / millimeter, eY - 7.5 - definition.psuT / millimeter, eY - 7.5, 77.5 - definition.psuH / millimeter / 2, 77.5 + definition.psuH / millimeter / 2), "Netzteil 24 V DC", NETZTEIL);
        nm(ctx, B(ctx, id, "lr", eX + 220, eX + 250, eY - 30, eY - 7.5, 20, 52), "Lochraster-Verteiler 24 V", PCB);

        // =============== Bedienpult, Signalsäule, Steckdosenleiste ===============
        const pY = -plB / 2 + 10;
        nm(ctx, B(ctx, id, "pult", eX, eX + 120, pY, pY + 70, 0, 40), "P80 Bedienpult", PLA);
        var kk = 0;
        for (var b in [[GRUEN, "Start I1"], [ROT, "Stopp I2"], [BLAU, "Quittieren I3"], [GELB, "Auto/Hand I4"]])
        {
            nm(ctx, B(ctx, id, "tk" ~ kk, eX + 10 + kk * 26, eX + 22 + kk * 26, pY + 8, pY + 20, 40, 44), "Kit-Taster " ~ b[1], DUNKEL);
            nm(ctx, B(ctx, id, "tc" ~ kk, eX + 11.5 + kk * 26, eX + 20.5 + kk * 26, pY + 9.5, pY + 18.5, 44, 48), "Tasterkappe " ~ b[1], b[0]);
            kk += 1;
        }
        lcd1602(ctx, id, "lcd", eX + 20, pY + 30, 40);
        const sX = colR - 30;
        const sY = -plB / 2 + 45;
        nm(ctx, Cz(ctx, id, "sFu", sX, sY, 0, 8, 20), "P86 Signalsaeule Fuss", PLA);
        nm(ctx, Cz(ctx, id, "sRo", sX, sY, 8, 140, 6), "P86 Rohr", PLA);
        var lz = 140;
        var li = 0;
        for (var l in [[GRUEN, "gruen"], [GELB, "gelb"], [ROT, "rot"]])
        {
            nm(ctx, Cz(ctx, id, "sseg" ~ li, sX, sY, lz, lz + 18, 14), "P87 Segment " ~ l[1], l[0]);
            lz += 19;
            li += 1;
        }
        nm(ctx, Cz(ctx, id, "sDe", sX, sY, lz, lz + 6, 14), "P88 Deckel", PLA);
        nm(ctx, B(ctx, id, "sdl", xMin + plL + 20, xMin + plL + 60, -200, 100, -plT, -plT + 40), "Steckdosenleiste mit Schalter = NOT-HALT", NOT_HALT);

        // =============== Leitungen ===============
        if (!definition.ohneLeitungen)
        {
            for (var i = 0; i < 6; i += 1)
            {
                const vx = vX + 19 + i * 14;
                pipe(ctx, id, "hose" ~ i, [vector(vx, vY - vL / 2 - 10, 10), vector(vx, vY - vL / 2 - 40, 10), vector(colL + 30 + i * 4, beamY + h / 2 + 10, 10),
                            vector(colL + 30 + i * 4, beamY + h / 2 + 10, x2Z + 41), vector(-120 + i * 4, beamY + h / 2 + 45, x2Z + 41)], 2, "Schlauch 4 mm V" ~ (i + 1), LUFT);
                pipe(ctx, id, "kab" ~ i, [vector(vx, vY + vL / 2, 14), vector(vx, eY - 40, 6), vector(eX + 20 + i * 8, eY - 40, 6), vector(eX + 20 + i * 8, eY - 40, 20)], 1.5, "VAVE-Kabel V" ~ (i + 1) ~ " -> Q" ~ (i + 1), KABEL);
            }
            // Energiekette: hinten oben auf einer Ablage, ausserhalb der Zylinder; bewegtes Ende ueber einen Galgen zum Wagen X2
            const ekY = beamY + h / 2 + 45;
            const ekZ = x2Z + 45;
            const xl = (x - 120) / 2 + 20;
            nm(ctx, B(ctx, id, "ekR", -130, xl, ekY - 12, ekY + 12, ekZ - 4, ekZ), "P50 Ablagerinne", PLA);
            nm(ctx, B(ctx, id, "ekRS", -130, -110, beamY - h / 2, ekY + 12, bz + h, ekZ - 4), "P50 Stuetze", PLA);
            for (var t = 0; t < 40; t += 1)
            {
                const xt = -120 + t * ((xl - (-120)) / 40);
                if (xt + 8 < xl)
                    nm(ctx, B(ctx, id, "ek" ~ t, xt, xt + 8, ekY - 10, ekY + 10, ekZ, ekZ + 14), "P48 Energiekette", DUNKEL);
            }
            nm(ctx, Cy(ctx, id, "ekS", xl, ekZ + 35, ekY - 10, ekY + 10, 35), "P48 Energiekette Schleife", DUNKEL);
            if (abs(x - xl) > 1)
                nm(ctx, B(ctx, id, "ekO", min(x, xl), max(x, xl), ekY - 10, ekY + 10, ekZ + 56, ekZ + 70), "P48 Energiekette oben", DUNKEL);
            nm(ctx, B(ctx, id, "ekA", x + 26, x + 32, wagF, wagF + 6, bz + h, ekZ + 76), "P49 Galgen Wagen X2", PLA);
            nm(ctx, B(ctx, id, "ekA2", x + 26, x + 32, wagF, ekY + 10, ekZ + 70, ekZ + 76), "P49 Galgen Arm", PLA);
        }

        reportFeatureInfo(ctx, id, "Pos " ~ pi ~ (definition.zUnten ? " - Z unten" : " - Z oben") ~ " - Greifpunkt " ~ roundToPrecision(c - greifL, 1) ~ " mm - tiefste Fingerspitze " ~ roundToPrecision(c - greifL - 12, 1) ~ " mm - Greiferlinie Y = " ~ roundToPrecision(yZ, 1) ~ " mm");
    });

// =====================================================================
//  Farben
// =====================================================================
const HOLZ = color(0.79, 0.64, 0.42);
const HOLZ_D = color(0.69, 0.54, 0.33);
const PLA = color(0.85, 0.41, 0.16);
const PLA_WEISS = color(0.94, 0.93, 0.90);
const TPU = color(0.12, 0.13, 0.15);
const ALU = color(0.76, 0.79, 0.81);
const STAHL = color(0.90, 0.90, 0.90);
const DUNKEL = color(0.18, 0.19, 0.21);
const VENTIL = color(0.29, 0.34, 0.39);
const LOGO_GRAU = color(0.60, 0.65, 0.70);
const NETZTEIL = color(0.80, 0.82, 0.84);
const PCB = color(0.07, 0.09, 0.10);
const PCB_BLAU = color(0.10, 0.25, 0.60);
const LUFT = color(0.18, 0.50, 0.78);
const KABEL = color(0.60, 0.64, 0.68);
const GRUEN = color(0.18, 0.70, 0.35);
const ROT = color(0.85, 0.20, 0.15);
const BLAU = color(0.18, 0.40, 0.80);
const GELB = color(0.95, 0.76, 0.10);
const LED_GELB = color(1.0, 0.75, 0.1);
const DISPLAY = color(0.62, 0.70, 0.60);
const NOT_HALT = color(0.95, 0.85, 0.10);

// =====================================================================
//  Baugruppen
// =====================================================================

// Festo DSBC (ISO 15552): Profil dB × dB, Deckel je 18 mm, Stange Ø12 (Gewinde M10 × 1,25)
function dsbc(ctx is Context, id is Id, n is string, x0 is number, y is number, z is number, L is number, dB is number, stange is number, name is string)
{
    nm(ctx, B(ctx, id, n ~ "p", x0 + 18, x0 + L - 18, y - dB / 2 + 2, y + dB / 2 - 2, z - dB / 2 + 2, z + dB / 2 - 2), name ~ " Profil", ALU);
    nm(ctx, B(ctx, id, n ~ "d1", x0, x0 + 18, y - dB / 2, y + dB / 2, z - dB / 2, z + dB / 2), name ~ " Deckel", ALU);
    nm(ctx, B(ctx, id, n ~ "d2", x0 + L - 18, x0 + L, y - dB / 2, y + dB / 2, z - dB / 2, z + dB / 2), name ~ " Deckel", ALU);
    nm(ctx, Cx(ctx, id, n ~ "st", y, z, x0 + L, x0 + L + stange, 6), name ~ " Kolbenstange", STAHL);
    nm(ctx, Cx(ctx, id, n ~ "ge", y, z, x0 + L + stange - 0.01, x0 + L + stange + 22, 5), name ~ " Gewinde M10", STAHL);
    for (var dx in [9, L - 9])
    {
        nm(ctx, Cz(ctx, id, n ~ "a" ~ round(dx), x0 + dx, y, z + dB / 2 - 0.01, z + dB / 2 + 8, 5), name ~ " Anschluss G1/8", DUNKEL);
        nm(ctx, Cy(ctx, id, n ~ "ds" ~ round(dx), x0 + dx, z - 8, y - dB / 2 - 3, y - dB / 2 + 0.01, 3), name ~ " Daempfungsschraube", STAHL);
    }
    for (var dx in [30, L - 50])
        nm(ctx, B(ctx, id, n ~ "r" ~ round(dx), x0 + dx, x0 + dx + 25, y - 3, y + 3, z + dB / 2 - 1, z + dB / 2 + 3), name ~ " Reedschalter", DUNKEL);
}

// Metal Work CMPG 16/25 (Datenblatt): Gehäuse 30 × 64 × 58, Platte 25 × 62 × 8, Abstand 5,
// 2 Führungsstangen Ø10, Kolbenstange Ø8. Oberkante Gehäuse bei zTop, aus = Ausfahrweg.
function cmpg(ctx is Context, id is Id, n is string, x is number, y is number, zUnterkante is number, aus is number, name is string)
{
    nm(ctx, B(ctx, id, n ~ "g", x - 15, x + 15, y - 32, y + 32, zUnterkante, zUnterkante + 58), name ~ " Gehaeuse", ALU);
    const pz = zUnterkante - 5 - aus;
    nm(ctx, B(ctx, id, n ~ "p", x - 12.5, x + 12.5, y - 31, y + 31, pz - 8, pz), name ~ " Jochplatte", ALU);
    for (var yy in [-23, 23])
        nm(ctx, Cz(ctx, id, n ~ "f" ~ (yy + 30), x, y + yy, pz - 0.01, zUnterkante + 0.01, 5), name ~ " Fuehrungsstange", STAHL);
    nm(ctx, Cz(ctx, id, n ~ "k", x, y, pz - 0.01, zUnterkante + 0.01, 4), name ~ " Kolbenstange", STAHL);
    nm(ctx, B(ctx, id, n ~ "r1", x + 15 - 0.01, x + 18, y - 25, y - 21, zUnterkante + 5, zUnterkante + 30), name ~ " Reedschalter", DUNKEL);
    for (var zz in [12, 40])
        nm(ctx, Cx(ctx, id, n ~ "a" ~ zz, y + 20, zUnterkante + zz, x - 15 - 6, x - 15 + 0.01, 3), name ~ " Anschluss M5", DUNKEL);
}

// Schnellkupplung, vereinfacht (Detail: Feature "ADAM Schnellkupplung"), Ursprung = Kupplungsebene
function kupplung(ctx is Context, id is Id, n is string, x is number, y is number, c is number)
{
    const g = B(ctx, id, n ~ "g", x - 23, x + 23, y - 32.5, y + 40, c, c + 24);
    const bo = Cz(ctx, id, n ~ "b", x, y, c - 0.5, c + 12.2, 7.2);
    opBoolean(ctx, id + (n ~ "c"), { "tools" : bo, "targets" : g, "operationType" : BooleanOperationType.SUBTRACTION });
    nm(ctx, g, "P01 Kupplungsgehaeuse", PLA);
    nm(ctx, B(ctx, id, n ~ "kd", x - 21, x + 21, y + 40, y + 44, c + 0.5, c + 14.5), "P04 Kolbendeckel", DUNKEL);
    nm(ctx, B(ctx, id, n ~ "fd", x - 21, x + 21, y - 36.5, y - 32.5, c + 0.5, c + 14.5), "P04b Federdeckel", DUNKEL);
    nm(ctx, B(ctx, id, n ~ "sl", x + 23, x + 26, y - 20, y + 28, c + 3, c + 20), "P08 Seitenleiste", ALU);
    nm(ctx, Cy(ctx, id, n ~ "v4", x, c + 7.5, y + 44, y + 52, 4), "Steckverbinder V4", DUNKEL);
    nm(ctx, Cx(ctx, id, n ~ "v5", y, c + 18, x - 31, x - 23, 4), "Steckverbinder V5", DUNKEL);
}

// Greifer: Flansch Ø40 × 8, Hals SW12 × halsL, Pad Ø24 × 6, Körper bis zur Greifebene. art 0..5 = T1..T6
function greifer(ctx is Context, id is Id, n is string, x is number, y is number, top is number, art is number, greifL is number, halsL is number, name is string)
{
    nm(ctx, Cz(ctx, id, n ~ "zp", x, y, top, top + 12, 7), name ~ " Zapfen", PLA);
    nm(ctx, Cz(ctx, id, n ~ "fl", x, y, top - 8, top, 20), name ~ " Flansch", PLA);
    nm(ctx, Cz(ctx, id, n ~ "ha", x, y, top - 8 - halsL, top - 8, 7), name ~ " Hals", PLA);
    const pad = top - 8 - halsL;
    nm(ctx, Cz(ctx, id, n ~ "pd", x, y, pad - 6, pad, 12), name ~ " Pad", PLA);
    const g = top - greifL;                                    // Greifebene
    if (art == 0)          // T1 Vakuum: Körper mit Venturi, TPU-Saugnapf
    {
        nm(ctx, Cz(ctx, id, n ~ "k", x, y, g + 12, pad - 6, 8), name ~ " Koerper", PLA);
        nm(ctx, B(ctx, id, n ~ "ej", x + 8, x + 16, y - 5, y + 5, g + 25, g + 40), name ~ " Venturi-Duese", PLA);
        nm(ctx, Kz(ctx, id, n ~ "sn", x, y, g, g + 12, 12, 5), name ~ " Saugnapf TPU", TPU);
    }
    else if (art == 1)     // T2 Fin-Ray
    {
        nm(ctx, B(ctx, id, n ~ "k", x - 15, x + 15, y - 8, y + 8, g + 20, pad - 6), name ~ " Gehaeuse", PLA);
        nm(ctx, B(ctx, id, n ~ "f1", x - 15, x - 9, y - 7, y + 7, g - 12, g + 20), name ~ " Finger TPU", TPU);
        nm(ctx, B(ctx, id, n ~ "f2", x + 9, x + 15, y - 7, y + 7, g - 12, g + 20), name ~ " Finger TPU", TPU);
    }
    else if (art == 2)     // T3 Soft-Greifer
    {
        nm(ctx, Cz(ctx, id, n ~ "k", x, y, g + 18, pad - 6, 12), name ~ " Verteiler", PLA_WEISS);
        for (var j = 0; j < 3; j += 1)
        {
            const a = j * 120 * degree;
            nm(ctx, B(ctx, id, n ~ "f" ~ j, x + 9 * cos(a) - 3, x + 9 * cos(a) + 3, y + 9 * sin(a) - 4, y + 9 * sin(a) + 4, g - 12, g + 18), name ~ " PneuNet-Finger TPU", TPU);
        }
    }
    else if (art == 3)     // T4 Parallelgreifer
    {
        nm(ctx, B(ctx, id, n ~ "k", x - 17, x + 17, y - 9, y + 9, g + 20, pad - 6), name ~ " Gehaeuse", PLA);
        nm(ctx, B(ctx, id, n ~ "b1", x - 15, x - 10, y - 7, y + 7, g - 10, g + 20), name ~ " Backe", PLA_WEISS);
        nm(ctx, B(ctx, id, n ~ "b2", x + 10, x + 15, y - 7, y + 7, g - 10, g + 20), name ~ " Backe", PLA_WEISS);
    }
    else if (art == 4)     // T5 Bernoulli
    {
        nm(ctx, Cz(ctx, id, n ~ "k", x, y, g + 6, pad - 6, 6), name ~ " Schaft", PLA);
        nm(ctx, Cz(ctx, id, n ~ "d", x, y, g, g + 6, 20), name ~ " Bernoulli-Duese", PLA_WEISS);
    }
    else                   // T6 Mehrfach-Sauger
    {
        nm(ctx, Cz(ctx, id, n ~ "k", x, y, g + 18, pad - 6, 6), name ~ " Schaft", PLA);
        nm(ctx, B(ctx, id, n ~ "kr", x - 24, x + 24, y - 15, y + 15, g + 14, g + 18), name ~ " Kreuztraeger", PLA);
        for (var p in [[-20, -11], [20, -11], [-20, 11], [20, 11]])
            nm(ctx, Kz(ctx, id, n ~ "s" ~ round(p[0] + 30) ~ round(p[1] + 30), x + p[0], y + p[1], g, g + 14, 6, 3), name ~ " Saugnapf TPU", TPU);
    }
}

// Siemens LOGO! 8 (71,5 × 90 × 60), auf Hutschiene; mitDisplay = Grundgerät
function logo(ctx is Context, id is Id, n is string, x0 is number, yWand is number, z0 is number, mitDisplay is boolean, name is string)
{
    nm(ctx, B(ctx, id, n ~ "g", x0, x0 + 71.5, yWand - 53, yWand, z0, z0 + 90), name, LOGO_GRAU);
    nm(ctx, B(ctx, id, n ~ "f", x0 + 2, x0 + 69.5, yWand - 60, yWand - 52.99, z0 + 20, z0 + 70), name ~ " Front", LOGO_GRAU);
    if (mitDisplay)
    {
        nm(ctx, B(ctx, id, n ~ "d", x0 + 6, x0 + 40, yWand - 60.5, yWand - 59.99, z0 + 40, z0 + 64), name ~ " Display", DISPLAY);
        var k = 0;
        for (var p in [[52, 58], [52, 44], [45, 51], [59, 51], [46, 36], [60, 36]])
        {
            nm(ctx, B(ctx, id, n ~ "t" ~ k, x0 + p[0] - 3, x0 + p[0] + 3, yWand - 61.5, yWand - 59.99, z0 + p[1] - 3, z0 + p[1] + 3), name ~ " Taste", k == 5 ? GRUEN : LOGO_GRAU);
            k += 1;
        }
        nm(ctx, B(ctx, id, n ~ "lan", x0 + 50, x0 + 66, yWand - 54, yWand - 52.99, z0 + 5, z0 + 18), name ~ " LAN-Buchse", DUNKEL);
    }
    for (var k = 0; k < 8; k += 1)
    {
        nm(ctx, Cy(ctx, id, n ~ "ko" ~ k, x0 + 6 + k * 8.5, z0 + 84, yWand - 50, yWand - 46, 1.8), name ~ " Klemme oben", STAHL);
        nm(ctx, Cy(ctx, id, n ~ "ku" ~ k, x0 + 6 + k * 8.5, z0 + 6, yWand - 50, yWand - 46, 1.8), name ~ " Klemme unten", STAHL);
    }
}

// Freenove ESP32-S3 WROOM CAM (ca. 63,5 × 25,5), Kamera nach unten, an der Unterseite des Arms (zOben)
function esp32cam(ctx is Context, id is Id, n is string, x is number, y is number, zOben is number)
{
    nm(ctx, B(ctx, id, n ~ "p", x - 12.75, x + 12.75, y - 31.75, y + 31.75, zOben - 1.6, zOben), "Freenove ESP32-S3 CAM Platine", PCB);
    nm(ctx, B(ctx, id, n ~ "m", x - 9, x + 9, y + 6, y + 31, zOben - 4.7, zOben - 1.6), "ESP32-S3-WROOM-1 Modul", STAHL);
    nm(ctx, B(ctx, id, n ~ "c", x - 4.25, x + 4.25, y - 14, y - 5.5, zOben - 6, zOben - 1.6), "Kamera OV2640", DUNKEL);
    nm(ctx, Cz(ctx, id, n ~ "l", x, y - 9.75, zOben - 9, zOben - 6, 3), "Kameraobjektiv", DUNKEL);
    for (var s in [-1, 1])
        nm(ctx, B(ctx, id, n ~ "u" ~ (s + 1), x - 4.5 + s * 6, x + 4.5 + s * 6, y - 31.75 - 1, y - 24.25, zOben - 4.8, zOben - 1.6), "USB-C", STAHL);
}

// LCD1602 mit I²C-Adapter: Platine 80 × 36, Rahmen 71 × 24, Fenster 64,5 × 14,5
function lcd1602(ctx is Context, id is Id, n is string, x0 is number, y0 is number, z is number)
{
    nm(ctx, B(ctx, id, n ~ "p", x0, x0 + 80, y0, y0 + 36, z, z + 1.6), "LCD1602 Platine", PCB_BLAU);
    nm(ctx, B(ctx, id, n ~ "r", x0 + 4.5, x0 + 75.5, y0 + 6, y0 + 30, z + 1.6, z + 9), "LCD1602 Rahmen", DUNKEL);
    nm(ctx, B(ctx, id, n ~ "f", x0 + 7.75, x0 + 72.25, y0 + 10.75, y0 + 25.25, z + 9, z + 9.2), "LCD1602 Anzeige", DISPLAY);
}

// SG90: Körper 22,5 × 12,2 × 22,7, Flansch 32,2 breit auf 15,9 mm, Abtrieb oben
function sg90(ctx is Context, id is Id, n is string, x is number, y is number, z0 is number)
{
    nm(ctx, B(ctx, id, n ~ "k", x - 11.25, x + 11.25, y - 6.1, y + 6.1, z0, z0 + 22.7), "SG90 Servo", BLAU);
    nm(ctx, B(ctx, id, n ~ "f", x - 16.1, x + 16.1, y - 6.1, y + 6.1, z0 + 15.9, z0 + 18.4), "SG90 Flansch", BLAU);
    nm(ctx, Cz(ctx, id, n ~ "a", x + 5.5, y, z0 + 22.7, z0 + 26.7, 2.4), "SG90 Abtrieb", PLA_WEISS);
}

// 28BYJ-48: Ø28 × 19, Laschen 42 mm (Lochabstand 35), Welle Ø5 versetzt 8 mm, Abtrieb nach unten
function motor28(ctx is Context, id is Id, n is string, x is number, y is number, z0 is number)
{
    nm(ctx, Cz(ctx, id, n ~ "k", x, y, z0 + 1.5, z0 + 20.5, 14), "28BYJ-48 Schrittmotor", STAHL);
    nm(ctx, B(ctx, id, n ~ "l", x - 21, x + 21, y - 3.5, y + 3.5, z0 + 20.5, z0 + 21.5), "28BYJ-48 Laschen", STAHL);
    nm(ctx, B(ctx, id, n ~ "b", x - 8.5, x + 8.5, y + 10, y + 17, z0 + 4, z0 + 18), "28BYJ-48 Kabelkappe", BLAU);
    nm(ctx, Cz(ctx, id, n ~ "w", x, y - 8, z0 - 8, z0 + 1.6, 2.5), "28BYJ-48 Welle", STAHL);
}

// ULN2003-Treiberplatine 35 × 32
function uln(ctx is Context, id is Id, n is string, x is number, y is number, z is number)
{
    nm(ctx, B(ctx, id, n ~ "p", x - 17.5, x + 17.5, y - 16, y + 16, z, z + 1.6), "ULN2003-Treiber", PCB_BLAU);
    nm(ctx, B(ctx, id, n ~ "c", x - 10, x + 10, y - 4, y + 4, z + 1.6, z + 5), "ULN2003 Chip", DUNKEL);
    nm(ctx, B(ctx, id, n ~ "s", x + 8, x + 16, y + 4, y + 13, z + 1.6, z + 8), "Stecker Motor", PLA_WEISS);
}

// Kleiner Kit-Taster 6 × 6 × 5
function taster6(ctx is Context, id is Id, n is string, x is number, y is number, z is number, name is string)
{
    nm(ctx, B(ctx, id, n ~ "k", x - 3, x + 3, y - 3, y + 3, z, z + 3.5), name, DUNKEL);
    nm(ctx, Cz(ctx, id, n ~ "s", x, y, z + 3.5, z + 5, 1.7), name ~ " Knopf", DUNKEL);
}

// Rutsche: Abwurfstelle bei y = yZ + 20 auf Höhe zAb, fällt um "winkel" zur Bedienerseite
function rutsche(ctx is Context, id is Id, n is string, x is number, yZ is number, zAb is number, winkel is number, name is string)
{
    const L = 170;
    const bo = B(ctx, id, n ~ "b", x - 35, x + 35, yZ + 20 - L, yZ + 20, zAb - 3, zAb);
    const w1 = B(ctx, id, n ~ "w1", x - 35, x - 32, yZ + 20 - L, yZ + 20, zAb, zAb + 22);
    const w2 = B(ctx, id, n ~ "w2", x + 32, x + 35, yZ + 20 - L, yZ + 20, zAb, zAb + 22);
    const w3 = B(ctx, id, n ~ "w3", x - 35, x + 35, yZ + 17, yZ + 20, zAb, zAb + 22);
    const alle = qUnion([bo, w1, w2, w3]);
    rot(ctx, id, n ~ "r", alle, vector(x, yZ + 20, zAb), vector(1, 0, 0), winkel);
    nm(ctx, alle, name, PLA);
    nm(ctx, B(ctx, id, n ~ "s1", x - 6, x + 6, yZ + 6, yZ + 18, 0, zAb - 3), name ~ " Stuetze", PLA);
    const zEnd = zAb - (L - 30) * sin(winkel * degree) - 3;
    if (zEnd > 1)
        nm(ctx, B(ctx, id, n ~ "s2", x - 6, x + 6, yZ - 130, yZ - 118, 0, zEnd), name ~ " Stuetze", PLA);
}

// =====================================================================
//  Grundformen (Zahlen in mm)
// =====================================================================
function B(ctx is Context, id is Id, n is string, x0 is number, x1 is number, y0 is number, y1 is number, z0 is number, z1 is number) returns Query
{
    fCuboid(ctx, id + n, { "corner1" : vector(x0, y0, z0) * millimeter, "corner2" : vector(x1, y1, z1) * millimeter });
    return qCreatedBy(id + n, EntityType.BODY);
}

function Cp(ctx is Context, id is Id, n is string, p0 is Vector, p1 is Vector, r is number) returns Query
{
    fCylinder(ctx, id + n, { "bottomCenter" : p0 * millimeter, "topCenter" : p1 * millimeter, "radius" : r * millimeter });
    return qCreatedBy(id + n, EntityType.BODY);
}

function Cz(ctx is Context, id is Id, n is string, x is number, y is number, z0 is number, z1 is number, r is number) returns Query
{
    return Cp(ctx, id, n, vector(x, y, z0), vector(x, y, z1), r);
}

function Cx(ctx is Context, id is Id, n is string, y is number, z is number, x0 is number, x1 is number, r is number) returns Query
{
    return Cp(ctx, id, n, vector(x0, y, z), vector(x1, y, z), r);
}

function Cy(ctx is Context, id is Id, n is string, x is number, z is number, y0 is number, y1 is number, r is number) returns Query
{
    return Cp(ctx, id, n, vector(x, y0, z), vector(x, y1, z), r);
}

// Kegel senkrecht: unten Radius r0, oben Radius r1
function Kz(ctx is Context, id is Id, n is string, x is number, y is number, z0 is number, z1 is number, r0 is number, r1 is number) returns Query
{
    fCone(ctx, id + n, { "bottomCenter" : vector(x, y, z0) * millimeter, "topCenter" : vector(x, y, z1) * millimeter, "bottomRadius" : r0 * millimeter, "topRadius" : r1 * millimeter });
    return qCreatedBy(id + n, EntityType.BODY);
}

// Schlauch / Kabel als Polyline aus Zylindern mit Kugeln an den Knicken.
// Alle Teilkörper entstehen unter der Unter-Id "id + n" und werden gemeinsam benannt.
function pipe(ctx is Context, id is Id, n is string, pts is array, r is number, name is string, col is Color)
{
    const pid = id + n;
    for (var i = 0; i < size(pts) - 1; i += 1)
    {
        if (norm(pts[i + 1] - pts[i]) > 0.1)
            Cp(ctx, pid, "s" ~ i, pts[i], pts[i + 1], r);
        if (i > 0)
            fSphere(ctx, pid + ("k" ~ i), { "center" : pts[i] * millimeter, "radius" : r * millimeter });
    }
    nm(ctx, qCreatedBy(pid, EntityType.BODY), name, col);
}

function rot(ctx is Context, id is Id, n is string, bodies is Query, pivot is Vector, axis is Vector, grad is number)
{
    opTransform(ctx, id + n, { "bodies" : bodies, "transform" : rotationAround(line(pivot * millimeter, axis), grad * degree) });
}

function nm(ctx is Context, bodies is Query, name is string, col is Color)
{
    setProperty(ctx, { "entities" : bodies, "propertyType" : PropertyType.NAME, "value" : name });
    setProperty(ctx, { "entities" : bodies, "propertyType" : PropertyType.APPEARANCE, "value" : col });
}
