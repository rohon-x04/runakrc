// Copies Three.js into www/lib and points index.html at the local copy,
// so the APK works fully offline.
import { mkdirSync, copyFileSync, readFileSync, writeFileSync, existsSync } from 'node:fs';

mkdirSync('www/lib', { recursive: true });
copyFileSync('node_modules/three/build/three.module.js', 'www/lib/three.module.js');

mkdirSync('www/lib/addons/loaders', { recursive: true });
mkdirSync('www/lib/addons/utils', { recursive: true });
copyFileSync('node_modules/three/examples/jsm/loaders/GLTFLoader.js', 'www/lib/addons/loaders/GLTFLoader.js');
copyFileSync('node_modules/three/examples/jsm/utils/BufferGeometryUtils.js', 'www/lib/addons/utils/BufferGeometryUtils.js');
copyFileSync('node_modules/three/examples/jsm/loaders/DRACOLoader.js', 'www/lib/addons/loaders/DRACOLoader.js');
if (existsSync('node_modules/three/examples/jsm/utils/SkeletonUtils.js')) copyFileSync('node_modules/three/examples/jsm/utils/SkeletonUtils.js', 'www/lib/addons/utils/SkeletonUtils.js');
const addons = 'https://cdn.jsdelivr.net/npm/three@0.160.0/examples/jsm/';
const cdn = 'https://cdn.jsdelivr.net/npm/three@0.160.0/build/three.module.js';
const html = readFileSync('www/index.html', 'utf8');
if (html.includes(cdn)) {
  writeFileSync('www/index.html', html.replace(cdn, './lib/three.module.js').replace(addons, './lib/addons/'));
  console.log('index.html now uses ./lib/three.module.js');
} else {
  console.log('index.html already uses the local Three.js copy');
}
