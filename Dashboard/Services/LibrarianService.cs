using System.IO;
using Dashboard.Engines;

namespace Dashboard.Services;

/// <summary>
/// Copies artifacts between the workspace's Jobs/Lesson/Brain trees and per-agent sandboxes.
/// All paths ultimately originate from JSON payloads - including payloads embedded in an
/// agent's own LLM-generated [COMMAND] blocks - so every resolved path is verified to stay
/// inside the expected root before any file I/O happens, to prevent path traversal
/// (e.g. a crafted "../../secrets.txt" or "..\\..\\whatever" segment).
/// </summary>
public static class LibrarianService
{

    public static void AppendArtifact(string rootDir, string relativePath, string content)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            throw new ArgumentException("Path must not be empty.", nameof(relativePath));

        var resolvedPath = ResolveAndRequireWithinRoot(rootDir, relativePath, "Append target");
        var dir = Path.GetDirectoryName(resolvedPath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        File.AppendAllText(resolvedPath, content + Environment.NewLine);
        File.SetLastWriteTime(resolvedPath, DateTime.Now);
    }

    public static void StageArtifact(string rootDir, string relativePath, string agentName)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            throw new ArgumentException("Artifact path must not be empty.", nameof(relativePath));

        // If the path begins with top-level root folders like Jobs/ or Lesson/, resolve directly against rootDir
        var normalized = relativePath.Replace('\\', '/').TrimStart('/');

        string candidateRelative = normalized.StartsWith("Jobs/", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("Lesson/", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("Brain/", StringComparison.OrdinalIgnoreCase)
                ? normalized
                : Path.Combine("Brain", normalized);

        var sourcePath = ResolveAndRequireWithinRoot(rootDir, candidateRelative, "Artifact path");

        if (!File.Exists(sourcePath))
        {
            throw new FileNotFoundException($"Artifact not found: {sourcePath}", sourcePath);
        }

        var safeFileName = RequireBareFileName(Path.GetFileName(sourcePath), "Artifact file name");
        var targetDir = ResolveAndRequireWithinRoot(rootDir, Path.Combine("SandBoxes", RequireBareFileName(agentName, "Agent name")), "Sandbox directory");
        Directory.CreateDirectory(targetDir);

        var targetPath = Path.Combine(targetDir, safeFileName);
        File.Copy(sourcePath, targetPath, overwrite: true);
        File.SetLastWriteTime(targetPath, DateTime.Now);
    }

    public static void PromoteArtifact(string rootPath, string sourceAgent, string fileName, string relativeBrainDestination)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name must not be empty.", nameof(fileName));

        // fileName must be a bare file name - never a path - so it can't escape the sandbox or
        // the destination directory via "..", absolute paths, or nested subdirectories.
        var safeFileName = RequireBareFileName(fileName, "File name");
        var safeSourceAgent = RequireBareFileName(sourceAgent, "Source agent name");

        var cleanRoot = AgentEngine.NormalizePath(rootPath).TrimEnd('/');

        var sandboxFile = ResolveAndRequireWithinRoot(cleanRoot, Path.Combine("SandBoxes", safeSourceAgent, safeFileName), "Sandbox artifact path");
        if (!File.Exists(sandboxFile))
            throw new FileNotFoundException($"Sandbox artifact not found: {sandboxFile}");

        var cleanRelDest = AgentEngine.NormalizePath(relativeBrainDestination).TrimStart('/');
        var relativeTarget = cleanRelDest.StartsWith("Brain/", StringComparison.OrdinalIgnoreCase)
            ? cleanRelDest
            : $"Brain/{cleanRelDest}";

        var targetBrainDir = ResolveAndRequireWithinRoot(cleanRoot, relativeTarget, "Promotion destination");
        Directory.CreateDirectory(targetBrainDir);

        var destination = Path.Combine(targetBrainDir, safeFileName);
        File.Copy(sandboxFile, destination, overwrite: true);
        File.SetLastWriteTime(destination, DateTime.Now);
    }

    /// <summary>
    /// Rejects any value that isn't a single path segment (no directory separators, no "..", not rooted).
    /// Used for values that are supposed to be a bare file or directory name (file names, agent names).
    /// </summary>
    internal static string RequireBareFileName(string? value, string what)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{what} must not be empty.");

        var candidate = value.Trim();
        var bareName = Path.GetFileName(candidate.Replace('\\', '/'));

        if (string.IsNullOrEmpty(bareName) ||
            bareName != candidate ||
            candidate.Contains("..") ||
            Path.IsPathRooted(candidate))
        {
            throw new InvalidOperationException($"{what} '{value}' is not a valid bare file name.");
        }

        return bareName;
    }

    /// <summary>
    /// Combines rootDir with a relative path and verifies the fully-resolved, canonical result
    /// still lives under rootDir - blocking "../" traversal regardless of how it's encoded.
    /// </summary>
    internal static string ResolveAndRequireWithinRoot(string rootDir, string relativePath, string what)
    {
        var fullRoot = Path.GetFullPath(AgentEngine.NormalizePath(rootDir));
        var combined = Path.GetFullPath(Path.Combine(fullRoot, relativePath));

        var rootWithSeparator = fullRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;

        if (!combined.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(combined, fullRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"{what} '{relativePath}' resolves outside the workspace root and was rejected.");
        }

        return AgentEngine.NormalizePath(combined);
    }
}