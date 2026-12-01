# 11 · Schnellkupplung: Konstruktion, Druck, Montage, Test

CAD (parametrisch, CadQuery): [`cad/kupplung.py`](../cad/kupplung.py). Die STEP- und STL-Dateien liegen in [`cad/kupplung/`](../cad/kupplung/).
Neu erzeugen: `pip install cadquery` und `python3 cad/kupplung.py`. Am Ende läuft automatisch die Prüfung auf Überschneidungen und Riegeleingriff.

![Schnitte](../cad/kupplung/schnitte_kupplung.png)

## So funktioniert sie

- **Greiferseite (P05):** Flansch Ø 40 mit **Zapfen Ø 14**, Zentrierkegel Ø 20 und **Riegelnut** (Kern Ø 10). Durch die Mitte läuft der Luftkanal Ø 3 bis unten zum Greifer.
- **Portalseite (P01):** Gehäuse 46 × 72,5 × 24 mm. Der Zapfen fährt in die Bohrung, der Kegel zentriert, und zwei Passstifte (Ø 4 und Ø 5, unterschiedlich) erlauben **nur eine Lage**.
- **Riegel:** Ein flacher **Schlüssellochschieber** (P03) wird von einer Feder in die Nut gedrückt. **Stromlos = verriegelt.**
- **Lösen:** V4 gibt Druck auf den **Kolben Ø 10** (P02). Er schiebt den Schieber 6,5 mm zurück, das große Loch Ø 15 kommt über den Zapfen, und der Greifer ist frei.
- **Luft zum Greifer:** V5 → M5-Anschluss seitlich → Bohrungsgrund → **Stirn-O-Ring 6 × 1,5** → Zapfen → Hals → Greifer.
- **Erkennung „gekuppelt“ (I13):** Der Flansch drückt den TPU-Taststift (P07) 1 mm hoch auf den Kit-Taster.

## Teile

| Nr | Teil | Material / Profil | Druckausrichtung | Zubehör |
|---|---|---|---|---|
| P01 | Kupplungsgehäuse | PLA, Profil D (100 %) | **auf dem Kopf** (Oberseite aufs Bett), Passstifte zeigen nach oben | 4× M3-Einschmelzmutter oben, 4× M3 an ±Y, 2× M3 an +X, 1× M5 seitlich (−X) |
| P02 | Entriegelungskolben | PLA, Profil F | stehend, Stange nach oben | O-Ring **7 × 1,5** |
| P03 | Riegelschieber | PLA, Profil F | flach | – |
| P03b | Druckstück | PLA, Profil F | flach auf der Zungenseite | – |
| P04 | Kolbendeckel | PLA, Profil D | flach, Zapfen nach oben | 1× M5-Einschmelzmutter (V4), 2× M3 × 10, Dichtung (TPU-Scheibe oder Silikon) |
| P04b | Federdeckel | PLA, Profil S | flach | 2× M3 × 10 |
| P05 | Greiferflansch mit Hals 65 | PLA, Profil D | **stehend auf dem Pad**, Baumstützen unter dem Flansch | O-Ring (Greiferseite), 3× M3 zum Greiferkörper |
| P06 | Testflansch | PLA, Profil D | stehend | 1× M5-Einschmelzmutter unten (Prüfanschluss) |
| P07 | Taststift | **TPU** | stehend | – |
| P08 | Seitenleiste | PLA, Profil F | auf der Kopfplatte | 2× M3 × 10 |

Dazu: Druckfeder **OBI 6,16 × 40,9 × 0,56 mm (Art. 6116561), auf 17 mm gekürzt** (Einbaulänge 13 mm verriegelt, 6,5 mm entriegelt, ca. 2–8 N), O-Ringe aus dem **OBI-Set 393 214** (6 × 1,5 und 7 × 1,5), **ein Kit-Taster 6 × 6**.

Die O-Ring-Maße stehen oben in `kupplung.py` (`OR_STIRN`, `OR_KOLBEN`). Passen deine O-Ringe nicht, dort ändern und neu erzeugen.

