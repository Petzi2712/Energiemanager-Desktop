// The standalone edition runs in a browser sandbox. No network or native APIs.
const localApp=(()=>{
 const storageKey='sysdatiq-browser-v1'
 const codec=new TextEncoder()
 let respond,db,key,salt,snapshot,temporary=false
 function check(ok,reason){if(!ok)throw new Error(reason)}
 const random=n=>crypto.getRandomValues(new Uint8Array(n))
 const encode=bytes=>{
   let text=''
   for(let i=0;i<bytes.length;i+=8192)text+=String.fromCharCode(...bytes.subarray(i,i+8192))
   return btoa(text)
 }
 const decode=str=>Uint8Array.from(atob(str),ch=>ch.charCodeAt(0))
 async function derive(pass,s){
   const base=await crypto.subtle.importKey('raw',codec.encode(pass),'PBKDF2',false,['deriveKey'])
   return crypto.subtle.deriveKey({name:'PBKDF2',salt:s,iterations:600000,hash:'SHA-256'},base,
     {name:'AES-GCM',length:256},false,['encrypt','decrypt'])
 }
 async function seal(record,k,s){
   const iv=random(12)
   const bytes=await crypto.subtle.encrypt({name:'AES-GCM',iv},k,codec.encode(JSON.stringify(record)))
   return JSON.stringify({format:'SysDatIQ-Browser-1',salt:encode(s),iv:encode(iv),data:encode(new Uint8Array(bytes))})
 }
 async function unlock(text,password,name){
   try{
     const box=JSON.parse(text)
     check(box.format==='SysDatIQ-Browser-1','Format')
     const s=decode(box.salt),k=await derive(password,s)
     const plain=await crypto.subtle.decrypt({name:'AES-GCM',iv:decode(box.iv)},k,decode(box.data))
     const value=JSON.parse(new TextDecoder().decode(plain))
     check(typeof value.user==='string' && value.user && (!name||name===value.user),'Konto')
     check(Array.isArray(value.events)&&value.events.every((e,i)=>e.id===i+1&&Number.isSafeInteger(e.customer)&&
        (e.art!=='Anlage'||e.energie==null||Number.isFinite(e.energie))),'Datenformat')
     return {value,k,s}
   }catch{throw new Error('Zugangsdaten oder Sicherungsdatei ungültig. Bitte prüfen.')}
 }
 async function persist(value){
   if(!temporary){
     const text=await seal(value,key,salt)
     check(localStorage.getItem(storageKey)===snapshot,'Daten in anderem Fenster geändert. Bitte neu anmelden.')
     localStorage.setItem(storageKey,text)
     snapshot=text
   }
   db=value
 }
 function cents(n){return Math.round((n+Number.EPSILON*n)*100)}
 function amount(n){return cents(n)/100}
 function append(record,customer,art,data,source='Manuell'){
   const events=record.events,id=events.length+1
   const rows=events.filter(r=>r.customer===customer)
   const d=Object.fromEntries(Object.entries(data).map(([k,v])=>[k,String(v).trim()]))
   const ref=(key,kind)=>{
     const r=rows.find(x=>x.art===kind&&String(x.id)===d[key])
     check(r,'Bitte '+kind+' aus dieser Kundenakte auswählen.')
     return r
   }
   function number(k,max=1e12,positive=false){
     const n=Number(String(d[k]).replace(',','.'))
     check(/^\d+([.,]\d+)?$/.test(d[k])&&n<=max&&(!positive||n>0),'Wert prüfen: '+(labels[k]||k))
     return n
   }
   if(art==='Kunde'){
     check(d.name&&d.nummer,'Firmenname und Nummer fehlen.')
     check(!events.some(r=>r.art==='Kunde'&&r.nummer.toLowerCase()===d.nummer.toLowerCase()),'Kundennummer bereits vergeben.')
     customer=id
   }else check(rows.some(r=>r.art==='Kunde'),'Kunde fehlt.')
   if(['Anlage','Messstelle','Gebäude'].includes(art))ref('standort','Standort')
   switch(art){
     case 'Anlage':
       if(d.gebäude)check(ref('gebäude','Gebäude').standort===d.standort,'Gebäude gehört zu anderem Standort.')
       d.energie=null
       if(d.direkt)d.energie=number('direkt')
       else if(d.anzahl||d.kW||d.stunden||d.last){
         const count=number('anzahl',1e6,true)
         check(Number.isInteger(count),'Ganze Stückzahl erforderlich.')
         d.energie=count*number('kW',1e6)*number('stunden',8784)*number('last',100)/100
       }
       break
     case 'Messstelle':
       number('faktor',1e6,true)
       check(!rows.some(r=>r.art===art&&r.gerät===d.gerät),'Gerät bereits vergeben.')
       if(d.eltern){
         const parent=ref('eltern','Messstelle')
         check(['standort','einheit','medium'].every(k=>d[k]===parent[k]),'Zuordnung zum Hauptzähler prüfen.')
       }
       break
     case 'Ablesung':{
       const meter=ref('messstelle','Messstelle'),value=number('stand'),time=Date.parse(d.datum)
       check(/^\d{4}-\d\d-\d\dT\d\d:\d\d[+-]\d\d:\d\d$/.test(d.datum)&&Number.isFinite(time),'Ablesezeit und UTC-Versatz prüfen.')
       for(const old of rows.filter(r=>r.art===art&&r.messstelle===d.messstelle)){
         const delta=time-Date.parse(old.datum)
         check(delta!==0,'Zeitpunkt bereits erfasst.')
         check(delta*(value-num(old.stand))>=0,'Rückläufiger Stand. Gerätewechsel oder Überlauf klären.')
       }
       Object.assign(d,{gerät:meter.gerät,einheit:meter.einheit,quelle:source})
       break
     }
     case 'Maßnahme':{
       const start=ref('anlage','Anlage').energie
       check(start!=null,'Jahresbedarf der Anlage fehlt.')
       const saving=start*number('prozent',100)/100
       const net=saving*number('preis',10000)-number('mehrkosten')
       const capital=number('investition')-number('förderung')
       const years=number('jahre',100,true),rate=1+number('zins',100)/100
       check(capital>=0&&Number.isInteger(years),'Förderung und volle Laufzeit prüfen.')
       let pv=0
       for(let i=0;i<years;i++)pv=(pv+net)/rate
       Object.assign(d,{basis:start,ziel:start-saving,ersparnis:saving,netto:net,kapitaleinsatz:capital,kapitalwert:amount(pv-capital)})
       if(net>0)d.amortisation=amount(capital/net)
       break
     }
     case 'Angebot':
       d.netto=amount(number('menge',1e5,true)*number('satz',1e6,true))
       d.brutto=amount(d.netto+amount(d.netto*number('steuer',100)/100))
       check(d.brutto>0,'Angebotsbetrag zu klein.')
       break
     case 'Rechnung':
       d.brutto=ref('angebot','Angebot').brutto
       check(!rows.some(x=>x.art===art&&x.angebot===d.angebot),'Angebot bereits berechnet.')
       break
     case 'Zahlung':{
       const gross=ref('rechnung','Rechnung').brutto
       const value=number('betrag',1e12,true)
       const paid=rows.filter(x=>x.art===art&&x.rechnung===d.rechnung).reduce((s,x)=>s+cents(num(x.betrag)),0)
       check(amount(value)===value&&paid+cents(value)<=cents(gross),'Centbetrag und offenen Posten prüfen.')
       break
     }
     case 'Bericht':d.stand=rows.at(-1).id;break
     case 'Erledigt':ref('aufgabe','Aufgabe');break
   }
   events.push({...d,customer,art,id,zeit:new Date().toISOString(),benutzer:record.user})
   return customer
 }
 function view(customer){
   const customers=db.events.filter(r=>r.art==='Kunde').map(({id,nummer,name})=>
     ({id,nummer,name,fertig:db.events.some(x=>x.customer===id&&x.art==='Abschluss')}))
   const rows=db.events.filter(r=>r.customer===customer).map(({customer,...rest})=>rest)
   for(const r of rows){
     if(r.art==='Rechnung')r.offen=rows.filter(x=>x.art==='Zahlung'&&x.rechnung==r.id)
       .reduce((n,x)=>n-cents(num(x.betrag)),cents(r.brutto))/100
     if(r.art==='Messstelle'){
       const v=rows.filter(x=>x.art==='Ablesung'&&x.messstelle==r.id).sort((a,b)=>Date.parse(a.datum)-Date.parse(b.datum))
       if(v.length)Object.assign(r,{stand:v.at(-1).stand,von:v[0].datum,bis:v.at(-1).datum})
       if(v.length>1)r.verbrauch=(num(v.at(-1).stand)-num(v[0].stand))*num(r.faktor)
     }
   }
   return {user:db.user,customer,customers,rows,temporary}
 }
 async function selectFile(accept){
   const input=document.createElement('input')
   input.type='file';input.accept=accept
   const file=await new Promise(resolve=>{
     input.onchange=()=>resolve(input.files[0])
     input.oncancel=()=>resolve(null)
     input.click()
   })
   check(file,'Dateiauswahl abgebrochen.')
   check(file.size<=10*1024*1024,'Datei größer als 10 MiB.')
   return file.text()
 }
 async function handle({action,customer,kind,data}){
   check(globalThis.crypto?.subtle,'Bitte die entpackte HTML-Datei lokal in Edge oder Chrome öffnen.')
   if(action==='init'){
     db=key=salt=null;temporary=false
     try{
       snapshot=localStorage.getItem(storageKey)
       if(snapshot===null){
         localStorage.setItem(storageKey+'-probe','1')
         localStorage.removeItem(storageKey+'-probe')
       }
     }catch{
       temporary=true
       snapshot=null
     }
     return {configured:snapshot!==null,temporary}
   }
   if(action==='setup'){
     check(snapshot===null&&data.user.trim()&&data.pass.trim().length>=12,'Name und Kennwort ab 12 Zeichen erforderlich.')
     salt=random(16);key=await derive(data.pass,salt)
     await persist({user:data.user.trim(),events:[]})
     return view(0)
   }
   if(action==='login'||action==='restore'){
     const restoring=action==='restore'
     const text=restoring?await selectFile('.sysdat'):localStorage.getItem(storageKey)
     if(!restoring)check(data.user.trim(),'Benutzername erforderlich.')
     const opened=await unlock(text,data.pass,restoring?null:data.user.trim())
     temporary=restoring;db=opened.value;key=opened.k;salt=opened.s;snapshot=text
     return view(0)
   }
   check(db,'Bitte anmelden.')
   if(action==='save'||action==='csv'){
     const copy=structuredClone(db)
     if(action==='save')customer=append(copy,customer,kind,data)
     else{
       const lines=(await selectFile('.csv')).trim().split(/\r?\n/)
       check(lines.shift()==='Messstelle;Zeitpunkt;Stand'&&lines.length>0&&lines.length<=1000,'CSV-Kopf oder Zeilenzahl prüfen.')
       for(const [i,line] of lines.entries()){
         const fields=line.split(';')
         check(fields.length===3&&fields[0]===data.messstelle,'CSV-Zuordnung in Zeile '+(i+2)+' prüfen.')
         append(copy,customer,'Ablesung',{messstelle:fields[0],datum:fields[1],stand:fields[2]},'CSV')
       }
       check(confirm(lines.length+' Werte übernehmen?\n'+lines.slice(0,5).join('\n')),'Import abgebrochen.')
     }
     await persist(copy)
   }else if(action==='backup'){
     check(data.pass.trim().length>=12,'Mindestens 12 Zeichen erforderlich.')
     const s=random(16),text=await seal(db,await derive(data.pass,s),s)
     const a=document.createElement('a')
     a.href=URL.createObjectURL(new Blob([text],{type:'application/octet-stream'}))
     a.download='SysDatIQ-Browsertest.sysdat';a.click()
     setTimeout(()=>URL.revokeObjectURL(a.href),30000)
   }else if(action==='print')window.print()
   else check(action==='view','Funktion in der Browserfassung nicht verfügbar.')
   return view(customer)
 }
 return {
   addEventListener(_,fn){respond=fn},
   async postMessage(q){
     let data
     try{data=await handle(q)}
     catch(e){data={error:e instanceof DOMException?'Browser-Speicher nicht verfügbar oder voll. Bitte normales Browserfenster verwenden.':e.message}}
     respond({data})
   }
 }
})()
