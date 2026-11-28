using UzayIstasyonuKrizYonetimSistemi;

namespace UzayIstasyonuKrizYonetimSistemi;

internal class OksijenKacagi:Olay
{
    public OksijenKacagi(int olayid) : base(olayid, "Oksijen Kaçağı")
    {
    }

    public override int RiskHesapla(IstasyonModulu modul)
    {
        int risk = Siddet * 15 + (100 - modul.OksijenSeviyesi) / 2;
        if (risk>100)
        {
            return 100;
        }
        return risk;
    }
    public override int MaliyetHesapla()
    {
        return Siddet*20;
    }
    public override void EtkiUygula(IstasyonModulu modul)
    {
        modul.OksijenSeviyesi -= Siddet * 9;
    }

    public override void BilgiGoster()
    {
        Console.WriteLine("Oksijen Kaçağı");
        base.BilgiGoster();
    }

    public override void MudahaleEt(IstasyonModulu modul)
    {
        base.MudahaleEt(modul);
        modul.OksijenSeviyesi += Siddet * 8;
        if (modul.OksijenSeviyesi > 100)
            modul.OksijenSeviyesi = 100;
    }

}
