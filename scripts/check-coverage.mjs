// Usage: node scripts/check-coverage.mjs <product>
// Compare endpoints documented in docs/<product>/raw/*.md with docs/<product>-admin-openapi.yaml.
import { readFileSync, readdirSync } from 'node:fs';
import { join, dirname } from 'node:path';
import { fileURLToPath } from 'node:url';
import YAML from 'yaml';

const EXTRACTORS = {
  // Qoder: one or more lines like `GET /v1/organizations/{organization_id}/groups`
  qoder: (md) => [...md.matchAll(/^`(GET|POST|PUT|PATCH|DELETE) +(\/v1\/[^`\s]*)`/gm)]
    .map((m) => `${m[1]} ${m[2]}`),
  // TRAE: one endpoint per page: 请求方式：`PATCH` + 请求地址：`{域名}/openapi/v1/users`
  trae: (md) => {
    const method = md.match(/请求方式[^`\n]*`([A-Z]+)`/);
    const path = md.match(/请求地址[^`\n]*`\{域名\}([^`\s]+)`/);
    return method && path ? [`${method[1]} ${path[1]}`] : [];
  },
};

const product = process.argv[2];
const extract = EXTRACTORS[product];
if (!extract) {
  console.error(`usage: node check-coverage.mjs <${Object.keys(EXTRACTORS).join('|')}>`);
  process.exit(2);
}

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const rawDir = join(root, `docs/${product}/raw`);
const documented = new Set();
for (const f of readdirSync(rawDir).filter((f) => f.endsWith('.md'))) {
  extract(readFileSync(join(rawDir, f), 'utf8')).forEach((e) => documented.add(e));
}
const spec = YAML.parse(readFileSync(join(root, `docs/${product}-admin-openapi.yaml`), 'utf8'));
const specified = new Set();
for (const [path, item] of Object.entries(spec.paths)) {
  for (const m of ['get', 'put', 'post', 'delete', 'patch']) if (item[m]) specified.add(`${m.toUpperCase()} ${path}`);
}
const missing = [...documented].filter((e) => !specified.has(e)).sort();
const extra = [...specified].filter((e) => !documented.has(e)).sort();
console.log(`${product}: documented ${documented.size}, in spec ${specified.size}`);
missing.forEach((e) => console.log(`MISSING ${e}`));
extra.forEach((e) => console.log(`EXTRA   ${e}`));
process.exit(missing.length || extra.length ? 1 : 0);
