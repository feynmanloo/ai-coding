import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { crc32, inflateRawSync } from 'node:zlib';

const script = fileURLToPath(new URL('../../../scripts/doubao-qoder-pack.mjs', import.meta.url));
const version = '0.1.2-rc.1';
const archive = `doubao-qoder-admin-plugin-${version}`;
const cli = 'qoder-admin-doubao';
const npmName = `${cli}-${version}.tgz`;
const tarball = `https://packages.fixture.test/${npmName}`;

function temp(t) {
  const out = mkdtempSync(join(tmpdir(), 'doubao-pack-test-'));
  t.after(() => rmSync(out, { recursive: true, force: true }));
  return out;
}

function pack(out, mode, ...flags) {
  return spawnSync(process.execPath, [script, mode, '--version', version, '--out', out, ...flags], { encoding: 'utf8' });
}

function artifact(out, filename) {
  const data = readFileSync(join(out, filename));
  const hash = createHash('sha256').update(data).digest('hex');
  assert.equal(readFileSync(join(out, `${filename}.sha256`), 'utf8'), `${hash}  ${filename}\n`);
  return data;
}

function entries(zip) {
  const result = new Map();
  let offset = 0;
  while (zip.readUInt32LE(offset) === 0x04034b50) {
    assert.equal(zip.readUInt16LE(offset + 6), 0); // No encryption or indirect sizes.
    assert.equal(zip.readUInt16LE(offset + 8), 8);
    const nameStart = offset + 30;
    const nameEnd = nameStart + zip.readUInt16LE(offset + 26);
    const name = zip.toString('ascii', nameStart, nameEnd);
    assert(!result.has(name));
    const start = nameEnd + zip.readUInt16LE(offset + 28);
    const end = start + zip.readUInt32LE(offset + 18);
    const data = inflateRawSync(zip.subarray(start, end));
    assert.equal(data.length, zip.readUInt32LE(offset + 22));
    assert.equal(crc32(data), zip.readUInt32LE(offset + 14));
    result.set(name, data);
    offset = end;
  }
  assert.equal(zip.readUInt32LE(offset), 0x02014b50);
  assert.equal(zip.readUInt32LE(zip.length - 22), 0x06054b50);
  assert.equal(zip.readUInt32LE(zip.length - 6), offset);
  assert.equal(zip.readUInt16LE(zip.length - 12), result.size);
  return result;
}

test('builds a deterministic local ZIP with the required root and no binary', t => {
  const out = temp(t);
  const first = pack(out, 'zip', '--test');
  assert.equal(first.status, 0, first.stderr);
  const zip = artifact(out, `${archive}-test.zip`);
  const files = entries(zip);
  assert.deepEqual([...files.keys()], [
    'plugin.json', 'com.doubao/cli.json', 'com.doubao/assets/plugin-icon.png',
    'skills/qoder-enterprise-seats/SKILL.md', 'skills/qoder-enterprise-seats/assets/icon.png',
  ]);
  const manifest = JSON.parse(files.get('plugin.json'));
  assert.equal(manifest.name, 'doubao-qoder-admin-plugin');
  assert.equal(manifest.extensions['com.doubao'].privacyPolicyUrl, undefined);
  const config = JSON.parse(files.get('com.doubao/cli.json'));
  assert.deepEqual(config.connectors[cli], {
    install: { default: [`npm install -g --ignore-scripts https://artifacts.example.invalid/${npmName}`] },
    versionCheck: { default: [`${cli} --version`] },
    statusMatchRegex: '"logged_in"\\s*:\\s*true',
    auth: { default: [`${cli} login --with-apikey`] },
    status: { default: [`${cli} status`] },
    unAuth: { default: [`${cli} logout`] },
    help: { default: [`${cli} --help`] },
  });
  for (const [path, data] of files) {
    if (!path.endsWith('.png')) continue;
    assert.equal(data.readUInt32BE(16), 512);
    assert.equal(data.readUInt32BE(20), 512);
  }
  const second = pack(out, 'zip', '--test');
  assert.equal(second.status, 0, second.stderr);
  assert.deepEqual(artifact(out, `${archive}-test.zip`), zip);
});

test('renders a pinned install URL and check-only review metadata without contacting either host', t => {
  const out = temp(t);
  const privacy = 'https://policies.fixture.company/privacy';
  const result = pack(out, 'zip', '--tarball-url', tarball, '--review', '--privacy-policy-url', privacy);
  assert.equal(result.status, 0, result.stderr);
  const files = entries(artifact(out, `${archive}.zip`));
  const cliJson = JSON.parse(files.get('com.doubao/cli.json'));
  assert.equal(cliJson.connectors[cli].install.default[0], `npm install -g --ignore-scripts ${tarball}`);
  assert.equal(JSON.parse(files.get('plugin.json')).extensions['com.doubao'].privacyPolicyUrl, privacy);
  const changed = pack(out, 'zip', '--tarball-url', `https://different.fixture.test/${npmName}`);
  assert.equal(changed.status, 1);
  assert.match(changed.stderr, /Existing artifact differs/);
});

test('rejects unsafe, unversioned, or incomplete review configurations', t => {
  const out = temp(t);
  for (const flags of [
    [], ['--test', '--tarball-url', tarball], ['--tarball-url', tarball, '--review'],
    ['--tarball-url', `https://fixture.invalid/${npmName}`],
    ['--tarball-url', 'https://packages.fixture.test/qoder-admin-doubao-latest.tgz'],
    ['--tarball-url', tarball.replace('https:', 'http:')],
    ['--tarball-url', tarball.replace('packages.', 'name:secret@packages.')],
    ['--tarball-url', `${tarball}?token=value`], ['--tarball-url', `${tarball}#fragment`],
    ['--tarball-url', `${tarball};false`],
  ]) {
    const result = pack(out, 'zip', ...flags);
    assert.equal(result.status, 1, JSON.stringify(flags));
  }
});

test('refuses to assemble a multi-platform tarball with missing native binaries', t => {
  const out = temp(t);
  const result = pack(out, 'npm', '--binaries', out);
  assert.equal(result.status, 1);
  assert.match(result.stderr, /Missing native executable for linux-x64/);
});
