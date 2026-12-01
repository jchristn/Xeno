namespace Xeno.Publisher
{
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    /// File system helpers shared by channels.
    /// </summary>
    public static class FileSystemUtil
    {
        /// <summary>
        /// Copies a directory tree, preserving Unix file modes, and replaces files that already exist.
        /// </summary>
        /// <param name="source">Directory to copy.</param>
        /// <param name="destination">Destination directory; created when missing.</param>
        /// <exception cref="DirectoryNotFoundException">The source does not exist.</exception>
        public static void CopyTree(string source, string destination)
        {
            if (!Directory.Exists(source)) throw new DirectoryNotFoundException("Directory not found: " + source);
            Directory.CreateDirectory(destination);
            foreach (string directory in Directory.GetDirectories(source, "*", SearchOption.AllDirectories))
            {
                Directory.CreateDirectory(Path.Combine(destination, Path.GetRelativePath(source, directory)));
            }

            foreach (string file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
            {
                File.Copy(file, Path.Combine(destination, Path.GetRelativePath(source, file)), true);
            }
        }

        /// <summary>
        /// Deletes a directory when it exists and creates it empty.
        /// </summary>
        /// <param name="path">Directory.</param>
        /// <returns>The path.</returns>
        public static string Reset(string path)
        {
            if (Directory.Exists(path)) Directory.Delete(path, true);
            Directory.CreateDirectory(path);
            return path;
        }

        /// <summary>
        /// Total size in bytes of every file under a directory. Symbolic links are not counted or followed.
        /// </summary>
        /// <param name="path">Directory.</param>
        /// <returns>Size in bytes, or 0 when the directory does not exist.</returns>
        public static long Size(string path)
        {
            long total = 0;
            foreach (FileInfo file in Files(path))
            {
                total += file.Length;
            }

            return total;
        }

        /// <summary>
        /// Every regular file under a directory, recursively, without following symbolic links. .NET's
        /// <see cref="SearchOption.AllDirectories"/> follows links to directories on macOS and Linux, so a staged
        /// <c>Applications -> /Applications</c> link (the .dmg's drag target) would walk the whole of /Applications,
        /// which on a CI runner with several Xcodes runs the job out of memory.
        /// </summary>
        /// <param name="path">Directory.</param>
        /// <returns>Files, or none when the directory does not exist.</returns>
        public static IEnumerable<FileInfo> Files(string path)
        {
            if (!Directory.Exists(path)) yield break;
            Stack<DirectoryInfo> pending = new Stack<DirectoryInfo>();
            pending.Push(new DirectoryInfo(path));
            while (pending.Count > 0)
            {
                foreach (FileSystemInfo entry in pending.Pop().EnumerateFileSystemInfos())
                {
                    if (entry.LinkTarget != null) continue;
                    if (entry is DirectoryInfo directory) pending.Push(directory);
                    else if (entry is FileInfo file) yield return file;
                }
            }
        }

        /// <summary>
        /// Writes text with Unix line endings, which shell scripts, plists, and desktop entries need even when the
        /// Publisher runs on Windows.
        /// </summary>
        /// <param name="path">File to write.</param>
        /// <param name="text">Content.</param>
        public static void WriteUnixText(string path, string text)
        {
            File.WriteAllText(path, text.Replace("\r\n", "\n", System.StringComparison.Ordinal));
        }
    }
}
