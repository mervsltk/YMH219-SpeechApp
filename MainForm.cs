using System.Globalization;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text;

namespace SpeechApp;

public class MainForm : Form
{
    private readonly SpeechSynthesizer _sentezleyici = new SpeechSynthesizer();
    private SpeechRecognitionEngine _tanima;

    // --- Text-to-Speech arayüzü ---
    private readonly TextBox _txtOku = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill };
    private readonly Button _btnBaslat = new Button { Text = "▶ Başlat", Width = 90 };
    private readonly Button _btnDuraklat = new Button { Text = "⏸ Duraklat", Width = 100 };
    private readonly Button _btnDurdur = new Button { Text = "⏹ Durdur", Width = 90 };
    private readonly Button _btnTtsTemizle = new Button { Text = "Temizle", Width = 80 };
    private readonly ComboBox _cmbSes = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly TrackBar _tbHiz = new TrackBar { Minimum = -10, Maximum = 10, Value = 0, Width = 140, TickFrequency = 5 };

    // --- Speech-to-Text arayüzü ---
    private readonly TextBox _txtSonuc = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill };
    private readonly ListBox _lstZaman = new ListBox { Dock = DockStyle.Bottom, Height = 90, HorizontalScrollbar = true };
    private readonly Button _btnDinle = new Button { Text = "🎤 Dinlemeyi Başlat", Width = 150 };
    private readonly Button _btnDinleDurdur = new Button { Text = "⏹ Dinlemeyi Durdur", Width = 150, Enabled = false };
    private readonly Button _btnSttTemizle = new Button { Text = "Temizle", Width = 80 };
    private readonly Button _btnKaydet = new Button { Text = "TXT'ye Kaydet", Width = 110 };

    private readonly Label _lblDurum = new Label { Dock = DockStyle.Bottom, Height = 26, Padding = new Padding(6, 5, 0, 0), BackColor = Color.WhiteSmoke, Text = "Durum: Hazır" };

    public MainForm()
    {
        Text = "Speech-to-Text / Text-to-Speech — YMH219";
        Size = new Size(820, 640);
        StartPosition = FormStartPosition.CenterScreen;

        // ---- TTS grubu ----
        var grpTts = new GroupBox { Text = "Metni Sese Çevir (Text-to-Speech)", Dock = DockStyle.Top, Height = 270, Padding = new Padding(8) };
        var ttsKontrol = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 70 };
        ttsKontrol.Controls.AddRange(new Control[] { _btnBaslat, _btnDuraklat, _btnDurdur, _btnTtsTemizle });
        ttsKontrol.Controls.Add(new Label { Text = "Ses:", AutoSize = true, Margin = new Padding(12, 8, 2, 0) });
        ttsKontrol.Controls.Add(_cmbSes);
        ttsKontrol.Controls.Add(new Label { Text = "Hız:", AutoSize = true, Margin = new Padding(12, 8, 2, 0) });
        ttsKontrol.Controls.Add(_tbHiz);
        grpTts.Controls.Add(_txtOku);
        grpTts.Controls.Add(ttsKontrol);

        // ---- STT grubu ----
        var grpStt = new GroupBox { Text = "Konuşmayı Metne Çevir (Speech-to-Text)", Dock = DockStyle.Fill, Padding = new Padding(8) };
        var sttKontrol = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
        sttKontrol.Controls.AddRange(new Control[] { _btnDinle, _btnDinleDurdur, _btnSttTemizle, _btnKaydet });
        grpStt.Controls.Add(_txtSonuc);
        grpStt.Controls.Add(_lstZaman);
        grpStt.Controls.Add(sttKontrol);

        Controls.Add(grpStt);
        Controls.Add(grpTts);
        Controls.Add(_lblDurum);

        _btnBaslat.Click += (s, e) => Oku();
        _btnDuraklat.Click += (s, e) => DuraklatDevam();
        _btnDurdur.Click += (s, e) => { _sentezleyici.SpeakAsyncCancelAll(); };
        _btnTtsTemizle.Click += (s, e) => _txtOku.Clear();
        _btnDinle.Click += (s, e) => DinlemeyiBaslat();
        _btnDinleDurdur.Click += (s, e) => DinlemeyiDurdur();
        _btnSttTemizle.Click += (s, e) => { _txtSonuc.Clear(); _lstZaman.Items.Clear(); };
        _btnKaydet.Click += (s, e) => MetniKaydet();

        _sentezleyici.SpeakCompleted += (s, e) => BeginInvoke(new Action(() =>
        {
            _btnDuraklat.Text = "⏸ Duraklat";
            Durum("Hazır");
        }));

        SesleriYukle();
        FormClosing += (s, e) =>
        {
            _sentezleyici.SpeakAsyncCancelAll();
            _sentezleyici.Dispose();
            DinlemeyiDurdur();
        };
    }

    private void SesleriYukle()
    {
        try
        {
            foreach (var v in _sentezleyici.GetInstalledVoices().Where(v => v.Enabled))
                _cmbSes.Items.Add(v.VoiceInfo.Name);
            if (_cmbSes.Items.Count > 0) _cmbSes.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            Durum("Ses listesi alınamadı: " + ex.Message);
        }
    }

    // ===================== Text-to-Speech =====================
    private void Oku()
    {
        string metin = _txtOku.Text.Trim();
        if (metin.Length == 0)
        {
            MessageBox.Show("Okutmak için bir metin yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _sentezleyici.SpeakAsyncCancelAll();
            if (_cmbSes.SelectedItem != null) _sentezleyici.SelectVoice(_cmbSes.SelectedItem.ToString());
            _sentezleyici.Rate = _tbHiz.Value;
            _sentezleyici.SpeakAsync(metin);
            Durum("Metin okunuyor...");
        }
        catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException)
        {
            MessageBox.Show("Metin okutulamadı. Sistemde yüklü bir ses bulunamamış olabilir.\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Durum("Hata: ses sentezi başarısız");
        }
    }

    private void DuraklatDevam()
    {
        if (_sentezleyici.State == SynthesizerState.Speaking)
        {
            _sentezleyici.Pause();
            _btnDuraklat.Text = "▶ Devam";
            Durum("Okuma duraklatıldı");
        }
        else if (_sentezleyici.State == SynthesizerState.Paused)
        {
            _sentezleyici.Resume();
            _btnDuraklat.Text = "⏸ Duraklat";
            Durum("Metin okunuyor...");
        }
    }

    // ===================== Speech-to-Text =====================
    private void DinlemeyiBaslat()
    {
        try
        {
            var tanimlar = SpeechRecognitionEngine.InstalledRecognizers();
            var secilen = tanimlar.FirstOrDefault(r => r.Culture.Name == "tr-TR")
                       ?? tanimlar.FirstOrDefault(r => r.Culture.Name == "en-US")
                       ?? tanimlar.FirstOrDefault();
            if (secilen == null)
            {
                MessageBox.Show("Sistemde yüklü bir konuşma tanıma dili yok.\nWindows Ayarlar > Zaman ve Dil > Konuşma bölümünden bir dil ekleyin.",
                    "Konuşma Tanıma Yok", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _tanima = new SpeechRecognitionEngine(secilen);
            _tanima.LoadGrammar(new DictationGrammar());
            _tanima.SetInputToDefaultAudioDevice();   // mikrofon yoksa istisna fırlatır
            _tanima.SpeechRecognized += Tanima_SpeechRecognized;
            _tanima.RecognizeAsync(RecognizeMode.Multiple);

            _btnDinle.Enabled = false;
            _btnDinleDurdur.Enabled = true;
            Durum($"Dinleniyor ({secilen.Culture.Name})... konuşabilirsiniz");
        }
        catch (Exception ex)
        {
            DinlemeyiDurdur();
            MessageBox.Show("Mikrofon veya konuşma tanıma servisine erişilemedi.\nMikrofonunuzun bağlı ve izinlerin açık olduğundan emin olun.\n\nDetay: " + ex.Message,
                "Mikrofon Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Tanima_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
    {
        // Bu olay arka plan iş parçacığında gelir; arayüze BeginInvoke ile erişilir.
        string metin = e.Result.Text;
        float guven = e.Result.Confidence;
        BeginInvoke(new Action(() =>
        {
            _txtSonuc.AppendText(metin + " ");
            _lstZaman.Items.Add($"[{DateTime.Now:HH:mm:ss}] {metin}  (güven: %{guven * 100:0})");
            _lstZaman.TopIndex = _lstZaman.Items.Count - 1;
        }));
    }

    private void DinlemeyiDurdur()
    {
        if (_tanima != null)
        {
            try
            {
                _tanima.SpeechRecognized -= Tanima_SpeechRecognized;
                _tanima.RecognizeAsyncCancel();
                _tanima.Dispose();
            }
            catch (Exception) { }
            _tanima = null;
        }
        _btnDinle.Enabled = true;
        _btnDinleDurdur.Enabled = false;
        Durum("Hazır");
    }

    private void MetniKaydet()
    {
        if (_txtSonuc.TextLength == 0)
        {
            MessageBox.Show("Kaydedilecek metin yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dlg = new SaveFileDialog { Filter = "Metin dosyası (*.txt)|*.txt", FileName = "konusma.txt" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        try
        {
            File.WriteAllText(dlg.FileName, _txtSonuc.Text, Encoding.UTF8);
            Durum("Metin kaydedildi: " + dlg.FileName);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Durum(string metin) => _lblDurum.Text = "Durum: " + metin;
}
