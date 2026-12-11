using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;

internal sealed class ResetWindow : Form
{
    private readonly string folder;
    private readonly Label status;
    private readonly Button reset;

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new ResetWindow());
    }

    private ResetWindow()
    {
        var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        folder = Path.IsPathRooted(roaming) ? Path.Combine(roaming, "AnyDesk") : null;

        Text = "AnyDesk Ayar Sıfırlama";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(574, 360);
        BackColor = Color.FromArgb(21, 24, 23);
        ForeColor = Color.FromArgb(237, 240, 235);
        Font = new Font("Segoe UI", 10);

        var muted = Color.FromArgb(168, 180, 173);
        var green = Color.FromArgb(166, 220, 193);
        var rule = Color.FromArgb(64, 74, 68);

        Controls.Add(new Panel
        {
            Location = new Point(32, 34),
            Size = new Size(24, 3),
            BackColor = green
        });
        Controls.Add(CreateLabel("AnyDesk’i sıfırla", 29, 47, 510, 51, 27, ForeColor));
        Controls.Add(CreateLabel(
            "AnyDesk’i kapat, ardından yerel ayar klasörünü taşı.",
            32, 104, 510, 30, 11, muted));

        var card = new Panel
        {
            Location = new Point(32, 151),
            Size = new Size(510, 111),
            BackColor = Color.FromArgb(29, 35, 32)
        };
        card.Paint += delegate(object sender, PaintEventArgs args)
        {
            using (var pen = new Pen(rule))
                args.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };
        card.Controls.Add(CreateLabel("Yerel ayar klasörü", 17, 12, 476, 23, 10, ForeColor));

        var path = new TextBox
        {
            Text = folder ?? "Roaming klasörü bulunamadı",
            Location = new Point(20, 41),
            Width = 470,
            ReadOnly = true,
            BackColor = Color.FromArgb(29, 35, 32),
            ForeColor = green,
            BorderStyle = BorderStyle.None,
            Font = new Font("Consolas", 11),
            AccessibleName = "Yerel ayar klasörünün yolu"
        };
        card.Controls.Add(path);

        status = CreateLabel("", 17, 70, 476, 37, 9, muted);
        status.AccessibleName = "İşlem durumu";
        card.Controls.Add(status);
        Controls.Add(card);

        reset = new Button
        {
            Text = "Geri Dönüşüm Kutusu’na taşı",
            Location = new Point(265, 290),
            Size = new Size(277, 43),
            FlatStyle = FlatStyle.Flat,
            BackColor = green,
            ForeColor = Color.FromArgb(18, 38, 29),
            Font = new Font("Segoe UI Semibold", 10),
            UseVisualStyleBackColor = false
        };
        reset.FlatAppearance.BorderSize = 0;
        reset.FlatAppearance.MouseOverBackColor = Color.FromArgb(186, 236, 211);
        reset.FlatAppearance.MouseDownBackColor = Color.FromArgb(145, 198, 171);
        reset.Click += ResetFolder;
        Controls.Add(reset);

        var close = new Button
        {
            Text = "Kapat",
            BackColor = Color.FromArgb(29, 35, 32),
            UseVisualStyleBackColor = false,
            Location = new Point(157, 290),
            Size = new Size(96, 43),
            FlatStyle = FlatStyle.Flat,
            DialogResult = DialogResult.Cancel
        };
        close.FlatAppearance.BorderColor = rule;
        close.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 49, 45);
        close.FlatAppearance.MouseDownBackColor = Color.FromArgb(51, 60, 55);
        Controls.Add(close);
        CancelButton = close;
        Shown += delegate { RefreshStatus(); ActiveControl = close; };
        Activated += delegate { reset.Enabled = folder != null && Directory.Exists(folder); };
    }

    private Label CreateLabel(string text, int x, int y, int width, int height, int size, Color color)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = new Font(size >= 27 ? "Segoe UI Semibold" : "Segoe UI", size),
            ForeColor = color
        };
    }

    private void RefreshStatus()
    {
        reset.Enabled = folder != null && Directory.Exists(folder);
        status.Text = reset.Enabled ? "AnyDesk klasörü bulundu." : "AnyDesk klasörü bulunamadı.";
    }

    private void ResetFolder(object sender, EventArgs args)
    {
        if (MessageBox.Show(this,
            "AnyDesk’in yerel ayarları, geçmişi ve kimlik bilgileri etkilenebilir. Klasör taşınsın mı?",
            Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
            != DialogResult.Yes)
            return;

        try
        {
            if (!Directory.Exists(folder))
            {
                RefreshStatus();
                return;
            }

            if ((File.GetAttributes(folder) & FileAttributes.ReparsePoint) != 0)
            {
                status.Text = "AnyDesk klasörü bir bağlantı olduğu için işlem durduruldu.";
                return;
            }

            FileSystem.DeleteDirectory(folder, UIOption.OnlyErrorDialogs,
                RecycleOption.SendToRecycleBin, UICancelOption.ThrowException);
            RefreshStatus();
            if (!reset.Enabled)
                status.Text = "AnyDesk klasörü Geri Dönüşüm Kutusu’na taşındı.";
        }
        catch (OperationCanceledException)
        {
            status.Text = "İşlem iptal edildi.";
        }
        catch (IOException)
        {
            status.Text = "Klasör taşınamadı. AnyDesk’i kapatıp tekrar dene.";
        }
        catch (UnauthorizedAccessException)
        {
            status.Text = "Klasöre erişim reddedildi.";
        }
    }
}

