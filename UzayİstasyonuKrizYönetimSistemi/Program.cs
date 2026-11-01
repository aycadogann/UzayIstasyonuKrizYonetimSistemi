using UzayİstasyonuKrizYönetimSistemi;

string secim;
Istasyon istasyon = new Istasyon();
IstasyonModulu istasyonModulu1 = new IstasyonModulu("A01","Yaşam Alanı",95,90);
IstasyonModulu istasyonModulu2 = new IstasyonModulu("B02","Bilim Laboratuvarı",80,75);
IstasyonModulu istasyonModulu3 = new IstasyonModulu("C03","Enerji Merkezi",100,60);
IstasyonModulu istasyonModulu4 = new IstasyonModulu("D04","Tarım Ünitesi",70,85);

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
            break;
        case "2":
            //hata veriyor
            istasyon.ModulEkle(istasyonModulu1);
            istasyonModulu1.DurumGoster();
            break;
        case "3":
            break;
        case "4":
            break;
        case "5":
            break;
        case "6":
            break;
        case "7":
            break;
        case "8":
            break;
        default:
            break;
    }
}
while (secim != "0");