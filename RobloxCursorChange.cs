using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Collections.Generic;

[assembly: System.Reflection.AssemblyCompany("Skebobinka625/Lyasya_coolest_cat")]
[assembly: System.Reflection.AssemblyProduct("RobloxCursorChange")]
[assembly: System.Reflection.AssemblyCopyright("Copyright (c) 2027 Skebobinka625/Lyasya_coolest_cat")]
partial class Corner : Form
{
    static Color C(string s)
    {
        return ColorTranslator.FromHtml("#" + s);
    }
    static Color ink = C("F3F6FF"), sage = C("C2DBFF"), paper = C("18233A");
    static string root =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Roblox\Versions");
    const string tail = @"content\textures\Cursors\KeyboardMouse";
    string folder, backup;
    Label version, status;
    Button apply, undo;
    Dictionary<string, byte[]> pending = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
    string[] names = { "ArrowCursor.png", "ArrowFarCursor.png" };
    Card[] slots = new Card[2];
    static Font F(float size)
    {
        return new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Pixel);
    }
    class Card : Button
    {
        public Image preview;
        public string title, sub;
        public bool hover;
        public Card()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
        }
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hover = true;
            Invalidate();
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hover = false;
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.DrawImage(Parent.BackgroundImage, ClientRectangle, Bounds, GraphicsUnit.Pixel);
            using (var p = new GraphicsPath())
            {
                int w = Width - 2, h = Height - 2, d = title == null ? 26 : 46;
                p.AddArc(1, 1, d, d, 180, 90);
                p.AddArc(w - d, 1, d, d, 270, 90);
                p.AddArc(w - d, h - d, d, d, 0, 90);
                p.AddArc(1, h - d, d, d, 90, 90);
                p.CloseFigure();
                bool primary = BackColor == sage;
                int a = hover && Enabled ? 85 : primary && Enabled ? 65 : 36;
                using (var b = new LinearGradientBrush(
                           ClientRectangle, Color.FromArgb(a, primary ? C("89AEF5") : C("E8F1FF")),
                           Color.FromArgb(a - 14, primary ? C("B599FF") : C("97B2E1")), 125f)) g.FillPath(b, p);
                using (var pen = new Pen(Color.FromArgb(hover ? 112 : 62, 232, 241, 255))) g.DrawPath(pen, p);
                if (Focused && ShowFocusCues)
                    g.DrawPath(Pens.LightBlue, p);
            }
            if (title == null)
            {
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, Enabled ? ForeColor : C("A8B6D0"),
                                      TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }
            using (var b = new SolidBrush(C(preview == null ? "283C61" : "52669A")))
                g.FillEllipse(b, Width / 2 - 38, 17, 76, 76);
            if (preview == null)
            {
                using (var pen = new Pen(sage, 3))
                {
                    g.DrawLine(pen, Width / 2 - 11, 55, Width / 2 + 11, 55);
                    g.DrawLine(pen, Width / 2, 44, Width / 2, 66);
                }
            }
            else
            {
                float k = 62f / Math.Max(preview.Width, preview.Height);
                int x = Math.Max(1, (int)(preview.Width * k)), y = Math.Max(1, (int)(preview.Height * k));
                g.DrawImage(preview, (Width - x) / 2, 55 - y / 2, x, y);
            }
            using (var f = F(16)) TextRenderer.DrawText(g, title, f, new Rectangle(0, 101, Width, 25), ink,
                                                        TextFormatFlags.HorizontalCenter);
            using (var f = F(13)) TextRenderer.DrawText(g, sub, f, new Rectangle(4, 131, Width - 8, 25), sage,
                                                        TextFormatFlags.HorizontalCenter);
        }
    }
    Label L(string t, int x, int y, int w, int h, int size, Color color)
    {
        var l = new Label { BackColor = Color.Transparent,
                            Text = t,
                            Bounds = new Rectangle(x, y, w, h),
                            Font = F(size),
                            ForeColor = color,
                            TextAlign = ContentAlignment.MiddleLeft,
                            AutoEllipsis = true };
        Controls.Add(l);
        return l;
    }
    Card B(string t, int x, int y, int w, int h, Color bg, Color fg, Action fn)
    {
        var b = new Card { Text = t,       Font = F(14),   Bounds = new Rectangle(x, y, w, h),
                           BackColor = bg, ForeColor = fg, AccessibleName = t };
        b.Click += delegate
        {
            Safe(fn);
        };
        Controls.Add(b);
        return b;
    }
    void Safe(Action fn)
    {
        try
        {
            fn();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "RobloxCursorChange", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
    static void Skin(Form form)
    {
        form.BackColor = C("090E1C");
        var bmp = new Bitmap(form.ClientSize.Width, form.ClientSize.Height);
        using (var g = Graphics.FromImage(bmp))
        {
            using (var brush = new LinearGradientBrush(form.ClientRectangle, C("17365F"), C("231C4B"), 135f))
            {
                brush.InterpolationColors = new ColorBlend { Colors = new[] { C("163963"), C("09142B"), C("2D2057") },
                                                             Positions = new[] { 0f, .5f, 1f } };
                g.FillRectangle(brush, form.ClientRectangle);
            }
        }
        form.BackgroundImage = bmp;
        form.BackgroundImageLayout = ImageLayout.None;
    }
    bool Confirm(string name)
    {
        using (var f = new Form { Text = T("Select Roblox version", "Выбор версии Roblox"),
                                  ClientSize = new Size(410, 186), FormBorderStyle = FormBorderStyle.FixedDialog,
                                  StartPosition = FormStartPosition.CenterParent, MaximizeBox = false,
                                  MinimizeBox = false, ShowInTaskbar = false })
        {
            Skin(f);
            f.Controls.Add(L(T("Use this Roblox folder?", "Это та папка Roblox?"), 22, 16, 370, 38, 22, ink));
            f.Controls.Add(L(name, 23, 57, 365, 32, 16, sage));
            var yes = B(T("Yes", "Да"), 22, 115, 177, 46, sage, ink, () => f.DialogResult = DialogResult.Yes);
            var no = B(T("No", "Нет"), 211, 115, 177, 46, paper, ink, () => f.DialogResult = DialogResult.No);
            f.Controls.Add(yes);
            f.Controls.Add(no);
            f.AcceptButton = yes;
            f.CancelButton = no;
            return f.ShowDialog(this) == DialogResult.Yes;
        }
    }
    static string config = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                        "RobloxCursorChange", "language.txt");
    static bool russian;
    static string T(string en, string ru)
    {
        return russian ? ru : en;
    }
    void Settings()
    {
        using (var f = new Form { Text = T("Settings", "Настройки"), ClientSize = new Size(410, 187),
                                  FormBorderStyle = FormBorderStyle.FixedDialog,
                                  StartPosition = FormStartPosition.CenterParent, MaximizeBox = false,
                                  MinimizeBox = false, ShowInTaskbar = false })
        {
            Skin(f);
            f.Controls.Add(L(T("Language", "Язык"), 22, 16, 370, 38, 22, ink));
            var en =
                B("English", 22, 74, 177, 46, !russian ? sage : paper, ink, () => f.DialogResult = DialogResult.Yes);
            var ru =
                B("Русский", 211, 74, 177, 46, russian ? sage : paper, ink, () => f.DialogResult = DialogResult.No);
            f.Controls.Add(en);
            f.Controls.Add(ru);
            f.Controls.Add(L(T("Made by ", "Автор — ") + "Skebobinka625/Lyasya_coolest_cat", 22, 132, 373, 32, 13, sage));
            var result = f.ShowDialog(this);
            if (result == DialogResult.Cancel)
                return;
            Directory.CreateDirectory(Path.GetDirectoryName(config));
            File.WriteAllText(config, result == DialogResult.No ? "ru" : "en");
            russian = result == DialogResult.No;
            SuspendLayout();
            foreach (var slot in slots)
                if (slot.preview != null)
                    slot.preview.Dispose();
            while (Controls.Count > 0)
                Controls[0].Dispose();
            BuildUI();
            ResumeLayout();
        }
    }
    Corner()
    {
        Text = "RobloxCursorChange";
        ClientSize = new Size(568, 525);
        Skin(this);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Safe(() => russian = File.Exists(config) && File.ReadAllText(config).Trim() == "ru");
        BuildUI();
        Drop(this, null);
        Shown += delegate
        {
            Safe(FindFolder);
        };
    }
    void BuildUI()
    {
        L("RobloxCursorChange", 24, 12, 350, 40, 27, ink);
        L(T("Roblox cursor manager", "Курсоры Roblox"), 26, 53, 360, 23, 14, sage);
        B(T("Settings", "Настройки"), 404, 25, 139, 38, paper, ink, Settings);
        version = L(T("No folder selected", "Папка не выбрана"), 26, 92, 365, 36, 15, sage);
        B(T("Find folder", "Найти папку"), 404, 91, 139, 38, C("18233A"), ink, FindFolder);
        for (int i = 0; i < 2; i++)
        {
            int j = i;
            var b = slots[i] = B(names[i], 25 + 266 * i, 147, 252, 167, paper, ink, () => Pick(names[j]));
            b.title = names[i];
            Drop(b, names[i]);
        }
        var auto = B(T("Match PNGs by filename", "Выбрать PNG по имени файла"), 25, 326, 382, 43, paper, sage,
                     () => Pick(null));
        Drop(auto, null);
        B(T("Clear", "Очистить"), 417, 326, 126, 43, C("18233A"), ink, ClearAll);
        status = L("", 26, 376, 516, 58, 14, ink);
        apply = B(T("Replace cursors", "Заменить курсоры"), 25, 448, 252, 52, sage, Color.White,
                  () =>
                  {
                      Commit(folder, backup, pending);
                      ClearAll();
                      status.Text = T("Done! Restart Roblox to see the changes.",
                                      "Готово! Запусти Roblox заново, чтобы увидеть изменения.");
                  });
        undo = B(T("Undo replacement", "Отменить замену"), 291, 448, 252, 52, paper, ink, Restore);
        if (folder != null)
            version.Text = new DirectoryInfo(folder).Parent.Parent.Parent.Parent.Name;
        RefreshState();
    }
    void FindFolder()
    {
        if (!Directory.Exists(root))
        {
            status.Text = T("Roblox Versions folder not found.", "Папка Versions не найдена.");
            return;
        }
        var dirs = new DirectoryInfo(root)
                       .GetDirectories("version*")
                       .Where(d => Directory.Exists(Path.Combine(d.FullName, tail)))
                       .OrderByDescending(d => d.LastWriteTimeUtc)
                       .ToArray();
        foreach (var d in dirs)
        {
            if (!Confirm(d.Name))
                continue;
            folder = Path.Combine(d.FullName, tail);
            version.Text = d.Name;
            backup = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                  "RobloxCursorChange", d.Name, "last");
            ClearAll();
            return;
        }
        folder = backup = null;
        version.Text = T("No folder selected", "Папка не выбрана");
        ClearAll();
        status.Text = T("No more folders found. Click Find folder to try again.",
                        "Других подходящих папок нет. Для повторного поиска нажми «Найти папку».");
    }
    void ClearAll()
    {
        pending.Clear();
        RefreshState();
    }
    void RefreshState()
    {
        for (int i = 0; i < 2; i++)
        {
            var b = slots[i];
            if (b.preview != null)
                b.preview.Dispose();
            b.preview = null;
            if (pending.ContainsKey(names[i]))
                using (var m = new MemoryStream(pending[names[i]])) using (var img = Image.FromStream(m)) b.preview =
                    new Bitmap(img);
            b.sub = b.preview == null ? T("Drop a PNG or click", "Перетащи PNG или нажми")
                                      : T("Selected  •  Change", "Выбрано  •  Изменить");
            b.Invalidate();
        }
        status.Text = pending.Count == 0
                          ? T("Drop any PNG into a slot, or drop files on the wide button to match them by filename.",
                              "В ячейках имя файла любое. Для замены по имени перетащи PNG на широкую кнопку.")
                          : T("Ready to replace: ", "К замене: ") + String.Join(", ", pending.Keys);
        apply.Enabled = folder != null && pending.Count > 0;
        undo.Enabled = Directory.Exists(backup);
    }
    void Drop(Control c, string name)
    {
        c.AllowDrop = true;
        c.DragEnter += (s, e) =>
        {
            e.Effect = DragDropEffects.None;
            var paths = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (paths != null && paths.Length > 0 && (name == null || paths.Length == 1) &&
                paths.All(IsPngPath))
                e.Effect = DragDropEffects.Copy;
        };
        c.DragDrop += (s, e) => Safe(() => Add((string[])e.Data.GetData(DataFormats.FileDrop), name));
    }
    void Pick(string name)
    {
        using (var dlg = new OpenFileDialog { Filter = "PNG (*.png)|*.png",
                                              Multiselect = name == null }) if (dlg.ShowDialog(this) == DialogResult.OK)
            Add(dlg.FileNames, name);
    }
    static bool IsPngPath(string path)
    {
        return String.Equals(Path.GetExtension(path), ".png", StringComparison.OrdinalIgnoreCase)
               && File.Exists(path);
    }

    static readonly byte[] PngSignature = { 137, 80, 78, 71, 13, 10, 26, 10 };

    static byte[] Read(string path)
    {
        string error = T("Only valid PNG files are supported.", "Поддерживаются только файлы PNG.");
        if (!IsPngPath(path))
            throw new InvalidDataException(error);
        if (new FileInfo(path).Length > 16777216)
            throw new InvalidDataException(T("Choose a PNG up to 16 MB.", "Выбери PNG до 16 МБ."));

        var bytes = File.ReadAllBytes(path);
        if (!bytes.Take(PngSignature.Length).SequenceEqual(PngSignature))
            throw new InvalidDataException(error);
        try
        {
            using (var stream = new MemoryStream(bytes))
            using (var image = Image.FromStream(stream, true, true))
            {
                if (image.RawFormat.Guid != ImageFormat.Png.Guid)
                    throw new InvalidDataException(error);
            }
        }
        catch (ArgumentException ex)
        {
            throw new InvalidDataException(error, ex);
        }
        return bytes;
    }
    void Add(string[] files, string name)
    {
        if (folder == null)
            FindFolder();
        if (folder == null)
            return;
        if (name != null && files.Length != 1)
            throw new Exception(T("Drop one PNG per slot.", "В одну ячейку можно добавить один PNG."));
        var set = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in files)
        {
            string dest = name ?? Path.GetFileName(f);
            if (!names.Contains(dest, StringComparer.OrdinalIgnoreCase))
                throw new Exception(T("Only ArrowCursor.png and ArrowFarCursor.png can be matched by name.",
                                      "По имени принимаются только ArrowCursor.png и ArrowFarCursor.png."));
            if (!File.Exists(Path.Combine(folder, dest)))
                throw new Exception(T("Missing target file: ", "В папке нет файла ") + dest);
            set.Add(dest, Read(f));
        }
        foreach (var kv in set)
            pending[kv.Key] = kv.Value;
        RefreshState();
    }
    static void WriteSet(string dir, Dictionary<string, byte[]> data)
    {
        foreach (var kv in data)
        {
            string tmp = Path.Combine(dir, Guid.NewGuid().ToString());
            try
            {
                File.WriteAllBytes(tmp, kv.Value);
                File.Replace(tmp, Path.Combine(dir, kv.Key), null);
            }
            finally
            {
                File.Delete(tmp);
            }
        }
    }
    static Dictionary<string, byte[]> Originals(string dir, IEnumerable<string> keys)
    {
        return keys.ToDictionary(k => k, k => File.ReadAllBytes(Path.Combine(dir, k)));
    }
    static void Commit(string dir, string bak, Dictionary<string, byte[]> data)
    {
        var old = Originals(dir, data.Keys);
        string stage = bak + Guid.NewGuid();
        Directory.CreateDirectory(stage);
        foreach (var kv in old)
            File.WriteAllBytes(Path.Combine(stage, kv.Key), kv.Value);
        string prev = stage + "-prev";
        if (Directory.Exists(bak))
            Directory.Move(bak, prev);
        try
        {
            Directory.Move(stage, bak);
        }
        catch
        {
            if (Directory.Exists(prev))
                Directory.Move(prev, bak);
            throw;
        }
        try
        {
            WriteSet(dir, data);
        }
        catch
        {
            WriteSet(dir, old);
            throw;
        }
        if (Directory.Exists(prev))
            try
            {
                Directory.Delete(prev, true);
            }
            catch (IOException)
            {
            }
    }
    void Restore()
    {
        var data = Directory.GetFiles(backup, "*.png")
                       .Where(f => names.Contains(Path.GetFileName(f), StringComparer.OrdinalIgnoreCase))
                       .ToDictionary(f => Path.GetFileName(f), f => Read(f));
        var old = Originals(folder, data.Keys);
        try
        {
            WriteSet(folder, data);
        }
        catch
        {
            WriteSet(folder, old);
            throw;
        }
        Directory.Delete(backup, true);
        ClearAll();
        status.Text = T("Last replacement undone.", "Последняя замена отменена.");
    }
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new Corner());
    }
}

