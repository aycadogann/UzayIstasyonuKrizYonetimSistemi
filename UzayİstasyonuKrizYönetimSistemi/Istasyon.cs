using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace UzayIstasyonuKrizYonetimSistemi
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
        public decimal MudahaleButcesi => mudahaleButcesi;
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

        public bool ModulEkle(IstasyonModulu istasyonModulu)
        {
            if (istasyonModulu == null)
            {
                Console.WriteLine("Lütfen geçerli bir modül kodu giriniz!");
                return false;
            }
            for (int i = 0; i < modulSayisi; i++)
            {
                if (moduller[i].ModulKodu == istasyonModulu.ModulKodu)
                {
                    Console.WriteLine($"Bu modül kodu daha önce kullanıldı");
                    return false;
                }
            }
            if (modulSayisi >= moduller.Length)
            {
                Console.WriteLine($"Sadece {moduller.Length} modül eklenebilir!");
                return false;
            }

            moduller[modulSayisi] = istasyonModulu;
            modulSayisi++;
            return true;

        }

        public bool OlayEkle(Olay olay)
        {
            if (olay.IstasyonModulu == null)
            {
                Console.WriteLine("Lütfen geçerli bir modül kodu giriniz!");
                return false;
            }
            for (int i = 0; i < olaySayisi; i++)
            {
                if (olaylar[i].OlayId == olay.OlayId)
                {
                    Console.WriteLine($"Bu olay id daha önce kullanıldı!");
                    return false;
                }
            }

            if (olaySayisi >= olaylar.Length)
            {
                Console.WriteLine($"Sadece {olaylar.Length} olay eklenebilir!");
                return false;
            }
            olaylar[olaySayisi] = olay;
            olaySayisi++;
            return true;
        }

        public void AktifKrizleriGoruntule()
        {
            for (int i = 0; i < olaySayisi; i++)
            {
                if (!olaylar[i].CozulduMu)
                {
                    Console.WriteLine($"Olay: {olaylar[i].OlayAdi} Modül: {olaylar[i].IstasyonModulu?.ModulAdi} Risk: {RiskGetir(olaylar[i])}");
                }
            }
        }

        public void AktifKrizler()
        {
            AktifOlay = 0;
            CozulenOlay = 0;
            for (int i = 0; i < olaySayisi; i++)
            {
                if (!olaylar[i].CozulduMu)
                    AktifOlay++;
                else
                    CozulenOlay++;
            }
        }

        public IstasyonModulu? ModulBul(string kod)
        {
            string aranan = kod.Trim().ToUpper();
            for (int i = 0; i < modulSayisi; i++)
                if (moduller[i].ModulKodu.ToUpper() == aranan)
                    return moduller[i];
            return null;
        }

        public Olay? OlayBul(int id)
        {
            for (int i=0; i < olaySayisi; i++)
                if (olaylar[i].OlayId == id)
                    return olaylar[i];
            return null;
        }

        public int RiskGetir(Olay olay)
        {
            if (olay.IstasyonModulu == null) return 0;
            return olay.RiskHesapla(olay.IstasyonModulu);
        }

        public void KrizeMudahaleEt(int olayId)
        {
            Olay? olay = OlayBul(olayId);
            if (olay == null)
            {
                Console.WriteLine("Bu id ile olay bulunamadı!");
                return;
            }
            if (olay.CozulduMu)
            {
                Console.WriteLine("Bu olay zaten çözülmüş");
                return;
            }
            if (olay.IstasyonModulu == null)
            {
                Console.WriteLine("Olayın modülü yok!");
                return;
            }

            int maliyet = olay.MaliyetHesapla();
            if (maliyet > mudahaleButcesi)
            {
                Console.WriteLine($"Yetersiz bütçe! Gerekli: {maliyet}, Kalan: {mudahaleButcesi}");
                return;
            }

            olay.MudahaleEt(olay.IstasyonModulu);
            olay.CozulduMu = true;
            mudahaleButcesi -= maliyet;
            Console.WriteLine($"{olay.OlayAdi} çözüldü. Harcanan: {maliyet}, Kalan bütçe: {mudahaleButcesi}");
        }

        public void RiskSiralamasi()
        {
            Olay[] aktif = new Olay[olaySayisi];
            int adet = 0;
            for (int i = 0; i < olaySayisi; i++)
                if (!olaylar[i].CozulduMu)
                    aktif[adet++] = olaylar[i];

            if (adet == 0)
            {
                Console.WriteLine("Aktif kriz yok");
                return;
            }

            for (int i = 0; i < adet - 1; i++)
                for (int j = 0; j < adet - 1 - i; j++)
                    if (RiskGetir(aktif[j]) < RiskGetir(aktif[j + 1]))
                    {
                        Olay gecici = aktif[j];
                        aktif[j] = aktif[j + 1];
                        aktif[j + 1] = gecici;
                    }

            for (int i = 0; i < adet; i++)
                Console.WriteLine($"{i + 1}. {aktif[i].OlayAdi} - {aktif[i].IstasyonModulu?.ModulAdi} - Risk: {RiskGetir(aktif[i])}");
        }

        public Olay? EnRiskliOlay()
        {
            Olay? enRiskli = null;
            int enYuksek = -1;
            for (int i = 0; i < olaySayisi; i++)
            {
                if (olaylar[i].CozulduMu) continue;
                int risk = RiskGetir(olaylar[i]);
                if (risk > enYuksek) { enYuksek = risk; enRiskli = olaylar[i]; }
            }
            return enRiskli;
        }

        public double OrtalamaOksijen()
        {
            if (modulSayisi == 0) return 0;
            int toplamOksijen = 0;
            for (int i = 0; i < modulSayisi; i++)
            {
                toplamOksijen += moduller[i].OksijenSeviyesi;
            }
            return (double)toplamOksijen / modulSayisi;
        }

        public double OrtalamaEnerji()
        {
            if (modulSayisi == 0) return 0;
            int toplamEnerji = 0;
            for (int i = 0; i < modulSayisi; i++)
            {
                toplamEnerji += moduller[i].EnerjiSeviyesi;
            }
            return (double)toplamEnerji / modulSayisi;

        }


    }
}
