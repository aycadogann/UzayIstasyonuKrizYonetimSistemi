using System.Text;
using UzayIstasyonuKrizYonetimSistemi;


string secim, modulAra;
Istasyon istasyon = new Istasyon();
IstasyonModulu istasyonModulu1 = new IstasyonModulu("A01", "Yaşam Alanı", 95, 90);
istasyonModulu1.AktifMi = true;
IstasyonModulu istasyonModulu2 = new IstasyonModulu("B02", "Bilim Laboratuvarı", 80, 75);
istasyonModulu2.AktifMi = true;
IstasyonModulu istasyonModulu3 = new IstasyonModulu("C03", "Enerji Merkezi", 100, 60);
istasyonModulu3.AktifMi = true;
IstasyonModulu istasyonModulu4 = new IstasyonModulu("D04", "Tarım Ünitesi", 70, 85);
istasyonModulu4.AktifMi = true;

Olay yanginOlayi = new YanginOlayi(2);
yanginOlayi.IstasyonModulu = istasyonModulu1;
yanginOlayi.CozulduMu = false;
yanginOlayi.Siddet = 1;
Olay oksijenKacagi = new OksijenKacagi(1);
oksijenKacagi.IstasyonModulu = istasyonModulu2;
oksijenKacagi.CozulduMu = false;
oksijenKacagi.Siddet = 5;
Olay enerjiArizasi = new EnerjiArizasi(3);
enerjiArizasi.IstasyonModulu = istasyonModulu4;
enerjiArizasi.CozulduMu = true;
enerjiArizasi.Siddet = 3;

istasyon.ModulEkle(istasyonModulu1);
istasyon.ModulEkle(istasyonModulu2);
istasyon.ModulEkle(istasyonModulu3);
istasyon.ModulEkle(istasyonModulu4);
istasyon.OlayEkle(oksijenKacagi);
istasyon.OlayEkle(yanginOlayi);
istasyon.OlayEkle(enerjiArizasi);


