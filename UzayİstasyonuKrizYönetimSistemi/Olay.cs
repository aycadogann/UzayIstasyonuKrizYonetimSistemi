namespace UzayİstasyonuKrizYönetimSistemi
{
    public class Olay
    {
        public int? OlayId { get; set; }
        // public string? ModulKodu { get; set; }
        public string OlayAdi { get; set; }
        public int Siddet { get; set; }
        public char AlarmKodu { get; set; }
        public bool CozulduMu { get; set; }
        public int? MudahaleSuresi { get; set; }

        public IstasyonModulu? IstasyonModulu { get; set; }

        public Olay(int olayid, string olayAdi)
        {
            OlayId = olayid;
            OlayAdi = olayAdi;
        }

        public virtual int RiskHesapla(IstasyonModulu modul)
        {
            return 0;
        }

        public virtual int MaliyetHesapla()
        {
            return 0;
        }
        public virtual void EtkiUygula(IstasyonModulu modul)
        {

        }

        public virtual void MudahaleEt(IstasyonModulu modul)
        {
            if (!OlayId.HasValue)
            {
                Console.WriteLine("Geçerli bir olay id giriniz!");
                return;
            }
            else
            {
                if (CozulduMu)
                {
                    Console.WriteLine("Bu olay çözüldü!");
                    return;
                }
            }
        }

        public virtual void BilgiGoster()
        {
            Console.WriteLine($"\n\nOlay Adı: {OlayAdi} oluşturuldu");
            Console.WriteLine($"Modül: {IstasyonModulu?.ModulAdi}");
            Console.WriteLine($"Olay Şiddeti: {Siddet}");
            Console.WriteLine($"Müdahale Süresi: {MudahaleSuresi}");
            Console.WriteLine($"Olay çözüldü mü?: {(CozulduMu ? "Olay çözüldü" : "Olay çözülmedi")}\n\n");
        }



    }
}
