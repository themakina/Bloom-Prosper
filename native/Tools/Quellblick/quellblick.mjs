// Prüft die lokale Zeilenansicht mit der im Paket festgelegten Chromium-Version.
import assert from 'node:assert/strict';  // ↳ Bricht bei abweichenden Inhalten und Maßen ab.
import {chromium} from 'playwright';  // ↳ Verwendet Chromium aus der festgelegten Playwright-Version.

const url = new URL('../../../dist/Quellblick.html',import.meta.url).href;  // ↳ Öffnet die Ausgabe direkt vom Dateisystem.
const browser = await chromium.launch({executablePath: process.env.BLOOM_BROWSER || undefined});  // ↳ Erlaubt auch eine örtliche Chromium-Installation.
try {  // ↳ Schließt den Browser bei jedem Ausgang der Probe.
    for(const [width,height] of [[1420,860],[375,812],[320,620]]){  // ↳ Erfasst das Desktopfenster und zwei schmale Ansichten.
        const page=await browser.newPage({viewport:{width,height}});  // ↳ Beginnt jeden Durchgang ohne vorherigen Suchzustand.
        const errors=[];  // ↳ Sammelt Skriptfehler und Zugriffe außerhalb der Datei.
        page.on('pageerror',error=>errors.push(error.message));  // ↳ Bezieht auch Fehler nach dem Laden ein.
        page.on('request',request=>{if(!request.url().startsWith('file:'))errors.push(request.url());});  // ↳ Erwartet eine vollständig lokale Leseansicht.
        await page.goto(url);  // ↳ Lädt den erzeugten Bestand.
        const fits=async()=>{  // ↳ Misst die verfügbare Fläche ohne Bildaufzeichnung.
            const sizes=await page.evaluate(()=>{  // ↳ Liest die Abmessungen im aktuellen Fenster.
                const source=document.getElementById('source');  // ↳ Ermittelt den tatsächlich sichtbaren Quellbereich.
                return [document.body.scrollWidth-innerWidth,document.body.scrollHeight-innerHeight,source.clientHeight,source.scrollWidth-source.clientWidth];  // ↳ Misst seitlichen Überlauf und verbleibende Lesehöhe.
            });  // ↳ Ende der Messung.
            assert(sizes[0]<=1&&sizes[1]<=1&&sizes[2]>60&&sizes[3]<=1,JSON.stringify({width,sizes}));  // ↳ Verlangt Platz für Zeilen ohne horizontales Rollen.
        };  // ↳ Ende der Layoutprobe.
        const search=async(term,scope)=>{  // ↳ Kombiniert Freitext und Dateifilter.
            if(width<850)await page.click('#toggle');  // ↳ Öffnet auf dem Telefon zuerst das Seitenmenü.
            await page.fill('#path',term);  // ↳ Tippt die gesuchte Aufgabe ein.
            await page.selectOption('#scope',scope);  // ↳ Grenzt auf Code oder gleiche Inhalte ein.
            await page.locator('#list .file').first().click();  // ↳ Öffnet den ersten passenden Pfad.
        };  // ↳ Ende der Dateiauswahl.
        assert.equal(await page.textContent('#file'),'Planting.cs');  // ↳ Beginnt bei den Mengen und Abständen der Bepflanzung.
        await fits();  // ↳ Prüft die Startansicht.
        await page.fill('#find','Fläche');  // ↳ Sucht auch in den Erklärungen.
        assert(await page.locator('mark').count()>=2);  // ↳ Verlangt mehrere hervorgehobene Fundstellen.
        const first=await page.inputValue('#jump');  // ↳ Merkt sich den ersten Treffer.
        await page.click('#next');  // ↳ Springt vorwärts.
        assert.notEqual(await page.inputValue('#jump'),first);  // ↳ Der neue Treffer muss in einer anderen Zeile liegen.
        await page.click('#prev');  // ↳ Springt wieder zurück.
        assert.equal(await page.inputValue('#jump'),first);  // ↳ Vergleicht die wiedergefundene Zeilennummer.
        await page.fill('#find','');  // ↳ Beendet die Volltextsuche.
        await page.fill('#jump','14');  // ↳ Wählt eine vorhandene Zeile.
        await page.press('#jump','Enter');  // ↳ Prüft das Tastaturkürzel.
        const address=page.url();  // ↳ Bewahrt Pfad und Zeilennummer für das Neuladen.
        assert.equal(await page.innerText('.selected .number'),'14');  // ↳ Vergleicht die markierte Zeile mit der Eingabe.
        await search('FarmFixtures.cs','code');  // ↳ Sucht die zusammengeführten Kernproben.
        assert.equal(await page.innerText('#file'),'FarmFixtures.cs');  // ↳ Verifiziert den Wechsel.
        await fits();  // ↳ Prüft die längeren Fachkommentare.
        await search('BP-115 quellblick.py','code');  // ↳ Verbindet Anforderung und Dateiname.
        assert.equal(await page.innerText('#file'),'quellblick.py');  // ↳ Trifft den Generator.
        await fits();  // ↳ Prüft die Werkzeugansicht.
        await search('.webp','Ressource');  // ↳ Öffnet eine Grafik aus dem aktuellen Projekt.
        assert(await page.locator('#tools').isHidden());  // ↳ Die Dateiinformation besitzt keine Quellzeilen.
        await fits();  // ↳ Prüft lange Pfade und Prüfsummen.
        if(width<850)await page.click('#toggle');  // ↳ Öffnet die Projektauswahl erneut.
        await page.fill('#path','');  // ↳ Prüft alle Dateigruppen.
        await page.selectOption('#scope','same');  // ↳ Sucht mehrfach abgelegte Inhalte.
        if(await page.locator('#list .file').count()){  // ↳ Prüft den Vergleichspfad, wenn es identische Inhalte gibt.
            await page.locator('#list .file').first().click();  // ↳ Öffnet einen Treffer.
            const asset=page.url();  // ↳ Merkt sich den ersten Pfad.
            await page.click('#meta button');  // ↳ Wechselt zum identischen Inhalt.
            assert.notEqual(page.url(),asset);  // ↳ Erwartet einen anderen Git-Pfad.
        }else{  // ↳ Prüft auch einen Bestand ohne identische Dateien.
            assert.match(await page.innerText('#count'),/^0 von /i);  // ↳ Erwartet eine leere Trefferliste.
            assert.match(await page.innerText('#list'),/Keine Datei gefunden/);  // ↳ Erwartet eine verständliche Rückmeldung.
        }  // ↳ Ende der Dublettenprüfung.
        await page.goto(address);  // ↳ Kehrt zum gespeicherten Zeilensprung zurück.
        await page.reload();  // ↳ Prüft die Wiederherstellung beim Öffnen.
        assert.equal(await page.inputValue('#jump'),'14');  // ↳ Bestätigt die in der Adresse bewahrte Zeile.
        assert.deepEqual(errors,[]);  // ↳ Erwartet fehlerfreien Offline-Betrieb.
        await page.close();  // ↳ Gibt die gelesenen Quelldaten vor dem nächsten Durchgang frei.
        console.log('OK Quellblick',width,height,'Dateifilter, Suche, Zeilen, gleiche Inhalte, lokaler Betrieb');  // ↳ Meldet die geprüfte Fenstergröße im Laufprotokoll.
    }  // ↳ Ende der drei Fenstergrößen.
} finally {  // ↳ Räumt auch nach einem fehlgeschlagenen Test auf.
    await browser.close();  // ↳ Beendet die Testinstanz ohne Aufnahme.
}  // ↳ Ende der Browserprobe.
