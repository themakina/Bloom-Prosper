// Optionaler End-to-End-Test mit einem eigenen Profil je Browserkern.
const playwright=require('playwright')  // ↳ Setzt playwright auf require('playwright')
const {pathToFileURL}=require('node:url')  // ↳ Ergänzt den aktuellen Ausdruck um const…
const {resolve}=require('node:path')  // ↳ Ergänzt den aktuellen Ausdruck um const {resolve}=require('node:path')
const {mkdirSync,mkdtempSync,rmSync,readFileSync}=require('node:fs')  // ↳ Ergänzt den aktuellen Ausdruck um const…
const assert=require('node:assert/strict')  // ↳ Setzt assert auf require('node:assert/strict')
;(async()=>{  // ↳ Ergänzt den aktuellen Ausdruck um ;(async()=>{
 const name=process.env.BROWSER||'chromium'  // ↳ Setzt name auf process.env.BROWSER||'chromium'
 assert(['chromium','firefox','webkit'].includes(name),'BROWSER muss chromium, firefox oder webkit sein.')  // ↳ Ruft assert auf.
 const out=resolve(__dirname,'../testbilder',name)  // ↳ Setzt out auf resolve(__dirname,'../testbilder'…
 mkdirSync(out,{recursive:true})  // ↳ Ruft mkdirSync auf.
 const profile=mkdtempSync(resolve(out,'profil-'))  // ↳ Setzt profile auf mkdtempSync(resolve(out,'profil-')…
 const errors=[]  // ↳ Setzt errors auf []
 let context,page  // ↳ Ergänzt den aktuellen Ausdruck um let context,page
 const launch=async()=>{  // ↳ Setzt launch auf async()=>{
  context=await playwright[name].launchPersistentContext(profile,{  // ↳ Setzt context auf await…
   ...(name==='chromium'&&process.env.CHROME_BIN?{executablePath:process.env.CHROME_BIN}:{}),  // ↳ Ruft ... auf.
   acceptDownloads:true,viewport:{width:1600,height:1000}  // ↳ Legt den Eintrag acceptDownloads fest.
  })  // ↳ Ende von Block oder Ausdruck
  page=context.pages()[0]||await context.newPage()  // ↳ Setzt page auf context.pages()[0]||await…
  page.on('pageerror',error=>errors.push(String(error)))  // ↳ Ruft page.on auf.
  await page.goto(pathToFileURL(resolve(__dirname,'../Bloom-Prosper.html')).href)  // ↳ Ruft page.goto auf.
  await page.locator('#loading').waitFor({state:'hidden',timeout:15000})  // ↳ Ruft page.locator auf.
  await page.locator('[data-do="tool:hand"]').waitFor()  // ↳ Ruft page.locator auf.
 }  // ↳ Ende von Block oder Ausdruck
 try{  // ↳ Beginnt einen Abschnitt mit Fehlerbehandlung.
  const button=action=>page.locator('button[data-do="'+action+'"]:visible').first()  // ↳ Setzt button auf action=>page.locator('button[data-…
  const click=action=>button(action).click()  // ↳ Setzt click auf action=>button(action).click()
  const loadFile=async(path,slot)=>{  // ↳ Setzt loadFile auf async(path,slot)=>{
   await click('open:saves')  // ↳ Ruft click auf.
   const [picker]=await Promise.all([page.waitForEvent('filechooser'),click('import')])  // ↳ Ergänzt den aktuellen Ausdruck um const [picker]=await…
   await picker.setFiles(path)  // ↳ Ruft picker.setFiles auf.
   await click('commit:'+slot)  // ↳ Ruft click auf.
   await page.locator('#shade').waitFor({state:'hidden'})  // ↳ Ruft page.locator auf.
  }  // ↳ Ende von Block oder Ausdruck
  await launch()  // ↳ Ruft launch auf.
  await page.screenshot({path:out+'/start.png'})  // ↳ Ruft page.screenshot auf.
  await page.mouse.click(270,580)  // ↳ Ruft page.mouse.click auf.
  await page.locator('#nav i').waitFor({timeout:8000})  // ↳ Ruft page.locator auf.
  await click('open:bag');await click('move:bag:radish:1:1');await click('open:storage')  // ↳ Ruft click auf.
  await click('open:sell');await click('sell:radish:1:1')  // ↳ Ruft click auf.
  await click('open:buy');await click('buy:carrot:1')  // ↳ Ruft click auf.
  assert((await page.locator('#panel').innerText()).includes('5 im Vorrat'))  // ↳ Ruft assert auf.
  await click('close')  // ↳ Ruft click auf.
  await page.keyboard.press('n')  // ↳ Ruft page.keyboard.press auf.
  await page.mouse.click(504,584)  // ↳ Ruft page.mouse.click auf.
  await click('plan:14:carrot')  // ↳ Ruft click auf.
  await button('sow:14').waitFor()  // ↳ Ruft button auf.
  await click('close')  // ↳ Ruft click auf.
  await click('zoom:in');await click('zoom:out');await click('zoom:reset')  // ↳ Ruft click auf.
  await click('tool:hoe');await page.keyboard.press('r')  // ↳ Ruft click auf.
  await page.mouse.move(867,550);await page.mouse.down()  // ↳ Ruft page.mouse.move auf.
  await page.mouse.move(1033,673,{steps:10});await page.mouse.up()  // ↳ Ruft page.mouse.move auf.
  await page.locator('button[data-do="undo"]:enabled').waitFor()  // ↳ Ruft page.locator auf.
  await click('open:end');await click('finish')  // ↳ Ruft click auf.
  await page.getByText('Tagesbilanz',{exact:true}).waitFor()  // ↳ Ruft page.getByText auf.
  await page.screenshot({path:out+'/bilanz.png'})  // ↳ Ruft page.screenshot auf.
  await click('close')  // ↳ Ruft click auf.
  await click('open:saves')  // ↳ Ruft click auf.
  const [backup]=await Promise.all([page.waitForEvent('download'),click('export')])  // ↳ Ergänzt den aktuellen Ausdruck um const [backup]=await…
  const file=resolve(profile,'hof.json')  // ↳ Setzt file auf resolve(profile,'hof.json')
  await backup.saveAs(file)  // ↳ Ruft backup.saveAs auf.
  const old=JSON.parse(readFileSync(file,'utf8')).state  // ↳ Setzt old auf JSON.parse(readFileSync(file,'utf8…
  assert.equal(old.day,2)  // ↳ Prüft die Voraussetzung old.day,2)
  assert.equal(old.tiles.filter(t=>t.diag).length,4)  // ↳ Prüft die Voraussetzung old.tiles.filter(t=>t.diag).length,4)
  assert.equal(old.tiles[13].plan,'carrot')  // ↳ Prüft die Voraussetzung old.tiles[13].plan,'carrot')
  await context.close()  // ↳ Ruft context.close auf.
  await launch()  // ↳ Ruft launch auf.
  assert((await page.locator('.date').innerText()).includes('Tag 2'))  // ↳ Ruft assert auf.
  await loadFile(resolve(__dirname,'fixtures/0.1.0.json'),2)  // ↳ Ruft loadFile auf.
  await page.getByText('Apfelhain · 0.1.0',{exact:true}).waitFor()  // ↳ Ruft page.getByText auf.
  await loadFile(resolve(__dirname,'fixtures/0.1.1.json'),3)  // ↳ Ruft loadFile auf.
  await page.keyboard.press('k')  // ↳ Ruft page.keyboard.press auf.
  await page.getByText(/Kocht .*2 Nächten/).waitFor()  // ↳ Ruft page.getByText auf.
  await click('close')  // ↳ Ruft click auf.
  await loadFile(file,3)  // ↳ Ruft loadFile auf.
  await page.keyboard.press('b');await click('open:soil');await button('sow:14').waitFor();await click('close')  // ↳ Ruft page.keyboard.press auf.
  for(const [width,height] of [[1366,768],[1024,768],[844,390],[390,844],[320,580]]){  // ↳ Steuert die Schleife mit const [width,height] of…
   await page.setViewportSize({width,height})  // ↳ Ruft page.setViewportSize auf.
   await page.screenshot({path:out+'/'+width+'x'+height+'.png'})  // ↳ Ruft page.screenshot auf.
   await click('open:buy')  // ↳ Ruft click auf.
   assert(await button('buy:radish:1').isVisible())  // ↳ Ruft assert auf.
   await click('close')  // ↳ Ruft click auf.
   for(const key of ['2','3','7','v','n','1']){  // ↳ Steuert die Schleife mit const key of ['2','3','7','v','n','1'])
    await page.keyboard.press(key)  // ↳ Ruft page.keyboard.press auf.
    const fits=await page.locator('#tools button,#tray button').evaluateAll(items=>items.every(b=>{  // ↳ Setzt fits auf await page.locator('#tools…
     const r=b.getBoundingClientRect()  // ↳ Setzt r auf b.getBoundingClientRect()
     return r.left>=0&&r.right<=window.innerWidth+.25&&r.bottom<=window.innerHeight  // ↳ Liefert r.left>=0&&r.right<=window.innerWidth+.25&&r.bot…
    }))  // ↳ Ende von Block oder Ausdruck
    assert(fits,'Werkzeugleiste passt nicht bei '+width+' × '+height+' · '+key)  // ↳ Ruft assert auf.
   }  // ↳ Ende von Block oder Ausdruck
  }  // ↳ Ende von Block oder Ausdruck
  assert.deepEqual(errors,[])  // ↳ Prüft die Voraussetzung errors,[])
  console.log('Offline-Test erfolgreich. Kontrollbilder liegen in '+out)  // ↳ Gibt 'Offline-Test erfolgreich. Kontrollbilder… aus.
 }finally{  // ↳ Ergänzt den aktuellen Ausdruck um }finally{
  await context?.close()  // ↳ Ergänzt den aktuellen Ausdruck um await context?.close()
  rmSync(profile,{recursive:true,force:true})  // ↳ Ruft rmSync auf.
 }  // ↳ Ende von Block oder Ausdruck
})().catch(err=>{console.error(err.message);process.exitCode=1})  // ↳ Ergänzt den aktuellen Ausdruck um })().catch(err=>{console.error(err.m…
