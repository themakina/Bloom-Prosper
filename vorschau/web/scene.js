import * as T from './three.module.js';  // ↳ Bindet * as T from './three.module.js'; ein.
const $ = (s) => document.querySelector(s),  // ↳ Setzt $ auf (s) => document.querySelector(s),
  clamp = (n, a, b) => Math.max(a, Math.min(n, b)),  // ↳ Setzt clamp auf (n, a, b) => Math.max(a…
  v3 = (x, y, z) => new T.Vector3(x, y, z);  // ↳ Setzt v3 auf (x, y, z) => new T.Vector3(x, y…
const touch = matchMedia('(pointer:coarse)').matches;  // ↳ Setzt touch auf matchMedia('(pointer:coarse)').mat…
const reduced = matchMedia('(prefers-reduced-motion: reduce)').matches;  // ↳ Setzt reduced auf matchMedia('(prefers-reduced-motio…
const near = (x, z, a, b) => Math.hypot(x - a, z - b);  // ↳ Setzt near auf (x, z, a, b) => Math.hypot(x - a…
function area(canvas) {  // ↳ Definiert die Funktion area
  const { width: w, height: h } = canvas.getBoundingClientRect(),  // ↳ Ergänzt area um const { width: w, height: h } =…
    p = $('#panel').getBoundingClientRect();  // ↳ Setzt p auf $('#panel').getBoundingClientRect(…
  const mobile = matchMedia('(max-width:720px) and (orientation:portrait)').matches;  // ↳ Setzt mobile auf matchMedia('(max-width:720px) and…
  return {  // ↳ Liefert {
    w,  // ↳ Ergänzt area um w,
    h,  // ↳ Ergänzt area um h,
    x: w - (mobile ? 0 : (p.width || 358) + 14),  // ↳ Legt den Eintrag x fest.
    y: h - (mobile ? (p.height || 230) + 70 : 0),  // ↳ Legt den Eintrag y fest.
  };  // ↳ Ende von area
}  // ↳ Ende von area
async function load(url, type) {  // ↳ Definiert die Funktion load
  const r = await fetch(url);  // ↳ Setzt r auf await fetch(url);
  if (!r.ok) throw Error('Fehlende Modelldaten ' + r.status);  // ↳ Prüft die Bedingung (!r.ok) throw Error('Fehlende Modelldaten ' +…
  if (type === 'json') return r.json();  // ↳ Prüft die Bedingung (type === 'json') return r.json();
  const a = await r.arrayBuffer();  // ↳ Setzt a auf await r.arrayBuffer();
  return new Uint8Array(a)[0] === 31  // ↳ Liefert new Uint8Array(a)[0] === 31
    ? new Response(new Blob([a]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer()  // ↳ Ergänzt load um ? new Response(new…
    : a;  // ↳ Ergänzt load um : a;
}  // ↳ Ende von load
export async function makeView(data, select, clickGround) {  // ↳ Definiert die Funktion makeView
  const canvas = $('#world');  // ↳ Setzt canvas auf $('#world');
  const gl = canvas.getContext('webgl2', {  // ↳ Setzt gl auf canvas.getContext('webgl2', {
    alpha: false,  // ↳ Legt den Eintrag alpha fest.
    antialias: true,  // ↳ Legt den Eintrag antialias fest.
    powerPreference: 'high-performance',  // ↳ Legt den Eintrag powerPreference fest.
  });  // ↳ Ende von load
  if (!gl) return floorPlan(canvas, data, select, clickGround);  // ↳ Prüft die Bedingung (!gl) return floorPlan(canvas, data, select…
  const [lib, buf] = await Promise.all([load('models.json', 'json'), load('world.bin')]);  // ↳ Ergänzt load um const [lib, buf] = await…
  const render = new T.WebGLRenderer({ canvas, context: gl, antialias: true });  // ↳ Setzt render auf new T.WebGLRenderer({ canvas…
  render.setPixelRatio(Math.min(window.devicePixelRatio, touch ? 1.3 : 1.55));  // ↳ Ruft render.setPixelRatio auf.
  render.shadowMap.enabled = true;  // ↳ Setzt render.shadowMap.enabled auf true;
  render.shadowMap.type = T.PCFShadowMap;  // ↳ Setzt render.shadowMap.type auf T.PCFShadowMap;
  const scene = new T.Scene(),  // ↳ Setzt scene auf new T.Scene(),
    camera = new T.PerspectiveCamera(42, 1, 0.09, 168);  // ↳ Setzt camera auf new T.PerspectiveCamera(42, 1…
  scene.background = new T.Color('#c7dded');  // ↳ Setzt scene.background auf new T.Color('#c7dded');
  scene.fog = new T.FogExp2('#c8dede', 0.014);  // ↳ Setzt scene.fog auf new T.FogExp2('#c8dede', 0.014);
  const sky = new T.HemisphereLight(0xfff9ea, 0xacc4b8, 1.73);  // ↳ Setzt sky auf new T.HemisphereLight(0xfff9ea…
  scene.add(sky);  // ↳ Ruft scene.add auf.
  const sun = new T.DirectionalLight(0xffe6bc, 2.24);  // ↳ Setzt sun auf new T.DirectionalLight(0xffe6bc…
  sun.castShadow = true;  // ↳ Setzt sun.castShadow auf true;
  Object.assign(sun.shadow.camera, { top: 16, bottom: -16, left: -16, right: 16, near: 1, far: 90 });  // ↳ Ruft Object.assign auf.
  sun.shadow.camera.updateProjectionMatrix();  // ↳ Ruft sun.shadow.camera.updateProjectionMatrix auf.
  sun.shadow.mapSize.setScalar(touch ? 1024 : 2048);  // ↳ Ruft sun.shadow.mapSize.setScalar auf.
  sun.shadow.bias = -0.00023;  // ↳ Setzt sun.shadow.bias auf -0.00023;
  sun.shadow.normalBias = 0.018;  // ↳ Setzt sun.shadow.normalBias auf 0.018;
  scene.add(sun, sun.target);  // ↳ Ruft scene.add auf.
  const flat = new T.MeshStandardMaterial({ color: 0x84a566, roughness: 0.98 });  // ↳ Setzt flat auf new T.MeshStandardMaterial({…
  const field = new T.Mesh(new T.PlaneGeometry(330, 330), flat);  // ↳ Setzt field auf new T.Mesh(new…
  field.rotation.x = -Math.PI / 2;  // ↳ Setzt field.rotation.x auf -Math.PI / 2;
  field.position.y = -0.09;  // ↳ Setzt field.position.y auf -0.09;
  field.receiveShadow = true;  // ↳ Setzt field.receiveShadow auf true;
  scene.add(field);  // ↳ Ruft scene.add auf.
  const cube = new T.BoxGeometry(1, 1, 1),  // ↳ Setzt cube auf new T.BoxGeometry(1, 1, 1),
    shades = new Map(),  // ↳ Setzt shades auf new Map(),
    assets = new Map();  // ↳ Setzt assets auf new Map();
  function box(pos, size, c, parent = scene) {  // ↳ Definiert die Funktion box
    if (!shades.has(c)) shades.set(c, new T.MeshStandardMaterial({ color: c, roughness: 0.89 }));  // ↳ Prüft die Bedingung (!shades.has(c)) shades.set(c, new…
    const m = new T.Mesh(cube, shades.get(c));  // ↳ Setzt m auf new T.Mesh(cube, shades.get(c));
    m.position.set(...pos);  // ↳ Ruft m.position.set auf.
    m.scale.set(...size);  // ↳ Ruft m.scale.set auf.
    m.castShadow = true;  // ↳ Setzt m.castShadow auf true;
    m.receiveShadow = true;  // ↳ Setzt m.receiveShadow auf true;
    parent.add(m);  // ↳ Ruft parent.add auf.
    return m;  // ↳ Liefert m
  }  // ↳ Ende von box
  const toLinear = Array.from(  // ↳ Setzt toLinear auf Array.from(
    { length: 256 },  // ↳ Ergänzt box um { length: 256 },
    (_, i) => new T.Color().setRGB(i / 255, 0, 0, T.SRGBColorSpace).r,  // ↳ Ergänzt box um (_, i) => new T.Color().setRGB(i /…
  );  // ↳ Ende von box
  function mesh(name) {  // ↳ Definiert die Funktion mesh
    if (assets.has(name)) return assets.get(name);  // ↳ Prüft die Bedingung (assets.has(name)) return assets.get(name);
    const models = (lib.parts[name] || []).map(({ offset, n, m, alpha, metal, rough }) => {  // ↳ Setzt models auf (lib.parts[name] || []).map(({…
      const g = new T.BufferGeometry();  // ↳ Setzt g auf new T.BufferGeometry();
      g.setAttribute('position', new T.BufferAttribute(new Float32Array(buf, offset, 3 * n), 3));  // ↳ Ruft g.setAttribute auf.
      const norm = new Int8Array(buf, offset + n * 12, n * 4),  // ↳ Setzt norm auf new Int8Array(buf, offset + n *…
        col = new Uint8Array(buf, offset + n * 16, n * 4);  // ↳ Setzt col auf new Uint8Array(buf, offset + n *…
      const ns = new Int8Array(n * 3),  // ↳ Setzt ns auf new Int8Array(n * 3),
        cs = new Float32Array(n * 3);  // ↳ Setzt cs auf new Float32Array(n * 3);
      for (let i = 0; i < n; ++i)  // ↳ Steuert die Schleife mit let i = 0; i < n; ++i)
        for (let k = 0; k < 3; ++k) {  // ↳ Steuert die Schleife mit let k = 0; k < 3; ++k)
          ns[i * 3 + k] = norm[i * 4 + k];  // ↳ Setzt ns[i * 3 + k] auf norm[i * 4 + k];
          cs[i * 3 + k] = toLinear[col[i * 4 + k]];  // ↳ Setzt cs[i * 3 + k] auf toLinear[col[i * 4 + k]];
        }  // ↳ Ende von mesh
      g.setAttribute('normal', new T.BufferAttribute(ns, 3, true));  // ↳ Ruft g.setAttribute auf.
      g.setAttribute('color', new T.BufferAttribute(cs, 3));  // ↳ Ruft g.setAttribute auf.
      g.setIndex(new T.BufferAttribute(new Uint32Array(buf, offset + n * 20, m), 1));  // ↳ Ruft g.setIndex auf.
      g.computeBoundingSphere();  // ↳ Ruft g.computeBoundingSphere auf.
      const mat = new T.MeshStandardMaterial({  // ↳ Setzt mat auf new T.MeshStandardMaterial({
        vertexColors: true,  // ↳ Legt den Eintrag vertexColors fest.
        metalness: Math.min(0.32, metal),  // ↳ Legt den Eintrag metalness fest.
        roughness: Math.max(0.35, rough),  // ↳ Legt den Eintrag roughness fest.
        side: T.DoubleSide,  // ↳ Legt den Eintrag side fest.
        transparent: alpha < 0.997,  // ↳ Legt den Eintrag transparent fest.
        opacity: alpha,  // ↳ Legt den Eintrag opacity fest.
        depthWrite: alpha > 0.99,  // ↳ Legt den Eintrag depthWrite fest.
      });  // ↳ Ende von mesh
      return { g, mat };  // ↳ Liefert { g, mat }
    });  // ↳ Ende von mesh
    assets.set(name, models);  // ↳ Ruft assets.set auf.
    return models;  // ↳ Liefert models
  }  // ↳ Ende von mesh
  function model(key, x = 0, y = 0, z = 0, parent = scene) {  // ↳ Definiert die Funktion model
    const node = new T.Group();  // ↳ Setzt node auf new T.Group();
    node.position.set(x, y, z);  // ↳ Ruft node.position.set auf.
    for (const { g, mat } of mesh(key)) {  // ↳ Steuert die Schleife mit const { g, mat } of mesh(key))
      const m = new T.Mesh(g, mat);  // ↳ Setzt m auf new T.Mesh(g, mat);
      m.castShadow = !mat.transparent;  // ↳ Setzt m.castShadow auf !mat.transparent;
      m.receiveShadow = true;  // ↳ Setzt m.receiveShadow auf true;
      node.add(m);  // ↳ Ruft node.add auf.
    }  // ↳ Ende von model
    parent.add(node);  // ↳ Ruft parent.add auf.
    return node;  // ↳ Liefert node
  }  // ↳ Ende von model
  const base = model('base'),  // ↳ Setzt base auf model('base'),
    rack = model('bay'),  // ↳ Setzt rack auf model('bay'),
    roof = model('roof'),  // ↳ Setzt roof auf model('roof'),
    doors = [model('door'), model('door')],  // ↳ Setzt doors auf [model('door'), model('door')],
    gate = model('gate', 43.87, 0.9, 9.46);  // ↳ Setzt gate auf model('gate', 43.87, 0.9, 9.46);
  model('cart1', 44.5, 0.02, -0.49);  // ↳ Ruft model auf.
  const distant = [];  // ↳ Setzt distant auf [];
  for (const a of lib.scenery) {  // ↳ Steuert die Schleife mit const a of lib.scenery)
    if (a.key === 'vpath0') {  // ↳ Prüft die Bedingung (a.key === 'vpath0')
      box([a.x, -0.045, a.z], [a.width, 0.09, a.depth], 0xc7b99b);  // ↳ Ruft box auf.
      continue;  // ↳ Springt zum nächsten Durchlauf.
    }  // ↳ Ende von model
    for (let i = 0; lib.parts[a.key + '-' + i]; i++) {  // ↳ Steuert die Schleife mit let i = 0; lib.parts[a.key + '-' + i]; i++)
      const el = model(a.key + '-' + i, a.x, 0, a.z);  // ↳ Setzt el auf model(a.key + '-' + i, a.x, 0…
      el.rotation.y = a.rotation;  // ↳ Setzt el.rotation.y auf a.rotation;
      distant.push({ el, dist: a.key.startsWith('vwood') ? 31 : 53 });  // ↳ Ruft distant.push auf.
    }  // ↳ Ende von model
  }  // ↳ Ende von model
  const floor = box([0, -0.077, 0], [24, 0.038, 24], 0x8eae65);  // ↳ Setzt floor auf box([0, -0.077, 0], [24, 0.038…
  floor.receiveShadow = true;  // ↳ Setzt floor.receiveShadow auf true;
  // A flecked field outside the game buildings. Never used for collision.
  let rng = 74;  // ↳ Setzt rng auf 74;
  const rand = () => (rng = (Math.imul(rng, 1664525) + 1013904223) >>> 0) / 4294967296;  // ↳ Setzt rand auf () => (rng = (Math.imul(rng…
  const grass = new T.InstancedMesh(new T.ConeGeometry(0.055, 0.175, 4), new T.MeshLambertMaterial(), 4100);  // ↳ Setzt grass auf new T.InstancedMesh(new…
  const d = new T.Object3D();  // ↳ Setzt d auf new T.Object3D();
  for (let i = 0; i < 4100; i++) {  // ↳ Steuert die Schleife mit let i = 0; i < 4100; i++)
    const x = rand() * 112 - 42,  // ↳ Setzt x auf rand() * 112 - 42,
      z = rand() * 101 - 55;  // ↳ Setzt z auf rand() * 101 - 55;
    if (x > 35 && x < 65 && z > -45 && z < 14) {  // ↳ Prüft die Bedingung (x > 35 && x < 65 && z > -45 && z < 14)
      --i;  // ↳ Ergänzt model um --i;
      continue;  // ↳ Springt zum nächsten Durchlauf.
    }  // ↳ Ende von model
    d.position.set(x, -0.027, z);  // ↳ Ruft d.position.set auf.
    d.rotation.set(0, rand() * 3, 0.23);  // ↳ Ruft d.rotation.set auf.
    d.scale.setScalar(0.45 + rand());  // ↳ Ruft d.scale.setScalar auf.
    d.updateMatrix();  // ↳ Ruft d.updateMatrix auf.
    grass.setMatrixAt(i, d.matrix);  // ↳ Ruft grass.setMatrixAt auf.
    grass.setColorAt(i, new T.Color().setHSL(0.18 + rand() * 0.07, 0.39, 0.33 + rand() * 0.15));  // ↳ Ruft grass.setColorAt auf.
  }  // ↳ Ende von model
  scene.add(grass);  // ↳ Ruft scene.add auf.
  // Product geometry and slot positions come from the same shelf plan as CentreView.
  const display = data.goods.map((p) => {  // ↳ Setzt display auf data.goods.map((p) => {
    const n = Math.min(24, p.shelf),  // ↳ Setzt n auf Math.min(24, p.shelf),
      group = new T.Group();  // ↳ Setzt group auf new T.Group();
    group.position.set(p.x, 0, p.z);  // ↳ Ruft group.position.set auf.
    scene.add(group);  // ↳ Ruft scene.add auf.
    for (const { g, mat } of mesh('p' + p.key)) {  // ↳ Steuert die Schleife mit const { g, mat } of mesh('p' + p.key))
      const row = new T.InstancedMesh(g, mat, n);  // ↳ Setzt row auf new T.InstancedMesh(g, mat, n);
      row.receiveShadow = true;  // ↳ Setzt row.receiveShadow auf true;
      for (let i = 0; i < n; i++) {  // ↳ Steuert die Schleife mit let i = 0; i < n; i++)
        if (p.tub) d.position.set(0.258 + (i % 2) * 0.477, 0.186, 0.348 + Math.floor(i / 2) * 0.332);  // ↳ Prüft die Bedingung (p.tub) d.position.set(0.258 + (i % 2) * 0.477…
        else  // ↳ Ergänzt model um else
          d.position.set(  // ↳ Ruft d.position.set auf.
            0.157 + (i % 4) * 0.228,  // ↳ Ergänzt model um 0.157 + (i % 4) * 0.228,
            0.186 + (i % 3) * 0.445,  // ↳ Ergänzt model um 0.186 + (i % 3) * 0.445,
            0.293 + Math.floor(i / 12) * 0.328,  // ↳ Ergänzt model um 0.293 + Math.floor(i / 12) * 0.328,
          );  // ↳ Ende von model
        d.scale.setScalar(1);  // ↳ Ruft d.scale.setScalar auf.
        d.rotation.set(0, 0, 0);  // ↳ Ruft d.rotation.set auf.
        d.updateMatrix();  // ↳ Ruft d.updateMatrix auf.
        row.setMatrixAt(i, d.matrix);  // ↳ Ruft row.setMatrixAt auf.
      }  // ↳ Ende von model
      group.add(row);  // ↳ Ruft group.add auf.
    }  // ↳ Ende von model
    return { group, p, bounds: new T.Box3(v3(p.x, 0, p.z), v3(p.x + 1, 1.69, p.z + 1)) };  // ↳ Liefert { group, p, bounds: new T.Box3(v3(p.x, 0, p.z)…
  });  // ↳ Ende von model
  const person = new T.Group();  // ↳ Setzt person auf new T.Group();
  scene.add(person);  // ↳ Ruft scene.add auf.
  const pieces = lib.motion.idle[0].map((_, i) => model('body' + i, 0, 0, 0, person));  // ↳ Setzt pieces auf lib.motion.idle[0].map((_, i) =>…
  const movingFrame = new T.Group(),  // ↳ Setzt movingFrame auf new T.Group(),
    packages = new T.Group(),  // ↳ Setzt packages auf new T.Group(),
    cargo = new T.Group();  // ↳ Setzt cargo auf new T.Group();
  person.add(movingFrame, cargo);  // ↳ Ruft person.add auf.
  scene.add(packages);  // ↳ Ruft scene.add auf.
  const glow = new T.Mesh(  // ↳ Setzt glow auf new T.Mesh(
    new T.RingGeometry(0.414, 0.476, 56),  // ↳ Ergänzt model um new T.RingGeometry(0.414, 0.476…
    new T.MeshBasicMaterial({ color: 0xffe395, side: T.DoubleSide }),  // ↳ Ergänzt model um new T.MeshBasicMaterial({ color:…
  );  // ↳ Ende von model
  glow.rotation.x = -Math.PI / 2;  // ↳ Setzt glow.rotation.x auf -Math.PI / 2;
  glow.position.y = 0.045;  // ↳ Setzt glow.position.y auf 0.045;
  person.add(glow);  // ↳ Ruft person.add auf.
  const halo = new T.LineSegments(  // ↳ Setzt halo auf new T.LineSegments(
    new T.EdgesGeometry(new T.BoxGeometry(1.03, 1.73, 1.03)),  // ↳ Ergänzt model um new T.EdgesGeometry(new…
    new T.LineBasicMaterial({ color: 0xffefa4 }),  // ↳ Ergänzt model um new T.LineBasicMaterial({ color:…
  );  // ↳ Ende von model
  const pane = new T.Mesh(  // ↳ Setzt pane auf new T.Mesh(
    cube,  // ↳ Ergänzt model um cube,
    new T.MeshBasicMaterial({  // ↳ Ergänzt model um new T.MeshBasicMaterial({
      color: 0xffcb43,  // ↳ Legt den Eintrag color fest.
      opacity: 0.18,  // ↳ Legt den Eintrag opacity fest.
      transparent: true,  // ↳ Legt den Eintrag transparent fest.
      depthWrite: false,  // ↳ Legt den Eintrag depthWrite fest.
      blending: T.AdditiveBlending,  // ↳ Legt den Eintrag blending fest.
    }),  // ↳ Ende von model
  );  // ↳ Ende von model
  pane.scale.set(1.025, 1.72, 1.025);  // ↳ Ruft pane.scale.set auf.
  halo.add(pane);  // ↳ Ruft halo.add auf.
  scene.add(halo);  // ↳ Ruft scene.add auf.
  const bed = new T.Group();  // ↳ Setzt bed auf new T.Group();
  scene.add(bed);  // ↳ Ruft scene.add auf.
  const dots = new T.InstancedMesh(  // ↳ Setzt dots auf new T.InstancedMesh(
    new T.CylinderGeometry(0.085, 0.085, 0.014, 10),  // ↳ Ergänzt model um new T.CylinderGeometry(0.085…
    new T.MeshBasicMaterial({ color: 0xf9bd57 }),  // ↳ Ergänzt model um new T.MeshBasicMaterial({ color:…
    400,  // ↳ Ergänzt model um 400,
  );  // ↳ Ende von model
  dots.frustumCulled = false;  // ↳ Setzt dots.frustumCulled auf false;
  dots.count = 0;  // ↳ Setzt dots.count auf 0;
  scene.add(dots);  // ↳ Ruft scene.add auf.
  let x = 47.8,  // ↳ Setzt x auf 47.8,
    z = -1.85,  // ↳ Setzt z auf -1.85,
    distance = 11.6,  // ↳ Setzt distance auf 11.6,
    yaw = -0.48,  // ↳ Setzt yaw auf -0.48,
    pitch = 0.71,  // ↳ Setzt pitch auf 0.71,
    aimX = x,  // ↳ Setzt aimX auf x,
    aimZ = z,  // ↳ Setzt aimZ auf z,
    zoom = distance,  // ↳ Setzt zoom auf distance,
    az = yaw,  // ↳ Setzt az auf yaw,
    elev = pitch,  // ↳ Setzt elev auf pitch,
    track = false,  // ↳ Setzt track auf false,
    showRoof = false;  // ↳ Setzt showRoof auf false;
  let lastArea = '',  // ↳ Setzt lastArea auf '',
    lastAct = '',  // ↳ Setzt lastAct auf '',
    t = 0,  // ↳ Setzt t auf 0,
    poseT = 0,  // ↳ Setzt poseT auf 0,
    moveYaw = 1.3,  // ↳ Setzt moveYaw auf 1.3,
    sliding = 0,  // ↳ Setzt sliding auf 0,
    selected = '',  // ↳ Setzt selected auf '',
    state = null,  // ↳ Setzt state auf null,
    orderAtDock = 0,  // ↳ Setzt orderAtDock auf 0,
    cartKey = '',  // ↳ Setzt cartKey auf '',
    lastPack = '',  // ↳ Setzt lastPack auf '',
    lastLoad = '';  // ↳ Setzt lastLoad auf '';
  const direction = new T.Quaternion(),  // ↳ Setzt direction auf new T.Quaternion(),
    dragStart = new Map(),  // ↳ Setzt dragStart auf new Map(),
    ray = new T.Raycaster(),  // ↳ Setzt ray auf new T.Raycaster(),
    plane = new T.Plane(v3(0, 1, 0), 0);  // ↳ Setzt plane auf new T.Plane(v3(0, 1, 0), 0);
  const from = v3(0, 0, 0),  // ↳ Setzt from auf v3(0, 0, 0),
    tmp = v3(0, 0, 0);  // ↳ Setzt tmp auf v3(0, 0, 0);
  function focus(a, b, r = 10, follow = false, ext = false) {  // ↳ Definiert die Funktion focus
    aimX = a;  // ↳ Setzt aimX auf a;
    aimZ = b;  // ↳ Setzt aimZ auf b;
    zoom = r;  // ↳ Setzt zoom auf r;
    track = follow;  // ↳ Setzt track auf follow;
    showRoof = ext;  // ↳ Setzt showRoof auf ext;
    if (ext) {  // ↳ Prüft die Bedingung (ext)
      az = -1.32;  // ↳ Setzt az auf -1.32;
      elev = 0.44;  // ↳ Setzt elev auf 0.44;
    } else if (r >= 20) {  // ↳ Wechselt zum Alternativzweig.
      az = 0;  // ↳ Setzt az auf 0;
      elev = 1.12;  // ↳ Setzt elev auf 1.12;
    } else {  // ↳ Wechselt zum Alternativzweig.
      az = -0.42;  // ↳ Setzt az auf -0.42;
      elev = 0.69;  // ↳ Setzt elev auf 0.69;
    }  // ↳ Ende von focus
  }  // ↳ Ende von focus
  const resize = () => {  // ↳ Setzt resize auf () => {
    const a = area(canvas),  // ↳ Setzt a auf area(canvas),
      tag = [a.w, a.h, a.x, a.y].join('/');  // ↳ Setzt tag auf [a.w, a.h, a.x, a.y].join('/');
    if (tag === lastArea) return;  // ↳ Prüft die Bedingung (tag === lastArea) return;
    lastArea = tag;  // ↳ Setzt lastArea auf tag;
    render.setSize(a.w, a.h, false);  // ↳ Ruft render.setSize auf.
    camera.setViewOffset(a.w, a.h, Math.round((a.w - a.x) / 2), Math.round((a.h - a.y) / 2), a.w, a.h);  // ↳ Ruft camera.setViewOffset auf.
  };  // ↳ Ende von focus
  const observe = new ResizeObserver(resize);  // ↳ Setzt observe auf new ResizeObserver(resize);
  observe.observe($('#panel'));  // ↳ Ruft observe.observe auf.
  observe.observe(canvas);  // ↳ Ruft observe.observe auf.
  resize();  // ↳ Ruft resize auf.
  function project(a, y, b) {  // ↳ Definiert die Funktion project
    tmp.set(a, y, b).project(camera);  // ↳ Ruft tmp.set auf.
    return [  // ↳ Liefert [
      ((tmp.x + 1) * canvas.clientWidth) / 2,  // ↳ Ergänzt project um ((tmp.x + 1) * canvas.clientWidth)…
      ((1 - tmp.y) * canvas.clientHeight) / 2,  // ↳ Ergänzt project um ((1 - tmp.y) * canvas.clientHeight)…
      tmp.z > 1 || tmp.z < 0,  // ↳ Ergänzt project um tmp.z > 1 || tmp.z < 0,
    ];  // ↳ Ende von project
  }  // ↳ Ende von project
  function pick(e) {  // ↳ Definiert die Funktion pick
    let r = canvas.getBoundingClientRect();  // ↳ Setzt r auf canvas.getBoundingClientRect();
    ray.setFromCamera(  // ↳ Ruft ray.setFromCamera auf.
      new T.Vector2(((e.clientX - r.left) / r.width) * 2 - 1, 1 - (2 * (e.clientY - r.top)) / r.height),  // ↳ Ergänzt pick um new T.Vector2(((e.clientX - r.left)…
      camera,  // ↳ Ergänzt pick um camera,
    );  // ↳ Ende von pick
    let best = Infinity,  // ↳ Setzt best auf Infinity,
      item;  // ↳ Ergänzt pick um item;
    if (!showRoof)  // ↳ Prüft die Bedingung (!showRoof)
      for (const h of display)  // ↳ Steuert die Schleife mit const h of display)
        if (ray.ray.intersectBox(h.bounds, tmp)) {  // ↳ Prüft die Bedingung (ray.ray.intersectBox(h.bounds, tmp))
          let dst = tmp.distanceTo(ray.ray.origin);  // ↳ Setzt dst auf tmp.distanceTo(ray.ray.origin);
          if (dst < best) {  // ↳ Prüft die Bedingung (dst < best)
            best = dst;  // ↳ Setzt best auf dst;
            item = h.p;  // ↳ Setzt item auf h.p;
          }  // ↳ Ende von pick
        }  // ↳ Ende von pick
    if (item) {  // ↳ Prüft die Bedingung (item)
      select(item.key);  // ↳ Ruft select auf.
      return;  // ↳ Beendet den Aufruf.
    }  // ↳ Ende von pick
    if (ray.ray.intersectPlane(plane, from)) clickGround(Math.floor(from.x), Math.floor(from.z));  // ↳ Prüft die Bedingung (ray.ray.intersectPlane(plane, from))…
  }  // ↳ Ende von pick
  let moved = 0,  // ↳ Setzt moved auf 0,
    gap = 0;  // ↳ Setzt gap auf 0;
  canvas.addEventListener('contextmenu', (e) => e.preventDefault());  // ↳ Ruft canvas.addEventListener auf.
  canvas.addEventListener('pointerdown', (e) => {  // ↳ Ruft canvas.addEventListener auf.
    canvas.setPointerCapture(e.pointerId);  // ↳ Ruft canvas.setPointerCapture auf.
    dragStart.set(e.pointerId, [e.clientX, e.clientY]);  // ↳ Ruft dragStart.set auf.
    moved = 0;  // ↳ Setzt moved auf 0;
    gap = 0;  // ↳ Setzt gap auf 0;
  });  // ↳ Ende von pick
  canvas.addEventListener('pointermove', (e) => {  // ↳ Ruft canvas.addEventListener auf.
    if (!dragStart.has(e.pointerId)) return;  // ↳ Prüft die Bedingung (!dragStart.has(e.pointerId)) return;
    let [a, b] = dragStart.get(e.pointerId),  // ↳ Ergänzt pick um let [a, b] =…
      dx = e.clientX - a,  // ↳ Setzt dx auf e.clientX - a,
      dy = e.clientY - b;  // ↳ Setzt dy auf e.clientY - b;
    dragStart.set(e.pointerId, [e.clientX, e.clientY]);  // ↳ Ruft dragStart.set auf.
    moved += Math.abs(dx) + Math.abs(dy);  // ↳ Aktualisiert moved über += mit Math.abs(dx) + Math.abs(dy);
    if (dragStart.size > 1) {  // ↳ Prüft die Bedingung (dragStart.size > 1)
      let [u, v] = [...dragStart.values()],  // ↳ Ergänzt pick um let [u, v] =…
        newGap = near(...u, ...v);  // ↳ Setzt newGap auf near(...u, ...v);
      if (gap > 0 && newGap > 1) zoom = clamp((zoom * gap) / newGap, 4, 50);  // ↳ Prüft die Bedingung (gap > 0 && newGap > 1) zoom = clamp((zoom *…
      gap = newGap;  // ↳ Setzt gap auf newGap;
      moved = 99;  // ↳ Setzt moved auf 99;
      return;  // ↳ Beendet den Aufruf.
    }  // ↳ Ende von pick
    if (moved < 4) return;  // ↳ Prüft die Bedingung (moved < 4) return;
    track = false;  // ↳ Setzt track auf false;
    if (e.buttons === 2 || e.shiftKey) {  // ↳ Prüft die Bedingung (e.buttons === 2 || e.shiftKey)
      az -= dx * 0.009;  // ↳ Aktualisiert az über -= mit dx * 0.009;
      elev = clamp(elev + dy * 0.009, 0.23, 1.44);  // ↳ Setzt elev auf clamp(elev + dy * 0.009, 0.23…
    } else {  // ↳ Wechselt zum Alternativzweig.
      let scale = (distance * 0.85) / canvas.clientHeight;  // ↳ Setzt scale auf (distance * 0.85) /…
      aimX = clamp(aimX - (Math.cos(yaw) * dx + Math.sin(yaw) * dy) * scale, -35, 63);  // ↳ Setzt aimX auf clamp(aimX - (Math.cos(yaw) * dx…
      aimZ = clamp(aimZ + (Math.sin(yaw) * dx - Math.cos(yaw) * dy) * scale, -44, 34);  // ↳ Setzt aimZ auf clamp(aimZ + (Math.sin(yaw) * dx…
    }  // ↳ Ende von pick
  });  // ↳ Ende von pick
  canvas.addEventListener('pointerup', (e) => {  // ↳ Ruft canvas.addEventListener auf.
    dragStart.delete(e.pointerId);  // ↳ Ruft dragStart.delete auf.
    if (moved < 5 && e.button === 0) pick(e);  // ↳ Prüft die Bedingung (moved < 5 && e.button === 0) pick(e);
  });  // ↳ Ende von pick
  canvas.addEventListener('pointercancel', (e) => dragStart.delete(e.pointerId));  // ↳ Ruft canvas.addEventListener auf.
  canvas.addEventListener(  // ↳ Ruft canvas.addEventListener auf.
    'wheel',  // ↳ Ergänzt pick um 'wheel',
    (e) => {  // ↳ Ergänzt pick um (e) => {
      e.preventDefault();  // ↳ Ruft e.preventDefault auf.
      let amount = clamp(e.deltaY, -150, 150);  // ↳ Setzt amount auf clamp(e.deltaY, -150, 150);
      if (e.shiftKey) az += amount * 0.004;  // ↳ Prüft die Bedingung (e.shiftKey) az += amount * 0.004;
      else if (e.altKey) elev = clamp(elev + amount * 0.004, 0.23, 1.44);  // ↳ Prüft die Bedingung (e.altKey) elev = clamp(elev + amount * 0.004…
      else zoom = clamp(zoom * Math.exp(amount * (e.ctrlKey ? 0.008 : 0.0019)), 4, 50);  // ↳ Verarbeitet den übrigen Fall.
    },  // ↳ Ende von pick
    { passive: false },  // ↳ Ergänzt pick um { passive: false },
  );  // ↳ Ende von pick
  function stack(parent, lines, start, cols, rows, scale, limit) {  // ↳ Definiert die Funktion stack
    let i = 0;  // ↳ Setzt i auf 0;
    for (let l of lines)  // ↳ Steuert die Schleife mit let l of lines)
      for (let n = 0; n < l.units && i < limit; n++, i++) {  // ↳ Steuert die Schleife mit let n = 0; n < l.units && i < limit; n++, i++)
        let [x, y, z] = start;  // ↳ Ergänzt stack um let [x, y, z] = start;
        model(  // ↳ Ruft model auf.
          'p' + l.key,  // ↳ Ergänzt stack um 'p' + l.key,
          x + (i % cols) * 0.232 * scale,  // ↳ Ergänzt stack um x + (i % cols) * 0.232 * scale,
          y + Math.floor(i / cols / rows) * 0.287 * scale,  // ↳ Ergänzt stack um y + Math.floor(i / cols / rows) *…
          z + (Math.floor(i / cols) % rows) * 0.31 * scale,  // ↳ Ergänzt stack um z + (Math.floor(i / cols) % rows) *…
          parent,  // ↳ Ergänzt stack um parent,
        ).scale.setScalar(scale);  // ↳ Ergänzt stack um ).scale.setScalar(scale);
      }  // ↳ Ende von stack
  }  // ↳ Ende von stack
  function update(s, key, path = []) {  // ↳ Definiert die Funktion update
    state = s;  // ↳ Setzt state auf s;
    selected = key;  // ↳ Setzt selected auf key;
    for (let i = 0; i < display.length; i++) {  // ↳ Steuert die Schleife mit let i = 0; i < display.length; i++)
      let { group, p } = display[i];  // ↳ Ergänzt update um let { group, p } = display[i];
      for (let m of group.children) m.count = Math.min(24, p.shelf, s.stock[i][0]);  // ↳ Steuert die Schleife mit let m of group.children) m.count = Math.min(24…
      if (p.key === key) halo.position.set(p.x + 0.5, 0.89, p.z + 0.5);  // ↳ Prüft die Bedingung (p.key === key) halo.position.set(p.x + 0.5…
    }  // ↳ Ende von update
    let ck = JSON.stringify([s.cart, s.checkout.lines]);  // ↳ Setzt ck auf JSON.stringify([s.cart…
    if (ck !== cartKey) {  // ↳ Prüft die Bedingung (ck !== cartKey)
      cartKey = ck;  // ↳ Setzt cartKey auf ck;
      movingFrame.clear();  // ↳ Ruft movingFrame.clear auf.
      if (s.cart >= 0) {  // ↳ Prüft die Bedingung (s.cart >= 0)
        const hand = s.cart === 0;  // ↳ Setzt hand auf s.cart === 0;
        model('cart' + s.cart, 0, 0, 0, movingFrame);  // ↳ Ruft model auf.
        movingFrame.position.set(...(hand ? [0.395, 0.48, 0.12] : [0, 0.026, 0.665]));  // ↳ Ruft movingFrame.position.set auf.
        stack(  // ↳ Ruft stack auf.
          movingFrame,  // ↳ Ergänzt update um movingFrame,
          s.checkout.lines,  // ↳ Ergänzt update um s.checkout.lines,
          hand ? [-0.115, 0.047, -0.061] : [-0.165, 0.238, -0.15],  // ↳ Ergänzt update um hand ? [-0.115, 0.047, -0.061] :…
          3,  // ↳ Ergänzt update um 3,
          hand ? 2 : 3,  // ↳ Ergänzt update um hand ? 2 : 3,
          hand ? 0.43 : 0.63,  // ↳ Ergänzt update um hand ? 0.43 : 0.63,
          18,  // ↳ Ergänzt update um 18,
        );  // ↳ Ende von update
      }  // ↳ Ende von update
    }  // ↳ Ende von update
    const o = s.order;  // ↳ Setzt o auf s.order;
    orderAtDock = o ? o.total - o.delivered - o.onBoard : 0;  // ↳ Setzt orderAtDock auf o ? o.total - o.delivered -…
    let sig = JSON.stringify(o);  // ↳ Setzt sig auf JSON.stringify(o);
    if (sig !== lastPack) {  // ↳ Prüft die Bedingung (sig !== lastPack)
      lastPack = sig;  // ↳ Setzt lastPack auf sig;
      packages.clear();  // ↳ Ruft packages.clear auf.
      cargo.clear();  // ↳ Ruft cargo.clear auf.
      if (o) {  // ↳ Prüft die Bedingung (o)
        const lines = o.lines.flatMap((l) =>  // ↳ Setzt lines auf o.lines.flatMap((l) =>
          Array.from({ length: Math.min(500, l.units) }, () => ({ key: l.key, units: 1 })),  // ↳ Ruft Array.from auf.
        );  // ↳ Ende von update
        stack(packages, lines.slice(o.delivered + o.onBoard), [43.24, 0.904, 8.32], 3, 8, 1, 72);  // ↳ Ruft stack auf.
        if (!o.courier)  // ↳ Prüft die Bedingung (!o.courier)
          stack(  // ↳ Ruft stack auf.
            cargo,  // ↳ Ergänzt update um cargo,
            lines.slice(o.delivered, o.delivered + o.onBoard),  // ↳ Ruft lines.slice auf.
            [-0.08, 0.84, 0.29],  // ↳ Ergänzt update um [-0.08, 0.84, 0.29],
            2,  // ↳ Ergänzt update um 2,
            1,  // ↳ Ergänzt update um 1,
            0.78,  // ↳ Ergänzt update um 0.78,
            6,  // ↳ Ergänzt update um 6,
          );  // ↳ Ende von update
      }  // ↳ Ende von update
    }  // ↳ Ende von update
    const signature = JSON.stringify(s.bed);  // ↳ Setzt signature auf JSON.stringify(s.bed);
    if (signature !== lastLoad) {  // ↳ Prüft die Bedingung (signature !== lastLoad)
      lastLoad = signature;  // ↳ Setzt lastLoad auf signature;
      bed.clear();  // ↳ Ruft bed.clear auf.
      if (s.bed) {  // ↳ Prüft die Bedingung (s.bed)
        box([1, 0.024, 1], [2, 0.091, 2], s.bed.moisture > 0 ? 0x62402c : 0x8a5335, bed);  // ↳ Ruft box auf.
        for (let i = 0; i < 7; i++)  // ↳ Steuert die Schleife mit let i = 0; i < 7; i++)
          box([0.16 + i * 0.277, 0.075, 1], [0.18, 0.042, 1.92], s.bed.feed ? 0x5b4129 : 0x74452e, bed);  // ↳ Ruft box auf.
        if (s.bed.crop) {  // ↳ Prüft die Bedingung (s.bed.crop)
          box([0.16, 0.28, 0.16], [0.029, 0.54, 0.035], 0xb18a51, bed);  // ↳ Ruft box auf.
          box([0.16, 0.48, 0.16], [0.29, 0.21, 0.035], 0xf5dfaa, bed);  // ↳ Ruft box auf.
        }  // ↳ Ende von update
      }  // ↳ Ende von update
    }  // ↳ Ende von update
    dots.count = Math.min(400, path.length);  // ↳ Setzt dots.count auf Math.min(400, path.length);
    for (let i = 0; i < dots.count; i++) {  // ↳ Steuert die Schleife mit let i = 0; i < dots.count; i++)
      d.scale.setScalar(1);  // ↳ Ruft d.scale.setScalar auf.
      d.position.set(path[i][0] + 0.5, 0.054, path[i][1] + 0.5);  // ↳ Ruft d.position.set auf.
      d.updateMatrix();  // ↳ Ruft d.updateMatrix auf.
      dots.setMatrixAt(i, d.matrix);  // ↳ Ruft dots.setMatrixAt auf.
    }  // ↳ Ende von update
    dots.instanceMatrix.needsUpdate = true;  // ↳ Setzt dots.instanceMatrix.needsUpdate auf true;
  }  // ↳ Ende von update
  function draw(f, dt) {  // ↳ Definiert die Funktion draw
    t += dt;  // ↳ Aktualisiert t über += mit dt;
    const k = reduced ? 1 : 1 - Math.exp(-dt * 7.7);  // ↳ Setzt k auf reduced ? 1 : 1 - Math.exp(-dt *…
    if (track) {  // ↳ Prüft die Bedingung (track)
      aimX = f.x;  // ↳ Setzt aimX auf f.x;
      aimZ = f.z;  // ↳ Setzt aimZ auf f.z;
      showRoof = false;  // ↳ Setzt showRoof auf false;
    }  // ↳ Ende von draw
    x += (aimX - x) * k;  // ↳ Aktualisiert x über += mit (aimX - x) * k;
    z += (aimZ - z) * k;  // ↳ Aktualisiert z über += mit (aimZ - z) * k;
    distance += (zoom - distance) * k;  // ↳ Aktualisiert distance über += mit (zoom - distance) * k;
    pitch += (elev - pitch) * k;  // ↳ Aktualisiert pitch über += mit (elev - pitch) * k;
    yaw += (az - yaw) * k;  // ↳ Aktualisiert yaw über += mit (az - yaw) * k;
    camera.position.set(  // ↳ Ruft camera.position.set auf.
      x + Math.sin(yaw) * distance * Math.cos(pitch),  // ↳ Ergänzt draw um x + Math.sin(yaw) * distance *…
      0.79 + Math.sin(pitch) * distance,  // ↳ Ergänzt draw um 0.79 + Math.sin(pitch) * distance,
      z + Math.cos(yaw) * distance * Math.cos(pitch),  // ↳ Ergänzt draw um z + Math.cos(yaw) * distance *…
    );  // ↳ Ende von draw
    camera.lookAt(x, 0.79, z);  // ↳ Ruft camera.lookAt auf.
    camera.updateMatrixWorld();  // ↳ Ruft camera.updateMatrixWorld auf.
    sun.position.set(x - 14, 24, z + 11);  // ↳ Ruft sun.position.set auf.
    sun.target.position.set(x, 0, z);  // ↳ Ruft sun.target.position.set auf.
    const isShop = x > 24 && z < 27;  // ↳ Setzt isShop auf x > 24 && z < 27;
    roof.visible = isShop && showRoof;  // ↳ Setzt roof.visible auf isShop && showRoof;
    halo.visible = !!selected && !showRoof;  // ↳ Setzt halo.visible auf !!selected && !showRoof;
    for (const a of distant)  // ↳ Steuert die Schleife mit const a of distant)
      a.el.visible = near(x, z, a.el.position.x, a.el.position.z) < a.dist + distance * 0.65;  // ↳ Setzt a.el.visible auf near(x, z, a.el.position.x…
    for (const { group, p } of display) {  // ↳ Steuert die Schleife mit const { group, p } of display)
      const range = near(p.x + 0.5, p.z + 0.5, x, z);  // ↳ Setzt range auf near(p.x + 0.5, p.z + 0.5, x, z);
      group.visible = (!showRoof || p.z < -12) && range < Math.max(14, distance * 0.79 + 4);  // ↳ Setzt group.visible auf (!showRoof || p.z < -12) && range…
      if (group.visible) for (const el of group.children) el.castShadow = range < 7;  // ↳ Prüft die Bedingung (group.visible) for (const el of…
    }  // ↳ Ende von draw
    const slide = Math.abs(f.x - 43.5) < 2.57 && Math.abs(f.z - 2) < 1.76 ? 1 : 0;  // ↳ Setzt slide auf Math.abs(f.x - 43.5) < 2.57 &&…
    sliding += (slide - sliding) * k;  // ↳ Aktualisiert sliding über += mit (slide - sliding) * k;
    for (let i = 0; i < 2; i++) doors[i].position.set(43.5, 0, 2 + (i ? 1 : -1) * (0.5 + 0.958 * sliding));  // ↳ Steuert die Schleife mit let i = 0; i < 2; i++)…
    gate.position.y += ((orderAtDock ? 1.99 : 0.9) - gate.position.y) * k;  // ↳ Aktualisiert gate.position.y über += mit ((orderAtDock ? 1.99 : 0.9) - gate.position.y)…
    let action = f.load && !state?.order?.courier ? 'carry' : f.action;  // ↳ Setzt action auf f.load && !state?.order?.courier…
    if (!lib.motion[action])  // ↳ Prüft die Bedingung (!lib.motion[action])
      action =  // ↳ Setzt action auf den folgenden Ausdruck
        action === 'take_pack' ||  // ↳ Ergänzt draw um action === 'take_pack' ||
        action === 'give_back' ||  // ↳ Ergänzt draw um action === 'give_back' ||
        action === 'collect_goods' ||  // ↳ Ergänzt draw um action === 'collect_goods' ||
        action === 'receive_goods'  // ↳ Ergänzt draw um action === 'receive_goods'
          ? 'load'  // ↳ Ergänzt draw um ? 'load'
          : 'idle';  // ↳ Ergänzt draw um : 'idle';
    if (action !== lastAct) {  // ↳ Prüft die Bedingung (action !== lastAct)
      lastAct = action;  // ↳ Setzt lastAct auf action;
      poseT = 0;  // ↳ Setzt poseT auf 0;
    }  // ↳ Ende von draw
    poseT += dt;  // ↳ Aktualisiert poseT über += mit dt;
    person.position.set(f.x, f.x > 36 ? 0.031 : 0, f.z);  // ↳ Ruft person.position.set auf.
    if (f.next) moveYaw = Math.atan2(f.next[0] + 0.5 - f.x, f.next[1] + 0.5 - f.z);  // ↳ Prüft die Bedingung (f.next) moveYaw = Math.atan2(f.next[0] + 0.5 -…
    else if (f.item && f.action !== 'idle') moveYaw = Math.PI;  // ↳ Prüft die Bedingung (f.item && f.action !== 'idle') moveYaw =…
    person.rotation.y +=  // ↳ Aktualisiert person.rotation.y über += mit dem folgenden Ausdruck.
      Math.atan2(Math.sin(moveYaw - person.rotation.y), Math.cos(moveYaw - person.rotation.y)) *  // ↳ Ruft Math.atan2 auf.
      Math.min(1, dt * 12);  // ↳ Ruft Math.min auf.
    const frames = lib.motion[action];  // ↳ Setzt frames auf lib.motion[action];
    const phase =  // ↳ Setzt phase auf den folgenden Ausdruck
      action === 'walk' || action === 'carry' ? f.metres / 1.28 : action === 'idle' ? t / 3.24 : f.progress;  // ↳ Ergänzt draw um action === 'walk' || action ===…
    const index = (phase % 1) * frames.length,  // ↳ Setzt index auf (phase % 1) * frames.length,
      a = frames[Math.floor(index)],  // ↳ Setzt a auf frames[Math.floor(index)],
      b = frames[(Math.floor(index) + 1) % frames.length],  // ↳ Setzt b auf frames[(Math.floor(index) + 1) %…
      mix = index % 1;  // ↳ Setzt mix auf index % 1;
    for (let i = 0; i < pieces.length; i++) {  // ↳ Steuert die Schleife mit let i = 0; i < pieces.length; i++)
      let node = pieces[i],  // ↳ Setzt node auf pieces[i],
        u = a[i],  // ↳ Setzt u auf a[i],
        v = b[i];  // ↳ Setzt v auf b[i];
      tmp.fromArray(u).lerp(from.fromArray(v), mix);  // ↳ Ruft tmp.fromArray auf.
      node.position.lerp(tmp, Math.min(1, dt * 35));  // ↳ Ruft node.position.lerp auf.
      direction.fromArray(u, 3).slerp(quat.fromArray(v, 3), mix);  // ↳ Ruft direction.fromArray auf.
      node.quaternion.slerp(direction, Math.min(1, dt * 30));  // ↳ Ruft node.quaternion.slerp auf.
    }  // ↳ Ende von draw
    render.render(scene, camera);  // ↳ Ruft render.render auf.
  }  // ↳ Ende von draw
  const quat = new T.Quaternion();  // ↳ Setzt quat auf new T.Quaternion();
  return {  // ↳ Liefert {
    draw,  // ↳ Ergänzt draw um draw,
    focus,  // ↳ Ergänzt draw um focus,
    update,  // ↳ Ergänzt draw um update,
    project,  // ↳ Ergänzt draw um project,
    resize,  // ↳ Ergänzt draw um resize,
    kind: '3D',  // ↳ Legt den Eintrag kind fest.
    zoom(f) {  // ↳ Ruft zoom auf.
      zoom = clamp(zoom * f, 4, 50);  // ↳ Setzt zoom auf clamp(zoom * f, 4, 50);
    },  // ↳ Ende von draw
    rotate() {  // ↳ Ruft rotate auf.
      az += Math.PI / 2;  // ↳ Aktualisiert az über += mit Math.PI / 2;
    },  // ↳ Ende von draw
    position() {  // ↳ Ruft position auf.
      return [x, z, distance, showRoof];  // ↳ Liefert [x, z, distance, showRoof]
    },  // ↳ Ende von draw
  };  // ↳ Ende von draw
}  // ↳ Ende von draw

// Map uses the same slot and actor positions when WebGL 2 is unavailable.
function floorPlan(canvas, data, select, clickGround) {  // ↳ Definiert die Funktion floorPlan
  const ctx = canvas.getContext('2d');  // ↳ Setzt ctx auf canvas.getContext('2d');
  let x = 49,  // ↳ Setzt x auf 49,
    z = -2,  // ↳ Setzt z auf -2,
    scale = 26,  // ↳ Setzt scale auf 26,
    follow = false,  // ↳ Setzt follow auf false,
    range = 13,  // ↳ Setzt range auf 13,
    key = '',  // ↳ Setzt key auf '',
    s,  // ↳ Ergänzt floorPlan um s,
    route = [],  // ↳ Setzt route auf [],
    r = 0;  // ↳ Setzt r auf 0;
  const project = (a, y, b) => {  // ↳ Setzt project auf (a, y, b) => {
    const u = area(canvas);  // ↳ Setzt u auf area(canvas);
    return [u.x / 2 + (a - x) * scale, u.y / 2 + (b - z) * scale - y * 7, false];  // ↳ Liefert [u.x / 2 + (a - x) * scale, u.y / 2 + (b - z) *…
  };  // ↳ Ende von floorPlan
  function rect(a, b, w, h, color) {  // ↳ Definiert die Funktion rect
    let [u, v] = project(a, 0, b);  // ↳ Ergänzt rect um let [u, v] = project(a, 0, b);
    ctx.fillStyle = color;  // ↳ Setzt ctx.fillStyle auf color;
    ctx.fillRect(u, v, w * scale, h * scale);  // ↳ Ruft ctx.fillRect auf.
  }  // ↳ Ende von rect
  function draw(f) {  // ↳ Definiert die Funktion draw
    const box = area(canvas);  // ↳ Setzt box auf area(canvas);
    if (canvas.width !== box.w || canvas.height !== box.h) {  // ↳ Prüft die Bedingung (canvas.width !== box.w || canvas.height !==…
      canvas.width = box.w;  // ↳ Setzt canvas.width auf box.w;
      canvas.height = box.h;  // ↳ Setzt canvas.height auf box.h;
    }  // ↳ Ende von draw
    if (follow) {  // ↳ Prüft die Bedingung (follow)
      x = f.x;  // ↳ Setzt x auf f.x;
      z = f.z;  // ↳ Setzt z auf f.z;
    }  // ↳ Ende von draw
    scale = Math.min(box.x, box.y) / range;  // ↳ Setzt scale auf Math.min(box.x, box.y) / range;
    ctx.fillStyle = '#b2c88a';  // ↳ Setzt ctx.fillStyle auf '#b2c88a';
    ctx.fillRect(0, 0, box.w, box.h);  // ↳ Ruft ctx.fillRect auf.
    rect(36, -12, 28, 26, '#89908a');  // ↳ Ruft rect auf.
    rect(43, -44, 19, 56, '#355345');  // ↳ Ruft rect auf.
    rect(44, -43.8, 17, 50.8, '#e1ddc6');  // ↳ Ruft rect auf.
    rect(43, 1, 1.3, 2, '#f8eab1');  // ↳ Ruft rect auf.
    rect(44, -43.8, 17, 31.8, '#a8b899');  // ↳ Ruft rect auf.
    rect(45, 4, 1, 2, '#13755d');  // ↳ Ruft rect auf.
    rect(44, -1, 1, 1, '#da9e39');  // ↳ Ruft rect auf.
    rect(43, 8, 1, 3, '#e9b55e');  // ↳ Ruft rect auf.
    rect(-10, -10, 6, 5, '#aa6549');  // ↳ Ruft rect auf.
    for (let p of data.goods) {  // ↳ Steuert die Schleife mit let p of data.goods)
      rect(p.x + 0.04, p.z + 0.05, 0.92, 0.89, p.key === key ? '#eea328' : '#805e47');  // ↳ Ruft rect auf.
      if (s.stock[p.i][0])  // ↳ Prüft die Bedingung (s.stock[p.i][0])
        rect(  // ↳ Ruft rect auf.
          p.x + 0.12,  // ↳ Ergänzt draw um p.x + 0.12,
          p.z + 0.16,  // ↳ Ergänzt draw um p.z + 0.16,
          0.76,  // ↳ Ergänzt draw um 0.76,
          0.66,  // ↳ Ergänzt draw um 0.66,
          p.tub ? '#417242' : p.kind === 'Saatgut' ? '#f3d880' : '#fabd87',  // ↳ Ergänzt draw um p.tub ? '#417242' : p.kind ===…
        );  // ↳ Ende von draw
    }  // ↳ Ende von draw
    for (let [a, b] of route) rect(a + 0.36, b + 0.36, 0.28, 0.28, '#b5762b');  // ↳ Steuert die Schleife mit let [a, b] of route) rect(a + 0.36, b + 0.36…
    if (s.bed) rect(0, 0, 2, 2, s.bed.crop ? '#588453' : '#805735');  // ↳ Prüft die Bedingung (s.bed) rect(0, 0, 2, 2, s.bed.crop ? '#588453'…
    const [u, v] = project(f.x, 0, f.z);  // ↳ Ergänzt draw um const [u, v] = project(f.x, 0, f.z);
    ctx.beginPath();  // ↳ Ruft ctx.beginPath auf.
    ctx.arc(u, v, Math.max(6, scale * 0.33), 0, 2 * Math.PI);  // ↳ Ruft ctx.arc auf.
    ctx.fillStyle = '#155842';  // ↳ Setzt ctx.fillStyle auf '#155842';
    ctx.fill();  // ↳ Ruft ctx.fill auf.
    ctx.strokeStyle = '#ffdb75';  // ↳ Setzt ctx.strokeStyle auf '#ffdb75';
    ctx.lineWidth = 3;  // ↳ Setzt ctx.lineWidth auf 3;
    ctx.stroke();  // ↳ Ruft ctx.stroke auf.
  }  // ↳ Ende von draw
  let down;  // ↳ Ergänzt draw um let down;
  canvas.onpointerdown = (e) => {  // ↳ Setzt canvas.onpointerdown auf (e) => {
    down = [e.offsetX, e.offsetY, x, z];  // ↳ Setzt down auf [e.offsetX, e.offsetY, x, z];
    canvas.setPointerCapture(e.pointerId);  // ↳ Ruft canvas.setPointerCapture auf.
  };  // ↳ Ende von draw
  canvas.onpointermove = (e) => {  // ↳ Setzt canvas.onpointermove auf (e) => {
    if (!down) return;  // ↳ Prüft die Bedingung (!down) return;
    follow = false;  // ↳ Setzt follow auf false;
    x = down[2] - (e.offsetX - down[0]) / scale;  // ↳ Setzt x auf down[2] - (e.offsetX - down[0]) /…
    z = down[3] - (e.offsetY - down[1]) / scale;  // ↳ Setzt z auf down[3] - (e.offsetY - down[1]) /…
  };  // ↳ Ende von draw
  canvas.onpointerup = (e) => {  // ↳ Setzt canvas.onpointerup auf (e) => {
    if (!down) return;  // ↳ Prüft die Bedingung (!down) return;
    let u = down;  // ↳ Setzt u auf down;
    down = null;  // ↳ Setzt down auf null;
    if (near(u[0], u[1], e.offsetX, e.offsetY) > 5) return;  // ↳ Prüft die Bedingung (near(u[0], u[1], e.offsetX, e.offsetY) > 5)…
    const b = area(canvas),  // ↳ Setzt b auf area(canvas),
      a = Math.floor(x + (e.offsetX - b.x / 2) / scale),  // ↳ Setzt a auf Math.floor(x + (e.offsetX - b.x /…
      c = Math.floor(z + (e.offsetY - b.y / 2) / scale),  // ↳ Setzt c auf Math.floor(z + (e.offsetY - b.y /…
      p = data.goods.find((v) => v.x === a && v.z === c);  // ↳ Setzt p auf data.goods.find((v) => v.x === a…
    if (p) select(p.key);  // ↳ Prüft die Bedingung (p) select(p.key);
    else clickGround(a, c);  // ↳ Verarbeitet den übrigen Fall.
  };  // ↳ Ende von draw
  const zoom = (k) => (range = clamp(range * k, 5, 55));  // ↳ Setzt zoom auf (k) => (range = clamp(range * k…
  canvas.onwheel = (e) => {  // ↳ Setzt canvas.onwheel auf (e) => {
    zoom(Math.exp(clamp(e.deltaY * 0.002, -0.2, 0.2)));  // ↳ Ruft zoom auf.
    e.preventDefault();  // ↳ Ruft e.preventDefault auf.
  };  // ↳ Ende von draw
  $('[data-a="rotate"]').hidden = true;  // ↳ Ruft $ auf.
  return {  // ↳ Liefert {
    kind: 'Lageplan',  // ↳ Legt den Eintrag kind fest.
    draw,  // ↳ Ergänzt draw um draw,
    project,  // ↳ Ergänzt draw um project,
    resize() {},  // ↳ Ruft resize auf.
    focus(a, b, n, t = false) {  // ↳ Ruft focus auf.
      x = a;  // ↳ Setzt x auf a;
      z = b;  // ↳ Setzt z auf b;
      range = n;  // ↳ Setzt range auf n;
      follow = t;  // ↳ Setzt follow auf t;
    },  // ↳ Ende von draw
    update(a, k, p) {  // ↳ Ruft update auf.
      s = a;  // ↳ Setzt s auf a;
      key = k;  // ↳ Setzt key auf k;
      route = p || [];  // ↳ Setzt route auf p || [];
    },  // ↳ Ende von draw
    position: () => [x, z, range, false],  // ↳ Legt den Eintrag position fest.
    rotate() {},  // ↳ Ruft rotate auf.
    zoom,  // ↳ Ergänzt draw um zoom,
  };  // ↳ Ende von draw
}  // ↳ Ende von draw
