// Optionaler End-to-End-Test mit einem eigenen Profil je Browserkern.
const playwright=require('playwright')
const {pathToFileURL}=require('node:url')
const {resolve}=require('node:path')
const {mkdirSync,mkdtempSync,rmSync,readFileSync}=require('node:fs')
const assert=require('node:assert/strict')
;(async()=>{
 const name=process.env.BROWSER||'chromium'
 assert(['chromium','firefox','webkit'].includes(name),'BROWSER muss chromium, firefox oder webkit sein.')
 const out=resolve(__dirname,'../testbilder',name)
 mkdirSync(out,{recursive:true})
 const profile=mkdtempSync(resolve(out,'profil-'))
 const errors=[]
 let context,page
 const launch=async()=>{
  context=await playwright[name].launchPersistentContext(profile,{
   ...(name==='chromium'&&process.env.CHROME_BIN?{executablePath:process.env.CHROME_BIN}:{}),
   acceptDownloads:true,viewport:{width:1600,height:1000}
  })
  page=context.pages()[0]||await context.newPage()
  page.on('pageerror',error=>errors.push(String(error)))
  await page.goto(pathToFileURL(resolve(__dirname,'../Bloom-Prosper.html')).href)
  await page.locator('#loading').waitFor({state:'hidden',timeout:15000})
  await page.locator('[data-do="tool:hand"]').waitFor()
 }
 try{
  const button=action=>page.locator('button[data-do="'+action+'"]:visible').first()
  const click=action=>button(action).click()
  const loadFile=async(path,slot)=>{
   await click('open:saves')
   const [picker]=await Promise.all([page.waitForEvent('filechooser'),click('import')])
   await picker.setFiles(path)
   await click('commit:'+slot)
   await page.locator('#shade').waitFor({state:'hidden'})
  }
  await launch()
  await page.screenshot({path:out+'/start.png'})
  await page.mouse.click(270,580)
  await page.locator('#nav i').waitFor({timeout:8000})
  await click('open:bag');await click('move:bag:radish:1:1');await click('open:storage')
  await click('open:sell');await click('sell:radish:1:1')
  await click('open:buy');await click('buy:carrot:1')
  assert((await page.locator('#panel').innerText()).includes('5 im Vorrat'))
  await click('close')
  await page.keyboard.press('n')
  await page.mouse.click(504,584)
  await click('plan:14:carrot')
  await button('sow:14').waitFor()
  await click('close')
  await click('zoom:in');await click('zoom:out');await click('zoom:reset')
  await click('tool:hoe');await page.keyboard.press('r')
  await page.mouse.move(867,550);await page.mouse.down()
  await page.mouse.move(1033,673,{steps:10});await page.mouse.up()
  await page.locator('button[data-do="undo"]:enabled').waitFor()
  await click('open:end');await click('finish')
  await page.getByText('Tagesbilanz',{exact:true}).waitFor()
  await page.screenshot({path:out+'/bilanz.png'})
  await click('close')
  await click('open:saves')
  const [backup]=await Promise.all([page.waitForEvent('download'),click('export')])
  const file=resolve(profile,'hof.json')
  await backup.saveAs(file)
  const old=JSON.parse(readFileSync(file,'utf8')).state
  assert.equal(old.day,2)
  assert.equal(old.tiles.filter(t=>t.diag).length,4)
  assert.equal(old.tiles[13].plan,'carrot')
  await context.close()
  await launch()
  assert((await page.locator('.date').innerText()).includes('Tag 2'))
  await loadFile(resolve(__dirname,'fixtures/0.1.0.json'),2)
  await page.getByText('Apfelhain · 0.1.0',{exact:true}).waitFor()
  await loadFile(resolve(__dirname,'fixtures/0.1.1.json'),3)
  await page.keyboard.press('k')
  await page.getByText(/Kocht .*2 Nächten/).waitFor()
  await click('close')
  await loadFile(file,3)
  await page.keyboard.press('b');await click('open:soil');await button('sow:14').waitFor();await click('close')
  for(const [width,height] of [[1366,768],[1024,768],[844,390],[390,844],[320,580]]){
   await page.setViewportSize({width,height})
   await page.screenshot({path:out+'/'+width+'x'+height+'.png'})
   await click('open:buy')
   assert(await button('buy:radish:1').isVisible())
   await click('close')
   for(const key of ['2','3','7','v','n','1']){
    await page.keyboard.press(key)
    const fits=await page.locator('#tools button,#tray button').evaluateAll(items=>items.every(b=>{
     const r=b.getBoundingClientRect()
     return r.left>=0&&r.right<=window.innerWidth+.25&&r.bottom<=window.innerHeight
    }))
    assert(fits,'Werkzeugleiste passt nicht bei '+width+' × '+height+' · '+key)
   }
  }
  assert.deepEqual(errors,[])
  console.log('Offline-Test erfolgreich. Kontrollbilder liegen in '+out)
 }finally{
  await context?.close()
  rmSync(profile,{recursive:true,force:true})
 }
})().catch(err=>{console.error(err.message);process.exitCode=1})
