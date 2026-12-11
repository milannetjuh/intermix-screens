// Knoppen van een vergadercamera (bijv. de afstandsbediening van een Logitech MeetUp of Rally).
// De pijltjes, home en zoom van zo'n afstandsbediening sturen alleen de camera. Volume en de belknoppen
// (microfoon uit, opnemen, ophangen) komen via de USB-kabel van de camera als HID-signaal bij de pc binnen.
// Dit deel luistert naar die signalen (Raw Input, ook als een ander venster actief is) en schrijft ze in
// het logboek, zodat te zien is welke knop wat stuurt.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

static partial class IntermixTV
{
    [StructLayout(LayoutKind.Sequential)] struct RAWINPUTDEVICE { public ushort usUsagePage, usUsage; public uint dwFlags; public IntPtr hwndTarget; }
    [DllImport("user32.dll", SetLastError = true)] static extern bool RegisterRawInputDevices(RAWINPUTDEVICE[] devs, uint count, uint size);
    [DllImport("user32.dll")] static extern uint GetRawInputData(IntPtr hRaw, uint cmd, IntPtr data, ref uint size, uint headerSize);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern uint GetRawInputDeviceInfo(IntPtr dev, uint cmd, IntPtr data, ref uint size);
    const uint RIDEV_INPUTSINK = 0x100, RIDEV_PAGEONLY = 0x20, RID_INPUT = 0x10000003, RIDI_DEVICENAME = 0x20000007, RIDI_DEVICEINFO = 0x2000000b, RIM_TYPEHID = 2;
    const int WM_INPUT = 0x00FF;

    static RemoteListener remote;

    // Op de UI-thread aanroepen (daar draait de berichtenlus)
    static void StartRemoteListener()
    {
        try { remote = new RemoteListener(); }
        catch (Exception ex) { Log("Knoppen van een camera worden niet gelezen: " + ex.Message); }
    }

    class RemoteListener : NativeWindow
    {
        readonly Dictionary<IntPtr, string> lastReport = new Dictionary<IntPtr, string>();
        readonly Dictionary<IntPtr, string> names = new Dictionary<IntPtr, string>();
        int logged; DateTime window = DateTime.Now;

        public RemoteListener()
        {
            CreateHandle(new CreateParams());
            // Hele pagina's: telefonie (0x0B), consumentenknoppen zoals volume (0x0C) en twee leverancierspagina's van Logitech
            ushort[] pages = { 0x0B, 0x0C, 0xFF00, 0xFF43 };
            var devs = new List<RAWINPUTDEVICE>();
            foreach (ushort p in pages) devs.Add(new RAWINPUTDEVICE { usUsagePage = p, usUsage = 0, dwFlags = RIDEV_INPUTSINK | RIDEV_PAGEONLY, hwndTarget = Handle });
            if (!RegisterRawInputDevices(devs.ToArray(), (uint)devs.Count, (uint)Marshal.SizeOf(typeof(RAWINPUTDEVICE))))
                Log("Knoppen van een camera: aanmelden mislukt (" + Marshal.GetLastWin32Error() + ")");
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_INPUT) { try { OnRaw(m.LParam); } catch { } }
            base.WndProc(ref m);
        }

        void OnRaw(IntPtr hRaw)
        {
            int hs = IntPtr.Size == 8 ? 24 : 16;   // RAWINPUTHEADER
            uint size = 0;
            GetRawInputData(hRaw, RID_INPUT, IntPtr.Zero, ref size, (uint)hs);
            if (size == 0) return;
            IntPtr buf = Marshal.AllocHGlobal((int)size);
            try
            {
                if (GetRawInputData(hRaw, RID_INPUT, buf, ref size, (uint)hs) != size) return;
                if ((uint)Marshal.ReadInt32(buf, 0) != RIM_TYPEHID) return;
                // Een knop van de camera telt als bladerknop: de presentatie stopt er niet door (en de pc vergrendelt niet)
                lastNavKey = unchecked((uint)Environment.TickCount);
                IntPtr dev = Marshal.ReadIntPtr(buf, 8);
                int sizeHid = Marshal.ReadInt32(buf, hs), count = Marshal.ReadInt32(buf, hs + 4);
                byte[] data = new byte[Math.Min(sizeHid * count, (int)size - hs - 8)];
                Marshal.Copy(buf + hs + 8, data, 0, data.Length);
                string hex = BitConverter.ToString(data);
                string prev; lastReport.TryGetValue(dev, out prev);
                if (prev == hex) return;
                lastReport[dev] = hex;
                if ((DateTime.Now - window).TotalMinutes >= 1) { window = DateTime.Now; logged = 0; }
                if (++logged > 40) return;   // niet het logboek volschrijven
                Log("Knop van een apparaat: " + DeviceName(dev) + " | " + hex);
            }
            finally { Marshal.FreeHGlobal(buf); }
        }

        string DeviceName(IntPtr dev)
        {
            string n; if (names.TryGetValue(dev, out n)) return n;
            n = "?";
            try
            {
                uint len = 0; GetRawInputDeviceInfo(dev, RIDI_DEVICENAME, IntPtr.Zero, ref len);
                IntPtr p = Marshal.AllocHGlobal((int)len * 2 + 2);
                try { GetRawInputDeviceInfo(dev, RIDI_DEVICENAME, p, ref len); n = Marshal.PtrToStringUni(p) ?? "?"; } finally { Marshal.FreeHGlobal(p); }
                var vid = System.Text.RegularExpressions.Regex.Match(n, "VID_([0-9A-F]{4})&PID_([0-9A-F]{4})", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                uint isz = 32; IntPtr info = Marshal.AllocHGlobal(32); Marshal.WriteInt32(info, 32);
                string usage = "";
                try { if (GetRawInputDeviceInfo(dev, RIDI_DEVICEINFO, info, ref isz) > 0 && Marshal.ReadInt32(info, 4) == (int)RIM_TYPEHID) usage = " pagina " + ((ushort)Marshal.ReadInt16(info, 20)).ToString("X2") + "/" + ((ushort)Marshal.ReadInt16(info, 22)).ToString("X2"); }
                finally { Marshal.FreeHGlobal(info); }
                n = (vid.Success ? "VID " + vid.Groups[1].Value + " PID " + vid.Groups[2].Value : n) + usage;
            }
            catch { }
            names[dev] = n; return n;
        }
    }
}
