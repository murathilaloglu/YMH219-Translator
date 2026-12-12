using System.Text;
using YMH219Translator.Models;
using YMH219Translator.Services;

namespace YMH219Translator;

/// <summary>
/// Ana pencere. Sadece arayüz mantığını içerir; çeviri, geçmiş ve seslendirme işleri servis sınıflarındadır.
/// </summary>
public partial class AnaForm : Form
{
    private readonly CeviriServisi _ceviriServisi = new();
    private readonly GecmisYoneticisi _gecmis = new();
    private readonly SesliOkuyucu _okuyucu = new();

    // Devam eden isteği iptal edebilmek için. null ise şu an istek yok demektir.
    private CancellationTokenSource? _iptalKaynagi;

    public AnaForm()
    {
        InitializeComponent();
        DilleriYukle();
        OlaylariBagla();
        KarakterSayaciniGuncelle();
    }

    private void DilleriYukle()
    {
        // İki ComboBox'a aynı DataSource verilirse seçimleri birbirine bağlanır;
        // bu yüzden öğeleri ayrı ayrı ekliyoruz.
        cmbKaynakDil.Items.AddRange(Dil.Desteklenenler.ToArray<object>());
        cmbHedefDil.Items.AddRange(Dil.Desteklenenler.ToArray<object>());
        cmbKaynakDil.SelectedIndex = 1; // İngilizce
        cmbHedefDil.SelectedIndex = 0;  // Türkçe
    }

    private void OlaylariBagla()
    {
        btnCevir.Click += async (_, _) => await CevirVeyaIptalEtAsync();
        btnTemizle.Click += (_, _) => Temizle();
        btnDilDegistir.Click += (_, _) => DilleriDegistir();
        btnKopyala.Click += (_, _) => Kopyala();
        btnSeslendir.Click += (_, _) => Seslendir();
        btnGecmisKaydet.Click += async (_, _) => await GecmisiKaydetAsync();
        btnGecmisTemizle.Click += (_, _) => GecmisiTemizle();
        lstGecmis.DoubleClick += (_, _) => GecmistenYukle();
        txtKaynak.TextChanged += (_, _) => KarakterSayaciniGuncelle();
        txtKaynak.KeyDown += TxtKaynak_KeyDown;
        _gecmis.Degisti += (_, _) => GecmisListesiniYenile();
        FormClosed += (_, _) => KaynaklariBirak();
    }

    // ------------------------------------------------------------------ Çeviri

    private async Task CevirVeyaIptalEtAsync()
    {
        // İstek sürerken buton "İptal" olur; tekrar basılırsa isteği iptal ederiz.
        if (_iptalKaynagi != null)
        {
            _iptalKaynagi.Cancel();
            return;
        }

        if (cmbKaynakDil.SelectedItem is not Dil kaynak || cmbHedefDil.SelectedItem is not Dil hedef)
        {
            Uyari("Lütfen kaynak ve hedef dili seçin.");
            return;
        }

        string metin = txtKaynak.Text.Trim();
        _iptalKaynagi = new CancellationTokenSource();
        MesgulModu(true);

        try
        {
            // await: istek arka planda sürerken UI iş parçacığı serbest kalır, form donmaz.
            CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(metin, kaynak, hedef, _iptalKaynagi.Token);

            txtSonuc.Text = sonuc.CevrilmisMetin;
            lblEslesme.Text = sonuc.Eslesme is double e ? $"Eşleşme oranı: %{e * 100:0}" : "";
            _gecmis.Ekle(sonuc);
            Durum($"Çeviri tamamlandı ({kaynak.Ad} → {hedef.Ad}).");
        }
        catch (ArgumentException ex)          // Kullanıcı girdisi hatası
        {
            Uyari(ex.Message.Split(" (Parameter")[0]);
            Durum("Girdi hatası.");
        }
        catch (CeviriHatasi ex)               // Ağ / servis hatası
        {
            MessageBox.Show(ex.Message, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Durum("Hata: " + ex.Message);
        }
        catch (OperationCanceledException)    // Kullanıcı iptal etti
        {
            Durum("Çeviri iptal edildi.");
        }
        catch (Exception ex)                  // Beklenmeyen her şey: uygulama kapanmasın
        {
            MessageBox.Show("Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            Durum("Beklenmeyen hata.");
        }
        finally
        {
            _iptalKaynagi.Dispose();
            _iptalKaynagi = null;
            MesgulModu(false);
        }
    }

    /// <summary>İstek sürerken kullanıcıya görsel geri bildirim verir ve çakışan işlemleri engeller.</summary>
    private void MesgulModu(bool mesgul)
    {
        btnCevir.Text = mesgul ? "İptal" : "Çevir";
        prgYukleniyor.Visible = mesgul;
        cmbKaynakDil.Enabled = cmbHedefDil.Enabled = btnDilDegistir.Enabled = !mesgul;
        txtKaynak.ReadOnly = mesgul;
        btnTemizle.Enabled = !mesgul;
        UseWaitCursor = false; // Form donmadığı için bekleme imleci yerine ilerleme çubuğu kullanıyoruz.
        if (mesgul) Durum("Çevriliyor...");
    }

    private void TxtKaynak_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true; // TextBox'a yeni satır eklenmesin
            btnCevir.PerformClick();
        }
    }

