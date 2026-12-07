using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Qoder.Admin.Cli.Doubao;

// This isolates OS users, not other processes running as the connector's user.
internal sealed class DoubaoKeyStore(string directory)
{
    private const UnixFileMode DirectoryMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;
    private const UnixFileMode FileModeBits = UnixFileMode.UserRead | UnixFileMode.UserWrite;
    private string KeyPath => Path.Combine(directory, "key");

    internal static DoubaoKeyStore? ForCurrentUser()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return Path.IsPathFullyQualified(home) ? new(Path.Combine(home, ".qoder-admin-doubao")) : null;
    }

    internal QoderCredentials? Read()
    {
        const int MaxRecordBytes = 32 * 1024; // Includes JSON escaping of the longest legal Key and org ID.
        if (OperatingSystem.IsWindows() || !Directory.Exists(directory) || !File.Exists(KeyPath)) return null;
        if (!IsPrivateDirectory() || (File.GetAttributes(KeyPath) & (FileAttributes.ReparsePoint | FileAttributes.Directory)) != 0
            || File.GetUnixFileMode(KeyPath) != FileModeBits || new FileInfo(KeyPath).Length > MaxRecordBytes)
        {
            return null;
        }
        using var file = File.OpenRead(KeyPath);
        var bytes = new byte[MaxRecordBytes + 1];
        var length = file.ReadAtLeast(bytes, bytes.Length, throwOnEndOfStream: false);
        if (length == 0 || length > MaxRecordBytes || bytes[0] != (byte)'{') return null; // Old Key-only format requires login again.
        try
        {
            var credentials = JsonSerializer.Deserialize(bytes.AsSpan(0, length), DoubaoJsonContext.Default.QoderCredentials);
            return credentials is not null && DoubaoApp.ValidKey(credentials.Key) && DoubaoApp.ValidOrgId(credentials.OrgId)
                ? credentials : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    internal bool Clear()
    {
        if (!Directory.Exists(directory)) return true;
        if (!IsPrivateDirectory()) return false;
        File.Delete(KeyPath);
        return true;
    }

    internal void Save(QoderCredentials credentials)
    {
        if (OperatingSystem.IsWindows()) throw new PlatformNotSupportedException();
        Directory.CreateDirectory(directory, DirectoryMode);
        if (!IsPrivateDirectory()) throw new IOException("Credential directory is not private.");
        var tempPath = Path.Combine(directory, $".key-{Guid.NewGuid():N}");
        try
        {
            using (var file = new FileStream(tempPath, new FileStreamOptions
            {
                Mode = FileMode.CreateNew, Access = FileAccess.Write, UnixCreateMode = FileModeBits,
            }))
            {
                JsonSerializer.Serialize(file, credentials, DoubaoJsonContext.Default.QoderCredentials);
            }
            File.Move(tempPath, KeyPath, overwrite: true);
        }
        finally { File.Delete(tempPath); }
    }

    private bool IsPrivateDirectory() => !OperatingSystem.IsWindows()
        && (File.GetAttributes(directory) & FileAttributes.ReparsePoint) == 0 && File.GetUnixFileMode(directory) == DirectoryMode;

    internal static CredentialSummary Summarize(string key, string source) => new(source,
        key[..Math.Min(7, key.Length / 4)], Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(key)))[..8]);
}
