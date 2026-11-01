namespace UzayİstasyonuKrizYönetimSistemi
{
    public class Olay
    {
        public int OlayId { get; set; }
       // public string? ModulKodu { get; set; }
        public int Siddet { get; set; }
        public char AlarmKodu { get; set; }
        public bool CozulduMu { get; set; }
        public int? MudahaleSuresi { get; set; }

        public IstasyonModulu? IstasyonModulu { get; set; }


    }
}
