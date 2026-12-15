// Reihenfolge ist auch die Sortierung im Hofbuch. Preise immer ganze Münzen.
export const VERSION='0.1.1'
export const SCHEMA=3
export const CROPS={
 radish:{name:'Radieschen',latin:'Raphanus sativus',family:'Kreuzblütler',seed:4,base:11,days:2,yield:1,season:[0,2],note:'Schnell erntereif. Ideal, um eine Lücke im Beet zu füllen.'},
 carrot:{name:'Möhre',latin:'Daucus carota',family:'Doldenblütler',seed:7,base:18,days:3,yield:1,season:[0,2],note:'Wechsle nach der Ernte die Pflanzenfamilie für eine bessere Qualität.'},
 lettuce:{name:'Kopfsalat',latin:'Lactuca sativa',family:'Korbblütler',seed:6,base:14,days:2,yield:1,season:[0,3],note:'Bringt schon nach zwei versorgten Nächten frische Köpfe.'},
 tomato:{name:'Tomate',latin:'Solanum lycopersicum',family:'Nachtschattengewächse',seed:19,base:13,days:4,yield:2,regrow:2,cycles:3,season:[1],note:'Drei Ernten von derselben Pflanze. Zwischen den Ernten weitergießen.'},
 berry:{name:'Erdbeere',latin:'Fragaria × ananassa',family:'Rosengewächse',seed:15,base:16,days:3,yield:1,regrow:2,cycles:3,season:[0,1],note:'Die Staude trägt nach der ersten Ernte zweimal neue Früchte.'},
 pumpkin:{name:'Kürbis',latin:'Cucurbita pepo',family:'Kürbisgewächse',seed:21,base:54,days:5,yield:1,season:[2],note:'Braucht Geduld. Kompost lohnt sich bei großen Früchten besonders.'},
 lavender:{name:'Lavendel',latin:'Lavandula angustifolia',family:'Lippenblütler',seed:17,base:24,days:4,yield:1,regrow:2,cycles:2,season:[1,3],note:'Ein zweiter Schnitt ist nach zwei weiteren Wachstumsnächten möglich.'},
 sunflower:{name:'Sonnenblume',latin:'Helianthus annuus',family:'Korbblütler',seed:12,base:32,days:4,yield:1,season:[1,2],note:'Die großen Blüten locken Schmetterlinge an und schmücken den Hof.'}
}
// Wasser und Entzug je Wachstumsnacht, jeweils in Punkten.
export const DEMAND={
 radish:   {water:45,n:7,p:6,k:9},
 carrot:   {water:45,n:6,p:6,k:11},
 lettuce:  {water:55,n:13,p:5,k:7},
 tomato:   {water:60,n:10,p:6,k:13},
 berry:    {water:50,n:7,p:6,k:10},
 pumpkin:  {water:65,n:12,p:7,k:14},
 lavender: {water:35,n:5,p:4,k:5},
 sunflower:{water:50,n:9,p:7,k:10}
}
export const RECIPES={
 sauce:{name:'Tomatensoße',input:'tomato',ingredient:'Tomaten',count:3,cost:4,nights:1,base:56,season:[2,3]},
 jam:{name:'Erdbeerkonfitüre',input:'berry',ingredient:'Erdbeeren',count:2,cost:5,nights:2,base:58,season:[0,3]}
}
export const KITCHEN_SLOTS=3
export const GOODS={...CROPS,egg:{name:'Hühnerei',base:12,season:[0,3]},...RECIPES}
export const DECOR={
 flowers:{name:'Blumeninsel',cost:12,w:82,h:65},
 bench:{name:'Sitzbank',cost:36,w:93,h:72,solid:true},
 bush:{name:'Buchsbaum',cost:14,w:77,h:77,solid:true},
 lamp:{name:'Hoflaterne',cost:28,w:52,h:100},
 fence:{name:'Gartenzaun',cost:9,w:84,h:62,solid:true},
 stone:{name:'Trittsteine',cost:5,w:81,h:53},
 sprinkler:{name:'Regner',cost:125,w:58,h:69,info:'Bewässert Beete in einem Radius von 1,55 Feldern.'}
}
export const SUPPLIES={compost:{name:'Kompost',cost:3,info:'Verbessert die Qualität einer Pflanze bis zur nächsten Ernte.'},wheat:{name:'Hühnerfutter',cost:4,info:'Eine Portion versorgt beide Hennen für einen Tag.'}}
export const UPGRADES={bag:{name:'Größerer Rucksack',levels:[55,110,180],info:'Platz für 12 weitere Waren.'},house:{name:'Lagerausbau',levels:[95,175,280],info:'40 zusätzliche Plätze im Schuppen.'},water:{name:'Breite Brause',levels:[145],info:'Gießt auch die direkten Nachbarn.'},kitchen:{name:'Einkochküche',levels:[90],info:'Verarbeite Tomaten und Erdbeeren. Du erreichst die Küche über den Rucksack oder das Bauernhaus.'}}
export const SEASONS=['Frühling','Sommer','Herbst','Winter']
export const WEATHER={sun:'Sonnig',cloud:'Bewölkt',rain:'Regen',mist:'Morgennebel',snow:'Schnee'}
export const QUALITY=['B','A','Premium']
export const TOOLS=[
 ['hand','Hand','Gehen, ernten, jäten oder gießen'],
 ['hoe','Hacke','Wiese umgraben · Ziehen für Reihen · R dreht das Beet'],
 ['seed','Saatgut','Sorte wählen und ins freie Beet säen'],
 ['water','Gießen','Trockene Beete gießen · Ziehen für mehrere'],
 ['basket','Ernten','Reife Früchte pflücken · Ziehen für mehrere'],
 ['compost','Düngen','Einmal je Ernte für mehr Qualität'],
 ['build','Bauen','Garten gestalten · R dreht die Ausrichtung'],
 ['remove','Spaten','Leeres Beet oder Dekoration entfernen']
]
export const INTRO=[
 {id:'grow',name:'Die erste Ernte',goal:'Ernte eine reife Pflanze.',icon:'basket',stat:'harvests',need:1,reward:10},
 {id:'cultivate',name:'Frische Erde',goal:'Lege drei neue Beete an.',icon:'hoe',stat:'dug',need:3,reward:14},
 {id:'sow',name:'Ein grüner Anfang',goal:'Säe fünf Pflanzen aus.',icon:'seed',stat:'sown',need:5,reward:20},
 {id:'sell',name:'Markttag',goal:'Verkaufe acht Waren am Markt.',icon:'shop',stat:'sold',need:8,reward:25},
 {id:'chickens',name:'Frühstück im Grünen',goal:'Sammle vier Eier am Hühnerstall.',icon:'egg',stat:'eggs',need:4,reward:18},
 {id:'craft',name:'Ein Platz zum Bleiben',goal:'Stelle vier Gartenobjekte auf.',icon:'bench',stat:'built',need:4,reward:16},
 {id:'rich',name:'Über das Gartentor hinaus',goal:'Verdiene 1.000 Münzen am Markt.',icon:'coin',stat:'revenue',need:1000,reward:80}
]
export const CUSTOMERS=[
 ['Mila','Das Wiesencafé braucht Nachschub für die Wochenkarte.'],
 ['Johann','Für den Frühstückskorb der Mühle fehlt mir noch etwas.'],
 ['Lotte','Ich bestücke die Marktstände für unser Dorffest.'],
 ['Emil','Ein Gast im Gasthaus hat eine besondere Bitte.']
]
export const BUILDINGS={
 home:{name:'Bauernhaus',tab:'farm',rect:[195,89,618,326],door:[460,364]},
 shop:{name:'Dorfmarkt',tab:'buy',rect:[1038,117,1297,315],door:[1172,346]},
 house:{name:'Lagerschuppen',tab:'storage',rect:[1306,111,1518,303],door:[1342,334]},
 coop:{name:'Hühnerstall',tab:'coop',rect:[1157,555,1325,699],door:[1140,704]}
}
export const ANIMALS={hen:{name:'Greta',type:'Weißes Landhuhn',product:'egg'},brown:{name:'Rosi',type:'Braunes Landhuhn',product:'egg'}}
export const DEFAULTS={length:14,pace:1,auto:false,health:true,market:true,weeds:true,advisor:true,sfx:true,music:false,motion:true,nutrients:true,reserve:true}
