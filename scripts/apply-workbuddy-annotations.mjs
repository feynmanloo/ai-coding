// Usage: node scripts/apply-workbuddy-annotations.mjs
//
// Reads:
//   docs/workbuddy/source.yaml       — official Tencent WorkBuddy spec (untouched)
//   docs/workbuddy/annotations.yaml  — method+path → operationId / English tag / x-cli-*
//
// Writes:
//   docs/workbuddy-admin-openapi.yaml  — annotated, sorted, concrete-server spec
//                                       consumed by AutoSDK + gen-cli-manifest.mjs.
//
// Fails closed if any operation lacks an annotation, any annotation key does not
// match a real operation, operationIds collide, or CLI command names collide
// (including group-prefix collisions: "a b" vs "a b c").
import { readFileSync, writeFileSync } from 'node:fs';
import { join, dirname } from 'node:path';
import { fileURLToPath } from 'node:url';
import YAML from 'yaml';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const sourcePath = join(root, 'docs/workbuddy/source.yaml');
const annotPath = join(root, 'docs/workbuddy/annotations.yaml');
const outPath = join(root, 'docs/workbuddy-admin-openapi.yaml');

const METHODS = ['get', 'put', 'post', 'delete', 'patch', 'head', 'options'];
const CLI_NAME_RE = /^[a-z][a-z0-9-]*( [a-z][a-z0-9-]*)*$/;

const spec = YAML.parse(readFileSync(sourcePath, 'utf8'));
const annot = YAML.parse(readFileSync(annotPath, 'utf8'));
const errors = [];

if (!annot || typeof annot !== 'object' || !annot.annotations) {
  errors.push('annotations.yaml must have an `annotations:` mapping keyed by "METHOD /path".');
}
const ann = annot.annotations ?? {};
const englishTags = annot.tags ?? {};

// Index real operations.
const realOps = new Map(); // key -> { path, method, op }
for (const [path, item] of Object.entries(spec.paths ?? {})) {
  for (const method of METHODS) {
    if (item?.[method]) realOps.set(`${method.toUpperCase()} ${path}`, { path, method, op: item[method] });
  }
}

// Every annotation key must match a real operation; every real operation must be annotated.
for (const key of Object.keys(ann)) {
  if (!realOps.has(key)) errors.push(`annotation for unknown operation: ${key}`);
}
for (const key of realOps.keys()) {
  if (!ann[key]) errors.push(`missing annotation for: ${key}`);
}

// Apply annotations.
const opIds = new Map();
const cliCommands = new Map();
const usedEnglishTags = new Set();
for (const [key, { path, method, op }] of realOps) {
  const a = ann[key];
  if (!a) continue; // already reported above

  if (!a.operationId || !/^[a-z][A-Za-z0-9]*$/.test(a.operationId)) {
    errors.push(`${key}: operationId must be lowerCamelCase identifier, got ${JSON.stringify(a.operationId)}`);
  } else if (opIds.has(a.operationId)) {
    errors.push(`${key}: duplicate operationId ${a.operationId} (also ${opIds.get(a.operationId)})`);
  } else {
    opIds.set(a.operationId, key);
    op.operationId = a.operationId;
  }

  if (!a.tag || typeof a.tag !== 'string') {
    errors.push(`${key}: missing English tag`);
  } else if (!englishTags[a.tag]) {
    errors.push(`${key}: English tag "${a.tag}" not declared in annotations.tags`);
  } else {
    usedEnglishTags.add(a.tag);
    op.tags = [a.tag];
  }

  if (!a.cli?.command || typeof a.cli.command !== 'string' || !CLI_NAME_RE.test(a.cli.command)) {
    errors.push(`${key}: x-cli-command must match ${CLI_NAME_RE}`);
  } else if (cliCommands.has(a.cli.command)) {
    errors.push(`${key}: duplicate x-cli-command "${a.cli.command}" (also ${cliCommands.get(a.cli.command)})`);
  } else {
    cliCommands.set(a.cli.command, key);
    op['x-cli-command'] = a.cli.command;
  }

  if (a.cli?.access !== 'read' && a.cli?.access !== 'write') {
    errors.push(`${key}: x-cli-access must be "read" or "write"`);
  } else {
    op['x-cli-access'] = a.cli.access;
  }
}

// Group-prefix collision: "a b" must not be a prefix of "a b c" (they would route ambiguously).
const names = [...cliCommands.keys()].sort();
for (let i = 0; i < names.length; i++) {
  for (let j = i + 1; j < names.length; j++) {
    if (names[j].startsWith(names[i] + ' ')) {
      errors.push(`x-cli-command collision: "${names[i]}" (${cliCommands.get(names[i])}) is a prefix of "${names[j]}" (${cliCommands.get(names[j])})`);
    }
  }
}

// Replace templated servers with a concrete default (runtime --base-url overrides).
spec.servers = [{ url: 'https://api.copilot.tencent.com/api/v1' }];
spec.openapi = '3.0.3';

// Build top-level tags block in the order declared by annotations.tags, only for used tags.
const declaredOrder = Object.keys(englishTags);
spec.tags = declaredOrder
  .filter((t) => usedEnglishTags.has(t))
  .map((name) => ({ name, description: englishTags[name] }));

// Sort paths and schemas for deterministic diffs.
spec.paths = Object.fromEntries(Object.entries(spec.paths).sort(([a], [b]) => a.localeCompare(b)));
if (spec.components?.schemas) {
  spec.components.schemas = Object.fromEntries(
    Object.entries(spec.components.schemas).sort(([a], [b]) => a.localeCompare(b)));
}

if (errors.length) {
  console.error(errors.join('\n'));
  process.exit(1);
}

const header = `# GENERATED by scripts/apply-workbuddy-annotations.mjs from docs/workbuddy/source.yaml + annotations.yaml.\n# Edit annotations.yaml (or source.yaml if the upstream spec changed), then re-run.\n`;
writeFileSync(outPath, header + YAML.stringify(spec, { lineWidth: 0, aliasDuplicateObjects: false }));
console.log(`wrote ${outPath}: ${opIds.size} operations, ${Object.keys(spec.paths).length} paths, ` +
  `${Object.keys(spec.components?.schemas ?? {}).length} schemas, ${spec.tags.length} tags`);
