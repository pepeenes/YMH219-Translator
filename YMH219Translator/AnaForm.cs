using YMH219Translator.Models;
using YMH219Translator.Services;

namespace YMH219Translator;

/// <summary>
/// Uygulamanın ana penceresi. Çeviri işini kendisi yapmaz;
/// ICeviriServisi üzerinden servis sınıfına devreder.
/// </summary>
public partial class AnaForm : Form
{
    private readonly ICeviriServisi _ceviriServisi;
    private readonly GecmisYoneticisi _gecmis = new();
    private SesliOkuyucu? _okuyucu;

    public AnaForm() : this(new CeviriServisi()) { }

    public AnaForm(ICeviriServisi ceviriServisi)
    {
        _ceviriServisi = ceviriServisi;
        InitializeComponent();
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        // Hazır dil listesini iki ComboBox'a da dolduruyoruz.
        foreach (Dil dil in Dil.HazirListe)
        {
            cmbKaynak.Items.Add(dil);
            cmbHedef.Items.Add(dil);
        }

        cmbKaynak.SelectedIndex = 1; // İngilizce
        cmbHedef.SelectedIndex = 0;  // Türkçe

        txtKaynak.MaxLength = _ceviriServisi.AzamiKarakter;
        KarakterSayaciniGuncelle();
        _gecmis.Degisti += (_, _) => GecmisListesiniYenile();
        DurumYaz("Hazır. Metni yazıp \"Çevir\"e basın.");
    }

    // Ctrl+Enter ile çeviri (çok satırlı TextBox içindeyken de çalışır).
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.Enter))
        {
            btnCevir.PerformClick();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef)
        {
            Uyar("Lütfen kaynak ve hedef dili seçin.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtKaynak.Text))
        {
            Uyar("Lütfen çevrilecek bir metin girin.");
            txtKaynak.Focus();
            return;
        }

        if (kaynak.Kod == hedef.Kod)
        {
            Uyar("Kaynak ve hedef dil aynı olamaz.");
            return;
        }

        MesgulModu(true);
        try
        {
            // await: istek sürerken arayüz donmaz, kullanıcı pencereyi hareket ettirebilir.
            CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(txtKaynak.Text, kaynak, hedef);

            txtSonuc.Text = sonuc.CevrilmisMetin;
            lblEslesme.Text = $"Eşleşme oranı: %{sonuc.EslesmeOrani * 100:0}";
            _gecmis.Ekle(sonuc);
            DurumYaz($"Çeviri tamamlandı ({kaynak.Ad} → {hedef.Ad}).");
        }
        catch (ArgumentException ex)
        {
            DurumYaz("Girdi hatası.");
            Uyar(ex.Message);
        }
        catch (CeviriHatasi ex)
        {
            DurumYaz("Çeviri yapılamadı.");
            MessageBox.Show(ex.Message, "Çeviri hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            MesgulModu(false);
        }
    }

    private void btnDegistir_Click(object? sender, EventArgs e)
    {
        // Dilleri yer değiştir; varsa çeviriyi yeni kaynak metin yap.
        (cmbKaynak.SelectedIndex, cmbHedef.SelectedIndex) = (cmbHedef.SelectedIndex, cmbKaynak.SelectedIndex);

        if (txtSonuc.TextLength > 0)
        {
            txtKaynak.Text = txtSonuc.Text;
            txtSonuc.Clear();
            lblEslesme.Text = "";
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        txtKaynak.Clear();
        txtSonuc.Clear();
        lblEslesme.Text = "";
        _okuyucu?.Durdur();
        txtKaynak.Focus();
        DurumYaz("Temizlendi.");
    }

    private void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (txtSonuc.TextLength == 0)
        {
            DurumYaz("Kopyalanacak bir çeviri yok.");
            return;
        }

        Clipboard.SetText(txtSonuc.Text);
        DurumYaz("Çeviri panoya kopyalandı.");
    }

    private void btnSesliOku_Click(object? sender, EventArgs e)
    {
        if (txtSonuc.TextLength == 0)
        {
            DurumYaz("Okunacak bir çeviri yok.");
            return;
        }

        try
        {
            _okuyucu ??= new SesliOkuyucu();
            string dilKodu = (cmbHedef.SelectedItem as Dil)?.Kod ?? "en";
            bool uygunSes = _okuyucu.Oku(txtSonuc.Text, dilKodu);
            DurumYaz(uygunSes
                ? "Sesli okunuyor…"
                : "Bu dil için Windows sesi yüklü değil; varsayılan sesle okunuyor.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Sesli okuma başlatılamadı:\n" + ex.Message, "Sesli okuma",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void lstGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (lstGecmis.SelectedItem is not CeviriSonucu kayit)
            return;

        cmbKaynak.SelectedItem = kayit.KaynakDil;
        cmbHedef.SelectedItem = kayit.HedefDil;
        txtKaynak.Text = kayit.KaynakMetin;
        txtSonuc.Text = kayit.CevrilmisMetin;
        lblEslesme.Text = $"Eşleşme oranı: %{kayit.EslesmeOrani * 100:0}";
        DurumYaz("Geçmişteki kayıt yüklendi.");
    }

    private async void btnGecmisKaydet_Click(object? sender, EventArgs e)
    {
        if (_gecmis.Sayi == 0)
        {
            Uyar("Kaydedilecek bir çeviri geçmişi yok.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Çeviri geçmişini kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            await _gecmis.DosyayaKaydetAsync(dialog.FileName);
            DurumYaz($"Geçmiş kaydedildi: {Path.GetFileName(dialog.FileName)}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Kayıt hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGecmisTemizle_Click(object? sender, EventArgs e)
    {
        if (_gecmis.Sayi == 0)
            return;

        if (MessageBox.Show("Tüm çeviri geçmişi silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _gecmis.Temizle();
            DurumYaz("Geçmiş silindi.");
        }
    }

    private void GecmisListesiniYenile()
    {
        lstGecmis.BeginUpdate();
        lstGecmis.Items.Clear();
        foreach (CeviriSonucu kayit in _gecmis.Kayitlar)
            lstGecmis.Items.Add(kayit);
        lstGecmis.EndUpdate();
        grpGecmis.Text = $"Çeviri geçmişi ({_gecmis.Sayi})";
    }

    private void txtKaynak_TextChanged(object? sender, EventArgs e) => KarakterSayaciniGuncelle();

    private void KarakterSayaciniGuncelle() =>
        lblKarakter.Text = $"{txtKaynak.TextLength} / {_ceviriServisi.AzamiKarakter}";

    /// <summary>İstek sürerken butonları kilitler ve ilerleme çubuğunu gösterir.</summary>
    private void MesgulModu(bool mesgul)
    {
        btnCevir.Enabled = !mesgul;
        btnDegistir.Enabled = !mesgul;
        cmbKaynak.Enabled = !mesgul;
        cmbHedef.Enabled = !mesgul;
        prgYukleniyor.Visible = mesgul;
        UseWaitCursor = mesgul;

        if (mesgul)
            DurumYaz("Çevriliyor…");
    }

    private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;

    private static void Uyar(string mesaj) =>
        MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void AnaForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _okuyucu?.Dispose();
        (_ceviriServisi as IDisposable)?.Dispose();
    }
}
