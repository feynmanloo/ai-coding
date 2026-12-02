#!/usr/bin/env node
// AutoSDK interpolates path parameters into URLs without escaping (an ID such as "a/b" or ".." would address a
// different endpoint). Rewrite every generated `path: $"..."` template so each {param} goes through
// AdminCli.Core.Http.PathSegment.Escape. Idempotent; fails if a template still contains a raw interpolation.
// Usage: node scripts/escape-sdk-paths.mjs <sdkDir>
import { readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const dir = process.argv[2];
if (!dir) { console.error('usage: escape-sdk-paths.mjs <sdkDir>'); process.exit(2); }

const ESCAPE = 'global::AdminCli.Core.Http.PathSegment.Escape';
let files = 0, params = 0;
for (const name of readdirSync(dir).filter(f => f.endsWith('.cs'))) {
  const file = join(dir, name);
  const src = readFileSync(file, 'utf8');
  const out = src.replace(/path: \$"([^"]*)"/g, (_, tpl) =>
    `path: $"${tpl.replace(/\{([A-Za-z_][A-Za-z0-9_]*)\}/g, (_, p) => { params++; return `{(${ESCAPE}(${p}))}`; })}"`);
  for (const m of out.matchAll(/path: \$"([^"]*)"/g)) {
    const raw = m[1].split(`{(${ESCAPE}(`).map((part, i) => (i === 0 ? part : part.replace(/^[A-Za-z0-9_]+\)\)\}/, ''))).join('');
    if (raw.includes('{')) { console.error(`${name}: unescaped path interpolation: ${m[1]}`); process.exit(1); }
  }
  if (out !== src) { writeFileSync(file, out); files++; }
}
console.log(`escaped ${params} path parameters in ${files} files`);
