// Scherm: een Intermix-scherm dat het bureaublad afdekt (bij opstarten, wisselen en buiten de schermtijden),
// eerst vergrendelen en dan pas stoppen, en Windows-meldingen en Edge-balken buiten beeld houden.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

static partial class IntermixTV
{
    // ---------- Afdekscherm ----------
    // Overgang: tijdens het starten of herstarten van de speler (verdwijnt vanzelf zodra de speler in beeld is).
    // Rust: bij opstarten en buiten de schermtijden (verdwijnt bij muis of toetsenbord, eventueel na vergrendelen).
    static Control UiInvoker;
    static CoverForm Cover;
    static volatile bool CoverShown, CoverIdle, CoverLocks, CoverAtStart, CoverStartIdle;
    static uint CoverInput;

    // Het afdekscherm heeft een eigen thread, zodat het al in beeld kan zijn voordat het icoon naast de klok er is
    static readonly object coverLock = new object();
    static void StartCoverThread()
    {
        lock (coverLock) {
        if (UiInvoker != null) return;
        InitUi();
        using (ManualResetEvent ready = new ManualResetEvent(false))
        {
            Thread t = new Thread(delegate ()
            {
                Control c = new Control(); IntPtr force = c.Handle;
                UiInvoker = c; ready.Set();
                Application.Run();
            });
            t.IsBackground = true; t.SetApartmentState(ApartmentState.STA); t.Start();
            ready.WaitOne(5000);
        }
        }
    }

    static bool uiReady;
    static void InitUi()
    {
        if (uiReady) return; uiReady = true;
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
    }

    // Rustig in- en uitfaden. Tonen wacht tot het scherm helemaal dekt, zodat er daarna veilig iets achter kan sluiten.
    static void ShowCover(bool idle, bool lockOnInput, int fadeMs = 450)
    {
        if (UiInvoker == null) StartCoverThread();
        if (UiInvoker == null || !UiInvoker.IsHandleCreated) { Log("Afdekscherm: nog geen venster beschikbaar"); return; }
        CoverIdle = idle; CoverLocks = lockOnInput; CoverInput = LastInput();
        if (CoverShown) return;
        CoverShown = true;
        using (ManualResetEvent covered = new ManualResetEvent(false))
        {
            try
            {
                UiInvoker.Invoke((Action)delegate
                {
                    if (Cover == null || Cover.IsDisposed) Cover = new CoverForm();
                    if (!Cover.Visible)
                    {
                        Cover.Opacity = 0;
                        Cover.Bounds = Screen.PrimaryScreen.Bounds;
                        Cover.Show();
                        ForceFront(Cover.Handle);
                    }
                    ManualResetEvent ev = covered;
                    Cover.FadeTo(1, fadeMs, delegate { try { ev.Set(); } catch { } });
                });
                covered.WaitOne(fadeMs + 1000);
            }
            catch (Exception ex) { CoverShown = false; Log("Afdekscherm tonen mislukt: " + ex.Message); }
        }
    }

    static void HideCover(int fadeMs = 700)
    {
        if (!CoverShown) return;
        CoverShown = false; CoverIdle = false;
        try
        {
            UiInvoker.BeginInvoke((Action)delegate
            {
                if (Cover == null || Cover.IsDisposed) return;
                // Boven de speler blijven tijdens het uitfaden (de speler is net naar voren gehaald)
                SetWindowPos(Cover.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | 0x10);
                Cover.FadeTo(0, fadeMs, delegate { if (!CoverShown) Cover.Hide(); });
            });
        }
        catch { }
    }

    // Bij een rustscherm: iemand gebruikt de pc. Eerst vergrendelen (als dat aan staat), dan pas het scherm weghalen.
    static void CheckCoverInput()
    {
        if (!CoverShown || !CoverIdle || LastInput() == CoverInput) return;
        ScreenOffByUs = false;
        if (CoverLocks && LockFirst()) { }
        HideCover(250);
    }

