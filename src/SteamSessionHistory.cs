using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace FarmHoras
{
    internal static class SteamSessionHistory
    {
        private static readonly Regex StartLine = new Regex(
            @"^\[(.{19})\] AppID (\d+) adding PID (\d+) as a tracked process .*FarmHoras\.exe"" --idle (\d+) (\d+) [0-9a-f]{32} (\d+) \d+ (\d+)""?$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex EndLine = new Regex(
            @"^\[(.{19})\] AppID (\d+) no longer tracking PID (\d+), exit code -?\d+$",
            RegexOptions.CultureInvariant);

        internal struct Session
        {
            internal DateTime StartUtc;
            internal DateTime EndUtc;
            internal DateTime DeadlineUtc;
        }

        internal static Dictionary<uint, Session> Read(uint account, string farmLog, string steamLog, DateTime reservationWriteUtc)
        {
            var sessions = new Dictionary<uint, Session>();
            if (!File.Exists(farmLog) || !File.Exists(steamLog))
            {
                return sessions;
            }

            var launches = ReadLaunches(farmLog);
            var processes = new Dictionary<uint, int>();
            foreach (string line in ReadShared(steamLog))
            {
                var start = StartLine.Match(line);
                uint appId;
                int pid;
                DateTime when;
                if (start.Success && uint.TryParse(start.Groups[2].Value, out appId) &&
                    int.TryParse(start.Groups[3].Value, out pid) &&
                    DateTime.TryParseExact(start.Groups[1].Value, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeLocal | DateTimeStyles.AdjustToUniversal, out when))
                {
                    DateTime launch;
                    long deadline;
                    uint loggedAccount;
                    if (start.Groups[2].Value == start.Groups[4].Value &&
                        uint.TryParse(start.Groups[7].Value, out loggedAccount) && loggedAccount == account &&
                        long.TryParse(start.Groups[6].Value, out deadline) && deadline > when.Ticks && deadline <= DateTime.MaxValue.Ticks &&
                        launches.TryGetValue(appId, out launch) &&
                        (launch - reservationWriteUtc).Duration() <= TimeSpan.FromSeconds(15) &&
                        (when - launch).Duration() <= TimeSpan.FromSeconds(15))
                    {
                        sessions[appId] = new Session { StartUtc = when, DeadlineUtc = new DateTime(deadline, DateTimeKind.Utc) };
                        processes[appId] = pid;
                    }
                    continue;
                }

                var end = EndLine.Match(line);
                Session session;
                int worker;
                if (end.Success && uint.TryParse(end.Groups[2].Value, out appId) &&
                    int.TryParse(end.Groups[3].Value, out pid) && processes.TryGetValue(appId, out worker) && worker == pid &&
                    sessions.TryGetValue(appId, out session) &&
                    DateTime.TryParseExact(end.Groups[1].Value, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture,
                        DateTimeStyles.AssumeLocal | DateTimeStyles.AdjustToUniversal, out when) && when >= session.StartUtc)
                {
                    session.EndUtc = when;
                    sessions[appId] = session;
                    processes.Remove(appId);
                }
            }

            foreach (var id in processes.Keys)
            {
                sessions.Remove(id);
            }
            return sessions;
        }

        private static Dictionary<uint, DateTime> ReadLaunches(string path)
        {
            var launches = new Dictionary<uint, DateTime>();
            foreach (string line in ReadShared(path))
            {
                var parts = line.Split(new[] { " | " }, 3, StringSplitOptions.None);
                DateTimeOffset time;
                uint id;
                if (parts.Length == 3 &&
                    (parts[2] == "Inicializando a Steamworks." || parts[2] == "Iniciando rodada de ajuste fino.") &&
                    uint.TryParse(parts[1], out id) &&
                    DateTimeOffset.TryParseExact(parts[0], "yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture, DateTimeStyles.None, out time))
                {
                    launches[id] = time.UtcDateTime;
                }
            }
            return launches;
        }

        private static IEnumerable<string> ReadShared(string path)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var reader = new StreamReader(stream))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    yield return line;
                }
            }
        }
    }
}
