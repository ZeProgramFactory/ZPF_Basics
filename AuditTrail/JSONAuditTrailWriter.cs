using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace ZPF.AT
{
   public class JSONAuditTrailWriter : IAuditTrailWriter, IAsyncAuditTrailWriter
   {
      private static readonly ConcurrentDictionary<string, SemaphoreSlim> FileLocks = new ConcurrentDictionary<string, SemaphoreSlim>(StringComparer.OrdinalIgnoreCase);
      private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
      private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
      {
         DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
      };

      private readonly string outputFile;
      private readonly SemaphoreSlim fileLock;

      public enum FileTypes { FullJSON, PartialJSON, JSONLines }
      private readonly FileTypes _FileType;

      public JSONAuditTrailWriter(string outputFile, FileTypes fileType = FileTypes.FullJSON)
      {
         if (outputFile == null) throw new ArgumentNullException(nameof(outputFile));

         this.outputFile = Path.GetFullPath(outputFile);
         this._FileType = fileType;
         fileLock = FileLocks.GetOrAdd(this.outputFile, _ => new SemaphoreSlim(1, 1));
      }

      public void Clean(AuditTrailViewModel sender)
      {
         if (sender == null) throw new ArgumentNullException(nameof(sender));

         fileLock.Wait();
         try
         {
            if (!File.Exists(outputFile)) return;

            List<AuditTrail> records = ReadRecords();
            while (records.Count > sender.MaxLines)
            {
               records.RemoveAt(0);
            }

            SaveRecords(records);
         }
         finally
         {
            fileLock.Release();
         }
      }

      public ObservableCollection<AuditTrail> LoadAuditTrail(AuditTrailViewModel sender, bool Filtered = true, long MaxRecords = 500)
      {
         if (sender == null) throw new ArgumentNullException(nameof(sender));
         if (MaxRecords < 0) throw new ArgumentOutOfRangeException(nameof(MaxRecords));

         fileLock.Wait();
         try
         {
            if (!File.Exists(outputFile)) return sender.Logs;

            List<AuditTrail> records = ReadRecords();
            while (records.Count > MaxRecords)
            {
               records.RemoveAt(0);
            }

            return new ObservableCollection<AuditTrail>(records);
         }
         finally
         {
            fileLock.Release();
         }
      }

      public void WriteLine(AuditTrailViewModel sender, AuditTrail message)
      {
         if (message == null) throw new ArgumentNullException(nameof(message));

         fileLock.Wait();
         try
         {
            if (_FileType == FileTypes.JSONLines)
            {
               File.AppendAllText(outputFile, JsonSerializer.Serialize(message, SerializerOptions) + Environment.NewLine, Utf8);
               return;
            }

            List<AuditTrail> records = ReadRecords();
            records.Add(message);
            SaveRecords(records);
         }
         finally
         {
            fileLock.Release();
         }
      }

      public async Task WriteLineAsync(AuditTrailViewModel sender, AuditTrail message, CancellationToken cancellationToken = default(CancellationToken))
      {
         if (message == null) throw new ArgumentNullException(nameof(message));

         await fileLock.WaitAsync(cancellationToken).ConfigureAwait(false);
         try
         {
            if (_FileType == FileTypes.JSONLines)
            {
               using (var stream = new FileStream(outputFile, FileMode.Append, FileAccess.Write, FileShare.Read, 4096, true))
               using (var writer = new StreamWriter(stream, Utf8))
               {
                  await writer.WriteLineAsync(JsonSerializer.Serialize(message, SerializerOptions)).ConfigureAwait(false);
               }
               return;
            }

            List<AuditTrail> records = await ReadRecordsAsync().ConfigureAwait(false);
            records.Add(message);
            await SaveRecordsAsync(records).ConfigureAwait(false);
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

      private List<AuditTrail> ReadRecords()
      {
         if (!File.Exists(outputFile)) return new List<AuditTrail>();

         if (_FileType == FileTypes.JSONLines)
         {
            var records = new List<AuditTrail>();
            foreach (string line in File.ReadAllLines(outputFile, Utf8))
            {
               if (!string.IsNullOrWhiteSpace(line))
               {
                  records.Add(DeserializeRecord(line));
               }
            }
            return records;
         }

         string json = File.ReadAllText(outputFile, Utf8);
         if (string.IsNullOrWhiteSpace(json)) return new List<AuditTrail>();
         if (_FileType == FileTypes.PartialJSON && !json.TrimEnd().EndsWith("]", StringComparison.Ordinal)) json += "]";

         return JsonSerializer.Deserialize<List<AuditTrail>>(json, SerializerOptions) ?? new List<AuditTrail>();
      }

      private async Task<List<AuditTrail>> ReadRecordsAsync()
      {
         if (!File.Exists(outputFile)) return new List<AuditTrail>();

         using (var reader = new StreamReader(outputFile, Utf8))
         {
            if (_FileType != FileTypes.JSONLines)
            {
               string json = await reader.ReadToEndAsync().ConfigureAwait(false);
               if (string.IsNullOrWhiteSpace(json)) return new List<AuditTrail>();
               if (_FileType == FileTypes.PartialJSON && !json.TrimEnd().EndsWith("]", StringComparison.Ordinal)) json += "]";
               return JsonSerializer.Deserialize<List<AuditTrail>>(json, SerializerOptions) ?? new List<AuditTrail>();
            }

            var records = new List<AuditTrail>();
            string? line;
            while ((line = await reader.ReadLineAsync().ConfigureAwait(false)) != null)
            {
               if (!string.IsNullOrWhiteSpace(line))
               {
                  records.Add(DeserializeRecord(line));
               }
            }
            return records;
         }
      }

      private static AuditTrail DeserializeRecord(string json)
      {
         return JsonSerializer.Deserialize<AuditTrail>(json, SerializerOptions)
            ?? throw new JsonException("An audit trail record cannot be null.");
      }

      private void SaveRecords(List<AuditTrail> records)
      {
         File.WriteAllText(outputFile, GetSerializedRecords(records), Utf8);
      }

      private async Task SaveRecordsAsync(List<AuditTrail> records)
      {
         using (var writer = new StreamWriter(outputFile, false, Utf8))
         {
            await writer.WriteAsync(GetSerializedRecords(records)).ConfigureAwait(false);
         }
      }

      private string GetSerializedRecords(List<AuditTrail> records)
      {
         if (_FileType == FileTypes.JSONLines)
         {
            if (records.Count == 0) return string.Empty;
            var lines = new List<string>(records.Count);
            foreach (AuditTrail record in records)
            {
               lines.Add(JsonSerializer.Serialize(record, SerializerOptions));
            }
            return string.Join(Environment.NewLine, lines) + Environment.NewLine;
         }

         string json = JsonSerializer.Serialize(records, SerializerOptions);
         return _FileType == FileTypes.PartialJSON ? json.Substring(0, json.Length - 1) : json;
      }
   }
}
