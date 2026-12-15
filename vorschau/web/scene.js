import * as T from './three.module.min.js';
const $ = (s) => document.querySelector(s),
  clamp = (n, a, b) => Math.max(a, Math.min(n, b)),
  v3 = (x, y, z) => new T.Vector3(x, y, z);
const touch = matchMedia('(pointer:coarse)').matches;
const reduced = matchMedia('(prefers-reduced-motion: reduce)').matches;
const near = (x, z, a, b) => Math.hypot(x - a, z - b);
function area(canvas) {
  const { width: w, height: h } = canvas.getBoundingClientRect(),
    p = $('#panel').getBoundingClientRect();
  const mobile = matchMedia('(max-width:720px) and (orientation:portrait)').matches;
  return {
    w,
    h,
    x: w - (mobile ? 0 : (p.width || 358) + 14),
    y: h - (mobile ? (p.height || 230) + 70 : 0),
  };
}
async function load(url, type) {
  const r = await fetch(url);
  if (!r.ok) throw Error('Fehlende Modelldaten ' + r.status);
  if (type === 'json') return r.json();
  const a = await r.arrayBuffer();
  return new Uint8Array(a)[0] === 31
    ? new Response(new Blob([a]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer()
    : a;
}
export async function makeView(data, select, clickGround) {
  const canvas = $('#world');
  const gl = canvas.getContext('webgl2', {
    alpha: false,
    antialias: true,
    powerPreference: 'high-performance',
  });
  if (!gl) return floorPlan(canvas, data, select, clickGround);
  const [lib, buf] = await Promise.all([load('models.json', 'json'), load('world.bin')]);
  const render = new T.WebGLRenderer({ canvas, context: gl, antialias: true });
  render.setPixelRatio(Math.min(window.devicePixelRatio, touch ? 1.3 : 1.55));
  render.shadowMap.enabled = true;
  render.shadowMap.type = T.PCFSoftShadowMap;
  const scene = new T.Scene(),
    camera = new T.PerspectiveCamera(42, 1, 0.09, 168);
  scene.background = new T.Color('#c7dded');
  scene.fog = new T.FogExp2('#c8dede', 0.014);
  const sky = new T.HemisphereLight(0xfff9ea, 0xacc4b8, 1.73);
  scene.add(sky);
  const sun = new T.DirectionalLight(0xffe6bc, 2.24);
  sun.castShadow = true;
  Object.assign(sun.shadow.camera, { top: 16, bottom: -16, left: -16, right: 16, near: 1, far: 90 });
  sun.shadow.camera.updateProjectionMatrix();
  sun.shadow.mapSize.setScalar(touch ? 1024 : 2048);
  sun.shadow.bias = -0.00023;
  sun.shadow.normalBias = 0.018;
  scene.add(sun, sun.target);
  const flat = new T.MeshStandardMaterial({ color: 0x84a566, roughness: 0.98 });
  const field = new T.Mesh(new T.PlaneGeometry(330, 330), flat);
  field.rotation.x = -Math.PI / 2;
  field.position.y = -0.09;
  field.receiveShadow = true;
  scene.add(field);
  const cube = new T.BoxGeometry(1, 1, 1),
    shades = new Map(),
    assets = new Map();
  function box(pos, size, c, parent = scene) {
    if (!shades.has(c)) shades.set(c, new T.MeshStandardMaterial({ color: c, roughness: 0.89 }));
    const m = new T.Mesh(cube, shades.get(c));
    m.position.set(...pos);
    m.scale.set(...size);
    m.castShadow = true;
    m.receiveShadow = true;
    parent.add(m);
    return m;
  }
  const toLinear = Array.from(
    { length: 256 },
    (_, i) => new T.Color().setRGB(i / 255, 0, 0, T.SRGBColorSpace).r,
  );
  function mesh(name) {
    if (assets.has(name)) return assets.get(name);
    const models = (lib.parts[name] || []).map(({ offset, n, m, alpha, metal, rough }) => {
      const g = new T.BufferGeometry();
      g.setAttribute('position', new T.BufferAttribute(new Float32Array(buf, offset, 3 * n), 3));
      const norm = new Int8Array(buf, offset + n * 12, n * 4),
        col = new Uint8Array(buf, offset + n * 16, n * 4);
      const ns = new Int8Array(n * 3),
        cs = new Float32Array(n * 3);
      for (let i = 0; i < n; ++i)
        for (let k = 0; k < 3; ++k) {
          ns[i * 3 + k] = norm[i * 4 + k];
          cs[i * 3 + k] = toLinear[col[i * 4 + k]];
        }
      g.setAttribute('normal', new T.BufferAttribute(ns, 3, true));
      g.setAttribute('color', new T.BufferAttribute(cs, 3));
      g.setIndex(new T.BufferAttribute(new Uint32Array(buf, offset + n * 20, m), 1));
      g.computeBoundingSphere();
      const mat = new T.MeshStandardMaterial({
        vertexColors: true,
        metalness: Math.min(0.32, metal),
        roughness: Math.max(0.35, rough),
        side: T.DoubleSide,
        transparent: alpha < 0.997,
        opacity: alpha,
        depthWrite: alpha > 0.99,
      });
      return { g, mat };
    });
    assets.set(name, models);
    return models;
  }
  function model(key, x = 0, y = 0, z = 0, parent = scene) {
    const node = new T.Group();
    node.position.set(x, y, z);
    for (const { g, mat } of mesh(key)) {
      const m = new T.Mesh(g, mat);
      m.castShadow = !mat.transparent;
      m.receiveShadow = true;
      node.add(m);
    }
    parent.add(node);
    return node;
  }
  const base = model('base'),
    rack = model('bay'),
    roof = model('roof'),
    doors = [model('door'), model('door')],
    gate = model('gate', 43.87, 0.9, 9.46);
  model('cart1', 44.5, 0.02, -0.49);
  const distant = [];
  for (const a of lib.scenery) {
    if (a.key === 'vpath0') {
      box([a.x, -0.045, a.z], [a.width, 0.09, a.depth], 0xc7b99b);
      continue;
    }
    for (let i = 0; lib.parts[a.key + '-' + i]; i++) {
      const el = model(a.key + '-' + i, a.x, 0, a.z);
      el.rotation.y = a.rotation;
      distant.push({ el, dist: a.key.startsWith('vwood') ? 31 : 53 });
    }
  }
  const floor = box([0, -0.077, 0], [24, 0.038, 24], 0x8eae65);
  floor.receiveShadow = true;
  // A flecked field outside the game buildings. Never used for collision.
  let rng = 74;
  const rand = () => (rng = (Math.imul(rng, 1664525) + 1013904223) >>> 0) / 4294967296;
  const grass = new T.InstancedMesh(new T.ConeGeometry(0.055, 0.175, 4), new T.MeshLambertMaterial(), 4100);
  const d = new T.Object3D();
  for (let i = 0; i < 4100; i++) {
    const x = rand() * 112 - 42,
      z = rand() * 101 - 55;
    if (x > 35 && x < 65 && z > -45 && z < 14) {
      --i;
      continue;
    }
    d.position.set(x, -0.027, z);
    d.rotation.set(0, rand() * 3, 0.23);
    d.scale.setScalar(0.45 + rand());
    d.updateMatrix();
    grass.setMatrixAt(i, d.matrix);
    grass.setColorAt(i, new T.Color().setHSL(0.18 + rand() * 0.07, 0.39, 0.33 + rand() * 0.15));
  }
  scene.add(grass);
  // Product geometry and slot positions come from the same shelf plan as CentreView.
  const display = data.goods.map((p) => {
    const n = Math.min(24, p.shelf),
      group = new T.Group();
    group.position.set(p.x, 0, p.z);
    scene.add(group);
    for (const { g, mat } of mesh('p' + p.key)) {
      const row = new T.InstancedMesh(g, mat, n);
      row.receiveShadow = true;
      for (let i = 0; i < n; i++) {
        if (p.tub) d.position.set(0.258 + (i % 2) * 0.477, 0.186, 0.348 + Math.floor(i / 2) * 0.332);
        else
          d.position.set(
            0.157 + (i % 4) * 0.228,
            0.186 + (i % 3) * 0.445,
            0.293 + Math.floor(i / 12) * 0.328,
          );
        d.scale.setScalar(1);
        d.rotation.set(0, 0, 0);
        d.updateMatrix();
        row.setMatrixAt(i, d.matrix);
      }
      group.add(row);
    }
    return { group, p, bounds: new T.Box3(v3(p.x, 0, p.z), v3(p.x + 1, 1.69, p.z + 1)) };
  });
  const person = new T.Group();
  scene.add(person);
  const pieces = lib.motion.idle[0].map((_, i) => model('body' + i, 0, 0, 0, person));
  const movingFrame = new T.Group(),
    packages = new T.Group(),
    cargo = new T.Group();
  person.add(movingFrame, cargo);
  scene.add(packages);
  const glow = new T.Mesh(
    new T.RingGeometry(0.414, 0.476, 56),
    new T.MeshBasicMaterial({ color: 0xffe395, side: T.DoubleSide }),
  );
  glow.rotation.x = -Math.PI / 2;
  glow.position.y = 0.045;
  person.add(glow);
  const halo = new T.LineSegments(
    new T.EdgesGeometry(new T.BoxGeometry(1.03, 1.73, 1.03)),
    new T.LineBasicMaterial({ color: 0xffefa4 }),
  );
  const pane = new T.Mesh(
    cube,
    new T.MeshBasicMaterial({
      color: 0xffcb43,
      opacity: 0.18,
      transparent: true,
      depthWrite: false,
      blending: T.AdditiveBlending,
    }),
  );
  pane.scale.set(1.025, 1.72, 1.025);
  halo.add(pane);
  scene.add(halo);
  const bed = new T.Group();
  scene.add(bed);
  const dots = new T.InstancedMesh(
    new T.CylinderGeometry(0.085, 0.085, 0.014, 10),
    new T.MeshBasicMaterial({ color: 0xf9bd57 }),
    400,
  );
  dots.frustumCulled = false;
  dots.count = 0;
  scene.add(dots);
  let x = 47.8,
    z = -1.85,
    distance = 11.6,
    yaw = -0.48,
    pitch = 0.71,
    aimX = x,
    aimZ = z,
    zoom = distance,
    az = yaw,
    elev = pitch,
    track = false,
    showRoof = false;
  let lastArea = '',
    lastAct = '',
    t = 0,
    poseT = 0,
    moveYaw = 1.3,
    sliding = 0,
    selected = '',
    state = null,
    orderAtDock = 0,
    cartKey = '',
    lastPack = '',
    lastLoad = '';
  const direction = new T.Quaternion(),
    dragStart = new Map(),
    ray = new T.Raycaster(),
    plane = new T.Plane(v3(0, 1, 0), 0);
  const from = v3(0, 0, 0),
    tmp = v3(0, 0, 0);
  function focus(a, b, r = 10, follow = false, ext = false) {
    aimX = a;
    aimZ = b;
    zoom = r;
    track = follow;
    showRoof = ext;
    if (ext) {
      az = -1.32;
      elev = 0.44;
    } else if (r >= 20) {
      az = 0;
      elev = 1.12;
    } else {
      az = -0.42;
      elev = 0.69;
    }
  }
  const resize = () => {
    const a = area(canvas),
      tag = [a.w, a.h, a.x, a.y].join('/');
    if (tag === lastArea) return;
    lastArea = tag;
    render.setSize(a.w, a.h, false);
    camera.setViewOffset(a.w, a.h, Math.round((a.w - a.x) / 2), Math.round((a.h - a.y) / 2), a.w, a.h);
  };
  const observe = new ResizeObserver(resize);
  observe.observe($('#panel'));
  observe.observe(canvas);
  resize();
  function project(a, y, b) {
    tmp.set(a, y, b).project(camera);
    return [
      ((tmp.x + 1) * canvas.clientWidth) / 2,
      ((1 - tmp.y) * canvas.clientHeight) / 2,
      tmp.z > 1 || tmp.z < 0,
    ];
  }
  function pick(e) {
    let r = canvas.getBoundingClientRect();
    ray.setFromCamera(
      new T.Vector2(((e.clientX - r.left) / r.width) * 2 - 1, 1 - (2 * (e.clientY - r.top)) / r.height),
      camera,
    );
    let best = Infinity,
      item;
    if (!showRoof)
      for (const h of display)
        if (ray.ray.intersectBox(h.bounds, tmp)) {
          let dst = tmp.distanceTo(ray.ray.origin);
          if (dst < best) {
            best = dst;
            item = h.p;
          }
        }
    if (item) {
      select(item.key);
      return;
    }
    if (ray.ray.intersectPlane(plane, from)) clickGround(Math.floor(from.x), Math.floor(from.z));
  }
  let moved = 0,
    gap = 0;
  canvas.addEventListener('contextmenu', (e) => e.preventDefault());
  canvas.addEventListener('pointerdown', (e) => {
    canvas.setPointerCapture(e.pointerId);
    dragStart.set(e.pointerId, [e.clientX, e.clientY]);
    moved = 0;
    gap = 0;
  });
  canvas.addEventListener('pointermove', (e) => {
    if (!dragStart.has(e.pointerId)) return;
    let [a, b] = dragStart.get(e.pointerId),
      dx = e.clientX - a,
      dy = e.clientY - b;
    dragStart.set(e.pointerId, [e.clientX, e.clientY]);
    moved += Math.abs(dx) + Math.abs(dy);
    if (dragStart.size > 1) {
      let [u, v] = [...dragStart.values()],
        newGap = near(...u, ...v);
      if (gap > 0 && newGap > 1) zoom = clamp((zoom * gap) / newGap, 4, 50);
      gap = newGap;
      moved = 99;
      return;
    }
    if (moved < 4) return;
    track = false;
    if (e.buttons === 2 || e.shiftKey) {
      az -= dx * 0.009;
      elev = clamp(elev + dy * 0.009, 0.23, 1.44);
    } else {
      let scale = (distance * 0.85) / canvas.clientHeight;
      aimX = clamp(aimX - (Math.cos(yaw) * dx + Math.sin(yaw) * dy) * scale, -35, 63);
      aimZ = clamp(aimZ + (Math.sin(yaw) * dx - Math.cos(yaw) * dy) * scale, -44, 34);
    }
  });
  canvas.addEventListener('pointerup', (e) => {
    dragStart.delete(e.pointerId);
    if (moved < 5 && e.button === 0) pick(e);
  });
  canvas.addEventListener('pointercancel', (e) => dragStart.delete(e.pointerId));
  canvas.addEventListener(
    'wheel',
    (e) => {
      e.preventDefault();
      let amount = clamp(e.deltaY, -150, 150);
      if (e.shiftKey) az += amount * 0.004;
      else if (e.altKey) elev = clamp(elev + amount * 0.004, 0.23, 1.44);
      else zoom = clamp(zoom * Math.exp(amount * (e.ctrlKey ? 0.008 : 0.0019)), 4, 50);
    },
    { passive: false },
  );
  function stack(parent, lines, start, cols, rows, scale, limit) {
    let i = 0;
    for (let l of lines)
      for (let n = 0; n < l.units && i < limit; n++, i++) {
        let [x, y, z] = start;
        model(
          'p' + l.key,
          x + (i % cols) * 0.232 * scale,
          y + Math.floor(i / cols / rows) * 0.287 * scale,
          z + (Math.floor(i / cols) % rows) * 0.31 * scale,
          parent,
        ).scale.setScalar(scale);
      }
  }
  function update(s, key, path = []) {
    state = s;
    selected = key;
    for (let i = 0; i < display.length; i++) {
      let { group, p } = display[i];
      for (let m of group.children) m.count = Math.min(24, p.shelf, s.stock[i][0]);
      if (p.key === key) halo.position.set(p.x + 0.5, 0.89, p.z + 0.5);
    }
    let ck = JSON.stringify([s.cart, s.checkout.lines]);
    if (ck !== cartKey) {
      cartKey = ck;
      movingFrame.clear();
      if (s.cart >= 0) {
        const hand = s.cart === 0;
        model('cart' + s.cart, 0, 0, 0, movingFrame);
        movingFrame.position.set(...(hand ? [0.395, 0.48, 0.12] : [0, 0.026, 0.665]));
        stack(
          movingFrame,
          s.checkout.lines,
          hand ? [-0.115, 0.047, -0.061] : [-0.165, 0.238, -0.15],
          3,
          hand ? 2 : 3,
          hand ? 0.43 : 0.63,
          18,
        );
      }
    }
    const o = s.order;
    orderAtDock = o ? o.total - o.delivered - o.onBoard : 0;
    let sig = JSON.stringify(o);
    if (sig !== lastPack) {
      lastPack = sig;
      packages.clear();
      cargo.clear();
      if (o) {
        const lines = o.lines.flatMap((l) =>
          Array.from({ length: Math.min(500, l.units) }, () => ({ key: l.key, units: 1 })),
        );
        stack(packages, lines.slice(o.delivered + o.onBoard), [43.24, 0.904, 8.32], 3, 8, 1, 72);
        if (!o.courier)
          stack(
            cargo,
            lines.slice(o.delivered, o.delivered + o.onBoard),
            [-0.08, 0.84, 0.29],
            2,
            1,
            0.78,
            6,
          );
      }
    }
    const signature = JSON.stringify(s.bed);
    if (signature !== lastLoad) {
      lastLoad = signature;
      bed.clear();
      if (s.bed) {
        box([1, 0.024, 1], [2, 0.091, 2], s.bed.moisture > 0 ? 0x62402c : 0x8a5335, bed);
        for (let i = 0; i < 7; i++)
          box([0.16 + i * 0.277, 0.075, 1], [0.18, 0.042, 1.92], s.bed.feed ? 0x5b4129 : 0x74452e, bed);
        if (s.bed.crop) {
          box([0.16, 0.28, 0.16], [0.029, 0.54, 0.035], 0xb18a51, bed);
          box([0.16, 0.48, 0.16], [0.29, 0.21, 0.035], 0xf5dfaa, bed);
        }
      }
    }
    dots.count = Math.min(400, path.length);
    for (let i = 0; i < dots.count; i++) {
      d.scale.setScalar(1);
      d.position.set(path[i][0] + 0.5, 0.054, path[i][1] + 0.5);
      d.updateMatrix();
      dots.setMatrixAt(i, d.matrix);
    }
    dots.instanceMatrix.needsUpdate = true;
  }
  function draw(f, dt) {
    t += dt;
    const k = reduced ? 1 : 1 - Math.exp(-dt * 7.7);
    if (track) {
      aimX = f.x;
      aimZ = f.z;
      showRoof = false;
    }
    x += (aimX - x) * k;
    z += (aimZ - z) * k;
    distance += (zoom - distance) * k;
    pitch += (elev - pitch) * k;
    yaw += (az - yaw) * k;
    camera.position.set(
      x + Math.sin(yaw) * distance * Math.cos(pitch),
      0.79 + Math.sin(pitch) * distance,
      z + Math.cos(yaw) * distance * Math.cos(pitch),
    );
    camera.lookAt(x, 0.79, z);
    camera.updateMatrixWorld();
    sun.position.set(x - 14, 24, z + 11);
    sun.target.position.set(x, 0, z);
    const isShop = x > 24 && z < 27;
    roof.visible = isShop && showRoof;
    halo.visible = !!selected && !showRoof;
    for (const a of distant)
      a.el.visible = near(x, z, a.el.position.x, a.el.position.z) < a.dist + distance * 0.65;
    for (const { group, p } of display) {
      const range = near(p.x + 0.5, p.z + 0.5, x, z);
      group.visible = (!showRoof || p.z < -12) && range < Math.max(14, distance * 0.79 + 4);
      if (group.visible) for (const el of group.children) el.castShadow = range < 7;
    }
    const slide = Math.abs(f.x - 43.5) < 2.57 && Math.abs(f.z - 2) < 1.76 ? 1 : 0;
    sliding += (slide - sliding) * k;
    for (let i = 0; i < 2; i++) doors[i].position.set(43.5, 0, 2 + (i ? 1 : -1) * (0.5 + 0.958 * sliding));
    gate.position.y += ((orderAtDock ? 1.99 : 0.9) - gate.position.y) * k;
    let action = f.load && !state?.order?.courier ? 'carry' : f.action;
    if (!lib.motion[action])
      action =
        action === 'take_pack' ||
        action === 'give_back' ||
        action === 'collect_goods' ||
        action === 'receive_goods'
          ? 'load'
          : 'idle';
    if (action !== lastAct) {
      lastAct = action;
      poseT = 0;
    }
    poseT += dt;
    person.position.set(f.x, f.x > 36 ? 0.031 : 0, f.z);
    if (f.next) moveYaw = Math.atan2(f.next[0] + 0.5 - f.x, f.next[1] + 0.5 - f.z);
    else if (f.item && f.action !== 'idle') moveYaw = Math.PI;
    person.rotation.y +=
      Math.atan2(Math.sin(moveYaw - person.rotation.y), Math.cos(moveYaw - person.rotation.y)) *
      Math.min(1, dt * 12);
    const frames = lib.motion[action];
    const phase =
      action === 'walk' || action === 'carry' ? f.metres / 1.28 : action === 'idle' ? t / 3.24 : f.progress;
    const index = (phase % 1) * frames.length,
      a = frames[Math.floor(index)],
      b = frames[(Math.floor(index) + 1) % frames.length],
      mix = index % 1;
    for (let i = 0; i < pieces.length; i++) {
      let node = pieces[i],
        u = a[i],
        v = b[i];
      tmp.fromArray(u).lerp(from.fromArray(v), mix);
      node.position.lerp(tmp, Math.min(1, dt * 35));
      direction.fromArray(u, 3).slerp(quat.fromArray(v, 3), mix);
      node.quaternion.slerp(direction, Math.min(1, dt * 30));
    }
    render.render(scene, camera);
  }
  const quat = new T.Quaternion();
  return {
    draw,
    focus,
    update,
    project,
    resize,
    kind: '3D',
    zoom(f) {
      zoom = clamp(zoom * f, 4, 50);
    },
    rotate() {
      az += Math.PI / 2;
    },
    position() {
      return [x, z, distance, showRoof];
    },
  };
}

// Map uses the same slot and actor positions when WebGL 2 is unavailable.
function floorPlan(canvas, data, select, clickGround) {
  const ctx = canvas.getContext('2d');
  let x = 49,
    z = -2,
    scale = 26,
    follow = false,
    range = 13,
    key = '',
    s,
    route = [],
    r = 0;
  const project = (a, y, b) => {
    const u = area(canvas);
    return [u.x / 2 + (a - x) * scale, u.y / 2 + (b - z) * scale - y * 7, false];
  };
  function rect(a, b, w, h, color) {
    let [u, v] = project(a, 0, b);
    ctx.fillStyle = color;
    ctx.fillRect(u, v, w * scale, h * scale);
  }
  function draw(f) {
    const box = area(canvas);
    if (canvas.width !== box.w || canvas.height !== box.h) {
      canvas.width = box.w;
      canvas.height = box.h;
    }
    if (follow) {
      x = f.x;
      z = f.z;
    }
    scale = Math.min(box.x, box.y) / range;
    ctx.fillStyle = '#b2c88a';
    ctx.fillRect(0, 0, box.w, box.h);
    rect(36, -12, 28, 26, '#89908a');
    rect(43, -44, 19, 56, '#355345');
    rect(44, -43.8, 17, 50.8, '#e1ddc6');
    rect(43, 1, 1.3, 2, '#f8eab1');
    rect(44, -43.8, 17, 31.8, '#a8b899');
    rect(45, 4, 1, 2, '#13755d');
    rect(44, -1, 1, 1, '#da9e39');
    rect(43, 8, 1, 3, '#e9b55e');
    rect(-10, -10, 6, 5, '#aa6549');
    for (let p of data.goods) {
      rect(p.x + 0.04, p.z + 0.05, 0.92, 0.89, p.key === key ? '#eea328' : '#805e47');
      if (s.stock[p.i][0])
        rect(
          p.x + 0.12,
          p.z + 0.16,
          0.76,
          0.66,
          p.tub ? '#417242' : p.kind === 'Saatgut' ? '#f3d880' : '#fabd87',
        );
    }
    for (let [a, b] of route) rect(a + 0.36, b + 0.36, 0.28, 0.28, '#b5762b');
    if (s.bed) rect(0, 0, 2, 2, s.bed.crop ? '#588453' : '#805735');
    const [u, v] = project(f.x, 0, f.z);
    ctx.beginPath();
    ctx.arc(u, v, Math.max(6, scale * 0.33), 0, 2 * Math.PI);
    ctx.fillStyle = '#155842';
    ctx.fill();
    ctx.strokeStyle = '#ffdb75';
    ctx.lineWidth = 3;
    ctx.stroke();
  }
  let down;
  canvas.onpointerdown = (e) => {
    down = [e.offsetX, e.offsetY, x, z];
    canvas.setPointerCapture(e.pointerId);
  };
  canvas.onpointermove = (e) => {
    if (!down) return;
    follow = false;
    x = down[2] - (e.offsetX - down[0]) / scale;
    z = down[3] - (e.offsetY - down[1]) / scale;
  };
  canvas.onpointerup = (e) => {
    if (!down) return;
    let u = down;
    down = null;
    if (near(u[0], u[1], e.offsetX, e.offsetY) > 5) return;
    const b = area(canvas),
      a = Math.floor(x + (e.offsetX - b.x / 2) / scale),
      c = Math.floor(z + (e.offsetY - b.y / 2) / scale),
      p = data.goods.find((v) => v.x === a && v.z === c);
    if (p) select(p.key);
    else clickGround(a, c);
  };
  const zoom = (k) => (range = clamp(range * k, 5, 55));
  canvas.onwheel = (e) => {
    zoom(Math.exp(clamp(e.deltaY * 0.002, -0.2, 0.2)));
    e.preventDefault();
  };
  $('[data-a="rotate"]').hidden = true;
  return {
    kind: 'Lageplan',
    draw,
    project,
    resize() {},
    focus(a, b, n, t = false) {
      x = a;
      z = b;
      range = n;
      follow = t;
    },
    update(a, k, p) {
      s = a;
      key = k;
      route = p || [];
    },
    position: () => [x, z, range, false],
    rotate() {},
    zoom,
  };
}
