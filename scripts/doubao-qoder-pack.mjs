#!/usr/bin/env node
import { execSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { mkdirSync, mkdtempSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { parseArgs } from 'node:util';
import { parse as parseYaml } from 'yaml';
import { pluginZip } from './doubao-qoder-pack-zip.mjs';

const pluginName = 'doubao-qoder-admin-plugin';
const command = 'qoder-admin-doubao';
const root = fileURLToPath(new URL(`../plugins/${pluginName}/`, import.meta.url));
const skillName = 'qoder-enterprise-seats';
const skillDir = `skills/${skillName}`;
const rids = ['linux-x64', 'osx-arm64', 'win-x64'];
const number = '(?:0|[1-9][0-9]*)';
const identifier = `(?:${number}|[0-9]*[a-zA-Z-][0-9a-zA-Z-]*)`;
const versionPattern = new RegExp(`^${number}\\.${number}\\.${number}(?:-${identifier}(?:\\.${identifier})*)?$`);
const formatJson = data => `${JSON.stringify(data, null, 2)}\n`;
const read = path => readFileSync(join(root, path));
const assert = (condition, message) => { if (!condition) throw new Error(message); };
const npmFilename = version => `${command}-${version}.tgz`;

function httpsUrl(value) {
  // The full string is a literal Shell argument. Do not allow shell syntax, escapes,
  // query/fragment, credentials, path traversal, or URL parser normalization.
  assert(typeof value === 'string' && /^https:\/\/[A-Za-z0-9.-]+(?::[0-9]+)?\/[A-Za-z0-9._/-]*$/.test(value),
    'Expected a plain absolute HTTPS URL without credentials, query, fragment or shell syntax.');
  const url = new URL(value);
  assert(url.href === value && !url.pathname.startsWith('//'), 'Expected a canonical HTTPS URL.');
  return url;
}

function validateText(value, field, max, display = false) {
  assert(typeof value === 'string' && value.trim() && Buffer.byteLength(value) <= max, `Invalid ${field}.`);
  assert(!/(?:[A-Za-z0-9]\p{Script=Han}|\p{Script=Han}[A-Za-z0-9])/u.test(value), `Missing Chinese/English spacing in ${field}.`);
  if (display) assert(!/MCP|CLI|连接器|智能体|Agent/i.test(value), `Unsupported term in ${field}.`);
}

function renderZip(version, { 'tarball-url': tarballUrl, 'privacy-policy-url': privacyUrl, review, test }) {
  assert(test ? !tarballUrl && !review : tarballUrl, 'Use --test for a local fixture ZIP or pass --tarball-url for an installable ZIP.');
  assert(!review || privacyUrl, '--review requires --privacy-policy-url.');
  const tarball = npmFilename(version);
  const installUrl = httpsUrl(test ? `https://artifacts.example.invalid/${tarball}` : tarballUrl);
  assert(test || !/(?:^|\.)invalid$/.test(installUrl.hostname), 'Use --test for reserved .invalid URLs.');
  assert(installUrl.pathname.endsWith(`/${tarball}`), 'The install URL must point to the exact versioned npm tarball filename.');

  const manifest = JSON.parse(read('plugin.json'));
  assert(manifest.name === pluginName && /^[a-z0-9-]{1,63}$/.test(manifest.name), 'Invalid Plugin name.');
  validateText(manifest.description, 'Plugin description', 1024);
  const display = manifest.extensions['com.doubao'];
  assert(!Object.hasOwn(display, 'privacyPolicyUrl'), 'Provide the privacy URL at build time, not in the template.');
  if (privacyUrl) {
    const privacy = httpsUrl(privacyUrl);
    assert(!/(?:^|\.)(?:invalid|test|example|localhost)$/.test(privacy.hostname) &&
      !/(?:^|\.)example\.(?:com|net|org)$/.test(privacy.hostname), 'Provide the real provider privacy policy URL.');
    display.privacyPolicyUrl = privacy.href;
  }
  validateText(display.displayName.zh, 'Plugin display name', 63, true);
  validateText(display.displayDescription.zh, 'Plugin display description', 1024);

  const skillPath = `${skillDir}/SKILL.md`;
  const skill = read(skillPath);
  const frontMatter = /^---\r?\n([\s\S]*?)\r?\n---\r?\n/.exec(skill.toString('utf8'));
  assert(frontMatter, 'Missing Skill YAML front matter.');
  const metadata = parseYaml(frontMatter[1]);
  assert(metadata.name === skillName && /^[a-z0-9-]{1,63}$/.test(metadata.name), 'Skill name does not match its directory.');
  validateText(metadata.description, 'Skill description', 1024);
  validateText(metadata.metadata.display_name, 'Skill display name', 63, true);
  validateText(metadata.metadata.display_description, 'Skill display description', 1024);

  const cli = JSON.parse(read('com.doubao/cli.json'));
  const connectors = cli.connectors;
  assert(Object.keys(connectors).length === 1 && Object.hasOwn(connectors, command), 'Expected exactly one Qoder CLI connector.');
  const expected = {
    install: { default: ['npm install -g --ignore-scripts __QODER_TARBALL_URL__'] },
    versionCheck: { default: [`${command} --version`] },
    statusMatchRegex: '"logged_in"\\s*:\\s*true',
    auth: { default: [`${command} login --with-apikey`] },
    status: { default: [`${command} status`] },
    unAuth: { default: [`${command} logout`] },
    help: { default: [`${command} --help`] },
  };
  assert(Object.keys(connectors[command]).length === Object.keys(expected).length &&
    Object.entries(expected).every(([key, value]) => JSON.stringify(connectors[command][key]) === JSON.stringify(value)),
  'Unexpected CLI command template or auth fields.');
  connectors[command].install.default = [`npm install -g --ignore-scripts ${installUrl.href}`];

  // Package only these known files; the npm launcher, binaries and working-tree data cannot enter the ZIP.
  const iconPath = 'com.doubao/assets/plugin-icon.png';
  const skillIcon = `${skillDir}/assets/icon.png`;
  assert(display.icon === `./${iconPath}` && display.chatIcon === `./${iconPath}` &&
    metadata.metadata.icon === './assets/icon.png', 'Unexpected icon paths.');
  const icon = read(iconPath);
  assert(icon.length >= 33 && icon.subarray(0, 8).equals(Buffer.from('89504e470d0a1a0a', 'hex')) &&
    icon.toString('ascii', 12, 16) === 'IHDR' && icon.readUInt32BE(16) === 512 && icon.readUInt32BE(20) === 512,
  'Expected a 512×512 PNG icon.');
  return pluginZip(new Map([
    ['plugin.json', Buffer.from(formatJson(manifest))],
    ['com.doubao/cli.json', Buffer.from(formatJson(cli))],
    [iconPath, icon], [skillPath, skill], [skillIcon, icon],
  ]));
}

function packNpm(version, binaries, smokeRid) {
  assert(!smokeRid || rids.includes(smokeRid), 'Unsupported --smoke-rid.');
  const staging = mkdtempSync(join(tmpdir(), 'qoder-doubao-pack-'));
  try {
    const launcher = join(staging, 'launcher.mjs');
    writeFileSync(launcher, read('npm/launcher.mjs'), { mode: 0o755 });
    for (const rid of smokeRid ? [smokeRid] : rids) {
      const executable = rid === 'win-x64' ? `${command}.exe` : command;
      const source = join(binaries, rid, executable);
      const info = statSync(source, { throwIfNoEntry: false });
      assert(info?.isFile() && info.size > 0, `Missing native executable for ${rid}: ${source}`);
      const dest = join(staging, 'bin', rid, executable);
      mkdirSync(dirname(dest), { recursive: true });
      writeFileSync(dest, readFileSync(source), { mode: 0o755 });
    }
    writeFileSync(join(staging, 'package.json'), formatJson({
      name: command, version, description: 'Read-only Qoder connector CLI for Doubao',
      bin: { [command]: './launcher.mjs' }, files: ['launcher.mjs', 'bin/'], engines: { node: '>=22.13.0' },
    }));
    // npm is on PATH; the shell command is fixed, and user paths are passed via cwd, not interpolated.
    const [packed] = JSON.parse(execSync('npm pack --offline --ignore-scripts --json', { cwd: staging, encoding: 'utf8' }));
    assert(packed.filename === npmFilename(version) && packed.version === version, 'Unexpected npm pack result.');
    return readFileSync(join(staging, packed.filename));
  } finally {
    rmSync(staging, { recursive: true, force: true });
  }
}

function main() {
  const [mode, ...args] = process.argv.slice(2);
  assert(mode === 'zip' || mode === 'npm', 'Usage: doubao-qoder-pack.mjs <zip|npm> --version <semver> --out <dir>');
  const string = { type: 'string' };
  const bool = { type: 'boolean' };
  const { values } = parseArgs({ args, options: {
    version: string, out: string,
    ...(mode === 'zip' ? { 'tarball-url': string, 'privacy-policy-url': string, review: bool, test: bool }
      : { binaries: string, 'smoke-rid': string }),
  } });
  const { version, out } = values;
  assert(version && version.length <= 100 && version.trim() === version && versionPattern.test(version),
    '--version must be SemVer without build metadata.');
  assert(out, '--out is required.');

  let filename, bytes;
  if (mode === 'zip') {
    filename = `${pluginName}-${version}${values.test ? '-test' : ''}.zip`;
    bytes = renderZip(version, values);
  } else {
    assert(values.binaries, '--binaries is required.');
    const smoke = values['smoke-rid'];
    assert(smoke === undefined || rids.includes(smoke), 'Unsupported --smoke-rid.');
    filename = smoke ? `${command}-${version}-smoke-${smoke}.tgz` : npmFilename(version);
    bytes = packNpm(version, resolve(values.binaries), smoke);
  }
  const dir = resolve(out);
  mkdirSync(dir, { recursive: true });
  // Never silently replace an artifact with a different build of the same version.
  const path = join(dir, filename);
  const existing = statSync(path, { throwIfNoEntry: false });
  if (existing) assert(existing.isFile() && readFileSync(path).equals(bytes), `Existing artifact differs: ${path}`);
  else writeFileSync(path, bytes, { flag: 'wx' });
  writeFileSync(`${path}.sha256`, `${createHash('sha256').update(bytes).digest('hex')}  ${filename}\n`);
  console.log(path);
}

try {
  main();
} catch (error) {
  console.error(error.message);
  process.exitCode = 1;
}
