using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UzayİstasyonuKrizYönetimSistemi
{
    public class Istasyon
    {
        private IstasyonModulu[] moduller = new IstasyonModulu[10];
        private Olay[] olaylar=new Olay[50];

        private int modulSayisi;
        private int olaySayisi;

        private decimal mudahaleButcesi = 300;

        public void ModulEkle(IstasyonModulu istasyonModulu)
        {
            foreach (var modul in moduller)
            {
                if (modul.ModulKodu == istasyonModulu.ModulKodu)
                {
                    Console.WriteLine($"{istasyonModulu.ModulKodu} daha önce eklenmiş.\nBaşka bir kod kullanınız!");
                    return;
                }
            }

            if (moduller.Length <= 10)
            {
                for (int i = 0; i < moduller.Length; i++)
                {
                    if (moduller[i] ==null)
                    {
                        moduller[i] = istasyonModulu;
                        return;
                    }
                }
            }
            else
            {
                Console.WriteLine($"Sadece {moduller.Length} modul eklenebilir!");
                return ;
            }
        }

        public void OlayEkle(Olay olay)
        {
            if (olaylar.Length <= 50)
            {

                for (int i = 0; i < olaylar.Length; i++)
                {
                    if (olaylar[i] == null && olaylar[i].IstasyonModulu.ModulKodu != null)
                    {
                        olaylar[i] = olay;
                        return;
                    }
                }
            }
            else
            {
                Console.WriteLine($"Sadece {olaylar.Length} olay eklenebilir!");
                return;
            }
        }
    }
}
