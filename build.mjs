// Kleine reproduzierbare Offline-Ausgabe. Keine installierten Pakete erforderlich.
import {readFileSync,writeFileSync,readdirSync} from 'node:fs'  // ↳ Bindet {readFileSync,writeFileSync,readdirSync} from… ein.
import {fileURLToPath} from 'node:url'  // ↳ Bindet {fileURLToPath} from 'node:url' ein.
process.chdir(fileURLToPath(new URL('.',import.meta.url)))  // ↳ Ruft process.chdir auf.
// Die Offline-Ausgabe soll durch reine Randkommentare nicht größer werden.
const read=p=>readFileSync(p,'utf8').replace(/  \/\/ \u21b3 [^\r\n]*$/gm,'')  // ↳ Setzt read auf p=>readFileSync(p,'utf8').replace(…
const art={}  // ↳ Setzt art auf {}
for(const path of readdirSync('assets').sort()){  // ↳ Steuert die Schleife mit const path of readdirSync('assets').sort())
 const [file,ext]=path.split('.')  // ↳ Ergänzt den aktuellen Ausdruck um const [file,ext]=path.split('.')
 if(!['woff','webp'].includes(ext))continue  // ↳ Prüft die Bedingung (!['woff','webp'].includes(ext))continue
 art[file]='data:'+(ext==='woff'?'font/woff':'image/webp')+';base64,'+readFileSync('assets/'+path).toString('base64')  // ↳ Setzt art[file] auf 'data:'+(ext==='woff'?'font/woff':…
}  // ↳ Ende von Block oder Ausdruck
const modules=new Map()  // ↳ Setzt modules auf new Map()
function load(name) {  // ↳ Definiert die Funktion load
 if(modules.has(name))return  // ↳ Prüft die Bedingung (modules.has(name))return
 const exports=[]  // ↳ Setzt exports auf []
 const code=read('src/'+name+'.mjs')  // ↳ Setzt code auf read('src/'+name+'.mjs')
  .replace(/^import \{([^}]+)\} from '\.\/(\w+)\.mjs'\s*$/gm,(_,items,id)=>{  // ↳ Ruft .replace auf.
   load(id)  // ↳ Ruft load auf.
   for(const key of items.split(',').map(s=>s.trim())){  // ↳ Steuert die Schleife mit const key of items.split(',').map(s=>s.trim()))
    if(!new RegExp('^export (?:async )?(?:class|function|const|let) '+key+'\\b','m').test(read('src/'+id+'.mjs')))throw Error('Fehlender benannter Export '+id+'.'+key)  // ↳ Prüft die Bedingung (!new RegExp('^export (?:async…
   }  // ↳ Ende von load
   return 'const {'+items+'}=modules.'+id+';\n'  // ↳ Liefert 'const {'+items+'}=modules.'+id+';\n'
  })  // ↳ Ende von load
  .replace(/^export ((?:async )?(?:class|const|function|let)) (\w+)/gm,(_,decl,id)=>{  // ↳ Ruft .replace auf.
   exports.push(id)  // ↳ Ruft exports.push auf.
   return decl+' '+id  // ↳ Liefert decl+' '+id
  })  // ↳ Ende von load
 if(/^export |^import /m.test(code))throw Error('Unbekannter Modultyp in '+name)  // ↳ Prüft die Bedingung (/^export |^import /m.test(code))throw…
 modules.set(name,'modules.'+name+'=(()=>{\n'+code+'\nreturn {'+exports.join(',')+'}\n})();')  // ↳ Ruft modules.set auf.
}  // ↳ Ende von load
load('main')  // ↳ Ruft load auf.
const bundle='"use strict";\nconst ASSETS='+JSON.stringify(art)+';\nconst modules={};\n'+Array.from(modules.values()).join('\n')  // ↳ Setzt bundle auf '"use strict";\nconst…
new Function(bundle)  // ↳ Ergänzt load um new Function(bundle)
const licenses=['Fraunces','Nunito'].map(font=>read('assets/'+font+'-Lizenz.txt')).join('\n')  // ↳ Setzt licenses auf ['Fraunces','Nunito'].map(font=>re…
const html=read('src/shell.html').replace('</head>',()=>'<!-- Schriftlizenzen\n'+licenses.replaceAll('--','==')+'\n-->\n</head>').replace('/* STYLE */',()=>read('src/style.css')).replace('/* PROGRAM */',()=>bundle.replaceAll('</script','<\\/script'))  // ↳ Setzt html auf read('src/shell.html').replace('</…
writeFileSync('Bloom-Prosper.html',html)  // ↳ Ruft writeFileSync auf.
console.log('Bloom-Prosper.html · '+Math.round(html.length/1024)+' KiB · '+modules.size+' Module')  // ↳ Gibt 'Bloom-Prosper.html ·… aus.
