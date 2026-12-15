// Kleine reproduzierbare Offline-Ausgabe. Keine installierten Pakete erforderlich.
import {readFileSync,writeFileSync,readdirSync} from 'node:fs'
import {fileURLToPath} from 'node:url'
process.chdir(fileURLToPath(new URL('.',import.meta.url)))
const read=p=>readFileSync(p,'utf8')
const art={}
for(const path of readdirSync('assets').sort()){
 const [file,ext]=path.split('.')
 if(!['woff','webp'].includes(ext))continue
 art[file]='data:'+(ext==='woff'?'font/woff':'image/webp')+';base64,'+readFileSync('assets/'+path).toString('base64')
}
const modules=new Map()
function load(name) {
 if(modules.has(name))return
 const exports=[]
 const code=read('src/'+name+'.mjs')
  .replace(/^import \{([^}]+)\} from '\.\/(\w+)\.mjs'\s*$/gm,(_,items,id)=>{
   load(id)
   for(const key of items.split(',').map(s=>s.trim())){
    if(!new RegExp('^export (?:async )?(?:class|function|const|let) '+key+'\\b','m').test(read('src/'+id+'.mjs')))throw Error('Fehlender benannter Export '+id+'.'+key)
   }
   return 'const {'+items+'}=modules.'+id+';\n'
  })
  .replace(/^export ((?:async )?(?:class|const|function|let)) (\w+)/gm,(_,decl,id)=>{
   exports.push(id)
   return decl+' '+id
  })
 if(/^export |^import /m.test(code))throw Error('Unbekannter Modultyp in '+name)
 modules.set(name,'modules.'+name+'=(()=>{\n'+code+'\nreturn {'+exports.join(',')+'}\n})();')
}
load('main')
const bundle='"use strict";\nconst ASSETS='+JSON.stringify(art)+';\nconst modules={};\n'+Array.from(modules.values()).join('\n')
new Function(bundle)
const licenses=['Fraunces','Nunito'].map(font=>read('assets/'+font+'-Lizenz.txt')).join('\n')
const html=read('src/shell.html').replace('</head>',()=>'<!-- Schriftlizenzen\n'+licenses.replaceAll('--','==')+'\n-->\n</head>').replace('/* STYLE */',()=>read('src/style.css')).replace('/* PROGRAM */',()=>bundle.replaceAll('</script','<\\/script'))
writeFileSync('Bloom-Prosper.html',html)
console.log('Bloom-Prosper.html · '+Math.round(html.length/1024)+' KiB · '+modules.size+' Module')
