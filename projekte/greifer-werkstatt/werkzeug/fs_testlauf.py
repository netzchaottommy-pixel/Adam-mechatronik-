import re,sys,subprocess,json
src=open(sys.argv[1],encoding='utf-8').read()
defs=json.loads(sys.argv[2])
# Feature-Körper und Hilfsfunktionen herauslösen
body_start=src.index("    {\n        const ctx = context;") if "const ctx = context;" in src else src.index("    {\n        const mm = millimeter;")
body_end=src.index("    });",body_start)
body=src[body_start:body_end+6]
rest=src[body_end+8:]
js=body.strip()
js=js[:-2] if js.endswith(');') else js
code="function FEATURE(context, id, definition)\n"+js.rstrip(')').rstrip()+"\n"+rest
code=re.sub(r'//[^\n]*','',code)
code=re.sub(r'annotation \{[^}]*\}','',code)
code=re.sub(r'\b(\w+) is (\w+)',r'\1',code)
code=re.sub(r'\)\s*returns \w+',')',code)
code=re.sub(r'for \(var (\w+) in ',r'for (var \1 of ',code)
code=code.replace(' ~ ',' + ')
code=re.sub(r'\s*\*\s*millimeter','',code); code=re.sub(r'\s*\*\s*degree','',code)
code=code.replace('norm(pts[i + 1] - pts[i])','normd(pts[i + 1], pts[i])')
code=code.replace('export const','const').replace('export enum','const')
mock=r'''
const millimeter=1, degree=1, PI=Math.PI;
const AdamPos={P0:"P0",P1:"P1",P2:"P2",P3:"P3"};
const EntityType={BODY:"BODY"}, BooleanOperationType={SUBTRACTION:1,UNION:2}, PropertyType={NAME:1,APPEARANCE:2};
function vector(a,b,c){return [a,b,c]} function color(r,g,b){return [r,g,b]}
function cos(d){return Math.cos(d*Math.PI/180)} function sin(d){return Math.sin(d*Math.PI/180)}
function round(x){return Math.round(x)} function abs(x){return Math.abs(x)} function min(a,b){return Math.min(a,b)} function max(a,b){return Math.max(a,b)}
function size(a){return a.length} function append(a,b){return a.concat([b])} function roundToPrecision(x,p){return Number(x.toFixed(p))}
function normd(a,b){return Math.hypot(a[0]-b[0],a[1]-b[1],a[2]-b[2])}
const IDS=new Set(); let errors=0, nb=0;
function useId(i){ if(IDS.has(i)){console.log("DOPPELTE ID:",i);errors++} if(!/^[A-Za-z0-9_]+$/.test(i)){console.log("UNGUELTIGE ID (nur A-Z, 0-9, _):",i);errors++} IDS.add(i)}
function fCuboid(ctx,i,d){useId(i);nb++;const a=d.corner1,b=d.corner2;for(let k=0;k<3;k++){if(Math.abs(a[k]-b[k])<1e-6||isNaN(a[k])||isNaN(b[k])){console.log("NULL-DICKE Quader",i,"Achse",k,JSON.stringify(a),JSON.stringify(b));errors++}}}
function fCylinder(ctx,i,d){useId(i);nb++;const L=normd(d.topCenter,d.bottomCenter);if(L<1e-6||isNaN(L)||!(d.radius>0)){console.log("NULL Zylinder",i,L,d.radius);errors++}}
function fCone(ctx,i,d){useId(i);nb++;const L=normd(d.topCenter,d.bottomCenter);if(L<1e-6||isNaN(L)){console.log("NULL Kegel",i);errors++}}
function fSphere(ctx,i,d){useId(i);nb++}
function opBoolean(ctx,i,d){useId(i)} function opTransform(ctx,i,d){useId(i)}
function qCreatedBy(i,t){return i} function qUnion(a){return a}
function setProperty(){} function line(p,a){return [p,a]} function rotationAround(l,a){return [l,a]} function transform(v){return v}
function reportFeatureInfo(ctx,i,m){console.log("INFO:",m)}
'''
open('run.js','w').write(mock+code+"\nFEATURE({}, 'F', "+json.dumps(defs)+");\nconsole.log('Koerper:',nb,'Fehler:',errors);\n")
r=subprocess.run(['node','run.js'],capture_output=True,text=True)
print(r.stdout[-3000:]); print(r.stderr[-2000:])
