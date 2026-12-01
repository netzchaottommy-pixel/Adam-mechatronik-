// Web-HMI (wird vom ESP32 ausgeliefert)
#pragma once
const char PAGE[] PROGMEM = R"HTML(<!doctype html><html lang="de"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1"><title>ADAM Greifer-Werkstatt</title>
<style>
body{margin:0;font:14px system-ui,sans-serif;background:#12161b;color:#e4e9ee}
main{max-width:900px;margin:auto;padding:16px;display:grid;gap:14px}
h1{margin:0;font-size:22px}h2{margin:0 0 8px;font-size:12px;letter-spacing:.1em;text-transform:uppercase;color:#8e99a6}
.card{background:#1a2027;border:1px solid #2b333d;border-radius:6px;padding:12px}
.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(260px,1fr));gap:14px}
button{font:inherit;color:#e4e9ee;background:#232b34;border:1px solid #2b333d;border-radius:4px;padding:8px 12px;cursor:pointer}
button.go{background:#2f9e57;border-color:#2f9e57}button.st{background:#c0392b;border-color:#c0392b}
.row{display:flex;flex-wrap:wrap;gap:6px}img{width:100%;border-radius:4px;background:#000;image-rendering:pixelated}
.io{display:grid;grid-template-columns:repeat(4,1fr);gap:4px;font:12px ui-monospace,monospace}
.io span{padding:4px;border:1px solid #2b333d;border-radius:3px;text-align:center}.on{background:#2f9e57}.q.on{background:#d35400}
.kv{display:grid;grid-template-columns:120px 1fr;gap:4px}.kv b{color:#8e99a6;font-weight:500}
.pill{display:inline-block;padding:2px 8px;border-radius:10px;background:#2b333d}.ok{background:#2f9e57}.bad{background:#c0392b}
</style></head><body><main>
<h1>ADAM Greifer-Werkstatt</h1>
<div class="card row"><button class="go" onclick="c('start')">Start</button><button class="st" onclick="c('stop')">Stopp</button>
<button onclick="c('ack')">Quittieren</button><button onclick="c('home')">Revolver referenzieren</button></div>
<div class="grid">
 <div class="card"><h2>Status</h2><div class="kv" id="kv"></div></div>
 <div class="card"><h2>Kamera</h2><img id="img" alt="Kamerabild"><div class="row" style="margin-top:8px">
  <button onclick="c('bg')">Leeren Schlitten lernen</button></div></div>
</div>
<div class="card"><h2>Teach-in: Teil auf den Schlitten legen, dann Klasse lernen</h2><div class="row" id="teach"></div></div>
<div class="grid">
 <div class="card"><h2>Eingänge I1–I16</h2><div class="io" id="ii"></div></div>
 <div class="card"><h2>Ausgänge Q1–Q6</h2><div class="io" id="qq"></div>
  <h2 style="margin-top:12px">Aktuellen Greifer setzen</h2><div class="row" id="tools"></div></div>
</div>
</main><script>
const CL=['Blechplatte','Apfel','Ei','Holzklotz','Folie','Gehäusedeckel'];
const TN=['T1 Vakuum','T2 Fin-Ray','T3 Soft','T4 Parallel','T5 Bernoulli','T6 Mehrfach'];
const IN=['Start','Stopp','Quitt.','Auto','X1 hi','X1 vo','X2 hi','X2 vo','Z oben','Z unten','Schw 0','Schw 90','gekupp.','Vakuum','Not-Aus','Teil da'];
const QN=['X1','X2','Z ab','Wechsler','Greifen','Schwenk'];
const TR=['Ladeplatz','fährt vor','am Teileplatz','fährt zurück'];
function c(x,k){fetch('/cmd?c='+x+(k!==undefined?'&k='+k:''))}
teach.innerHTML=CL.map((n,i)=>`<button onclick="c('teach',${i})">${n}</button>`).join('');
tools.innerHTML=TN.map((n,i)=>`<button onclick="c('tool',${i})">${n}</button>`).join('');
async function poll(){try{const s=await (await fetch('/status')).json();
 const p=(t,ok)=>`<span class="pill ${ok?'ok':'bad'}">${t}</span>`;
 kv.innerHTML=`<b>LOGO!</b><span>${p(s.mb?'verbunden':'keine Verbindung',s.mb)}</span>
 <b>Betrieb</b><span>${s.err?p('Störung',0):(s.auto?p('Automatik',1):'<span class=pill>bereit</span>')}</span>
 <b>Schritt</b><span>S${s.step<0?'–':s.step}</span><b>Greifer</b><span>${TN[s.tool]}</span>
 <b>Teil</b><span>${s.cls>=0?CL[s.cls]+' (Abstand '+s.dist+')':(s.area>0.02?'unbekannt':'kein Teil')}</span>
 <b>Messung</b><span>RGB ${s.rgb.join('/')} · Fläche ${(s.area*100).toFixed(1)} %</span>
 <b>Schlitten</b><span>${TR[s.tray]}</span><b>Revolver</b><span>${s.homed?p('referenziert',1):p('nicht referenziert',0)}</span>
 <b>Gelernt</b><span>${s.taught.map((t,i)=>t?CL[i]:'').filter(Boolean).join(', ')||'noch nichts'}</span>`;
 ii.innerHTML=s.I.map((v,i)=>`<span class="${v?'on':''}">I${i+1} ${IN[i]}</span>`).join('');
 qq.innerHTML=s.Q.map((v,i)=>`<span class="q ${v?'on':''}">Q${i+1} ${QN[i]}</span>`).join('');
}catch(e){}setTimeout(poll,500)}
function snap(){img.src='/snap?'+Date.now();setTimeout(snap,1500)}
poll();snap();
</script></body></html>)HTML";
