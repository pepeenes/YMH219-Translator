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
        (_ceviriServisi as IDisposable)?.Dispose();
    }
}
