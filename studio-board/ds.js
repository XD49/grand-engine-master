
(function(){
const TIER_H=240, W=240;
const STATUS={now:"Building now",next:"Next",later:"Later",idea:"Idea",rule:"Rule"};
let db=null, pages=[], curId=null, page=null, drafts=[];
let sel=null, linkMode=false, panel=null, preview=null;
let view={x:60,y:60,s:.8}, fitted={};
let saveT=null, saving=false, again=false, dirty=false;
let undoS=[], redoS=[], base="", extra=new Set(), clip=null, pasteN=0, lastMouse=null;

const $=id=>document.getElementById(id);
const canvas=$("canvas"), world=$("world"), side=$("side");
const clone=o=>JSON.parse(JSON.stringify(o));
function el(tag,cls,text){const e=document.createElement(tag);if(cls)e.className=cls;if(text!=null)e.textContent=text;return e}
function toast(t){const d=el("div","toast",t);document.body.appendChild(d);setTimeout(()=>d.remove(),2600)}
function uid(){return "n"+Math.random().toString(36).slice(2,9)}
function shown(){return preview?preview.snapshot:page}
function sheetMode(){const d=shown();return !!(d&&d.layout==="concepts")}
function beltMode(){const d=shown();return !!(d&&d.layout==="belts")}
function selIds(){return [sel,...extra].filter(Boolean)}

/* ---------- undo / redo: whole-page snapshots, grouped by the save debounce ---------- */
function ser(p){const o=Object.assign({},p);delete o.id;delete o.updatedAt;return JSON.stringify(o)}
function record(){
  if(!page||preview)return;const now=ser(page);if(now===base)return;
  undoS.push(base);if(undoS.length>100)undoS.shift();redoS=[];base=now;
}
function applyState(s){
  const order=page.order;page=JSON.parse(s);page.order=order;page.nodes=page.nodes||[];page.links=page.links||[];base=ser(page);
  if(sel&&!page.nodes.find(n=>n.id===sel))sel=null;extra.clear();
  $("ptitle").value=page.title||"";touch();renderTabs();renderAll();
  if(panel==="card"&&sel)openCard(sel);else if(panel==="page")openSettings();else if(panel!=="drafts")closePanel();
}
function undo(){if(!page||preview)return;record();if(!undoS.length){toast("Nothing to undo");return}redoS.push(base);applyState(undoS.pop());toast("Undone")}
function redo(){if(!page||preview)return;record();if(!redoS.length){toast("Nothing to redo");return}const s=redoS.pop();const keep=redoS;undoS.push(base);applyState(s);redoS=keep;toast("Redone")}

/* ---------- copy / cut / paste ---------- */
function copySel(){
  const ids=selIds();if(!page||!ids.length)return false;
  clip={nodes:clone(page.nodes.filter(n=>ids.includes(n.id))),links:page.links.filter(l=>ids.includes(l.from)&&ids.includes(l.to)).map(l=>({...l}))};
  try{localStorage.setItem("ds-clip",JSON.stringify(clip))}catch(e){}
  pasteN=0;toast("Copied "+clip.nodes.length+" card"+(clip.nodes.length>1?"s":""));return true;
}
function removeNodes(ids){
  if(!page||preview||!ids.length)return;
  page.nodes=page.nodes.filter(n=>!ids.includes(n.id));page.links=page.links.filter(l=>!ids.includes(l.from)&&!ids.includes(l.to));
  sel=null;extra.clear();touch();closePanel();renderAll();
}
function paste(){
  if(!page||preview)return;
  let c=clip;if(!c){try{c=JSON.parse(localStorage.getItem("ds-clip")||"null")}catch(e){c=null}}
  if(!c||!c.nodes||!c.nodes.length){toast("Nothing to paste");return}
  pasteN++;
  const x0=Math.min(...c.nodes.map(n=>n.x)),y0=Math.min(...c.nodes.map(n=>n.y));
  let dx,dy;
  if(sheetMode()){dx=5*pasteN;dy=0}
  else if(lastMouse){dx=Math.round((lastMouse.x-x0)/10)*10+(pasteN>1?20*(pasteN-1):0);dy=Math.round((lastMouse.y-y0)/10)*10+(pasteN>1?20*(pasteN-1):0)}
  else{dx=dy=40*pasteN}
  const map={};const added=c.nodes.map(n=>{const m=Object.assign(clone(n),{id:uid(),x:n.x+dx,y:n.y+dy});map[n.id]=m.id;return m});
  page.nodes.push(...added);
  (c.links||[]).forEach(l=>{if(map[l.from]&&map[l.to])page.links.push({from:map[l.from],to:map[l.to]})});
  sel=added[0].id;extra=new Set(added.slice(1).map(n=>n.id));
  touch();closePanel();renderAll();toast("Pasted "+added.length+" card"+(added.length>1?"s":""));
}
$("undoBtn").onclick=undo;$("redoBtn").onclick=redo;

/* ---------- saving ---------- */
function touch(){dirty=true;clearTimeout(saveT);saveT=setTimeout(flush,600)}
async function flush(){
  if(!db||!page||!curId)return;
  record();
  if(saving){again=true;return}
  saving=true;dirty=false;
  const body=clone(page);delete body.id;body.updatedAt=Date.now();
  try{await db.doc("pages/"+curId).set(body)}catch(e){toast("Could not save: "+(e&&e.code||"error"))}
  saving=false;
  if(again){again=false;flush()}
}

/* ---------- tabs and page ---------- */
function renderTabs(){
  const t=$("tabs");t.textContent="";
  pages.forEach(p=>{const b=el("button","tab"+(p.id===curId?" cur":""),p.title||"Untitled");b.type="button";b.onclick=()=>openPage(p.id);t.appendChild(b)});
}
function openPage(id){
  if(dirty)flush();
  curId=id;preview=null;sel=null;extra.clear();linkMode=false;bsel=null;
  const p=pages.find(x=>x.id===id);page=p?clone(p):null;
  if(page){page.nodes=page.nodes||[];page.links=page.links||[]}
  undoS=[];redoS=[];base=page?ser(page):"";
  try{localStorage.setItem("ds-page",id)}catch(e){}
  $("ptitle").value=page?page.title||"":"";
  if(!fitted[id]){fitted[id]=1;requestAnimationFrame(fit)}
  closePanel();renderTabs();renderAll();
}
$("ptitle").addEventListener("input",e=>{if(!page||preview)return;page.title=e.target.value;touch();renderTabs()});
$("addPage").onclick=async()=>{
  if(!db)return;
  const order=pages.reduce((m,p)=>Math.max(m,p.order||0),0)+1;
  try{const ref=await db.collection("pages").add({title:"Untitled mechanic",order,tiers:true,tierNames:[],nodes:[],links:[],updatedAt:Date.now()});pendingOpen=ref.id}catch(e){toast("Could not add a page")}
};
let pendingOpen=null;

/* ---------- canvas ---------- */
function applyView(){world.style.transform=`translate(${view.x}px,${view.y}px) scale(${view.s})`}
function renderAll(){
  world.textContent="";
  const data=shown();
  document.body.classList.toggle("sheetmode",sheetMode());
  document.body.classList.toggle("beltmode",beltMode());
  $("empty").hidden=!!data;
  if(!data){$("empty").textContent=db?"No pages yet. Add one with + Page.":"Saving isn't available in this view, so the studio can't load.";return}
  $("empty").hidden=true;
  if(beltMode()){beltRefresh();renderBanner();return}
  if(sheetMode()){renderSheet(data);renderBanner();return}
  if(data.tiers!==false){
    let maxT=1;(data.nodes||[]).forEach(n=>{maxT=Math.max(maxT,Math.floor(n.y/TIER_H)+2)});
    for(let i=0;i<maxT;i++){const b=el("div","band");b.style.top=(i*TIER_H)+"px";b.style.height=TIER_H+"px";
      const names=data.tierNames||[];b.appendChild(el("span",null,names[i]||("Tier "+i)));world.appendChild(b)}
  }
  const svg=document.createElementNS("http://www.w3.org/2000/svg","svg");svg.setAttribute("class","links");svg.id="links";world.appendChild(svg);
  (data.nodes||[]).forEach(n=>world.appendChild(cardEl(n)));
  applyView();requestAnimationFrame(drawLinks);
  $("linkBtn").classList.toggle("on",linkMode);
  renderBanner();
}
function cardEl(n){
  const c=el("div","card");c.dataset.id=n.id;c.style.left=n.x+"px";c.style.top=n.y+"px";
  if(sel===n.id||extra.has(n.id))c.classList.add("sel");if(linkMode&&sel===n.id)c.classList.add("linksrc");
  fillCard(c,n);return c;
}
function fillCard(c,n){
  c.textContent="";
  const st=n.status||"idea";c.appendChild(el("span","st s-"+st,STATUS[st]||st));
  c.appendChild(el("h3",null,n.title||"Untitled"));
  if(n.cost)c.appendChild(el("div","cost","Cost: "+n.cost));
  const items=(n.unlocks||"").split("\n").map(s=>s.trim()).filter(Boolean);
  if(items.length){const ul=el("ul");items.forEach(i=>ul.appendChild(el("li",null,i)));c.appendChild(ul)}
  if(n.feel)c.appendChild(el("div","feel","Feel: "+n.feel));
  if(n.notes)c.appendChild(el("div","notes",n.notes));
}
function drawLinks(){
  const svg=$("links");if(!svg)return;const data=shown();if(!data)return;
  svg.textContent="";
  const pos={};world.querySelectorAll(".card").forEach(c=>{pos[c.dataset.id]={x:parseFloat(c.style.left),y:parseFloat(c.style.top),h:c.offsetHeight}});
  (data.links||[]).forEach(l=>{
    const a=pos[l.from],b=pos[l.to];if(!a||!b)return;
    const x1=a.x+W/2,y1=a.y+a.h,x2=b.x+W/2,y2=b.y,m=Math.max(30,(y2-y1)/2);
    const p=document.createElementNS("http://www.w3.org/2000/svg","path");
    p.setAttribute("d",`M${x1} ${y1} C${x1} ${y1+m} ${x2} ${y2-m} ${x2} ${y2}`);
    if(sel&&(l.from===sel||l.to===sel))p.setAttribute("class","hot");
    svg.appendChild(p);
  });
}
function toWorld(cx,cy){const r=canvas.getBoundingClientRect();return{x:(cx-r.left-view.x)/view.s,y:(cy-r.top-view.y)/view.s}}
function fit(){
  const data=shown();if(!data||!(data.nodes||[]).length){view={x:60,y:60,s:.9};applyView();return}
  let x0=1e9,y0=1e9,x1=-1e9,y1=-1e9;data.nodes.forEach(n=>{x0=Math.min(x0,n.x);y0=Math.min(y0,n.y);x1=Math.max(x1,n.x+W);y1=Math.max(y1,n.y+200)});
  const r=canvas.getBoundingClientRect(),pad=40;
  const s=Math.min(1.2,Math.max(.25,Math.min((r.width-pad*2)/(x1-x0),(r.height-pad*2)/(y1-y0))));
  view={s,x:pad-x0*s+((r.width-pad*2)-(x1-x0)*s)/2,y:pad-y0*s};applyView();
}
function zoomAt(f,cx,cy){
  const r=canvas.getBoundingClientRect();if(cx==null){cx=r.left+r.width/2;cy=r.top+r.height/2}
  const w=toWorld(cx,cy);view.s=Math.min(2,Math.max(.2,view.s*f));
  view.x=cx-r.left-w.x*view.s;view.y=cy-r.top-w.y*view.s;applyView();
}
$("zoomIn").onclick=()=>zoomAt(1.2);$("zoomOut").onclick=()=>zoomAt(1/1.2);$("fit").onclick=fit;
canvas.addEventListener("wheel",e=>{e.preventDefault();zoomAt(e.deltaY<0?1.1:1/1.1,e.clientX,e.clientY)},{passive:false});

/* pointer: drag cards, pan background, pinch zoom */
let drag=null;const pts=new Map();let pinch=null;
canvas.addEventListener("pointerdown",e=>{
  pts.set(e.pointerId,{x:e.clientX,y:e.clientY});
  if(pts.size===2){const [a,b]=[...pts.values()];pinch={d:Math.hypot(a.x-b.x,a.y-b.y)};drag=null;return}
  const c=e.target.closest(".card");
  canvas.setPointerCapture(e.pointerId);
  if(c){const n=shown().nodes.find(x=>x.id===c.dataset.id);drag={kind:"card",id:n.id,el:c,sx:e.clientX,sy:e.clientY,ox:n.x,oy:n.y,moved:false,shift:e.shiftKey||e.ctrlKey||e.metaKey}}
  else{drag={kind:"pan",sx:e.clientX,sy:e.clientY,ox:view.x,oy:view.y,moved:false};canvas.classList.add("panning")}
});
canvas.addEventListener("pointerleave",()=>{lastMouse=null});
canvas.addEventListener("pointermove",e=>{
  if(e.pointerType==="mouse")lastMouse=toWorld(e.clientX,e.clientY);
  if(pts.has(e.pointerId))pts.set(e.pointerId,{x:e.clientX,y:e.clientY});
  if(pinch&&pts.size===2){const [a,b]=[...pts.values()];const d=Math.hypot(a.x-b.x,a.y-b.y);zoomAt(d/pinch.d,(a.x+b.x)/2,(a.y+b.y)/2);pinch.d=d;return}
  if(!drag)return;
  const dx=e.clientX-drag.sx,dy=e.clientY-drag.sy;
  if(Math.abs(dx)+Math.abs(dy)>4)drag.moved=true;
  if(drag.kind==="pan"){view.x=drag.ox+dx;view.y=drag.oy+dy;applyView()}
  else if(drag.moved&&!preview&&!linkMode){const n=page.nodes.find(x=>x.id===drag.id);n.x=drag.ox+dx/view.s;n.y=drag.oy+dy/view.s;drag.el.style.left=n.x+"px";drag.el.style.top=n.y+"px";drawLinks()}
});
function endPointer(e){
  pts.delete(e.pointerId);if(pts.size<2)pinch=null;
  if(!drag)return;const d=drag;drag=null;canvas.classList.remove("panning");
  if(d.kind==="pan"){if(!d.moved&&!linkMode){sel=null;extra.clear();closePanel();renderAll()}return}
  if(d.moved&&!preview&&!linkMode){const n=page.nodes.find(x=>x.id===d.id);n.x=Math.round(n.x/10)*10;n.y=Math.round(n.y/10)*10;touch();renderAll();return}
  tapCard(d.id,d.shift);
}
canvas.addEventListener("pointerup",endPointer);canvas.addEventListener("pointercancel",endPointer);

function markSel(){document.querySelectorAll("[data-id]").forEach(e=>e.classList.toggle("sel",e.dataset.id===sel||extra.has(e.dataset.id)))}
function tapCard(id,shift){
  if(linkMode&&sel&&!preview&&id!==sel){
    const i=page.links.findIndex(l=>l.from===sel&&l.to===id);
    if(i>=0){page.links.splice(i,1);toast("Link removed")}else{page.links.push({from:sel,to:id});toast("Linked: unlocks it")}
    touch();renderAll();return;
  }
  if(shift&&sel&&id!==sel){if(extra.has(id))extra.delete(id);else extra.add(id);closePanel();sheetMode()?markSel():renderAll();return}
  extra.clear();sel=id;if(!preview)openCard(id);
  if(sheetMode())markSel();else renderAll();
}

/* ---------- toolbar ---------- */
$("addCard").onclick=()=>{
  if(!page||preview)return;let x,y;
  if(sheetMode()){const ns=page.nodes;const top=ns.length?Math.max(...ns.map(n=>Math.floor(n.y/TIER_H))):0;
    const row=ns.filter(n=>Math.floor(n.y/TIER_H)===top);x=row.length?Math.max(...row.map(n=>n.x))+280:0;y=top*TIER_H+40}
  else{const r=canvas.getBoundingClientRect();const w=toWorld(r.left+r.width/2,r.top+r.height/3);x=Math.round((w.x-W/2)/10)*10;y=Math.round(w.y/10)*10}
  const n={id:uid(),title:"New card",cost:"",unlocks:"",feel:"",notes:"",status:"idea",x,y};
  page.nodes.push(n);sel=n.id;extra.clear();touch();renderAll();openCard(n.id);
};
$("linkBtn").onclick=()=>{if(!page||preview)return;linkMode=!linkMode;
  if(linkMode&&!sel)toast("Tap a card first, then press Link");else if(linkMode)toast("Now tap the card it unlocks. Tap again to unlink.");
  if(!sel)linkMode=false;renderAll()};
document.addEventListener("keydown",e=>{
  if(e.key==="Escape"){linkMode=false;renderAll();return}
  const t=e.target;if(t&&(t.isContentEditable||/^(INPUT|TEXTAREA|SELECT)$/.test(t.tagName)))return; // text fields keep their own undo and clipboard
  const mod=e.ctrlKey||e.metaKey;
  if(!mod){
    if(beltMode()){if(e.key==="r"||e.key==="R"){bdir=(bdir+(e.shiftKey?3:1))%4;refreshTools()}
      else if(e.key===" "){e.preventDefault();bplay=!bplay;refreshTools()}
      else if((e.key==="Delete"||e.key==="Backspace")&&bsel&&!preview){e.preventDefault();const s=sk();if(s&&s.tiles[bsel]){delete s.tiles[bsel];bsel=null;closePanel();bchanged()}}
      return}
    if(e.key==="Delete"&&selIds().length&&page&&!preview){e.preventDefault();removeNodes(selIds())}return}
  const k=e.key.toLowerCase();
  if(k==="z"&&!e.shiftKey){e.preventDefault();undo()}
  else if(k==="y"||(k==="z"&&e.shiftKey)){e.preventDefault();redo()}
  else if(k==="c"){if(String(getSelection()||""))return;if(copySel())e.preventDefault()}
  else if(k==="x"){if(preview)return;if(copySel()){e.preventDefault();removeNodes(selIds());toast("Cut")}}
  else if(k==="v"){e.preventDefault();paste()}
});

/* ---------- side panel ---------- */
function closePanel(){panel=null;side.hidden=true;side.textContent=""}
function field(label,value,multi,onInput,ph){
  const l=el("label",null,label);const i=multi?el("textarea"):el("input");i.value=value||"";if(ph)i.placeholder=ph;
  i.id="f-"+label.replace(/\W+/g,"-").toLowerCase();i.addEventListener("input",()=>onInput(i.value));l.appendChild(i);return l;
}
function openCard(id){
  const n=page.nodes.find(x=>x.id===id);if(!n)return;panel="card";side.hidden=false;side.textContent="";
  side.appendChild(el("h2",null,"Card"));
  const upd=(k)=>v=>{n[k]=v;touch();const c=world.querySelector(`.card[data-id="${n.id}"]`);if(c){fillCard(c,n);drawLinks()}
    const pp=$("sheet").querySelector(`.panel[data-id="${n.id}"]`);if(pp){pp.querySelector(".pbody").textContent="";fillPanel(pp,n)}};
  side.appendChild(field("Title",n.title,false,upd("title")));
  side.appendChild(field("Cost to unlock",n.cost,false,upd("cost"),"e.g. 30 iron ore, or 40 Insight"));
  side.appendChild(field("Unlocks (one per line)",n.unlocks,true,upd("unlocks")));
  side.appendChild(field("Intended feel",n.feel,false,upd("feel")));
  side.appendChild(field("Your feel notes",n.notes,true,upd("notes"),"How did it feel in the playtest?"));
  const l=el("label",null,"Status");const s=el("select");s.id="f-status";
  Object.keys(STATUS).forEach(k=>{const o=el("option",null,STATUS[k]);o.value=k;if((n.status||"idea")===k)o.selected=true;s.appendChild(o)});
  s.onchange=()=>upd("status")(s.value);l.appendChild(s);side.appendChild(l);
  const dl=el("label",null,"Live demo (shows on concept-sheet pages)");const ds=el("select");ds.id="f-demo";
  [["","None"],...Object.keys(DEMOS).map(k=>[k,DEMOS[k].label])].forEach(([v,t])=>{const o=el("option",null,t);o.value=v;if((n.demo||"")===v)o.selected=true;ds.appendChild(o)});
  ds.onchange=()=>{n.demo=ds.value;touch();renderAll()};dl.appendChild(ds);side.appendChild(dl);
  const row=el("div","row");
  const lb=el("button",null,"Link to a card it unlocks");lb.type="button";lb.onclick=()=>{linkMode=true;toast("Now tap the card it unlocks");renderAll()};
  const del=el("button","danger","Delete card");del.type="button";
  del.onclick=()=>{if(del.dataset.ask){removeNodes([n.id])}else{del.dataset.ask=1;del.textContent="Tap again to delete"}};
  const cp=el("button",null,"Duplicate");cp.type="button";cp.onclick=()=>{sel=n.id;extra.clear();if(copySel())paste()};
  const done=el("button",null,"Done");done.type="button";done.onclick=()=>{sel=null;extra.clear();linkMode=false;closePanel();renderAll()};
  if(sheetMode())lb.hidden=true;
  row.append(lb,cp,del,done);side.appendChild(row);
}
function openDrafts(){
  panel="drafts";side.hidden=false;side.textContent="";
  side.appendChild(el("h2",null,"Drafts of this page"));
  side.appendChild(el("div",null,"Save a draft before a big change. You can preview any draft and restore it."));
  const mine=drafts.filter(d=>d.pageId===curId).sort((a,b)=>b.at-a.at);
  const next="V"+(mine.filter(d=>/^V\d+$/.test(d.label)).length+1);
  const lab=field("Draft name",next,false,()=>{});const note=field("What changed",""
    ,false,()=>{},"e.g. tech tree before moving Lab earlier");
  const sv=el("button","primary","Save draft");sv.type="button";
  sv.onclick=async()=>{if(!page||!db)return;sv.disabled=true;
    const snap=clone(page);delete snap.id;
    try{await db.collection("drafts").add({pageId:curId,label:lab.querySelector("input").value||next,note:note.querySelector("input").value,at:Date.now(),snapshot:snap});toast("Draft saved")}catch(e){toast("Could not save the draft")}
    sv.disabled=false;openDrafts()};
  side.append(lab,note,sv);
  if(!mine.length)side.appendChild(el("small",null,"No drafts yet."));
  mine.forEach(d=>{
    const box=el("div","draft");box.appendChild(el("b",null,d.label));
    box.appendChild(el("small",null,new Date(d.at).toLocaleString()+(d.note?" · "+d.note:"")));
    const r=el("div","row");const pv=el("button",null,"Preview");pv.type="button";pv.onclick=()=>{preview=d;sel=null;renderAll();fit()};
    const rs=el("button",null,"Restore");rs.type="button";rs.onclick=()=>restore(d,rs);
    r.append(pv,rs);box.appendChild(r);side.appendChild(box);
  });
}
async function restore(d,btn){
  if(!btn.dataset.ask){btn.dataset.ask=1;btn.textContent="Tap again: current page is saved as a draft first";return}
  const cur=clone(page);delete cur.id;
  try{await db.collection("drafts").add({pageId:curId,label:"Before restoring "+d.label,note:"Saved automatically",at:Date.now(),snapshot:cur})}catch(e){toast("Could not back up the page, so nothing was restored");return}
  page=Object.assign(clone(d.snapshot),{order:page.order});preview=null;sel=null;$("ptitle").value=page.title||"";
  touch();renderAll();openDrafts();toast("Restored "+d.label);
}
function renderBanner(){
  const host=canvas.parentNode;const old=host.querySelector(".banner");if(old)old.remove();
  if(!preview)return;
  const b=el("div","banner");b.appendChild(el("span",null,"Previewing "+preview.label+" (read-only)"));
  const back=el("button",null,"Back to current");back.type="button";back.onclick=()=>{preview=null;renderAll();fit()};
  b.append(back);host.appendChild(b);
}
$("draftsBtn").onclick=()=>{if(!page)return;panel==="drafts"?closePanel():openDrafts()};
function openSettings(){
  panel="page";side.hidden=false;side.textContent="";side.appendChild(el("h2",null,"Page settings"));
  const ll=el("label",null,"Layout");const ls=el("select");ls.id="f-layout";
  [["board","Board: cards you arrange (a top-down tree)"],["concepts","Concept sheets: each idea with a live demo"],["belts","Belt sandbox: sketch belt layouts and run them"]].forEach(([v,t])=>{const o=el("option",null,t);o.value=v;if((page.layout||"board")===v)o.selected=true;ls.appendChild(o)});
  ls.onchange=()=>{page.layout=ls.value;touch();renderAll();if(ls.value==="board")requestAnimationFrame(fit)};ll.appendChild(ls);side.appendChild(ll);
  side.appendChild(el("small",null,"Concept sheets group cards by tier band and order them left to right. Switch to Board to rearrange them."));
  const tl=el("label",null,"");const cb=el("input");cb.type="checkbox";cb.id="f-tiers";cb.checked=page.tiers!==false;
  tl.style.flexDirection="row";tl.style.alignItems="center";tl.append(cb,document.createTextNode(" Show tier bands (top-down tree)"));
  cb.onchange=()=>{page.tiers=cb.checked;touch();renderAll()};side.appendChild(tl);
  side.appendChild(field("Tier names (one per line, top first)",(page.tierNames||[]).join("\n"),true,v=>{page.tierNames=v.split("\n");touch();renderAll()}));
  const del=el("button","danger","Delete this page");del.type="button";
  del.onclick=async()=>{if(!del.dataset.ask){del.dataset.ask=1;del.textContent="Tap again to delete (drafts stay)";return}
    try{await db.doc("pages/"+curId).delete();curId=null;page=null;closePanel()}catch(e){toast("Could not delete")}};
  side.appendChild(del);
}
$("pageBtn").onclick=()=>{if(!page||preview)return;panel==="page"?closePanel():openSettings()};

/* ---------- concept sheets: sections from tier bands, each card with its live demo ---------- */
function renderSheet(data){
  const sh=$("sheet");sh.textContent="";const groups={};
  (data.nodes||[]).forEach(n=>{const t=Math.max(0,Math.floor(n.y/TIER_H));(groups[t]=groups[t]||[]).push(n)});
  Object.keys(groups).map(Number).sort((a,b)=>a-b).forEach(t=>{
    const sec=el("section","sec");sec.appendChild(el("h2",null,(data.tierNames||[])[t]||("Section "+(t+1))));
    const g=el("div","grid");groups[t].sort((a,b)=>a.x-b.x).forEach(n=>g.appendChild(panelEl(n)));sec.appendChild(g);sh.appendChild(sec);
  });
  if(!(data.nodes||[]).length)sh.appendChild(el("div","dsm","No cards yet. Add one with + Card."));
}
function panelEl(n){
  const p=el("div","panel");p.dataset.id=n.id;if(sel===n.id||extra.has(n.id))p.classList.add("sel");
  const tap=e=>tapCard(n.id,e.shiftKey||e.ctrlKey||e.metaKey);
  const head=el("div","ptxt phead"),body=el("div","ptxt pbody");head.onclick=tap;body.onclick=tap;
  p.appendChild(head);
  const D=n.demo&&DEMOS[n.demo];
  if(D){const d=el("div","demo");d.appendChild(el("div","dlab","Try it: "+D.label));try{D.make(d)}catch(e){d.appendChild(el("div","dsm","This demo could not start."))}p.appendChild(d)}
  p.appendChild(body);fillPanel(p,n);return p;
}
// Title above the demo, the details below it.
function fillPanel(p,n){
  const head=p.querySelector(".phead"),body=p.querySelector(".pbody");if(!head||!body)return;
  fillCard(head,n);[...head.children].forEach(c=>{if(!(c.matches(".st,h3,.cost")))body.appendChild(c)});
  if(!body.children.length)body.hidden=true;else body.hidden=false;
}

/* ---------- live demos (pure illustrations; numbers are placeholders, not tuning) ---------- */
const ORE={plain:"Plain",rich:"Rich",lucky:"Lucky",vol:"Volatile",anc:"Ancient"};
const SVGNS="http://www.w3.org/2000/svg";
function chip(k){const c=el("span","ore o-"+k);c.title=ORE[k]||k;return c}
function lab(t){return el("div","dsm",t)}
function rowOf(...k){const r=el("div","row");r.append(...k);return r}
function btn(t,fn){const b=el("button",null,t);b.type="button";b.onclick=e=>{e.stopPropagation();fn(b)};return b}
function slider(min,max,val,fn,label,fmt){const l=el("label","dsl");const s=el("span");const i=el("input");i.type="range";i.min=min;i.max=max;i.value=val;
  const say=v=>{s.textContent=label+": "+(fmt?fmt(v):v)};i.oninput=()=>{say(+i.value);fn(+i.value)};i.onclick=e=>e.stopPropagation();say(val);l.append(s,i);return l}
function pick(bag){let t=0;for(const k in bag)t+=bag[k];let r=Math.random()*t;for(const k in bag){r-=bag[k];if(r<0)return k}return "plain"}
function pct(x){return Math.round(x*100)+"%"}
function meter(f,cls){const m=el("div","meter");const i=el("i",cls||null);i.style.width=Math.max(0,Math.min(100,f*100))+"%";m.appendChild(i);return m}
function bagView(bag){const d=el("div","dots");Object.keys(bag).forEach(k=>{for(let i=0;i<bag[k];i++)d.appendChild(chip(k))});return d}
function oddsText(bag){let t=0;for(const k in bag)t+=bag[k];return Object.keys(bag).filter(k=>k!=="plain").map(k=>ORE[k].toLowerCase()+" "+pct(bag[k]/t)).join(", ")}
function mkSelect(opts,onch){const s=el("select");opts.forEach(([v,t])=>{const o=el("option",null,t);o.value=v;s.appendChild(o)});s.onchange=()=>onch(s.value);s.onclick=e=>e.stopPropagation();return s}
function bagsDemo(b,bags){
  const outs=bags.map(g=>{const box=el("div","dcol");box.append(el("b",null,g.name),bagView(g.bag),lab("Each draw: "+oddsText(g.bag)+(g.note?". "+g.note:"")));const o=el("div","dots");box.appendChild(o);b.appendChild(box);return o});
  b.appendChild(rowOf(btn("Draw 10",()=>bags.forEach((g,i)=>{outs[i].textContent="";for(let j=0;j<10;j++)outs[i].appendChild(chip(pick(g.bag)))}))));
}
function histo(sd){
  const w=260,h=64,n=25,mean=12,svg=document.createElementNS(SVGNS,"svg");svg.setAttribute("viewBox",`0 0 ${w} ${h+14}`);svg.setAttribute("class","hist");
  svg.setAttribute("role","img");svg.setAttribute("aria-label","Spread of heat jumps");
  for(let i=0;i<n;i++){const y=Math.exp(-((i-mean)**2)/(2*sd*sd))/sd*1.4;const bh=Math.min(h,y*h);
    const r=document.createElementNS(SVGNS,"rect");r.setAttribute("x",i*(w/n)+1);r.setAttribute("y",h-bh);r.setAttribute("width",w/n-2);r.setAttribute("height",bh);svg.appendChild(r)}
  [["small jump",0,"start"],["big jump",w,"end"]].forEach(([s,x,a])=>{const t=document.createElementNS(SVGNS,"text");t.setAttribute("x",x);t.setAttribute("y",h+12);t.setAttribute("text-anchor",a);t.textContent=s;svg.appendChild(t)});
  return svg}
function spreadDemo(b,o){
  const out=el("div","dcol");const st={a:o.a0,fit:false};
  const show=()=>{out.textContent="";const r=o.calc(st);out.append(histo(r.sd),lab(r.text))};
  b.appendChild(slider(o.min,o.max,o.a0,v=>{st.a=v;show()},o.label,o.fmt));
  if(o.fit)b.appendChild(rowOf(btn("Luck fitting: empty",x=>{st.fit=!st.fit;x.textContent=st.fit?"Luck fitting: slotted":"Luck fitting: empty";show()})));
  b.appendChild(out);show()}

const DEMOS={
  bag:{label:"Draw from a vein's bag",make(b){bagsDemo(b,[{name:"Iron vein",bag:{plain:17,rich:2,lucky:1},note:"The bag is always on show"}])}},
  traits:{label:"Follow a trait up the chain",make(b){
    const info={rich:"worth ×2",lucky:"calms the next heat jump",vol:"worth ×3, adds heat",anc:"+1 push on the ladder"};
    const list=el("div","dcol");Object.keys(info).forEach(k=>{const r=el("div","dline");r.append(chip(k),el("b",null,ORE[k]),el("span",null,info[k]));list.appendChild(r)});
    let cur="rich";const chain=el("div","dline");
    const draw=()=>{chain.textContent="";["ore","bar","cog"].forEach((s,i)=>{if(i)chain.appendChild(el("span","arrow","→"));const w=el("span","dline");w.append(chip(cur),el("span",null,ORE[cur]+" "+s));chain.appendChild(w)})};
    const r=el("div","row");Object.keys(info).forEach(k=>r.appendChild(btn(ORE[k],()=>{cur=k;draw()})));
    draw();b.append(list,lab("The trait survives every step:"),r,chain)}},
  heat:{label:"Push against a hidden ceiling",make(b){
    let heat=0,ceil=0,push=0,over=false;const m=el("div");const t=lab("");
    const show=(msg,cls)=>{m.textContent="";m.appendChild(meter(heat/100,cls||"hot"));t.textContent=msg};
    const reset=()=>{heat=0;push=0;over=false;ceil=55+Math.random()*40;show("Heat 0. The ceiling is somewhere ahead, unseen.")};
    b.append(m,t,rowOf(
      btn("Push",()=>{if(over)return;push++;heat+=4+Math.random()*12;if(heat>=ceil){over=true;show(`Meltdown on push ${push}. The ceiling was ${Math.round(ceil)}.`,"bad")}else show(`Heat ${Math.round(heat)} after ${push} push${push>1?"es":""}. Ship, or push again?`)}),
      btn("Ship",()=>{if(over)return;over=true;show(`Shipped at heat ${Math.round(heat)} after ${push} pushes. The ceiling was ${Math.round(ceil)}.`,"good")}),
      btn("New burn",reset)));reset()}},
  ember:{label:"Mix fuel, see the Ember",make(b){
    const F=["Iron bar","Copper bar","Cog","Relay","Lens"].map(f=>[f,f]);const out=el("b");let x="Iron bar",y="Cog";
    const go=()=>{let r;if(x===y)r="Pure "+x.split(" ")[0].toLowerCase()+" Ember";else if(x==="Lens"||y==="Lens")r="Prism Ember";else if([x,y].includes("Relay")&&[x,y].includes("Cog"))r="Spark Ember";else r="Ash Ember";out.textContent="Ships out: "+r};
    const a=mkSelect(F,v=>{x=v;go()}),c=mkSelect(F,v=>{y=v;go()});c.value="Cog";
    b.append(lab("Chamber mix:"),rowOf(a,c),out,lab("The same mix always gives the same Ember. You discover recipes; you never roll for them."));go()}},
  sieve:{label:"Chain sieves: luck for speed",make(b){
    const out=el("div","dcol");
    const show=n=>{out.textContent="";let p=3/20;for(let i=0;i<n;i++)p=p+(1-p)*0.25*0.4;const sp=Math.pow(0.8,n);
      out.append(lab(`Chance of a trait: ${pct(p)}`),meter(p/0.5,"good"),lab(`Line speed: ${pct(sp)}`),meter(sp,"hot"));
      const d=el("div","dots");for(let i=0;i<20;i++)d.appendChild(chip(Math.random()<p?(Math.random()<.67?"rich":"lucky"):"plain"));out.append(lab("20 ores out of the last sieve:"),d)};
    b.append(slider(0,3,1,show,"Sieves in a row"),out);show(1)}},
  lodestone:{label:"Place lodestones next to drills",make(b){
    const C=6,R=3,drills=[[1,1],[3,1]],stones=new Set();const g=el("div","lgrid");const t=lab("");
    const adj=(x,y)=>{let k=0;stones.forEach(s=>{const[sx,sy]=s.split(",").map(Number);if(Math.abs(sx-x)<=1&&Math.abs(sy-y)<=1)k++});return k};
    const draw=()=>{g.textContent="";for(let y=0;y<R;y++)for(let x=0;x<C;x++){const key=x+","+y;const isD=drills.some(d=>d[0]===x&&d[1]===y);
        const c=el("button",isD?"drill":stones.has(key)?"stone":null,isD?"D+"+adj(x,y):stones.has(key)?"L":"");c.type="button";c.setAttribute("aria-label",isD?"Drill":stones.has(key)?"Lodestone":"Empty tile");
        c.onclick=e=>{e.stopPropagation();if(isD)return;if(stones.has(key))stones.delete(key);else if(stones.size<3)stones.add(key);draw()};g.appendChild(c)}
      t.textContent=`Tap tiles to place up to 3 lodestones (${3-stones.size} left). Rich ore per 20 draws: ${drills.map(d=>2+adj(d[0],d[1])).join(" and ")}. A stone between the drills boosts both.`};
    b.append(g,t);draw()}},
  diverter:{label:"Sort traits onto their own belt",make(b){
    const bag={plain:14,rich:3,lucky:1,vol:2};let filt="any",timer=null;const main=el("div","lane"),side=el("div","lane");const cnt=lab("Press Run.");const n={m:0,s:0};
    const sel=mkSelect([["any","Any trait"],["rich","Rich only"],["vol","Volatile only"]],v=>{filt=v});
    const put=(lane,k)=>{lane.insertBefore(chip(k),lane.firstChild);while(lane.children.length>16)lane.lastChild.remove()};
    const tick=()=>{if(!b.isConnected){clearInterval(timer);return}const k=pick(bag);const go=filt==="any"?k!=="plain":k===filt;if(go){put(side,k);n.s++}else{put(main,k);n.m++}cnt.textContent=`Main belt ${n.m}, trait belt ${n.s}`};
    const run=btn("Run belt",x=>{if(timer){clearInterval(timer);timer=null;x.textContent="Run belt"}else{timer=setInterval(tick,350);x.textContent="Stop"}});
    b.append(rowOf(el("span","dsm","Diverter sends:"),sel),lab("Main belt → smelters"),main,lab("Trait belt → the top of the chain"),side,cnt,rowOf(run))}},
  resonance:{label:"Line up three of a kind",make(b){
    const bag={plain:10,rich:4,lucky:3,vol:3};const seq=el("div","dots");const t=lab("");
    const score=a=>{let bonus=0,run=1;for(let i=1;i<a.length;i++){if(a[i]!=="plain"&&a[i]===a[i-1]){run++;if(run===3){bonus++;run=0}}else run=1}return bonus};
    const feed=sorted=>{const a=[];for(let i=0;i<12;i++)a.push(pick(bag));if(sorted){const o=["rich","lucky","vol","plain"];a.sort((x,y)=>o.indexOf(x)-o.indexOf(y))}
      seq.textContent="";a.forEach(k=>seq.appendChild(chip(k)));const s=score(a);t.textContent=s?`${s} resonance${s>1?"s":""}: +${s*10}% pay`:"No resonance this time"};
    b.append(lab("12 items entering the engine, left first:"),seq,t,rowOf(btn("As they come",()=>feed(false)),btn("Through a sequencer",()=>feed(true))));feed(false)}},
  prospector:{label:"Compare a drill and a prospector",make(b){
    bagsDemo(b,[{name:"Drill",bag:{plain:17,rich:2,lucky:1},note:"60 ore a minute, about 9 with traits"},{name:"Prospector drill",bag:{plain:12,rich:5,lucky:2,anc:1},note:"36 ore a minute, about 14 with traits"}])}},
  luckfit:{label:"Lucky ore and the luck fitting",make(b){spreadDemo(b,{min:0,max:100,a0:20,label:"Lucky ore in the chamber",fmt:v=>v+"%",fit:true,
    calc:s=>{const sd=Math.max(1.2,4*(1-s.a/100*(s.fit?0.7:0.4)));return{sd,text:`Heat jumps spread ±${sd.toFixed(1)}.`+(s.fit?" The fitting is at risk if you melt down.":"")}}})}},
  pressure:{label:"Watch the pressure build",make(b){
    const bag={plain:17,rich:2,lucky:1},FULL=8;let g=0;const m=el("div"),last=el("div","dots"),t=lab("Pressure 0 of "+FULL);
    const show=()=>{m.textContent="";m.appendChild(meter(g/FULL,g>=FULL-1?"bad":"hot"))};
    const draw=()=>{let k;if(g>=FULL){k=Math.random()<.67?"rich":"lucky";t.textContent="Gauge full: a trait, guaranteed. The gauge resets."}
      else{k=pick(bag);t.textContent=k==="plain"?`Plain. Pressure ${g+1} of ${FULL}.`:"A trait by luck. The gauge resets."}
      g=k==="plain"?g+1:0;last.insertBefore(chip(k),last.firstChild);while(last.children.length>20)last.lastChild.remove();show()};
    b.append(m,t,last,rowOf(btn("Draw 1",draw),btn("Draw 5",()=>{for(let i=0;i<5;i++)draw()})));show()}},
  spread:{label:"Shape how wild a push is",make(b){spreadDemo(b,{min:-100,max:100,a0:0,label:"Fuel mix",fmt:v=>v<0?`${-v}% lucky`:v>0?`${v}% volatile`:"even",
    calc:s=>{const v=s.a/100;const sd=Math.max(1.2,4*(1+0.7*v));return{sd,text:(v<0?"Calmer, more predictable pushes.":v>0?"Wilder pushes: more value, bigger swings.":"An even mix.")+` Value ×${(1+Math.max(0,v)*2).toFixed(1)}. The average jump and the hidden ceiling never change.`}}})}},
  overcharge:{label:"Run a drill overcharged",make(b){let on=true;const t=lab("");
    const tg=btn("Overcharge: on",x=>{on=!on;x.textContent="Overcharge: "+(on?"on":"off")});
    const run=()=>{let traits=0,crack=0;for(let m=1;m<=10;m++){for(let i=0;i<60;i++)if(Math.random()<(on?.3:.15))traits++;if(on&&Math.random()<.05){crack=m;break}}
      t.textContent=crack?`Cracked in minute ${crack}, after ${traits} traits. It's a wreck until you repair it.`:`10 minutes: ${traits} traits${on?", and it held":""}.`};
    b.append(lab("Overcharged: double trait chance, 5% a minute to crack."),rowOf(tg,btn("Run 10 minutes",run)),t)}},
  cursed:{label:"A normal vein against a cursed one",make(b){
    bagsDemo(b,[{name:"Normal vein",bag:{plain:17,rich:2,lucky:1}},{name:"Cursed vein",bag:{plain:19,anc:1},note:"Its Ancient ore is worth ×3"}])}},
  volatile:{label:"Fill the chamber with volatile ore",make(b){spreadDemo(b,{min:0,max:100,a0:30,label:"Volatile ore in the chamber",fmt:v=>v+"%",
    calc:s=>{const f=s.a/100;const sd=4*(1+1.5*f);return{sd,text:`Value ×${(1+2*f).toFixed(1)}. Heat jumps spread ±${sd.toFixed(1)}: the redline is easier to hit, and easier to overshoot.`}}})}},
};

/* ---------- belt sandbox: sketch belt layouts on a grid and run them ----------
   Page data: pieces[{id,name,letter,color,kind,desc,...kind params}] is the editable piece catalogue;
   sketches[{id,name,w,h,tiles:{"x,y":{t:pieceId,d,c}},notes}] and cur. c holds per-placed overrides.
   Directions: 0 up, 1 right, 2 down, 3 left. One item per tile. Numbers are sketch values, not game tuning. */
const DX=[0,1,0,-1],DY=[-1,0,1,0],ARROW=["↑","→","↓","←"],TICKS=12;
const KINDS={belt:"Belt",sorter:"Sorter",process:"Machine",source:"Drill",sink:"Engine"};
const COLORS={grey:"--band",blue:"--next",green:"--now",purple:"--idea",gold:"--rule",orange:"--accent",ink:"--ink"};
const MAT={iron:{name:"Iron",v:1,bar:3,col:"#8fa3b8"},copper:{name:"Copper",v:2,bar:5,col:"#c8743a"},aurite:{name:"Aurite",v:6,bar:15,col:"#5ec4b6"}};
const TMUL={plain:1,rich:2,lucky:1,vol:3};
const FILT=[["none","Nothing"],["trait","Any trait"],["rich","Rich"],["lucky","Lucky"],["vol","Volatile"],["plain","Plain"],["iron","Iron"],["copper","Copper"],["aurite","Aurite"],["ore","Ore (not smelted)"],["bar","Bars"],["all","Everything"],["alt","Every other item (split)"]];
const KIND_DEFAULT={belt:{speed:3},sorter:{left:"trait",right:"none",overflow:false,time:0.2},process:{op:"smelt",time:2,chance:25},source:{rate:1,ore:"iron",bag:{plain:17,rich:2,lucky:1,vol:0}},sink:{}};
const BUILTIN=[
  {id:"belt",name:"Belt",letter:"",color:"grey",kind:"belt",speed:3,desc:""},
  {id:"belt2",name:"Belt Mk II",letter:"",color:"blue",kind:"belt",speed:6,desc:""},
  {id:"drill",name:"Drill",letter:"D",color:"ink",kind:"source",rate:1,ore:"iron",bag:{plain:17,rich:2,lucky:1,vol:0},desc:""},
  {id:"sieve",name:"Sieve",letter:"S",color:"purple",kind:"process",op:"sieve",time:0.7,chance:25,desc:""},
  {id:"div",name:"Diverter",letter:"Y",color:"blue",kind:"sorter",left:"trait",right:"none",overflow:false,time:0.2,desc:""},
  {id:"split",name:"Splitter",letter:"½",color:"blue",kind:"sorter",left:"alt",right:"none",overflow:true,time:0.2,desc:""},
  {id:"tri",name:"Three-way sorter",letter:"W",color:"green",kind:"sorter",left:"rich",right:"vol",overflow:false,time:0.3,desc:""},
  {id:"smelt",name:"Smelter",letter:"F",color:"gold",kind:"process",op:"smelt",time:2,desc:""},
  {id:"engine",name:"Engine",letter:"E",color:"orange",kind:"sink",desc:""},
];
let btool="belt",bdir=1,bplay=true,bspeed=1,bts=28,bsel=null,bui=null,bdrag=null,bhover=null;
let sim={sid:null,items:{},tick:0,alt:{},log:[],made:0};
function pieces(){const d=shown();return (d&&d.pieces)||BUILTIN}
function pdef(id){return pieces().find(p=>p.id===id)||null}
function sk(){const d=shown();if(!d||!d.sketches||!d.sketches.length)return null;return d.sketches[Math.max(0,Math.min(d.cur||0,d.sketches.length-1))]}
function blankSketch(name){return{id:uid(),name:name||"New sketch",w:24,h:14,tiles:{},notes:""}}
function resetSim(){const s=sk();sim={sid:s?s.id:null,items:{},tick:0,alt:{},log:[],made:0}}
function fname(v){const f=FILT.find(x=>x[0]===v);return f?f[1].toLowerCase():String(v)}
function matches(f,it){switch(f){case"all":return true;case"trait":return it.k!=="plain";case"rich":case"lucky":case"vol":case"plain":return it.k===f;case"iron":case"copper":case"aurite":return it.m===f;case"ore":return !it.s;case"bar":return !!it.s}return false}
function kxy(k){return k.split(",").map(Number)}
// A placed sorter's rules: its own override, an older single-filter setting, or the piece's default.
function sortRules(tl,def){const c=tl.c||{};let L=c.left,R=c.right;
  if(L==null&&R==null&&c.f){if(c.side==="right"){R=c.f;L="none"}else{L=c.f;R="none"}}
  return{L:L||def.left||"none",R:R||def.right||"none"}}
function exitsFor(key,tl,def,it){
  if(def.kind!=="sorter")return{list:[tl.d],cyc:false};
  const {L,R}=sortRules(tl,def),left=(tl.d+3)%4,right=(tl.d+1)%4,fwd=tl.d;let primary=null,cyc=false;
  if(L!=="none"&&L!=="alt"&&matches(L,it))primary=left;else if(R!=="none"&&R!=="alt"&&matches(R,it))primary=right;
  if(primary==null){const c=[fwd];if(L==="alt")c.push(left);if(R==="alt")c.push(right);primary=c[(sim.alt[key]||0)%c.length];cyc=c.length>1}
  const list=[primary];
  if(def.overflow){[fwd,L!=="none"?left:null,R!=="none"?right:null].forEach(x=>{if(x!=null&&!list.includes(x))list.push(x)})}
  return{list,cyc};
}
function accepts(nt,nk,fromKey,it){
  const nd=nt&&pdef(nt.t);if(!nd||nd.kind==="source")return false;if(nd.kind==="sink")return true;
  const [x,y]=kxy(nk);if((x+DX[nt.d])+","+(y+DY[nt.d])===fromKey)return false; // never from its own front
  if(nd.kind==="sorter")return (x-DX[nt.d])+","+(y-DY[nt.d])===fromKey;     // sorters take from the back only
  if(nd.kind==="process"&&nd.op==="smelt"&&it.s)return false;return true}
function enter(nt,it){
  const nd=pdef(nt.t);it.stuck=0;it.cd=0;if(!nd)return;const c=nt.c||{};
  if(nd.kind==="process"){
    if(nd.op==="sieve"){const ch=c.chance!=null?c.chance:(nd.chance!=null?nd.chance:25);if(it.k==="plain"&&Math.random()<ch/100)it.k=pick({rich:2,lucky:1})}
    if(nd.op==="smelt")it.s=1;
    it.cd=Math.max(1,Math.round((nd.time||1)*TICKS))}
  else if(nd.kind==="belt")it.cd=Math.max(1,Math.round(TICKS/Math.max(.25,nd.speed||3)));
  else if(nd.kind==="sorter")it.cd=Math.max(1,Math.round((nd.time||.2)*TICKS));
}
function score(key,it){const m=MAT[it.m]||MAT.iron;sim.log.push({t:sim.tick,v:(it.s?m.bar:m.v)*(TMUL[it.k]||1),tr:it.k!=="plain"})}
function simTick(){
  const s=sk();if(!s)return;if(sim.sid!==s.id)resetSim();const T=s.tiles;sim.tick++;
  for(const key in T){const tl=T[key],d=pdef(tl.t);if(!d||d.kind!=="source"||sim.items[key])continue;const c=tl.c||{};
    const every=Math.max(1,Math.round(TICKS/Math.max(.1,d.rate||1)));
    if(sim.tick%every===0){sim.items[key]={m:c.ore||c.m||d.ore||"iron",k:pick(c.bag||d.bag||{plain:17,rich:2,lucky:1}),s:0,cd:0,stuck:0};sim.made++}}
  for(const key of Object.keys(sim.items)){const it=sim.items[key];if(!T[key]||!pdef(T[key].t)){delete sim.items[key];continue}if(it.cd>0)it.cd--}
  const moved=new Set();
  for(let pass=0;pass<8;pass++){let any=false;
    for(const key of Object.keys(sim.items)){
      if(moved.has(key))continue;const it=sim.items[key];if(!it||it.cd>0)continue;const tl=T[key],d=pdef(tl.t);
      if(d.kind==="sink"){score(key,it);delete sim.items[key];any=true;continue}
      const [x,y]=kxy(key);const ex=exitsFor(key,tl,d,it);
      for(const o of ex.list){const nk=(x+DX[o])+","+(y+DY[o]);
        if(!sim.items[nk]&&accepts(T[nk],nk,key,it)){delete sim.items[key];enter(T[nk],it);sim.items[nk]=it;moved.add(nk);any=true;if(ex.cyc)sim.alt[key]=(sim.alt[key]||0)+1;break}}}
    if(!any)break}
  for(const key in sim.items){const it=sim.items[key];if(!moved.has(key)&&it.cd===0)it.stuck++}
  const cut=sim.tick-60*TICKS;while(sim.log.length&&sim.log[0].t<=cut)sim.log.shift();
}
function bstats(){
  const s=sk();if(!s)return "";const secs=sim.tick/TICKS,span=Math.min(60,Math.max(1,secs)),per=60/span;let n=0,v=0,tr=0;sim.log.forEach(l=>{n++;v+=l.v;if(l.tr)tr++});
  const jams=Object.values(sim.items).filter(i=>i.stuck>TICKS).length;
  return `Engine (last ${Math.round(span)}s): ${Math.round(n*per)} items/min · ${Math.round(tr*per)} with traits · value ${Math.round(v*per)}/min   |   jammed tiles: ${jams}   |   time ${Math.floor(secs)}s${bplay?"":" (paused)"}`;
}
function autoDesc(p){
  const per=t=>{const r=1/Math.max(.05,t||1);return r>=1?(Math.round(r*10)/10)+" a second":"1 every "+(Math.round((t||1)*10)/10)+" s"};
  switch(p.kind){
    case"belt":return `Moves ${p.speed||3} tiles a second. Takes items from its back and sides, so lines can merge.`;
    case"source":return `Puts out ${p.rate||1} ${MAT[p.ore]?MAT[p.ore].name.toLowerCase():"iron"} ore a second from its bag (${oddsText(p.bag||{plain:1})}). Each placed drill can have its own ore and bag.`;
    case"sink":return "Eats anything from any side and scores it.";
    case"process":
      if(p.op==="sieve")return `Re-draws ${p.chance!=null?p.chance:25}% of plain ore as a trait. Handles ${per(p.time)}.`;
      if(p.op==="smelt")return `Turns ore into a bar and keeps its trait. Handles ${per(p.time)}. Refuses bars.`;
      return `Holds each item ${p.time||1} s, then passes it on (a slow gate).`;
    case"sorter":{const L=p.left||"none",R=p.right||"none",rules=[];
      if(L!=="none"&&L!=="alt")rules.push(fname(L)+" → left");if(R!=="none"&&R!=="alt")rules.push(fname(R)+" → right");
      const alts=[L==="alt"&&"left",R==="alt"&&"right"].filter(Boolean);
      rules.push(alts.length?"the rest take turns: straight on, then "+alts.join(", then "):"the rest → straight on");
      const txt=rules.join("; ");const both=L!=="none"&&L!=="alt"&&R!=="none"&&R!=="alt";
      return `Takes items from its back. ${txt[0].toUpperCase()+txt.slice(1)}${both?" (left is checked first)":""}. Handles ${per(p.time)}.`+(p.overflow?" If its exit is blocked, it uses another.":"")+" Each placed one can change its rules."}
  }
  return "";
}

/* drawing */
function bdraw(){
  if(!bui)return;const s=sk();const cv=bui.cv;if(!s){cv.width=cv.height=0;return}
  const dpr=window.devicePixelRatio||1,W2=s.w*bts,H2=s.h*bts;
  if(cv.width!==Math.round(W2*dpr)||cv.height!==Math.round(H2*dpr)){cv.width=Math.round(W2*dpr);cv.height=Math.round(H2*dpr);cv.style.width=W2+"px";cv.style.height=H2+"px"}
  const x=cv.getContext("2d");x.setTransform(dpr,0,0,dpr,0,0);
  const cs=getComputedStyle(document.documentElement),C=n=>cs.getPropertyValue(n).trim();
  x.fillStyle=C("--panel");x.fillRect(0,0,W2,H2);
  x.strokeStyle=C("--grid");x.lineWidth=1;x.beginPath();
  for(let i=0;i<=s.w;i++){x.moveTo(i*bts+.5,0);x.lineTo(i*bts+.5,H2)}for(let j=0;j<=s.h;j++){x.moveTo(0,j*bts+.5);x.lineTo(W2,j*bts+.5)}x.stroke();
  for(const k in s.tiles){const [tx,ty]=kxy(k);drawTile(x,tx,ty,s.tiles[k],C,1)}
  if(bhover&&!bdrag&&pdef(btool)&&!preview){const [hx,hy]=kxy(bhover);drawTile(x,hx,hy,{t:btool,d:bdir,c:{}},C,.35)}
  for(const k in sim.items){const it=sim.items[k];const [tx,ty]=kxy(k);drawItem(x,tx,ty,it,C)}
  if(bsel&&s.tiles[bsel]){const [sx,sy]=kxy(bsel);x.strokeStyle=C("--accent");x.lineWidth=2.5;x.strokeRect(sx*bts+1.5,sy*bts+1.5,bts-3,bts-3)}
}
function fgFor(color){return color==="grey"?"--ink":color==="ink"?"--bg":null}
function drawTile(x,tx,ty,tl,C,alpha){
  const h=bts/2,p=pdef(tl.t);x.save();x.globalAlpha=alpha;x.translate(tx*bts+h,ty*bts+h);
  if(!p){x.fillStyle=C("--line");x.fillRect(-h+1,-h+1,bts-2,bts-2);x.fillStyle=C("--muted");x.font=`600 ${Math.round(bts*.42)}px monospace`;x.textAlign="center";x.textBaseline="middle";x.fillText("?",0,1);x.restore();return}
  const col=C(COLORS[p.color]||"--line"),fg=fgFor(p.color)?C(fgFor(p.color)):"#fff";
  if(p.kind==="belt"){
    x.fillStyle=C("--band");x.fillRect(-h+1,-h+1,bts-2,bts-2);x.rotate(tl.d*Math.PI/2);
    x.strokeStyle=p.color==="grey"?C("--muted"):col;x.lineWidth=2;x.lineJoin="round";
    const sp=p.speed||3,rows=sp>=9?[-5,1,7]:sp>=5?[-3,4]:[1];
    rows.forEach(o=>{x.beginPath();x.moveTo(-h*.45,o+h*.25);x.lineTo(0,o-h*.2);x.lineTo(h*.45,o+h*.25);x.stroke()});
    x.rotate(-tl.d*Math.PI/2);
  }else{
    x.fillStyle=col;x.fillRect(-h+1,-h+1,bts-2,bts-2);
    if(p.kind!=="sink"){x.rotate(tl.d*Math.PI/2);x.fillStyle=fg;x.beginPath();x.moveTo(-5,-h+7);x.lineTo(0,-h+2);x.lineTo(5,-h+7);x.fill();
      if(p.kind==="sorter"){const {L,R}=sortRules(tl,p);x.fillStyle=fg;[[L,-1],[R,1]].forEach(([r,sx])=>{if(r==="none")return;x.beginPath();x.moveTo(sx*(h-7),-5);x.lineTo(sx*(h-2),0);x.lineTo(sx*(h-7),5);x.fill()})}
      x.rotate(-tl.d*Math.PI/2)}
  }
  if(p.letter){x.fillStyle=p.kind==="belt"?C("--ink"):fg;x.font=`600 ${Math.round(bts*.4)}px ${C("--mono")||"monospace"}`;x.textAlign="center";x.textBaseline="middle";x.fillText(p.letter,0,1)}
  x.restore();
}
function drawItem(x,tx,ty,it,C){
  const h=bts/2,r=bts*.24,cx=tx*bts+h,cy=ty*bts+h;
  if(it.stuck>TICKS){x.strokeStyle="#d23b2b";x.lineWidth=2;x.strokeRect(tx*bts+2,ty*bts+2,bts-4,bts-4)}
  x.fillStyle=(MAT[it.m]||MAT.iron).col;x.beginPath();
  if(it.s)x.rect(cx-r,cy-r,r*2,r*2);else x.arc(cx,cy,r,0,Math.PI*2);x.fill();
  if(it.k!=="plain"){x.strokeStyle=C("--o-"+it.k);x.lineWidth=3;x.stroke()}
}

/* editing the grid */
function bchanged(){touch();bdraw()}
function tileAt(e){const s=sk();if(!s)return null;const r=bui.cv.getBoundingClientRect();const tx=Math.floor((e.clientX-r.left)/bts),ty=Math.floor((e.clientY-r.top)/bts);
  if(tx<0||ty<0||tx>=s.w||ty>=s.h)return null;return{x:tx,y:ty,k:tx+","+ty}}
function place(k,t,d){const s=sk();const ex=s.tiles[k];if(ex&&ex.t===t&&ex.d===d)return;s.tiles[k]={t,d,c:ex&&ex.t===t?(ex.c||{}):{}};
  const pd=pdef(t);if(sim.items[k]&&pd&&pd.kind==="source")delete sim.items[k];bchanged()}
function eraseAt(k){const s=sk();if(s.tiles[k]){delete s.tiles[k];delete sim.items[k];if(bsel===k){bsel=null;closePanel()}bchanged()}}
function isBelt(t){const p=pdef(t);return !!(p&&p.kind==="belt")}
function paintStep(t){ // one tile further along a drag; belts turn to follow the drag
  const s=sk(),last=bdrag.last;const dx=t.x-last.x,dy=t.y-last.y;
  if(btool==="erase"){eraseAt(t.k);return}
  if(Math.abs(dx)+Math.abs(dy)===1){const d=dx===1?1:dx===-1?3:dy===1?2:0;const lt=s.tiles[last.k];if(lt&&isBelt(lt.t)&&lt.d!==d){lt.d=d}bdir=d;refreshTools()}
  place(t.k,btool,bdir);
}
function bdown(e){
  if(preview||!page)return;const t=tileAt(e);if(!t)return;
  if(btool==="select"){bsel=t.k;const s=sk();if(s.tiles[t.k])openTile(t.k);else{bsel=null;closePanel()}bdraw();return}
  if(btool!=="erase"&&!pdef(btool))return;
  try{bui.cv.setPointerCapture(e.pointerId)}catch(err){}bdrag={last:t};
  if(btool==="erase"){eraseAt(t.k);return}
  const ex=sk().tiles[t.k];
  if(ex&&ex.t===btool){ex.d=(ex.d+1)%4;bdir=ex.d;refreshTools();bchanged();return} // tap a placed piece to turn it
  place(t.k,btool,bdir);
}
function bmove(e){
  const t=tileAt(e);bhover=t?t.k:null;if(!bdrag||!t||t.k===bdrag.last.k)return;
  let cx=bdrag.last.x,cy=bdrag.last.y,guard=0; // walk tile by tile so a fast drag leaves no gaps
  while((cx!==t.x||cy!==t.y)&&guard++<200){if(cx!==t.x)cx+=Math.sign(t.x-cx);else cy+=Math.sign(t.y-cy);const step={x:cx,y:cy,k:cx+","+cy};paintStep(step);bdrag.last=step}
}
function bup(){bdrag=null}

/* side panels */
function numField(label,val,min,max,step,on){const l=field(label,String(val),false,v=>{const n=parseFloat(v);if(!isNaN(n))on(Math.max(min,Math.min(max,n)))});const i=l.querySelector("input");i.type="number";i.min=min;i.max=max;i.step=step;return l}
function selField(label,opts,val,on){const l=el("label",null,label);const s=el("select");opts.forEach(([v,t])=>{const o=el("option",null,t);o.value=v;if(String(val)===String(v))o.selected=true;s.appendChild(o)});s.onchange=()=>on(s.value);l.appendChild(s);return l}
function pieceChanged(){touch();if(bui){bui.toolSig="";rebuildTools();refreshTools();renderPieces()}bdraw()}
function openTile(k){
  const s=sk();const tl=s.tiles[k];if(!tl){closePanel();return}tl.c=tl.c||{};const p=pdef(tl.t);
  panel="tile";side.hidden=false;side.textContent="";
  side.appendChild(el("h2",null,p?p.name:"Unknown piece"));if(p)side.appendChild(el("div","dsm",autoDesc(p)));
  side.appendChild(selField("Facing",ARROW.map((a,i)=>[i,a+" "+["up","right","down","left"][i]]),tl.d,v=>{tl.d=+v;bchanged()}));
  const c=tl.c;
  if(p&&p.kind==="source"){
    side.appendChild(selField("Ore (this drill)",[["","Piece default ("+(MAT[p.ore]||MAT.iron).name+")"],...Object.keys(MAT).map(m=>[m,MAT[m].name])],c.ore||c.m||"",v=>{if(v)c.ore=v;else{delete c.ore;delete c.m}bchanged()}));
    const bag=c.bag||p.bag||{plain:17,rich:2,lucky:1,vol:0};
    side.appendChild(el("div","dsm",c.bag?"This drill's own bag:":"Bag (the piece's default until you change one):"));
    [["plain","Plain"],["rich","Rich"],["lucky","Lucky"],["vol","Volatile"]].forEach(([kk,t])=>side.appendChild(numField(t,bag[kk]||0,0,99,1,v=>{c.bag=c.bag||clone(p.bag||bag);c.bag[kk]=v;bchanged()})));
    if(c.bag){const rb=el("button",null,"Use the piece's bag again");rb.type="button";rb.onclick=()=>{delete c.bag;bchanged();openTile(k)};side.appendChild(rb)}
  }
  if(p&&p.kind==="sorter"){
    const {L,R}=sortRules(tl,p);
    const opts=def=>[["","Piece default ("+fname(def||"none")+")"],...FILT];
    side.appendChild(selField("Sends to its left",opts(p.left),c.left!=null?c.left:(c.f&&c.side!=="right"?c.f:""),v=>{delete c.f;delete c.side;if(v)c.left=v;else delete c.left;bchanged()}));
    side.appendChild(selField("Sends to its right",opts(p.right),c.right!=null?c.right:(c.f&&c.side==="right"?c.f:""),v=>{delete c.f;delete c.side;if(v)c.right=v;else delete c.right;bchanged()}));
    side.appendChild(el("div","dsm",`Now: ${fname(L)} → left, ${fname(R)} → right, the rest straight on.`));
  }
  if(p&&p.kind==="process"&&p.op==="sieve")side.appendChild(numField("Chance a plain ore becomes a trait (%), this sieve",c.chance!=null?c.chance:(p.chance!=null?p.chance:25),0,100,5,v=>{c.chance=v;bchanged()}));
  side.appendChild(field("Note",c.note||"",true,v=>{c.note=v;touch()},"Why is this here? Questions for Claude"));
  const row=el("div","row");
  if(p){const ed=el("button",null,"Edit the "+p.name+" card");ed.type="button";ed.onclick=()=>openPiece(p.id);row.appendChild(ed)}
  const del=el("button","danger","Remove");del.type="button";del.onclick=()=>{eraseAt(k)};
  const done=el("button",null,"Done");done.type="button";done.onclick=()=>{bsel=null;closePanel();bdraw()};
  row.append(del,done);side.appendChild(row);
}
function openPiece(id){
  if(preview||!page||!page.pieces)return;const p=page.pieces.find(x=>x.id===id);if(!p)return;
  panel="piece";side.hidden=false;side.textContent="";
  side.appendChild(el("h2",null,"Piece card"));
  side.appendChild(el("div","dsm","Changes here apply to every placed "+(p.name||"piece")+" in every sketch."));
  side.appendChild(field("Name",p.name,false,v=>{p.name=v;pieceChanged()}));
  side.appendChild(field("Letter on the tile (up to 2)",p.letter||"",false,v=>{p.letter=v.slice(0,2);pieceChanged()}));
  side.appendChild(selField("Colour",Object.keys(COLORS).map(k=>[k,k[0].toUpperCase()+k.slice(1)]),p.color||"grey",v=>{p.color=v;pieceChanged()}));
  side.appendChild(selField("Kind",Object.keys(KINDS).map(k=>[k,KINDS[k]]),p.kind,v=>{const d=KIND_DEFAULT[v];for(const k in d)if(p[k]==null)p[k]=clone(d[k]);p.kind=v;pieceChanged();openPiece(id)}));
  if(p.kind==="belt")side.appendChild(numField("Speed (tiles a second)",p.speed||3,.5,12,.5,v=>{p.speed=v;pieceChanged()}));
  if(p.kind==="sorter"){
    side.appendChild(selField("Sends to its left",FILT,p.left||"none",v=>{p.left=v;pieceChanged()}));
    side.appendChild(selField("Sends to its right",FILT,p.right||"none",v=>{p.right=v;pieceChanged()}));
    side.appendChild(selField("If its exit is blocked",[["no","Wait (hold the item)"],["yes","Use another exit"]],p.overflow?"yes":"no",v=>{p.overflow=v==="yes";pieceChanged()}));
    side.appendChild(numField("Seconds per item",p.time!=null?p.time:.2,.05,10,.05,v=>{p.time=v;pieceChanged()}));
    side.appendChild(el("div","dsm","Anything that matches neither side goes straight on. 'Every other item' makes it take turns between straight on and that side."));
  }
  if(p.kind==="process"){
    side.appendChild(selField("Does",[["smelt","Smelts ore into bars (refuses bars)"],["sieve","Sieves: plain ore may become a trait"],["pass","Nothing: a slow gate"]],p.op||"smelt",v=>{p.op=v;if(v==="sieve"&&p.chance==null)p.chance=25;pieceChanged();openPiece(id)}));
    side.appendChild(numField("Seconds per item",p.time||1,.1,30,.1,v=>{p.time=v;pieceChanged()}));
    if(p.op==="sieve")side.appendChild(numField("Chance a plain ore becomes a trait (%)",p.chance!=null?p.chance:25,0,100,5,v=>{p.chance=v;pieceChanged()}));
  }
  if(p.kind==="source"){
    p.bag=p.bag||{plain:17,rich:2,lucky:1,vol:0};
    side.appendChild(numField("Ore per second",p.rate||1,.1,12,.1,v=>{p.rate=v;pieceChanged()}));
    side.appendChild(selField("Ore",Object.keys(MAT).map(m=>[m,MAT[m].name]),p.ore||"iron",v=>{p.ore=v;pieceChanged()}));
    [["plain","Plain in bag"],["rich","Rich in bag"],["lucky","Lucky in bag"],["vol","Volatile in bag"]].forEach(([k,t])=>side.appendChild(numField(t,p.bag[k]||0,0,99,1,v=>{p.bag[k]=v;pieceChanged()})));
  }
  side.appendChild(field("Your notes on this piece",p.desc||"",true,v=>{p.desc=v;pieceChanged()},"What is it for? What should it feel like? Questions for Claude"));
  const row=el("div","row");
  const use=el("button","primary","Build with it");use.type="button";use.onclick=()=>{btool=id;refreshTools();renderPieces()};
  const cp=el("button",null,"Copy");cp.type="button";cp.onclick=()=>copyPiece(id);
  const placed=(page.sketches||[]).reduce((n,s)=>n+Object.values(s.tiles||{}).filter(t=>t.t===id).length,0);
  const del=el("button","danger","Delete card");del.type="button";
  del.onclick=()=>{if(!del.dataset.ask){del.dataset.ask=1;del.textContent=placed?`Tap again: also removes ${placed} placed`:"Tap again to delete";return}
    page.pieces=page.pieces.filter(x=>x.id!==id);(page.sketches||[]).forEach(s=>{for(const k in s.tiles)if(s.tiles[k].t===id)delete s.tiles[k]});
    if(btool===id)btool="select";closePanel();pieceChanged()};
  const done=el("button",null,"Done");done.type="button";done.onclick=()=>closePanel();
  row.append(use,cp,del,done);side.appendChild(row);
}
function newPiece(){
  if(preview||!page)return;page.pieces=page.pieces||clone(BUILTIN);
  const p=Object.assign({id:uid(),name:"New sorter",letter:"N",color:"green",kind:"sorter",desc:""},clone(KIND_DEFAULT.sorter));
  page.pieces.push(p);btool=p.id;pieceChanged();openPiece(p.id);
}
function copyPiece(id){
  if(preview||!page||!page.pieces)return;const i=page.pieces.findIndex(x=>x.id===id);if(i<0)return;
  const p=clone(page.pieces[i]);p.id=uid();p.name=(p.name||"Piece")+" copy";page.pieces.splice(i+1,0,p);btool=p.id;pieceChanged();openPiece(p.id);
}
function openSketch(){
  const s=sk();if(!s)return;panel="sketch";side.hidden=false;side.textContent="";
  side.appendChild(el("h2",null,"Sketch"));
  side.appendChild(field("Name",s.name,false,v=>{s.name=v;touch();refreshSketchSel()}));
  side.appendChild(numField("Width (tiles)",s.w,6,80,1,v=>{s.w=Math.round(v);bchanged()}));
  side.appendChild(numField("Height (tiles)",s.h,4,60,1,v=>{s.h=Math.round(v);bchanged()}));
  side.appendChild(field("Notes and questions for Claude",s.notes||"",true,v=>{s.notes=v;touch();if(bui)bui.notes.textContent=v?"Notes: "+v:""}));
  const row=el("div","row");
  const nb=el("button",null,"New blank sketch");nb.type="button";nb.onclick=()=>{page.sketches.push(blankSketch("Sketch "+(page.sketches.length+1)));page.cur=page.sketches.length-1;resetSim();touch();beltRefresh();openSketch()};
  const dup=el("button",null,"Duplicate");dup.type="button";dup.onclick=()=>{const c=clone(s);c.id=uid();c.name=s.name+" (copy)";page.sketches.splice((page.cur||0)+1,0,c);page.cur=(page.cur||0)+1;resetSim();touch();beltRefresh();openSketch()};
  const clr=el("button","danger","Clear tiles");clr.type="button";clr.onclick=()=>{if(!clr.dataset.ask){clr.dataset.ask=1;clr.textContent="Tap again to clear";return}s.tiles={};resetSim();bchanged();openSketch()};
  const del=el("button","danger","Delete sketch");del.type="button";del.onclick=()=>{if(page.sketches.length<2){toast("A page keeps at least one sketch");return}
    if(!del.dataset.ask){del.dataset.ask=1;del.textContent="Tap again to delete";return}page.sketches.splice(page.cur||0,1);page.cur=Math.max(0,(page.cur||0)-1);resetSim();touch();closePanel();beltRefresh()};
  row.append(nb,dup,clr,del);side.appendChild(row);
  side.appendChild(el("div","dsm","Undo (Ctrl+Z) covers every sketch and piece change. Save a draft before big rework."));
}

/* toolbar, piece cards and loop */
function swatch(p){const s=el("span","sw",p.letter||(p.kind==="belt"?"»":""));s.style.background="var("+(COLORS[p.color]||"--line")+")";const f=fgFor(p.color);s.style.color=f?"var("+f+")":"#fff";return s}
function buildBelts(){
  const root=$("belts");root.textContent="";const b=(t,fn,title)=>{const x=el("button",null,t);x.type="button";if(title)x.title=title;x.onclick=fn;return x};
  const main=el("div","bmain");const tools=el("div","btools");
  const face=b("",()=>{bdir=(bdir+1)%4;refreshTools()},"Facing for new pieces (R to turn)");
  const row2=el("div","btools");
  const play=b("",()=>{bplay=!bplay;refreshTools()},"Space to play or pause");
  const step=b("Step",()=>{bplay=false;simTick();refreshTools()});
  const speed=b("",()=>{bspeed=bspeed===1?4:bspeed===4?0.25:1;refreshTools()},"Simulation speed");
  const reset=b("Clear items",()=>{resetSim()},"Empty every belt and restart the clock");
  const sel=el("select");sel.setAttribute("aria-label","Sketch");sel.onchange=()=>{if(preview)return;page.cur=+sel.value;resetSim();bsel=null;closePanel();touch();beltRefresh()};
  const skb=b("Sketch settings",()=>{panel==="sketch"?closePanel():openSketch()});
  const zo=b("−",()=>{bts=Math.max(16,bts-4);bdraw()},"Zoom out"),zi=b("+",()=>{bts=Math.min(48,bts+4);bdraw()},"Zoom in");
  row2.append(play,step,speed,reset,el("span","sep"),sel,skb,el("span","sep"),zo,zi);
  const stats=el("div","bstats");
  const lg=el("div","blegend");const dot=(col,t)=>{const s=el("span");const i=el("i");i.style.background=col;s.append(i,document.createTextNode(t));return s};
  lg.append(dot(MAT.iron.col,"Iron"),dot(MAT.copper.col,"Copper"),dot(MAT.aurite.col,"Aurite"),el("span",null,"circle = ore, square = bar"),
    (()=>{const s=el("span");s.textContent="ring = trait (";["rich","lucky","vol"].forEach((k,i)=>{const r=el("i");r.style.background="transparent";r.style.border="3px solid var(--o-"+k+")";r.style.marginLeft=i?"6px":"0";s.append(r,document.createTextNode(ORE[k].toLowerCase()))});s.append(")");return s})(),
    el("span",null,"red box = jammed"));
  const scroll=el("div","bscroll");const cv=el("canvas");cv.setAttribute("aria-label","Belt sketch grid");const notes=el("div","bnotes");scroll.append(cv,notes);
  cv.addEventListener("pointerdown",bdown);cv.addEventListener("pointermove",bmove);cv.addEventListener("pointerup",bup);cv.addEventListener("pointercancel",bup);
  cv.addEventListener("pointerleave",()=>{bhover=null});
  main.append(tools,row2,stats,lg,scroll);
  const pc=el("aside","bpieces");pc.setAttribute("aria-label","Pieces");
  root.append(main,pc);
  bui={tools,tb:{},toolSig:"",face,play,speed,sel,stats,cv,notes,pc};
}
function rebuildTools(){
  const list=pieces();const sig=JSON.stringify(list.map(p=>[p.id,p.name]));if(sig===bui.toolSig)return;bui.toolSig=sig;
  bui.tools.textContent="";bui.tb={};
  const add=(k,t,title)=>{const x=el("button",null,t);x.type="button";if(title)x.title=title;x.onclick=()=>{btool=k;refreshTools();renderPieces()};bui.tb[k]=x;bui.tools.appendChild(x)};
  add("select","Select","Tap a piece to edit it. Also lets you scroll on a phone.");
  list.forEach(p=>add(p.id,p.name||"Piece",autoDesc(p)));
  add("erase","Erase","Drag to erase");
  bui.tools.append(el("span","sep"),bui.face);
}
function renderPieces(){
  if(!bui)return;const pc=bui.pc;const keep=pc.scrollTop;pc.textContent="";
  const head=el("div","phead2");head.appendChild(el("h2",null,"Pieces"));
  const nb=el("button",null,"+ New piece");nb.type="button";nb.onclick=newPiece;nb.disabled=!!preview;head.appendChild(nb);pc.appendChild(head);
  pc.appendChild(el("div","dsm","Click a card to build with it. Edit a card to change how that piece works everywhere, or Copy it to try a variant."));
  pieces().forEach(p=>{
    const c=el("div","pcard"+(btool===p.id?" on":""));c.onclick=()=>{btool=p.id;refreshTools();renderPieces()};
    const ph=el("div","ph");ph.append(swatch(p),el("b",null,p.name||"Piece"),el("span","kind",KINDS[p.kind]||p.kind));c.appendChild(ph);
    c.appendChild(el("p",null,autoDesc(p)));if(p.desc)c.appendChild(el("div","own",p.desc));
    if(!preview){const r=el("div","row");const mk=(t,fn)=>{const x=el("button",null,t);x.type="button";x.onclick=e=>{e.stopPropagation();fn()};return x};
      r.append(mk("Edit",()=>openPiece(p.id)),mk("Copy",()=>copyPiece(p.id)));c.appendChild(r)}
    pc.appendChild(c)});
  pc.scrollTop=keep;
}
function refreshSketchSel(){if(!bui)return;const d=shown();bui.sel.textContent="";(d.sketches||[]).forEach((s,i)=>{const o=el("option",null,s.name||("Sketch "+(i+1)));o.value=i;bui.sel.appendChild(o)});bui.sel.value=String(Math.min(d.cur||0,(d.sketches||[1]).length-1))}
function refreshTools(){if(!bui)return;
  for(const k in bui.tb)bui.tb[k].classList.toggle("on",k===btool);
  bui.face.textContent="Facing "+ARROW[bdir];bui.play.textContent=bplay?"Pause":"Play";bui.speed.textContent="Speed ×"+bspeed;
  bui.cv.style.touchAction=btool==="select"?"pan-x pan-y":"none";bui.cv.style.cursor=btool==="select"?"pointer":"crosshair"}
function beltRefresh(){
  if(!bui)buildBelts();
  if(page&&!preview){let ch=false;
    if(!page.pieces){page.pieces=clone(BUILTIN);ch=true}
    if(!page.sketches||!page.sketches.length){page.sketches=[blankSketch("Sketch 1")];page.cur=0;ch=true}
    if(ch)touch()}
  const s=sk();if(s&&sim.sid!==s.id)resetSim();
  if(bsel&&(!s||!s.tiles[bsel]))bsel=null;
  if(btool!=="select"&&btool!=="erase"&&!pdef(btool))btool="select";
  bui.toolSig="";rebuildTools();refreshSketchSel();refreshTools();renderPieces();bui.notes.textContent=s&&s.notes?"Notes: "+s.notes:"";bdraw();
}
let blast=0,bacc=0;
function bloop(ts){
  requestAnimationFrame(bloop);
  if(!bui||!document.body.classList.contains("beltmode")){blast=ts;return}
  const dt=Math.min(.25,Math.max(0,(ts-blast)/1000));blast=ts;
  if(bplay&&!preview){bacc+=dt*TICKS*bspeed;let n=0;while(bacc>=1&&n<300){simTick();bacc--;n++}}
  bdraw();bui.stats.textContent=bstats();
}
requestAnimationFrame(bloop);

/* ---------- boot ---------- */
renderAll();
let loaded=false;setTimeout(()=>{if(!loaded){$("empty").hidden=false;$("empty").textContent="The studio's data can't be reached yet."}},10000);
(async()=>{
  try{db=window.claude&&await window.claude.use("db")}catch(e){db=null}
  if(!db){$("empty").hidden=false;$("empty").textContent="Saving isn't available in this view. Open the artifact on claude.ai while signed in.";return}
  db.collection("pages").onSnapshot(snap=>{
    loaded=true;
    pages=snap.docs.map(d=>Object.assign({id:d.id},d.data())).sort((a,b)=>(a.order||0)-(b.order||0));
    if(pendingOpen&&pages.find(p=>p.id===pendingOpen)){const id=pendingOpen;pendingOpen=null;openPage(id);return}
    if(!curId||!pages.find(p=>p.id===curId)){let want=null;try{want=localStorage.getItem("ds-page")}catch(e){}
      const p=pages.find(x=>x.id===want)||pages[0];if(p){openPage(p.id);return}curId=null;page=null;renderTabs();renderAll();return}
    if(!dirty&&!saving&&!preview&&ser(pages.find(x=>x.id===curId))!==ser(page)){const p=pages.find(x=>x.id===curId);page=clone(p);page.nodes=page.nodes||[];page.links=page.links||[];base=ser(page);
      if(document.activeElement!==$("ptitle"))$("ptitle").value=page.title||"";
      if(!side.contains(document.activeElement)){renderAll();if(panel==="card"&&sel)openCard(sel)}}
    renderTabs();
  },e=>{$("empty").hidden=false;$("empty").textContent="The studio's data stopped loading. Reload the page."});
  db.collection("drafts").onSnapshot(snap=>{drafts=snap.docs.map(d=>Object.assign({id:d.id},d.data()));if(panel==="drafts"&&!side.contains(document.activeElement))openDrafts()},()=>{});
})();
})();
