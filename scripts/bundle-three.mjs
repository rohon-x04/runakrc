// Copies Three.js into www/lib and points index.html at the local copy,
// so the APK works fully offline.
import { mkdirSync, copyFileSync, readFileSync, writeFileSync } from 'node:fs';

mkdirSync('www/lib', { recursive: true });
copyFileSync('node_modules/three/build/three.module.js', 'www/lib/three.module.js');

const cdn = 'https://cdn.jsdelivr.net/npm/three@0.160.0/build/three.module.js';
const html = readFileSync('www/index.html', 'utf8');
if (html.includes(cdn)) {
  writeFileSync('www/index.html', html.replace(cdn, './lib/three.module.js'));
  console.log('index.html now uses ./lib/three.module.js');
} else {
  console.log('index.html already uses the local Three.js copy');
}
