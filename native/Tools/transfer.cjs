// Einmalige Übernahme der bestehenden Tabellen, Startwerte und Wachstumszeichnungen.
const {writeFileSync,copyFileSync,readdirSync}=require('node:fs')
const {createCanvas,loadImage}=require('@napi-rs/canvas')
process.chdir(__dirname+'/../..')
async function run(){
 const {CROPS,DEMAND,GOODS,DECOR,SUPPLIES,UPGRADES,INTRO,CUSTOMERS,SEASONS,WEATHER,QUALITY,RECIPES,BUILDINGS}=await import('../../src/data.mjs')
 const {newFarm}=await import('../../src/sim.mjs')
 const {growSprites}=await import('../../src/growth.mjs')
 const goods=Object.fromEntries(Object.entries(GOODS).map(([k,v])=>[k,{...v,...DEMAND[k]}]))
 writeFileSync('native/Core/catalog.json',JSON.stringify({goods,decor:DECOR,supplies:SUPPLIES,upgrades:UPGRADES,goals:INTRO.map(v=>({...v,goalText:v.goal})),buyers:JSON.parse(require("node:fs").readFileSync("native/Tools/buyers.json")),customers:CUSTOMERS,seasons:SEASONS,weather:WEATHER,quality:QUALITY,buildings:BUILDINGS,start:newFarm()},null,2)+'\n')
 const path='native/Client/Art/',images={}
 for(const file of readdirSync('assets').filter(x=>x.endsWith('.webp'))){
  copyFileSync('assets/'+file,path+file)
  images[file.split('.')[0]]=await loadImage('assets/'+file)
 }
 global.document={createElement:()=>createCanvas(216,198)}
 growSprites(images)
 for(const [key,c] of Object.entries(images))if(key.includes('_'))writeFileSync(path+key+'.png',c.toBuffer('image/png'))
}
run().catch(e=>{console.error(e);process.exit(1)})