    static void ForceFront(IntPtr h)
    {
        uint dummy;
        uint fg = GetWindowThreadProcessId(GetForegroundWindow(), out dummy), me = GetCurrentThreadId();
        if (fg != 0 && fg != me) AttachThreadInput(me, fg, true);
        SetWindowPos(h, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW);
        BringWindowToTop(h);
        SetForegroundWindow(h);
        if (fg != 0 && fg != me) AttachThreadInput(me, fg, false);
    }

    class CoverForm : Form
    {
        readonly Image logo;
        readonly System.Windows.Forms.Timer tick = new System.Windows.Forms.Timer();

        public CoverForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false; TopMost = true; StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(0x06, 0x27, 0x2E);
            DoubleBuffered = true; Text = "Intermix TV";
            try { string f = Path.Combine(Dir, "logo-wit.png"); if (File.Exists(f)) logo = Image.FromFile(f); } catch { }
            tick.Interval = 1000; tick.Tick += delegate { Invalidate(); }; tick.Start();
            Cursor.Hide();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias; g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            int w = ClientSize.Width, h = ClientSize.Height;
            float lw = w * 0.22f, lh = logo != null ? lw * logo.Height / logo.Width : 0;
            float top = h * 0.44f - lh;
            if (logo != null) g.DrawImage(logo, (w - lw) / 2, top, lw, lh);
            // Klok en datum, rustig eronder
            DateTime now = DateTime.Now;
            using (Font big = new Font("Segoe UI Light", h * 0.045f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Font small = new Font("Segoe UI", h * 0.018f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Brush fg = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
            using (Brush muted = new SolidBrush(Color.FromArgb(140, 255, 255, 255)))
            using (StringFormat c = new StringFormat { Alignment = StringAlignment.Center })
            {
                float y = h * 0.44f + h * 0.07f;
                g.DrawString(now.ToString("HH:mm"), big, fg, new RectangleF(0, y, w, big.Height * 1.4f), c);
                string date = now.ToString("dddd d MMMM", new System.Globalization.CultureInfo("nl-NL"));
                g.DrawString(date, small, muted, new RectangleF(0, y + big.Height * 1.25f, w, small.Height * 1.6f), c);
            }
            // Dun accentlijntje onderaan, zoals op de dia's
            using (Brush acc = new SolidBrush(Color.FromArgb(0x00, 0xAE, 0xC7)))
                g.FillRectangle(acc, (w - w * 0.04f) / 2, h * 0.44f + h * 0.035f, w * 0.04f, Math.Max(2, h * 0.004f));
        }

        // Opacity van nu naar het doel in ms milliseconden (zacht begin en eind)
        readonly System.Windows.Forms.Timer fade = new System.Windows.Forms.Timer { Interval = 15 };
        double from, to; DateTime fadeStart; int fadeLen; Action fadeDone;
        public void FadeTo(double target, int ms, Action done)
        {
            fade.Stop();
            Action prev = fadeDone; fadeDone = null;
            if (prev != null && target > 0) { try { prev(); } catch { } }   // een lopende inval is hiermee ook klaar
            from = Opacity; to = target; fadeLen = Math.Max(1, ms); fadeStart = DateTime.Now; fadeDone = done;
            if (Math.Abs(from - to) < 0.01) { Opacity = to; Finish(); return; }
            fade.Tick -= OnFade; fade.Tick += OnFade; fade.Start();
        }
        void OnFade(object s, EventArgs e)
        {
            double t = Math.Min(1, (DateTime.Now - fadeStart).TotalMilliseconds / fadeLen);
            double k = t * t * (3 - 2 * t);
            Opacity = from + (to - from) * k;
            if (t >= 1) { fade.Stop(); Finish(); }
        }
        void Finish() { Action d = fadeDone; fadeDone = null; if (d != null) d(); }

        protected override bool ShowWithoutActivation { get { return false; } }
        protected override void OnFormClosing(FormClosingEventArgs e) { if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); } else base.OnFormClosing(e); }
    }

