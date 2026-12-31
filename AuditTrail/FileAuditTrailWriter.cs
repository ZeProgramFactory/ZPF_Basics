using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ZPF.AT
{
   public class FileAuditTrailWriter : IAuditTrailWriter, IAsyncAuditTrailWriter
   {
      private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
      private readonly string outputFile;
      private readonly bool DebugOutput;
      private readonly SemaphoreSlim fileLock = new SemaphoreSlim(1, 1);

      public FileAuditTrailWriter(string outputFile, bool DebugOutput = true)
      {
         this.outputFile = outputFile ?? throw new ArgumentNullException(nameof(outputFile));
         this.DebugOutput = DebugOutput;
      }

      public void Clean(AuditTrailViewModel sender)
      {
         if (sender == null) throw new ArgumentNullException(nameof(sender));

         fileLock.Wait();
         try
         {
            if (!File.Exists(outputFile)) return;

            List<string> lines = new List<string>(File.ReadAllLines(outputFile, Utf8));
            while (lines.Count > sender.MaxLines)
            {
               lines.RemoveAt(0);
            }

            File.WriteAllText(outputFile, string.Join(Environment.NewLine, lines), Utf8);
         }
         finally
         {
            fileLock.Release();
         }
      }

      public ObservableCollection<AuditTrail> LoadAuditTrail(AuditTrailViewModel sender, bool Filtered = true, long MaxRecords = 500)
      {
         return sender.Logs;
      }

      public void WriteLine(AuditTrailViewModel sender, AuditTrail message)
      {
         if (sender == null) throw new ArgumentNullException(nameof(sender));
         if (message == null) throw new ArgumentNullException(nameof(message));

         string line = sender.FormatLine(message);
         fileLock.Wait();
         try
         {
            if (DebugOutput) Debug.WriteLine(line);

            var lines = new List<string> { line };
            if (message.Level == ErrorLevel.Critical && !string.IsNullOrEmpty(message.DataOut))
            {
               lines.Add(message.DataOut);
            }
            File.AppendAllLines(outputFile, lines, Utf8);
         }
         finally
         {
            fileLock.Release();
         }
      }

      public async Task WriteLineAsync(AuditTrailViewModel sender, AuditTrail message, CancellationToken cancellationToken = default(CancellationToken))
      {
         if (sender == null) throw new ArgumentNullException(nameof(sender));
         if (message == null) throw new ArgumentNullException(nameof(message));

         string line = sender.FormatLine(message);
         await fileLock.WaitAsync(cancellationToken).ConfigureAwait(false);
         try
         {
            if (DebugOutput) Debug.WriteLine(line);

            using (var stream = new FileStream(outputFile, FileMode.Append, FileAccess.Write, FileShare.Read, 4096, true))
            using (var writer = new StreamWriter(stream, Utf8))
            {
               await writer.WriteLineAsync(line).ConfigureAwait(false);
               if (message.Level == ErrorLevel.Critical && !string.IsNullOrEmpty(message.DataOut))
               {
                  await writer.WriteLineAsync(message.DataOut).ConfigureAwait(false);
               }
            }
         }
         finally
         {
            fileLock.Release();
         }
      }

      public long Begin(AuditTrailViewModel sender, AuditTrail message)
      {
         WriteLine(sender, message);
         return 1;
      }

      public void End(AuditTrailViewModel sender, long parent, ErrorLevel errorLevel, string message, string dataOutType, string dataOut)
      {
         WriteLine(sender, new AuditTrail { Level = errorLevel, Message = message, DataOutType = dataOutType, DataOut = dataOut });
      }
   }
}