Console.WriteLine("SİSTEM AKTİF-MARS YÖRÜNGESİ\n");
do
{
    Console.WriteLine("1.Modülleri Listele");
    Console.WriteLine("2.Yeni Modül Ekle");
    Console.WriteLine("3.Yeni Kriz Oluştur");
    Console.WriteLine("4.Aktif Krizleri Görüntüle");
    Console.WriteLine("5.Krize Müdahale Et");
    Console.WriteLine("6.Risk Sıralaması Yap");
    Console.WriteLine("7.İstasyon Raporunu Görüntüle");
    Console.WriteLine("8.Modül Ara");
    Console.WriteLine("0.Çıkış");
    Console.Write("\nSeçiminizi giriniz:");
    secim = Console.ReadLine() ?? "0";

    switch (secim)
    {
        case "0":
            Console.WriteLine("Çıkış yapılıyor");
            break;
        case "1":
            istasyon.ModulListele();
            break;
        case "2":
            {
                Console.Write("Modül kodu giriniz: ");
                string modulKodu = (Console.ReadLine()?.Trim().ToUpper()) ?? "";
                Console.Write("Modul adı giriniz: ");
                string modulAdi = (Console.ReadLine()?.Trim()) ?? "";
                IstasyonModulu istasyonModul = new IstasyonModulu(modulKodu, modulAdi);
                istasyonModul.AktifMi = true;
                var sonuc=istasyon.ModulEkle(istasyonModul);
                if (sonuc)
                {
                    Console.WriteLine("\nModül ekleme başarılı");
                    istasyonModul.DurumGoster();
                }
                break;
            }
        case "3":
            {
                Console.Write("\nModül Kodu giriniz: ");
                IstasyonModulu? modul = istasyon.ModulBul(Console.ReadLine() ?? "");
                if (modul == null)
                {
                    Console.WriteLine("Böyle bir modül yok!");
                    break;
                }
                Console.WriteLine("Olay türü (1-Yangın, 2-Oksijen Kaçağı, 3-Enerji Arızası): ");
                string tur = Console.ReadLine() ?? "";

                Console.Write("Olay Id giriniz: ");
                if (!int.TryParse(Console.ReadLine(), out int yeniId))
                {
                    Console.WriteLine("Geçersiz id!");
                    break;
                }
                Console.Write("Şiddet giriniz (1-5): ");
                if (!int.TryParse(Console.ReadLine(), out int siddet) || siddet < 1 || siddet > 5)
                {
                    Console.WriteLine("Siddet 1-5 arası olmalı!");
                    break;
                }
                Olay olay;
                if (tur == "1") olay = new YanginOlayi(yeniId);
                else if (tur == "2") olay = new OksijenKacagi(yeniId);
                else if (tur == "3") olay = new EnerjiArizasi(yeniId);
                else { Console.WriteLine("Geçersiz tür!"); break; }

                olay.IstasyonModulu = modul;
                olay.Siddet = siddet;
                if (istasyon.OlayEkle(olay))
                {
                    olay.EtkiUygula(modul);
                    olay.BilgiGoster();
                }
                break;
            }
        case "4":
            istasyon.AktifKrizleriGoruntule();
            break;
        case "5":
            {
                istasyon.AktifKrizleriGoruntule();
                Console.Write("Müdahale edilecek olay id: ");
                if (int.TryParse(Console.ReadLine(), out int mudahaleId))
                    istasyon.KrizeMudahaleEt(mudahaleId);
                else
                    Console.WriteLine("Geçersiz id!");
                break;
            }
        case "6":
            istasyon.RiskSiralamasi();
            break;
        case "7":
            Console.WriteLine(Rapor());
            break;
        case "8":
            Console.Write("\nLütfen bir modül kodu giriniz: ");
            modulAra = (Console.ReadLine()?.ToUpper()) ?? "";
            var bulunanModul = istasyon.ModulBul(modulAra);
            if (bulunanModul != null)
            {
                Console.WriteLine("Modül bulundu!");
                Console.WriteLine($"{bulunanModul?.ModulKodu} - {bulunanModul?.ModulAdi} - Oksijen Seviyesi: {bulunanModul?.OksijenSeviyesi} - Enerji Seviyesi: {bulunanModul?.EnerjiSeviyesi}");

            }
            else
            {
                Console.WriteLine("Modül bulunamadı");
            }
                break;
        default:
            Console.WriteLine("Geçersiz seçim");
            break;
    }

    if (secim != "0")
    {
        Console.Write("\nDevam etmek istiyor musunuz? (E/H)");
        string devam = (Console.ReadLine()?.ToUpper()) ?? "";
        if (devam != "E")
            secim = "0";
    }

}
while (secim != "0");


//devam etmek istiyor musun diye sor


string Rapor()
{
    Olay? enRiskli = istasyon.EnRiskliOlay();
    istasyon.AktifKrizler();
    StringBuilder sb = new StringBuilder();
    sb.AppendLine("");
    sb.AppendLine(new string('=', 40));
    sb.AppendLine("     MARS İSTASYONU DURUM RAPORU");
    sb.AppendLine(new string('=', 40));
    sb.AppendLine($"Toplam Modül: {istasyon.ModulSayisi}");
    sb.AppendLine($"Toplam Olay: {istasyon.OlaySayisi}");
    sb.AppendLine($"Aktif Olay:  {istasyon.AktifOlay}");
    sb.AppendLine($"Çözülen Olay: {istasyon.CozulenOlay} ");
    sb.AppendLine("");
    sb.AppendLine($"Ortalama Oksijen: %{istasyon.OrtalamaOksijen():F2}");
    sb.AppendLine($"Ortalama Enerji: %{istasyon.OrtalamaEnerji():F2}");
    sb.AppendLine($"Kalan Bütçe: {istasyon.MudahaleButcesi}");
    sb.AppendLine("");
    sb.AppendLine($"En Riskli Modül: {enRiskli?.IstasyonModulu?.ModulAdi ?? "-"}");
    sb.AppendLine($"En Yüksek Risk: {(enRiskli == null ? "-" : istasyon.RiskGetir(enRiskli).ToString())}");
    sb.AppendLine("");
    sb.AppendLine(new string('=', 40));
    string rapor = sb.ToString();
    return rapor;
}