    // ---------- Eerst vergrendelen, dan stoppen ----------
    // Zo is het bureaublad nooit even te zien tussen de presentatie en het aanmeldscherm.
    static bool LockFirst()
    {
        if (!LockPc()) return false;
        DateTime until = DateTime.Now.AddMilliseconds(2500);
        while (DateTime.Now < until && !SessionLocked && !DesktopLocked()) Thread.Sleep(30);
        Thread.Sleep(250);
        return true;
    }

    // ---------- Windows buiten beeld ----------
    // WindowsStil=ja (standaard op een tv-pc): geen meldingen van Windows en apps, geen "laten we je apparaat verder instellen"
    // en geen tips. Alleen voor deze gebruiker, geen beheerdersrechten nodig. Op nee zet het de meldingen weer aan.
    static string quietApplied;

    static void ApplyWindowsQuiet()
    {
        if (EditorOnly || IsDevFolder()) return;
        bool on = GetBool("WindowsStil", true);
        string state = on ? "ja" : "nee";
        if (quietApplied == state) return;
        quietApplied = state;
        if (!on && !GetBool("WindowsStilGezet", false)) return;   // nooit aangezet: niets terugdraaien
        try
        {
            int v = on ? 0 : 1;
            SetDword(@"Software\Microsoft\Windows\CurrentVersion\PushNotifications", "ToastEnabled", v);
            SetDword(@"Software\Microsoft\Windows\CurrentVersion\Notifications\Settings", "NOC_GLOBAL_SETTING_TOASTS_ENABLED", v);
            SetDword(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-310093Enabled", v);
            SetDword(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338389Enabled", v);
            SetDword(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SoftLandingEnabled", v);
            SetDword(@"Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement", "ScoobeSystemSettingEnabled", v);
            SetIni("WindowsStilGezet", on ? "ja" : "");
            Log(on ? "Windows-meldingen en tips uitgezet voor deze tv" : "Windows-meldingen en tips weer aangezet");
        }
        catch (Exception ex) { Log("Windows-meldingen instellen mislukt: " + ex.Message); }
    }

    static void SetDword(string key, string name, int value)
    {
        using (RegistryKey k = Registry.CurrentUser.CreateSubKey(key))
        {
            object cur = k.GetValue(name);
            if (cur is int && (int)cur == value) return;
            k.SetValue(name, value, RegistryValueKind.DWord);
        }
    }

    // Edge denkt na het afsluiten door ons dat hij gecrasht is en toont dan "Pagina's herstellen". Vooraf rechtzetten.
    static void MarkEdgeCleanExit(string profile)
    {
        try
        {
            string pref = Path.Combine(profile, "Default", "Preferences");
            if (!File.Exists(pref)) return;
            string t = File.ReadAllText(pref);
            string n = t.Replace("\"exit_type\":\"Crashed\"", "\"exit_type\":\"Normal\"").Replace("\"exited_cleanly\":false", "\"exited_cleanly\":true");
            if (n != t) File.WriteAllText(pref, n);
        }
        catch { }
    }

    // Geen vertaalbalk in het webvenster: die komt over de pagina en neemt de toetsen over
    static void TurnOffEdgeTranslate(string profile)
    {
        try
        {
            string dir = Path.Combine(profile, "Default"), pref = Path.Combine(dir, "Preferences");
            if (!File.Exists(pref)) { Directory.CreateDirectory(dir); File.WriteAllText(pref, "{\"translate\":{\"enabled\":false}}"); return; }
            string t = File.ReadAllText(pref);
            if (t.Contains("\"translate\":{\"enabled\":false")) return;
            string n = t.Replace("\"translate\":{\"enabled\":true", "\"translate\":{\"enabled\":false");
            if (n == t) n = t.Contains("\"translate\":{") ? t.Replace("\"translate\":{", "\"translate\":{\"enabled\":false,") : (t.StartsWith("{") ? "{\"translate\":{\"enabled\":false}," + t.Substring(1) : t);
            if (n != t) File.WriteAllText(pref, n);
        }
        catch { }
    }

    const string EdgeQuietArgs = " --hide-crash-restore-bubble --noerrdialogs --disable-session-crashed-bubble --no-default-browser-check";
}
