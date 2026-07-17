using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Hosting;

namespace Scrap_purchasing_distribution.Services
{
    public static class VisitCounterService
    {
        private const string CounterFilePath = "~/App_Data/visit-counts.json";
        private static readonly object SyncRoot = new object();

        public static void IncrementToday()
        {
            lock (SyncRoot)
            {
                try
                {
                    var counters = ReadCounters();
                    var today = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                    long currentCount;
                    counters.TryGetValue(today, out currentCount);
                    counters[today] = checked(currentCount + 1);

                    var retentionDate = DateTime.Today.AddDays(-365);
                    var expiredKeys = counters.Keys
                        .Where(key =>
                        {
                            DateTime date;
                            return DateTime.TryParseExact(
                                key,
                                "yyyy-MM-dd",
                                CultureInfo.InvariantCulture,
                                DateTimeStyles.None,
                                out date)
                                && date < retentionDate;
                        })
                        .ToList();

                    foreach (var key in expiredKeys)
                    {
                        counters.Remove(key);
                    }

                    WriteCounters(counters);
                }
                catch (IOException)
                {
                    // Không làm gián đoạn request nếu bộ đếm tạm thời không ghi được.
                }
                catch (UnauthorizedAccessException)
                {
                    // App_Data cần quyền ghi của IIS application pool.
                }
                catch (OverflowException)
                {
                    // Không tăng thêm khi bộ đếm đã đạt giới hạn Int64.
                }
            }
        }

        public static long GetTodayCount()
        {
            lock (SyncRoot)
            {
                try
                {
                    var counters = ReadCounters();
                    var today = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                    long count;
                    return counters.TryGetValue(today, out count) ? count : 0L;
                }
                catch (IOException)
                {
                    return 0L;
                }
                catch (UnauthorizedAccessException)
                {
                    return 0L;
                }
            }
        }

        private static Dictionary<string, long> ReadCounters()
        {
            var path = HostingEnvironment.MapPath(CounterFilePath);
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return new Dictionary<string, long>(StringComparer.Ordinal);
            }

            try
            {
                var json = File.ReadAllText(path);
                return JsonConvert.DeserializeObject<Dictionary<string, long>>(json)
                    ?? new Dictionary<string, long>(StringComparer.Ordinal);
            }
            catch (JsonException)
            {
                return new Dictionary<string, long>(StringComparer.Ordinal);
            }
        }

        private static void WriteCounters(Dictionary<string, long> counters)
        {
            var path = HostingEnvironment.MapPath(CounterFilePath);
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            var directory = Path.GetDirectoryName(path);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonConvert.SerializeObject(counters, Formatting.Indented);
            File.WriteAllText(path, json);
        }
    }
}
