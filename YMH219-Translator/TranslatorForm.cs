namespace Translator;

public class TranslatorForm : Form
{
    private readonly CeviriServisi _service = new CeviriServisi();
    private readonly ComboBox _cmbFrom, _cmbTo;
    private readonly TextBox _txtSource, _txtResult;
    private readonly Button _btnTranslate, _btnSwap, _btnClear;
    private readonly Label _lblStatus;
    private readonly ListBox _lstHistory;

    public TranslatorForm()
    {
        Text = "Çok Dilli Çeviri Uygulaması";
        ClientSize = new Size(760, 520);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Controls.Add(new Label { Text = "Kaynak dil:", AutoSize = true, Location = new Point(10, 12) });
        _cmbFrom = new ComboBox { Location = new Point(10, 33), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
        Controls.Add(new Label { Text = "Hedef dil:", AutoSize = true, Location = new Point(390, 12) });
        _cmbTo = new ComboBox { Location = new Point(390, 33), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };

        foreach (Language lang in Language.All)
        {
            _cmbFrom.Items.Add(lang);
            _cmbTo.Items.Add(lang);
        }
        _cmbFrom.SelectedIndex = 0;   // Türkçe
        _cmbTo.SelectedIndex = 1;     // İngilizce

        _txtSource = new TextBox
        {
            Location = new Point(10, 68),
            Size = new Size(360, 200),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 11)
        };
        _txtResult = new TextBox
        {
            Location = new Point(390, 68),
            Size = new Size(360, 200),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 11),
            BackColor = Color.WhiteSmoke
        };

        _btnTranslate = new Button { Text = "Çevir", Location = new Point(10, 278), Size = new Size(120, 34) };
        _btnSwap = new Button { Text = "Dilleri Değiştir", Location = new Point(140, 278), Size = new Size(140, 34) };
        _btnClear = new Button { Text = "Temizle", Location = new Point(290, 278), Size = new Size(100, 34) };
        _lblStatus = new Label { AutoSize = true, Location = new Point(410, 287), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        Controls.Add(new Label { Text = "Çeviri geçmişi:", AutoSize = true, Location = new Point(10, 328) });
        _lstHistory = new ListBox { Location = new Point(10, 350), Size = new Size(740, 160), HorizontalScrollbar = true };

        _btnTranslate.Click += (s, e) => TranslateText();
        _btnSwap.Click += (s, e) => SwapLanguages();
        _btnClear.Click += (s, e) => ClearAll();

        Controls.AddRange(new Control[]
        {
            _cmbFrom, _cmbTo, _txtSource, _txtResult,
            _btnTranslate, _btnSwap, _btnClear, _lblStatus, _lstHistory
        });
        SetStatus("Hazır", Color.Gray);
    }

    private void SetStatus(string text, Color color)
    {
        _lblStatus.Text = "● " + text;
        _lblStatus.ForeColor = color;
    }

    private void SetBusy(bool busy)
    {
        _btnTranslate.Enabled = !busy;
        _btnSwap.Enabled = !busy;
        _cmbFrom.Enabled = !busy;
        _cmbTo.Enabled = !busy;
    }

    private async void TranslateText()
    {
        var from = (Language)_cmbFrom.SelectedItem!;
        var to = (Language)_cmbTo.SelectedItem!;
        string text = _txtSource.Text.Trim();

        SetBusy(true);
        SetStatus("Çevriliyor...", Color.RoyalBlue);   // await sırasında arayüz donmaz
        try
        {
            string result = await _service.TranslateAsync(text, from.Code, to.Code);
            _txtResult.Text = result;
            AddHistory(from, to, text, result);
            SetStatus("Tamamlandı", Color.Green);
        }
        catch (TranslationException ex)
        {
            _txtResult.Clear();
            SetStatus("Hata", Color.Firebrick);
            MessageBox.Show(ex.Message, "Çeviri hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            _txtResult.Clear();
            SetStatus("Hata", Color.Firebrick);
            MessageBox.Show("Beklenmeyen bir hata oluştu: " + ex.Message, "Hata");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void AddHistory(Language from, Language to, string source, string result)
    {
        string one = source.Replace("\r\n", " ").Replace("\n", " ");
        string two = result.Replace("\r\n", " ").Replace("\n", " ");
        _lstHistory.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {from.Code} -> {to.Code}:  {one}  =>  {two}");
    }

    private void SwapLanguages()
    {
        int i = _cmbFrom.SelectedIndex;
        _cmbFrom.SelectedIndex = _cmbTo.SelectedIndex;
        _cmbTo.SelectedIndex = i;

        if (_txtResult.Text != "")
        {
            _txtSource.Text = _txtResult.Text;
            _txtResult.Clear();
        }
    }

    private void ClearAll()
    {
        _txtSource.Clear();
        _txtResult.Clear();
        SetStatus("Hazır", Color.Gray);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _service.Dispose();
        base.OnFormClosing(e);
    }
}