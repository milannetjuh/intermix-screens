// Overzicht van de tv's: elke tv schrijft elke minuut hoe hij ervoor staat (en een kleine schermafbeelding)
// naast zijn logboek op de NAS: IntermixTV-programma\logboeken\<pc-naam>.json en .jpg.
// De editor leest die bestanden en laat ze zien onder "Tv's".
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;

static partial class IntermixTV
{
    static int statusBusy;
    static string StatusDir()
    {
        string upd = UpdateDir();
        return upd.Length > 0 && Directory.Exists(upd) ? Path.Combine(upd, "logboeken") : "";
    }
    static string VersionOf(string exe) { return File.GetLastWriteTime(exe).ToString("yyyy-MM-dd HH:mm"); }

    static void WriteStatusAsync()
    {
        if (Interlocked.Exchange(ref statusBusy, 1) == 1) return;
        ThreadPool.QueueUserWorkItem(_ => { try { WriteStatus(); } catch { } finally { statusBusy = 0; } });
    }

    static void WriteStatus()
    {
        string dir = StatusDir(); if (dir.Length == 0) return;
        Directory.CreateDirectory(dir);
        string pc = Environment.MachineName;
        string dia = "null", shotTime = "";
        int port = PlayerPort;
        if (Playing && port > 0)
        {
            string ws = WebSocketUrl(port, false);
            string r = Cdp(ws, "Runtime.evaluate", "{\"expression\":\"JSON.stringify({w:innerWidth,h:innerHeight,dia:window.IX_NOW||null})\",\"returnByValue\":true}");
            if (r != null)
            {
                try
                {
                    var js = new JavaScriptSerializer();
                    var top = js.Deserialize<Dictionary<string, object>>(r);
                    var val = (string)((Dictionary<string, object>)((Dictionary<string, object>)top["result"])["result"])["value"];
                    var v = js.Deserialize<Dictionary<string, object>>(val);
                    if (v["dia"] != null) dia = js.Serialize(v["dia"]);
                    double w = Convert.ToDouble(v["w"]), h = Convert.ToDouble(v["h"]);
                    string clip = "{\"x\":0,\"y\":0,\"width\":" + w.ToString(CultureInfo.InvariantCulture) + ",\"height\":" + h.ToString(CultureInfo.InvariantCulture) + ",\"scale\":" + (640 / Math.Max(w, 1)).ToString("0.###", CultureInfo.InvariantCulture) + "}";
                    string shot = Cdp(ws, "Page.captureScreenshot", "{\"format\":\"jpeg\",\"quality\":70,\"clip\":" + clip + "}");
                    Match m = shot == null ? Match.Empty : Regex.Match(shot, "\"data\"\\s*:\\s*\"([^\"]+)\"");
                    if (m.Success) { File.WriteAllBytes(Path.Combine(dir, pc + ".jpg"), Convert.FromBase64String(m.Groups[1].Value)); shotTime = DateTime.Now.ToString("s"); }
                }
                catch { }
            }
        }
        // Laatste regels uit het logboek
        string[] last = new string[0];
        try
        {
            using (FileStream fs = new FileStream(LogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (StreamReader rd = new StreamReader(fs)) last = rd.ReadToEnd().Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0).Reverse().Take(6).Reverse().ToArray();
        }
        catch { }
        string old = Path.Combine(dir, pc + ".json");
        if (shotTime.Length == 0 && File.Exists(old)) { Match o = Regex.Match(File.ReadAllText(old, Encoding.UTF8), "\"beeldTijd\":\"([^\"]*)\""); if (o.Success) shotTime = o.Groups[1].Value; }
        StringBuilder sb = new StringBuilder("{");
        Action<string, string> add = (k, v) => sb.Append((sb.Length > 1 ? "," : "") + JsString(k) + ":" + v);
        add("naam", JsString(pc));
        add("rol", JsString(EditorOnly ? "editor" : "tv"));
        add("tijd", JsString(DateTime.Now.ToString("s")));
        add("versie", JsString(VersionOf(Path.Combine(Dir, "IntermixTV.exe"))));
        add("speelt", Playing ? "true" : "false");
        add("vergrendeld", DesktopLocked() ? "true" : "false");
        add("presenteert", JsString(Presenting ? PresentingName() : ""));
        add("status", JsString(Presenting ? "Presenteert " + PresentingName() : StatusText()));
        add("dia", dia);
        add("beeldTijd", JsString(shotTime));
        add("log", "[" + string.Join(",", last.Select(JsString)) + "]");
        sb.Append("}");
        File.WriteAllText(old + ".tmp", sb.ToString(), new UTF8Encoding(false));
        File.Copy(old + ".tmp", old, true); File.Delete(old + ".tmp");
    }

    // Voor de editor: alle tv's die zich gemeld hebben, en de nieuwste versie van het programma
    static string OverviewJson()
    {
        string dir = StatusDir();
        string exe = Path.Combine(UpdateDir(), "IntermixTV.exe");
        List<string> tvs = new List<string>();
        if (dir.Length > 0 && Directory.Exists(dir))
            foreach (string f in Directory.GetFiles(dir, "*.json"))
            {
                try { string t = File.ReadAllText(f, Encoding.UTF8).Trim(); if (t.StartsWith("{")) tvs.Add(t); } catch { }
            }
        return "{\"nu\":" + JsString(DateTime.Now.ToString("s")) + ",\"nieuwste\":" + JsString(File.Exists(exe) ? VersionOf(exe) : "") + ",\"tvs\":[" + string.Join(",", tvs) + "]}";
    }

    static string TvImage(string name)
    {
        string dir = StatusDir();
        if (dir.Length == 0 || !ValidTvName(name)) return null;
        string f = Path.Combine(dir, name + ".jpg");
        return File.Exists(f) ? f : null;
    }
}