## Montage

1. Einschmelzmuttern setzen: M5 seitlich (−X), M3 oben, an ±Y und an +X.
2. **O-Ring 6 × 1,5** in die Nut im Bohrungsgrund drücken (von unten durch die Zapfenbohrung).
3. **Riegelschieber** von der Seite (+X) in den Kanal schieben, Schlüsselloch Richtung Bohrung. **Seitenleiste** einschieben und verschrauben.
4. **Druckstück** mit der Zunge voran von −Y in die Federtasche, dann die **Feder**, dann den **Federdeckel** verschrauben.
5. **Kolben** mit O-Ring 7 × 1,5 (leicht gefettet) von +Y einsetzen, **Kolbendeckel** mit Dichtung verschrauben.
6. **Taststift** von unten einstecken, den Kit-Taster mit dem Knopf nach unten in die Tasche legen und die Kabel durch die Nut führen.

## Test von Hand (Etappe 2), bevor etwas am Portal hängt

| Test | Erwartung |
|---|---|
| Testflansch (P06) bei gelöstem Riegel einstecken (Schieber mit einem Schraubendreher zurückdrücken) | rutscht über den Kegel spielfrei hinein, nur in einer Lage |
| Schieber loslassen | rastet hörbar ein, Flansch sitzt fest, kein Wackeln |
| Druckluft 5 bar auf den M5 am Kolbendeckel (V4) | Schieber fährt zurück, Flansch fällt heraus |
| Druckluft auf den seitlichen M5 (V5), Testflansch eingerastet, Schlauch am Testflansch unten | Luft kommt unten heraus, an der Kupplung zischt nichts (Seifenwasser) |
| Taster am Multimeter | schaltet mit eingerastetem Flansch, öffnet ohne Flansch |
| Flansch von Hand nach unten ziehen | hält deutlich mehr als das Greifergewicht (ca. 3 N) |

Wenn etwas klemmt: `SP` (Druckspiel, 0,2 mm) in `kupplung.py` auf 0,25 setzen und neu drucken. Wenn die Stirndichtung leckt: Nuttiefe 1,0 → 0,9 mm (mehr Verpressung).

## Abstände beim Greiferwechsel (ergänzt in docs/10)

Bei Z unten steht das Kupplungsgehäuse auf Höhe der Nachbarflansche im Revolver. Die lange Seite liegt deshalb in Y.
- Abstand zum Zapfen des nächsten Nachbargreifers: **8,9 mm** ✔
- Abstand der Seitenleiste (+X) zum Revolvermotor: **ca. 14 mm** ✔

## Testpaket 1: alles, was du für den ersten Test brauchst

### Druckteile
| Teil | Datei | Druckausrichtung |
|---|---|---|
| P01–P04b, P07, P08 Kupplung | `cad/kupplung/P0*.stl` | siehe Tabelle oben |
| P06 Testflansch | `P06_testflansch.stl` | stehend |
| P05 Greiferflansch (1×) | `P05_greiferflansch_hals65.stl` | stehend auf dem Pad, Stützen unter dem Flansch |
| **P61T Test-Gabel** | `P61T_testgabel.stl` | **auf der Rückwand liegend** (dann braucht die Gabelplatte keine Stützen) |

### Zubehör aus dem Bestand
| Teil | Menge | wofür |
|---|---|---|
| Einschmelzmutter M5 × 6 (HOLMOL) | 3 | V5 seitlich, V4 im Kolbendeckel, Prüfanschluss im Testflansch |
| Einschmelzmutter M3 × 5 (HOLMOL) | 6 | Kolbendeckel 2, Federdeckel 2, Seitenleiste 2 (die 4 oben erst für den Anbau an die Schwenkeinheit) |
| Schraube M3 × 8 (Innensechskant, aus dem 1380er-Set) | 6 | Deckel und Seitenleiste |
| O-Ring 6 × 1,5 | 1 | Stirndichtung (Luftübergabe) |
| O-Ring 7 × 1,5 | 1 | Entriegelungskolben |
| Druckfeder OBI 6,16 × 40,9 × 0,56 (Art. 6116561), auf 17 mm kürzen | 1 | Riegel |
| Steckverbinder M5 → 4 mm | 3 | Druckluft V4, V5, Prüfanschluss |
| Schlauch 4 mm + Druckluft (3–5 bar) | | Zum Testen von Hand Schlauch einfach aufstecken bzw. abziehen |
| Vaseline / Fett | etwas | Kolben-O-Ring |
| Kit-Taster + 2 Kabel | 1 | optional, für den Taster-Test |
| Holzschrauben | 2 | Test-Gabel aufs Brett |
| Gewicht 300–500 g | | Haltetest |
| Seifenwasser | | Dichtheit |

