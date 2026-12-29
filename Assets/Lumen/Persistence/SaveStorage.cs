using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Lumen.Persistence
{
    public interface ISaveSerializer
    {
        string ToJson<T>(T value);
        T FromJson<T>(string json);
    }

    public interface ISaveStorage
    {
        bool Exists(string path);
        string ReadAllText(string path);
        void WriteTemp(string tempPath, string content);
        void CopyFile(string sourcePath, string destPath);
        void ReplaceAtomic(string tempPath, string targetPath);
        void DeleteIfExists(string path);
    }

    // Crash-safe filesystem storage using write-through flush and atomic replace/move.
    public sealed class FileSaveStorage : ISaveStorage
    {
        public bool Exists(string path) => !string.IsNullOrEmpty(path) && File.Exists(path);

        public string ReadAllText(string path) => File.ReadAllText(path, Encoding.UTF8);

        public void WriteTemp(string tempPath, string content)
        {
            string dir = Path.GetDirectoryName(tempPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            byte[] bytes = new UTF8Encoding(false).GetBytes(content);
            using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
            {
                fs.Write(bytes, 0, bytes.Length);
                fs.Flush(true);
            }
        }

        public void CopyFile(string sourcePath, string destPath)
        {
            string dir = Path.GetDirectoryName(destPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.Copy(sourcePath, destPath, true);
        }

        public void ReplaceAtomic(string tempPath, string targetPath)
        {
            string dir = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            if (File.Exists(targetPath))
            {
                try
                {
                    File.Replace(tempPath, targetPath, null, true);
                    return;
                }
                catch (IOException)
                {
                    // Fallback when filesystem does not support atomic File.Replace
                }
                File.Delete(targetPath);
            }
            File.Move(tempPath, targetPath);
        }

        public void DeleteIfExists(string path)
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    // Deterministic in-memory storage with programmable write-phase failure injection for ADR 002 tests.
    public enum WriteFaultMode
    {
        None = 0,
        FailBeforeTempWrite = 1,
        TruncateTempWrite = 2,
        FailAfterTempWriteBeforeBackup = 3,
        FailDuringBackupCopy = 4,
        FailDuringReplace = 5
    }

    public sealed class InMemorySaveStorage : ISaveStorage
    {
        readonly Dictionary<string, string> files = new Dictionary<string, string>(StringComparer.Ordinal);
        public WriteFaultMode NextFault { get; set; } = WriteFaultMode.None;

        public bool Exists(string path) => files.ContainsKey(path);
        public string ReadAllText(string path) => files[path];
        public void SetRaw(string path, string content) => files[path] = content;

        public void WriteTemp(string tempPath, string content)
        {
            if (NextFault == WriteFaultMode.FailBeforeTempWrite)
            {
                NextFault = WriteFaultMode.None;
                throw new IOException("Injected fault: FailBeforeTempWrite");
            }
            if (NextFault == WriteFaultMode.TruncateTempWrite)
            {
                NextFault = WriteFaultMode.None;
                files[tempPath] = content.Substring(0, Math.Max(1, content.Length / 2));
                throw new IOException("Injected fault: TruncateTempWrite");
            }
            files[tempPath] = content;
            if (NextFault == WriteFaultMode.FailAfterTempWriteBeforeBackup)
            {
                NextFault = WriteFaultMode.None;
                throw new IOException("Injected fault: FailAfterTempWriteBeforeBackup");
            }
        }

        public void CopyFile(string sourcePath, string destPath)
        {
            if (NextFault == WriteFaultMode.FailDuringBackupCopy)
            {
                NextFault = WriteFaultMode.None;
                throw new IOException("Injected fault: FailDuringBackupCopy");
            }
            files[destPath] = files[sourcePath];
        }

        public void ReplaceAtomic(string tempPath, string targetPath)
        {
            if (NextFault == WriteFaultMode.FailDuringReplace)
            {
                NextFault = WriteFaultMode.None;
                throw new IOException("Injected fault: FailDuringReplace");
            }
            files[targetPath] = files[tempPath];
            files.Remove(tempPath);
        }

        public void DeleteIfExists(string path) => files.Remove(path);
    }
}
