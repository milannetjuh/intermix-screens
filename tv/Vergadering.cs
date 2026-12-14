// Vergaderruimte: afspraken uit een agenda-link (iCal/ICS, zoals een gepubliceerde Outlook- of Google-agenda).
// De tv haalt elke 5 minuten de links op die in zijn dia's staan (veld "ics") en schrijft de afspraken van
// gisteren tot over een week naar vergaderingen.js, zodat de dia Vergaderruimte ze kan tonen.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

static partial class IntermixTV
{
    class Meeting { public string Title = "", Place = "", Uid = ""; public DateTime Start, End; public bool AllDay; }
    static readonly Dictionary<string, string> lastMeetings = new Dictionary<string, string>();

    static string IcsUrl(string u)
    {
        u = (u ?? "").Trim();
        if (u.StartsWith("webcal://", StringComparison.OrdinalIgnoreCase)) u = "https://" + u.Substring(9);
        return Regex.IsMatch(u, "^https?://", RegexOptions.IgnoreCase) ? u : "";
    }

    // Alle agenda-links in de dia's van deze tv
    static List<string> MeetingLinks()
    {
        List<string> r = new List<string>();
        try
        {
            string dj = Path.Combine(MediaDir, SlidesFile);
            if (!File.Exists(dj)) return r;
            foreach (Match m in Regex.Matches(File.ReadAllText(dj, Encoding.UTF8), "\"ics\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\""))
            {
                string u = IcsUrl(Regex.Unescape(m.Groups[1].Value));
                if (u.Length > 0 && !r.Contains(u)) r.Add(u);
            }
        }
        catch { }
        return r;
    }

    static void FetchMeetingsAsync()
    {
        System.Threading.ThreadPool.QueueUserWorkItem(_ =>
        {
            List<string> links = MeetingLinks();
            StringBuilder sb = new StringBuilder("window.MEETINGS = {");
            bool first = true;
            foreach (string u in links)
            {
                string json;
                try { json = MeetingsJson(u); lock (lastMeetings) lastMeetings[u] = json; }
                catch (Exception ex)
                {
                    lock (lastMeetings) lastMeetings.TryGetValue(u, out json);
                    Log("Agenda ophalen mislukt (de laatste afspraken blijven staan): " + ex.GetBaseException().Message);
                }
                if (json == null) continue;
                sb.Append((first ? "" : ",") + JsString(u) + ":" + json); first = false;
            }
            sb.Append("};\nwindow.MEETINGS_TIME = " + JsString(DateTime.Now.ToString("s")) + ";\n");
            try { File.WriteAllText(Path.Combine(Dir, "vergaderingen.js"), sb.ToString(), new UTF8Encoding(false)); } catch { }
        });
    }