    // ------------------------------------------------------------------ Yardımcı işlemler

    private void DilleriDegistir()
    {
        object? eskiKaynak = cmbKaynakDil.SelectedItem;
        cmbKaynakDil.SelectedItem = cmbHedefDil.SelectedItem;
        cmbHedefDil.SelectedItem = eskiKaynak;

        // Çeviri varsa metinleri de yer değiştir; böylece geri çeviri kolaylaşır.
        if (txtSonuc.TextLength > 0)
        {
            txtKaynak.Text = txtSonuc.Text;
            txtSonuc.Clear();
            lblEslesme.Text = "";
        }
    }

    private void Temizle()
    {
        txtKaynak.Clear();
        txtSonuc.Clear();
        lblEslesme.Text = "";
        _okuyucu.Durdur();
        Durum("Temizlendi.");
        txtKaynak.Focus();
    }

    private void Kopyala()
    {
        if (txtSonuc.TextLength == 0)
        {
            Uyari("Kopyalanacak bir çeviri yok.");
            return;
        }
        Clipboard.SetText(txtSonuc.Text);
        Durum("Çeviri panoya kopyalandı.");
    }

    private void Seslendir()
    {
        if (txtSonuc.TextLength == 0 || cmbHedefDil.SelectedItem is not Dil hedef)
        {
            Uyari("Seslendirilecek bir çeviri yok.");
            return;
        }

        try
        {
            bool uygunSes = _okuyucu.Oku(txtSonuc.Text, hedef.Kod);
            Durum(uygunSes
                ? $"{hedef.Ad} seslendiriliyor..."
                : $"Sistemde {hedef.Ad} ses paketi yok; varsayılan sesle okunuyor.");
        }
        catch (Exception ex)
        {
            Uyari("Seslendirme başlatılamadı: " + ex.Message);
        }
    }

    private void KarakterSayaciniGuncelle()
    {
        int bayt = Encoding.UTF8.GetByteCount(txtKaynak.Text);
        lblKarakter.Text = $"{bayt} / {CeviriServisi.MaksimumBayt} bayt";
        lblKarakter.ForeColor = bayt > CeviriServisi.MaksimumBayt ? Color.Firebrick : Color.DimGray;
    }

    // ------------------------------------------------------------------ Geçmiş

    private void GecmisListesiniYenile()
    {
        lstGecmis.BeginUpdate();
        lstGecmis.Items.Clear();
        foreach (CeviriSonucu kayit in _gecmis.Kayitlar)
            lstGecmis.Items.Add(kayit);
        lstGecmis.EndUpdate();
    }

    private void GecmistenYukle()
    {
        if (lstGecmis.SelectedItem is not CeviriSonucu kayit) return;
        cmbKaynakDil.SelectedItem = kayit.KaynakDil;
        cmbHedefDil.SelectedItem = kayit.HedefDil;
        txtKaynak.Text = kayit.KaynakMetin;
        txtSonuc.Text = kayit.CevrilmisMetin;
        lblEslesme.Text = "";
        Durum("Geçmişten yüklendi.");
    }

    private async Task GecmisiKaydetAsync()
    {
        if (_gecmis.Adet == 0)
        {
            Uyari("Kaydedilecek geçmiş yok.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt|JSON dosyası (*.json)|*.json",
            FileName = $"ceviri-gecmisi-{DateTime.Now:yyyyMMdd-HHmm}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            await _gecmis.DosyayaKaydetAsync(dialog.FileName);
            Durum("Geçmiş kaydedildi: " + dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void GecmisiTemizle()
    {
        if (_gecmis.Adet == 0) return;
        if (MessageBox.Show("Tüm çeviri geçmişi silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _gecmis.Temizle();
            Durum("Geçmiş temizlendi.");
        }
    }

    // ------------------------------------------------------------------ Ortak

    private void Durum(string mesaj) => lblDurum.Text = mesaj;

    private static void Uyari(string mesaj) =>
        MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void KaynaklariBirak()
    {
        _iptalKaynagi?.Cancel();
        _okuyucu.Dispose();
        _ceviriServisi.Dispose();
    }
}
