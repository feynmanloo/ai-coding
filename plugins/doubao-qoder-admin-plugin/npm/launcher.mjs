#!/usr/bin/env node
import { spawnSync } from 'node:child_process';
import { realpathSync } from 'node:fs';
import { constants } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

export function selectRid(platform, arch, glibcVersion) {
  if (platform === 'darwin' && arch === 'arm64') return 'osx-arm64';
  if (platform === 'win32' && arch === 'x64') return 'win-x64';
  if (platform !== 'linux' || arch !== 'x64') return undefined;
  const match = /^(\d+)\.(\d+)(?:\.\d+)*$/.exec(glibcVersion ?? '');
  if (!match) return undefined; // musl or an unknown runtime: fail closed.
  const major = Number(match[1]);
  const minor = Number(match[2]);
  return major > 2 || (major === 2 && minor >= 35) ? 'linux-x64' : undefined;
}

function fail(code, message) {
  process.stderr.write(`${JSON.stringify({ error: { exitCode: 1, code, message } })}\n`);
  return 1;
}

function run() {
  let glibcVersion;
  if (process.platform === 'linux' && process.arch === 'x64') {
    // Do not invoke ldd, trust an environment override, or print the report.
    process.report.excludeEnv = true;
    glibcVersion = process.report.getReport().header.glibcVersionRuntime;
  }
  const rid = selectRid(process.platform, process.arch, glibcVersion);
  if (!rid) {
    return fail('UnsupportedPlatform', 'Supported platforms: Linux x64 with glibc 2.35+, macOS arm64, Windows x64.');
  }

  const bin = rid === 'win-x64' ? 'qoder-admin-doubao.exe' : 'qoder-admin-doubao';
  const launcher = realpathSync(fileURLToPath(import.meta.url));
  const result = spawnSync(join(dirname(launcher), 'bin', rid, bin), process.argv.slice(2), {
    shell: false,
    stdio: 'inherit',
    windowsHide: true,
  });
  if (result.error) return fail('BinaryUnavailable', 'The native executable could not be started. Check the installed package.');
  if (result.signal) return 128 + (constants.signals[result.signal] ?? 0);
  return result.status ?? fail('BinaryUnavailable', 'The native executable did not return an exit code.');
}

if (process.argv[1] && realpathSync(process.argv[1]) === fileURLToPath(import.meta.url)) {
  try {
    process.exitCode = run();
  } catch {
    process.exitCode = fail('LauncherError', 'Could not start qoder-admin-doubao. Check the installed package and Node.js runtime.');
  }
}