    static string MeetingsJson(string url)
    {
        ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
        HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
        req.UserAgent = "IntermixTV/1.0"; req.Timeout = 20000;
        string text;
        using (WebResponse resp = req.GetResponse()) using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8)) text = sr.ReadToEnd();
        if (!text.Contains("BEGIN:VCALENDAR")) throw new Exception("dit is geen agenda-link (iCal/ICS)");
        DateTime from = DateTime.Today.AddDays(-1), to = DateTime.Today.AddDays(8);
        List<Meeting> list = ParseIcs(text, from, to).OrderBy(m => m.Start).Take(200).ToList();
        return "[" + string.Join(",", list.Select(m => "{\"titel\":" + JsString(m.Title) + ",\"plaats\":" + JsString(m.Place) +
            ",\"van\":" + JsString(m.Start.ToString("yyyy-MM-ddTHH:mm")) + ",\"tot\":" + JsString(m.End.ToString("yyyy-MM-ddTHH:mm")) +
            ",\"heleDag\":" + (m.AllDay ? "true" : "false") + "}")) + "]";
    }

    // ---------- iCal lezen ----------
    class IcsProp { public string Name, Value; public Dictionary<string, string> Par = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); }

    static IEnumerable<Meeting> ParseIcs(string text, DateTime from, DateTime to)
    {
        // Gevouwen regels weer aan elkaar
        string[] lines = Regex.Replace(text.Replace("\r\n", "\n").Replace("\r", "\n"), "\n[ \t]", "").Split('\n');
        List<List<IcsProp>> events = new List<List<IcsProp>>();
        List<IcsProp> cur = null; int depth = 0;
        foreach (string ln in lines)
        {
            if (ln == "BEGIN:VEVENT") { cur = new List<IcsProp>(); depth = 0; continue; }
            if (cur == null) continue;
            if (ln.StartsWith("BEGIN:")) { depth++; continue; }   // bijvoorbeeld VALARM
            if (ln.StartsWith("END:") && depth > 0) { depth--; continue; }
            if (ln == "END:VEVENT") { events.Add(cur); cur = null; continue; }
            if (depth > 0) continue;
            int c = ColonIndex(ln); if (c < 0) continue;
            string[] head = ln.Substring(0, c).Split(';');
            IcsProp p = new IcsProp { Name = head[0].ToUpperInvariant(), Value = ln.Substring(c + 1) };
            foreach (string kv in head.Skip(1)) { int e = kv.IndexOf('='); if (e > 0) p.Par[kv.Substring(0, e)] = kv.Substring(e + 1).Trim('"'); }
            cur.Add(p);
        }

        // Losse wijzigingen van een terugkerende afspraak (RECURRENCE-ID) vervangen die ene keer
        HashSet<string> moved = new HashSet<string>();
        foreach (var ev in events)
        {
            IcsProp rid = ev.FirstOrDefault(p => p.Name == "RECURRENCE-ID");
            if (rid == null) continue;
            bool ad; DateTime d = IcsDate(rid, out ad);
            moved.Add(Val(ev, "UID") + "|" + d.ToString("yyyyMMddHHmm"));
        }

        foreach (var ev in events)
        {
            if (Val(ev, "STATUS").Equals("CANCELLED", StringComparison.OrdinalIgnoreCase)) continue;
            IcsProp ps = ev.FirstOrDefault(p => p.Name == "DTSTART"); if (ps == null) continue;
            bool allDay, ad2; DateTime start = IcsDate(ps, out allDay);
            IcsProp pe = ev.FirstOrDefault(p => p.Name == "DTEND");
            DateTime end = pe != null ? IcsDate(pe, out ad2) : allDay ? start.AddDays(1) : start;
            IcsProp pd = ev.FirstOrDefault(p => p.Name == "DURATION");
            if (pe == null && pd != null) end = start + IcsDuration(pd.Value);
            TimeSpan len = end - start; if (len < TimeSpan.Zero) len = TimeSpan.Zero;
            string uid = Val(ev, "UID");
            Meeting tpl = new Meeting { Title = IcsText(Val(ev, "SUMMARY")), Place = IcsText(Val(ev, "LOCATION")), Uid = uid, AllDay = allDay };
            if (tpl.Title.Length == 0) tpl.Title = "Bezet";
            bool isOverride = ev.Any(p => p.Name == "RECURRENCE-ID");
            IcsProp rr = ev.FirstOrDefault(p => p.Name == "RRULE");
            HashSet<string> ex = new HashSet<string>();
            foreach (IcsProp x in ev.Where(p => p.Name == "EXDATE"))
                foreach (string one in x.Value.Split(','))
                {
                    IcsProp q = new IcsProp { Name = "EXDATE", Value = one, Par = x.Par }; bool a; ex.Add(IcsDate(q, out a).ToString("yyyyMMddHHmm"));
                }
            IEnumerable<DateTime> starts = rr != null && !isOverride ? Occurrences(start, rr.Value, from - len, to) : new[] { start };
            foreach (DateTime s in starts)
            {
                string key = s.ToString("yyyyMMddHHmm");
                if (ex.Contains(key) || (!isOverride && rr != null && moved.Contains(uid + "|" + key))) continue;
                DateTime e = s + len;
                if (e <= from || s >= to) continue;
                yield return new Meeting { Title = tpl.Title, Place = tpl.Place, Uid = uid, AllDay = allDay, Start = s, End = e };
            }
        }
    }

    static int ColonIndex(string ln)
    {
        bool q = false;
        for (int i = 0; i < ln.Length; i++) { if (ln[i] == '"') q = !q; else if (ln[i] == ':' && !q) return i; }
        return -1;
    }
    static string Val(List<IcsProp> ev, string name) { IcsProp p = ev.FirstOrDefault(x => x.Name == name); return p == null ? "" : p.Value; }
    static string IcsText(string v) { return v.Replace("\\n", " ").Replace("\\N", " ").Replace("\\,", ",").Replace("\\;", ";").Replace("\\\\", "\\").Trim(); }

    static DateTime IcsDate(IcsProp p, out bool allDay)
    {
        string v = p.Value.Trim();
        allDay = v.Length == 8 || (p.Par.ContainsKey("VALUE") && p.Par["VALUE"].Equals("DATE", StringComparison.OrdinalIgnoreCase));
        if (allDay) return DateTime.ParseExact(v.Substring(0, 8), "yyyyMMdd", CultureInfo.InvariantCulture);
        bool utc = v.EndsWith("Z");
        DateTime d = DateTime.ParseExact(v.TrimEnd('Z').Substring(0, 15), "yyyyMMdd'T'HHmmss", CultureInfo.InvariantCulture);
        if (utc) return DateTime.SpecifyKind(d, DateTimeKind.Utc).ToLocalTime();
        string tz; if (p.Par.TryGetValue("TZID", out tz)) return FromZone(d, tz);
        return d;
    }

    // Outlook gebruikt Windows-namen ("W. Europe Standard Time"), Google IANA-namen ("Europe/Amsterdam")
    static DateTime FromZone(DateTime d, string tz)
    {
        string[] tries = { tz, tz.StartsWith("Europe/") ? "W. Europe Standard Time" : "", tz == "Europe/London" ? "GMT Standard Time" : "", tz.StartsWith("America/New_York") ? "Eastern Standard Time" : "" };
        foreach (string t in tries.Where(x => x.Length > 0))
        {
            try { TimeZoneInfo z = TimeZoneInfo.FindSystemTimeZoneById(t); return TimeZoneInfo.ConvertTime(DateTime.SpecifyKind(d, DateTimeKind.Unspecified), z, TimeZoneInfo.Local); }
            catch { }
        }
        return d;
    }

    static TimeSpan IcsDuration(string v)
    {
        Match m = Regex.Match(v, "P(?:(\\d+)W)?(?:(\\d+)D)?(?:T(?:(\\d+)H)?(?:(\\d+)M)?(?:(\\d+)S)?)?");
        Func<int, int> g = i => m.Groups[i].Success ? int.Parse(m.Groups[i].Value) : 0;
        return m.Success ? new TimeSpan(g(1) * 7 + g(2), g(3), g(4), g(5)) : TimeSpan.Zero;
    }

    static readonly string[] IcsDays = { "SU", "MO", "TU", "WE", "TH", "FR", "SA" };

    // Terugkerende afspraken: dagelijks, wekelijks, maandelijks en jaarlijks (de vormen die Outlook en Google maken)
    static IEnumerable<DateTime> Occurrences(DateTime start, string rule, DateTime from, DateTime to)
    {
        Dictionary<string, string> r = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string kv in rule.Split(';')) { int e = kv.IndexOf('='); if (e > 0) r[kv.Substring(0, e)] = kv.Substring(e + 1); }
        string freq; r.TryGetValue("FREQ", out freq); freq = (freq ?? "").ToUpperInvariant();
        int interval = 1; string s; if (r.TryGetValue("INTERVAL", out s)) int.TryParse(s, out interval); if (interval < 1) interval = 1;
        int count = int.MaxValue; if (r.TryGetValue("COUNT", out s)) int.TryParse(s, out count);
        DateTime until = DateTime.MaxValue;
        if (r.TryGetValue("UNTIL", out s)) { bool a; until = IcsDate(new IcsProp { Value = s }, out a); if (a) until = until.AddDays(1).AddSeconds(-1); }
        List<string> byDay = r.TryGetValue("BYDAY", out s) ? s.Split(',').ToList() : new List<string>();
        List<int> byMonthDay = r.TryGetValue("BYMONTHDAY", out s) ? s.Split(',').Select(x => { int n; int.TryParse(x, out n); return n; }).Where(n => n != 0).ToList() : new List<int>();
        TimeSpan tod = start.TimeOfDay;
        int n2 = 0;
        Func<DateTime, bool> done = d => d > until || d >= to || n2 >= count;

        if (freq == "DAILY" || freq == "WEEKLY")
        {
            HashSet<string> days = new HashSet<string>(byDay.Select(x => x.Length >= 2 ? x.Substring(x.Length - 2).ToUpperInvariant() : x));
            if (freq == "WEEKLY" && days.Count == 0) days.Add(IcsDays[(int)start.DayOfWeek]);
            DateTime weekStart = start.Date.AddDays(-(((int)start.DayOfWeek + 6) % 7));   // maandag van de eerste week
            for (DateTime d = start.Date; d < to && d <= until; d = d.AddDays(1))
            {
                if (freq == "DAILY") { if ((d - start.Date).Days % interval != 0) continue; if (days.Count > 0 && !days.Contains(IcsDays[(int)d.DayOfWeek])) continue; }
                else { if (((d - weekStart).Days / 7) % interval != 0 || !days.Contains(IcsDays[(int)d.DayOfWeek])) continue; }
                DateTime o = d + tod; if (o < start) continue;
                if (done(o)) yield break;
                n2++; if (o >= from) yield return o;
            }
        }
        else if (freq == "MONTHLY" || freq == "YEARLY")
        {
            int step = freq == "YEARLY" ? 12 * interval : interval;
            for (DateTime m = new DateTime(start.Year, start.Month, 1); m < to && m <= until; m = m.AddMonths(step))
            {
                List<DateTime> cand = new List<DateTime>();
                int dim = DateTime.DaysInMonth(m.Year, m.Month);
                if (freq == "YEARLY" && m.Month != start.Month) continue;
                if (byDay.Count > 0)
                    foreach (string bd in byDay)
                    {
                        Match x = Regex.Match(bd.ToUpperInvariant(), "^([+-]?\\d+)?(SU|MO|TU|WE|TH|FR|SA)$"); if (!x.Success) continue;
                        int dow = Array.IndexOf(IcsDays, x.Groups[2].Value);
                        List<DateTime> all = Enumerable.Range(1, dim).Select(i => new DateTime(m.Year, m.Month, i)).Where(d => (int)d.DayOfWeek == dow).ToList();
                        int nth; string sp; r.TryGetValue("BYSETPOS", out sp);
                        if (x.Groups[1].Success && int.TryParse(x.Groups[1].Value, out nth)) { } else if (sp != null && int.TryParse(sp, out nth)) { } else nth = 0;
                        if (nth == 0) cand.AddRange(all);
                        else if (nth > 0 && nth <= all.Count) cand.Add(all[nth - 1]);
                        else if (nth < 0 && -nth <= all.Count) cand.Add(all[all.Count + nth]);
                    }
                else if (byMonthDay.Count > 0)
                    foreach (int md in byMonthDay) { int day = md > 0 ? md : dim + md + 1; if (day >= 1 && day <= dim) cand.Add(new DateTime(m.Year, m.Month, day)); }
                else if (start.Day <= dim) cand.Add(new DateTime(m.Year, m.Month, start.Day));
                foreach (DateTime d in cand.Distinct().OrderBy(x => x))
                {
                    DateTime o = d + tod; if (o < start) continue;
                    if (done(o)) yield break;
                    n2++; if (o >= from) yield return o;
                }
            }
        }
        else if (start >= from && start < to) yield return start;
    }
}
