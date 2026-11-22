using System.Text;
using UzayIstasyonuKrizYonetimSistemi;
using UzayİstasyonuKrizYönetimSistemi;

string secim, modulAra;
Istasyon istasyon = new Istasyon();
IstasyonModulu istasyonModulu1 = new IstasyonModulu("A01", "Yaşam Alanı", 95, 90);
IstasyonModulu istasyonModulu2 = new IstasyonModulu("B02", "Bilim Laboratuvarı", 80, 75);
IstasyonModulu istasyonModulu3 = new IstasyonModulu("C03", "Enerji Merkezi", 100, 60);
IstasyonModulu istasyonModulu4 = new IstasyonModulu("D04", "Tarım Ünitesi", 70, 85);

Olay yanginOlayi = new YanginOlayi(2);
yanginOlayi.IstasyonModulu = istasyonModulu1;
yanginOlayi.CozulduMu = false;
Olay oksijenKacagi = new OksijenKacagi(1);
oksijenKacagi.IstasyonModulu = istasyonModulu2;
oksijenKacagi.CozulduMu = false;
Olay enerjiArizasi = new EnerjiArizasi(3);
enerjiArizasi.IstasyonModulu = istasyonModulu4;
enerjiArizasi.CozulduMu = true;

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
    secim = Console.ReadLine();

    switch (secim)
    {
        case "1":
            istasyon.ModulListele();
            break;
        case "2":
            istasyon.ModulEkle(istasyonModulu2);
            istasyonModulu2.DurumGoster();

            //Console.Write("Modul kodu giriniz: ");
            //string modulKodu = Console.ReadLine();
            //Console.Write("Modul adı giriniz: ");
            //string modulAdi = Console.ReadLine();
            //IstasyonModulu istasyonModul = new IstasyonModulu(modulKodu, modulAdi);
            //istasyon.ModulEkle(istasyonModul);
            //istasyonModul.DurumGoster();

            break;
        case "3":
            //istasyon.OlayEkle(yanginOlayi);
            //yanginOlayi.BilgiGoster();

            Console.Write("\nModül Kodu giriniz: ");
            string modulKod = Console.ReadLine();
            Console.Write("Olay adı giriniz: ");
            string olayAdi = Console.ReadLine();
            Console.Write("Olay id giriniz: ");
            int olayid = Convert.ToInt32(Console.ReadLine());
            Console.Write("Şiddet giriniz: ");
            int siddet = Convert.ToInt32(Console.ReadLine());
            Olay olay = new Olay(olayid, olayAdi);
            olay.IstasyonModulu.ModulKodu = modulKod;
            olay.Siddet = siddet;
            istasyon.OlayEkle(olay);
            olay.BilgiGoster();
            break;
        case "4":
            istasyon.AktifKrizleriGoruntule();
            break;
        case "5":
            break;
        case "6":
            break;
        case "7":
            Console.WriteLine(Rapor());
            break;
        case "8":
            Console.Write("\nLütfen bir modül adı giriniz: ");
            modulAra = Console.ReadLine();
            istasyon.ModulAra(modulAra);
            break;
        default:
            break;
    }
}
while (secim != "0");





string Rapor()
{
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
    sb.AppendLine($"Ortalama Oksijen: %{(istasyon.OrtalamaOksijen())}");
    sb.AppendLine($"Ortalama Enerji: %{(istasyon.OrtalamaEnerji())}");
    //sb.AppendLine($"Ortalama Oksijen: {(istasyon.OrtalamaOksijen()):P0}");
    //sb.AppendLine($"Ortalama Enerji: {(istasyon.OrtalamaEnerji()):P0}");
    sb.AppendLine("Kalan Bütçe: ");
    sb.AppendLine("");
    sb.AppendLine("En Riskli Modül");
    sb.AppendLine("En Yüksek Risk: ");
    sb.AppendLine("");
    sb.AppendLine(new string('=', 40));
    string rapor = sb.ToString();
    return rapor;
}