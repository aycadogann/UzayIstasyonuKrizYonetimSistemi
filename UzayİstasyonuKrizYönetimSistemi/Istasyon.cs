using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace UzayİstasyonuKrizYönetimSistemi
{
    public class Istasyon
    {
        private IstasyonModulu[] moduller = new IstasyonModulu[10];
        private Olay[] olaylar = new Olay[50];

        private int modulSayisi;
        private int olaySayisi;
        private decimal mudahaleButcesi = 300;

        public int ModulSayisi { get => modulSayisi; }
        public int OlaySayisi { get => olaySayisi; }
        public int AktifOlay;
        public int CozulenOlay;
       

        public void ModulListele()
        {
            if (modulSayisi == 0)
            {
                Console.WriteLine("\n\nHenüz modül girilmemiş\n");
                return;
            }
            for (int i = 0; i < modulSayisi; i++)
            {
                if (moduller[i] != null)
                {
                    Console.WriteLine($"\n\nModül Kodu: {moduller[i].ModulKodu}\nModül Adı: {moduller[i].ModulAdi}\nOksijen Seviyesi: {moduller[i].OksijenSeviyesi}\nEnerji Seviyesi: {moduller[i].EnerjiSeviyesi}\n\n ");
                }
            }
        }

        public void ModulEkle(IstasyonModulu istasyonModulu)
        {
            if (modulSayisi > 0)
            {
                for (int i = 0; i < modulSayisi; i++)
                {
                    if (moduller[i].ModulKodu == istasyonModulu.ModulKodu)
                    {
                        Console.WriteLine($"{istasyonModulu.ModulKodu} daha önce eklenmiş.\nBaşka bir kod kullanınız!");
                        return;
                    }
                }
            }
            if (modulSayisi < 10)
            {
                for (int i = 0; i <= modulSayisi; i++)
                {
                    if (moduller[i] == null)
                    {
                        moduller[i] = istasyonModulu;
                        modulSayisi++;
                        return;
                    }
                }
            }
            else
            {
                Console.WriteLine($"Sadece {moduller.Length} modul eklenebilir!");
                return;
            }
        }

        public void OlayEkle(Olay olay)
        {
            if (olaySayisi > 0)
            {
                for (int i = 0; i < olaySayisi; i++)
                {
                    if (olaylar[i].OlayId == olay.OlayId)
                    {
                        Console.WriteLine($"Bu olayı daha önce eklediniz. Lütfen başka bir olay giriniz!");
                        return;
                    }
                    if (olaylar[i].IstasyonModulu?.ModulKodu == null)
                    {
                        Console.WriteLine("Lütfen geçerli bir modül kodu giriniz!");
                        return;
                    }
                }

            }
            if (olaySayisi < 50)
            {
                for (int i = 0; i <= olaySayisi; i++)
                {
                    if (olaylar[i] == null)
                    {
                        olaylar[i] = olay;
                        olaySayisi++;
                        return;
                    }
                }
            }
            else
            {
                Console.WriteLine($"Sadece {olaylar.Length} modul eklenebilir!");
                return;
            }
        }
        
        public void AktifKrizleriGoruntule()
        {
            for (int i = 0; i < olaySayisi; i++)
            {
                if (!olaylar[i].CozulduMu)
                {
                    Console.WriteLine($"Olay: {olaylar[i].OlayAdi} Modül: {olaylar[i].IstasyonModulu?.ModulAdi} Risk: ??");
                }
            }
        }

        public void AktifKrizler()
        {
            for (int i = 0; i < olaySayisi; i++)
            {
                if (!olaylar[i].CozulduMu)
                    AktifOlay++;
                else
                    CozulenOlay++;
            }
        }

        public void ModulAra(string modul)
        {
            string ara = modul.Trim().ToUpper();
            for (int i = 0;i < modulSayisi;i++)
            { 
                if (moduller[i].ModulKodu.Contains(ara))
                {
                    Console.WriteLine($"Modül Adı: {moduller[i].ModulAdi}\n");
                    return;
                }
            }
            Console.WriteLine("Modül bulunamadı!");
        }

        public double OrtalamaOksijen()
        {
            int toplamOksijen=0;
            for(int i = 0; i<modulSayisi;i++)
            { 
                toplamOksijen += moduller[i].OksijenSeviyesi;
            }
            return Convert.ToDouble(toplamOksijen / modulSayisi);
        }
        public double OrtalamaEnerji()
        {
            int toplamEnerji = 0;
            for (int i = 0; i < modulSayisi; i++)
            {
                toplamEnerji += moduller[i].EnerjiSeviyesi;
            }
           return (Convert.ToDouble(toplamEnerji / modulSayisi));

        }
    }
}
