using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace DocFlow.Infrastructure.Services;

internal static class ExecutableLocator
{
    public static string Resolve(string? configuredPath, string executableName)
    {
        var candidates = new List<string>();

        if (!string.IsNullOrWhiteSpace(configuredPath))
            candidates.Add(configuredPath.Trim());

        var envVarName = executableName.Equals("pg_dump", StringComparison.OrdinalIgnoreCase)
            ? "PG_DUMP_PATH"
            : executableName.Equals("pg_restore", StringComparison.OrdinalIgnoreCase)
                ? "PG_RESTORE_PATH"
                : null;

        if (!string.IsNullOrWhiteSpace(envVarName))
        {
            var envValue = Environment.GetEnvironmentVariable(envVarName);
            if (!string.IsNullOrWhiteSpace(envValue))
                candidates.Add(envValue.Trim());
        }

        candidates.Add(executableName);
        if (OperatingSystem.IsWindows() && !executableName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            candidates.Add($"{executableName}.exe");

        foreach (var candidate in candidates)
        {
            if (TryResolveCandidate(candidate, out var resolved))
                return resolved;
        }

        if (OperatingSystem.IsWindows())
        {
            foreach (var resolved in SearchCommonWindowsPostgresLocations(executableName))
                return resolved;

            foreach (var resolved in SearchWindowsRegistryLocations(executableName))
                return resolved;
        }

        throw new FileNotFoundException(
            $"No se encontró '{executableName}'. Configura BackupSettings o la variable de entorno correspondiente para apuntar al binario real.");
    }

    private static bool TryResolveCandidate(string candidate, out string resolved)
    {
        resolved = string.Empty;

        if (string.IsNullOrWhiteSpace(candidate))
            return false;

        if (Path.IsPathRooted(candidate))
        {
            if (File.Exists(candidate))
            {
                resolved = candidate;
                return true;
            }

            return false;
        }

        foreach (var pathDir in GetPathDirectories())
        {
            var fullPath = Path.Combine(pathDir, candidate);
            if (File.Exists(fullPath))
            {
                resolved = fullPath;
                return true;
            }
        }

        return false;
    }

    private static IEnumerable<string> GetPathDirectories()
    {
        var path = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrWhiteSpace(path))
            yield break;

        foreach (var dir in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (Directory.Exists(dir))
                yield return dir;
        }
    }

    private static IEnumerable<string> SearchCommonWindowsPostgresLocations(string executableName)
    {
        var exe = executableName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
            ? executableName
            : $"{executableName}.exe";

        var roots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFilesX86),
        }
        .Where(root => !string.IsNullOrWhiteSpace(root) && Directory.Exists(root))
        .Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var root in roots)
        {
            var postgresRoot = Path.Combine(root, "PostgreSQL");
            if (!Directory.Exists(postgresRoot))
                continue;

            foreach (var versionDir in Directory.EnumerateDirectories(postgresRoot))
            {
                var candidate = Path.Combine(versionDir, "bin", exe);
                if (File.Exists(candidate))
                    yield return candidate;
            }
        }
    }

    private static IEnumerable<string> SearchWindowsRegistryLocations(string executableName)
    {
        var exe = executableName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
            ? executableName
            : $"{executableName}.exe";

        var registryPaths = new[]
        {
            @"SOFTWARE\PostgreSQL\Installations",
            @"SOFTWARE\WOW6432Node\PostgreSQL\Installations",
        };

        foreach (var registryPath in registryPaths)
        {
            using var baseKey = Registry.LocalMachine.OpenSubKey(registryPath);
            if (baseKey is null)
                continue;

            foreach (var subKeyName in baseKey.GetSubKeyNames())
            {
                using var subKey = baseKey.OpenSubKey(subKeyName);
                if (subKey is null)
                    continue;

                var installDir = subKey.GetValue("Base Directory") as string
                    ?? subKey.GetValue("InstallDir") as string
                    ?? subKey.GetValue("Location") as string;

                if (string.IsNullOrWhiteSpace(installDir))
                    continue;

                var candidate = Path.Combine(installDir.Trim(), "bin", exe);
                if (File.Exists(candidate))
                    yield return candidate;
            }
        }
    }
}
