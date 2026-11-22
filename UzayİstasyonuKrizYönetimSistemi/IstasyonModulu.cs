
namespace UzayİstasyonuKrizYönetimSistemi
{
    public class IstasyonModulu
    {
        private int _oksijenSeviyesi;
        private int _enerjiSeviyesi;
        public string ModulKodu { get; set; }
        public string ModulAdi { get; }
        public bool AktifMi { get; set; }
        public int? SonBakimGunu { get; set; }
        public int OksijenSeviyesi
        {
            get => _oksijenSeviyesi; 
            set
            {
                if (value < 0)
                {
                    _oksijenSeviyesi = 0;
                    Console.WriteLine("Oksijen seviyesi 0'ın altında olamaz!");
                }
                else if (value > 100)
                {
                    _oksijenSeviyesi = 100;
                    Console.WriteLine("Oksijen seviyesi 100'ün üstünde olamaz!");
                }
                else
                {
                    _oksijenSeviyesi = value;
                }
            }
        }

        public int EnerjiSeviyesi
        {
            get => _enerjiSeviyesi;
            set
            {
                if (value < 0 )
                {
                    _enerjiSeviyesi = 0;
                    Console.WriteLine("Enerji seviyesi 0'ın altında olamaz!");
                }
                else if (value > 100)
                {
                    _enerjiSeviyesi = 100;
                    Console.WriteLine("Enerji seviyesi 100'ün üstünde olamaz!");
                }
                else
                {
                    _enerjiSeviyesi = value;
                }
            }
        }

        public IstasyonModulu(string modulKodu, string modulAdi, int oksijenSeviyesi, int enerjiSeviyesi)
        {
            ModulAdi = modulAdi;
            ModulKodu = modulKodu;
            OksijenSeviyesi = oksijenSeviyesi;
            EnerjiSeviyesi = enerjiSeviyesi;
        }

        //yardım aldım
        public IstasyonModulu(string modulKodu, string modulAdi) : this(modulKodu, modulAdi, 100, 100)
        {
            ModulAdi = modulAdi;
            ModulKodu = modulKodu;
        }

        public void DurumGoster()
        {
            Console.WriteLine("");
            Console.WriteLine(new string('-', 20));
            Console.WriteLine("Modül Durumu");
            Console.WriteLine(new string('-',20));
            Console.WriteLine($"\nModül Kodu : {ModulKodu}\nModül Adı : {ModulAdi}\nOksijen Seviyesi : {OksijenSeviyesi}" +
                $"\nEnerji Seviyesi : {EnerjiSeviyesi}\nSon Bakım Günü : {SonBakimGunu}\nAktif/Pasif : {(AktifMi ? "Aktif" : "Pasif")}\n\n");
        }

    }
}