**Andere O-Ring-Größen?** In `cad/kupplung.py` oben `OR_STIRN` und `OR_KOLBEN` ändern und neu erzeugen. Oder die Maße schicken, dann mache ich das.

### Test-Gabel (zusätzlich zur Tabelle oben)
| Test | Erwartung |
|---|---|
| Greiferflansch P05 waagerecht in die Gabel schieben | Hals gleitet über die Einführschrägen hinein, der Flansch liegt plan auf |
| Flansch in der Gabel verdrehen | dreht nur ca. ±3° (Spiel der Schlüsselfläche). Die Passstifte der Kupplung richten den Rest aus |
| Greifer senkrecht 50 mm herausheben | Hals rutscht frei durch die Gabel, nichts hakt |

## Testen ohne Kompressor

**Mechanisch, ganz ohne Luft:** Vor dem Einschrauben des Steckverbinders einen Stift (Ø ≤ 2,5 mm) durch das Luftloch im Kolbendeckel stecken und den Kolben hineindrücken. So lassen sich Einrasten, Entriegeln, Haltekraft, Taster und Test-Gabel prüfen.

**Mit Luft: Fahrrad-Standpumpe + gedruckter Pumpenadapter `X01_pumpenadapter.stl`** (Profil D, stehend drucken).
1. M5-Einschmelzmutter unten einsetzen, Steckverbinder M5 → 4 mm einschrauben, Schlauch zur Kupplung.
2. Pumpenkopf (Autoventil-Seite) auf den glatten Schaft stecken und den Hebel umlegen.
3. Auf **2–3 bar** pumpen, das Manometer der Pumpe zeigt den Druck.
   - Am Kolbendeckel (V4): Der Riegel muss öffnen.
   - Am seitlichen Anschluss (V5) mit eingerastetem Testflansch: Mit Seifenwasser auf Dichtheit prüfen und den Prüfanschluss unten zuhalten. Fällt der Druck am Manometer, ist es undicht.
4. Druck ablassen: Pumpenkopf abnehmen.

Falls der Pumpenkopf am gedruckten Schaft nicht dicht hält: eine Lage Teflonband um den Schaft wickeln.

**Einschmelzmuttern:** Die Bohrungen sind auf das HOLMOL-Set ausgelegt (M3 × 5 × Ø 5 → Bohrung 4,2 mm, M5 × 6 × Ø 7 → Bohrung 6,4 mm). Sitzen sie zu locker oder zu stramm, in `cad/kupplung.py` `EINS_M3` bzw. `EINS_M5` um 0,1–0,2 mm ändern.

## Alles auf einer Platte

`cad/kupplung/testpaket1_platte_PLA.3mf` enthält alle PLA-Teile, schon in Druckausrichtung angeordnet (Bambu P2S, 256 × 256 mm). Das TPU-Teil P07 wird separat gedruckt.

Einstellungen für die ganze Platte (Kompromiss für alle Teile):
- Schichthöhe **0,16 mm**, **4 Wände**, Füllung **100 %** (alle Teile sind klein, die Druckzeit steigt kaum)
- Stützen: **Baum, nur auf dem Druckbett**. Das stützt nur den Flansch von P05, Kanäle und Bohrungen bleiben frei
- Neu erzeugen: `python3 cad/druckplatte_kupplung.py`
