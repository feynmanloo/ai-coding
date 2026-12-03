import { crc32, deflateRawSync } from 'node:zlib';

// The Plugin has a fixed, tiny set of files. Write a regular ZIP (no encryption,
// symlinks or extra metadata) without requiring a platform-specific zip tool.
export function pluginZip(files) {
  if (!files.has('plugin.json') || files.size > 1024) throw new Error('Invalid Plugin ZIP root or entry count.');
  const locals = [];
  const directory = [];
  let offset = 0;
  let expanded = 0;
  for (const [path, bytes] of files) {
    if (!/^(?:[A-Za-z0-9-][A-Za-z0-9._-]*\/)*[A-Za-z0-9-][A-Za-z0-9._-]*$/.test(path) ||
        path.startsWith('__MACOSX/') || [...files.keys()].some(other => other.startsWith(`${path}/`))) {
      throw new Error('Invalid or conflicting Plugin ZIP path.');
    }
    expanded += bytes.length;
    if (bytes.length > 2_000_000 || expanded > 8_000_000) throw new Error('Plugin ZIP exceeds uncompressed size limits.');
    const name = Buffer.from(path);
    const compressed = deflateRawSync(bytes);
    const crc = crc32(bytes);

    const local = Buffer.alloc(30);
    local.writeUInt32LE(0x04034b50, 0);
    local.writeUInt16LE(20, 4); // ZIP format 2.0 for deflate.
    local.writeUInt16LE(8, 8); // Method: deflate, name is ASCII, no flags.
    local.writeUInt16LE(0x21, 12); // DOS date: 1980-01-01 (reproducible).
    local.writeUInt32LE(crc, 14);
    local.writeUInt32LE(compressed.length, 18);
    local.writeUInt32LE(bytes.length, 22);
    local.writeUInt16LE(name.length, 26);
    locals.push(local, name, compressed);

    const central = Buffer.alloc(46);
    central.writeUInt32LE(0x02014b50, 0);
    central.writeUInt16LE(0x0314, 4); // Creator: ZIP format 2.0, Unix mode below.
    local.copy(central, 6, 4, 28); // Extraction version through filename length.
    central.writeUInt32LE(0o100644 * 65536, 38);
    central.writeUInt32LE(offset, 42);
    directory.push(central, name);
    offset += local.length + name.length + compressed.length;
  }
  const end = Buffer.alloc(22);
  end.writeUInt32LE(0x06054b50, 0);
  end.writeUInt16LE(files.size, 8);
  end.writeUInt16LE(files.size, 10);
  end.writeUInt32LE(directory.reduce((size, bytes) => size + bytes.length, 0), 12);
  end.writeUInt32LE(offset, 16);
  const zip = Buffer.concat([...locals, ...directory, end]);
  if (zip.length > 16_000_000) throw new Error('Plugin ZIP exceeds compressed size limit.');
  return zip;
}
