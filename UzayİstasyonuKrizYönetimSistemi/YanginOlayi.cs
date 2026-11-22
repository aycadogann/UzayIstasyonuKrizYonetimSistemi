using UzayİstasyonuKrizYönetimSistemi;

namespace UzayIstasyonuKrizYonetimSistemi;

internal class YanginOlayi : Olay
{
    public YanginOlayi(int olayid) : base(olayid, "Yangın Olayı")
    {
    }

    public override int RiskHesapla(IstasyonModulu modul)
    {
        int risk = Siddet * 15 + (100 - modul.OksijenSeviyesi) / 4;
        if (risk > 100)
        {
            return 100;
        }
        return risk;
    }

    public override int MaliyetHesapla()
    {
        return Siddet * 15;
    }

    public override void EtkiUygula(IstasyonModulu modul)
    {
        modul.OksijenSeviyesi -= Siddet * 3;
        modul.EnerjiSeviyesi -= Siddet * 4;
    }

    public override void BilgiGoster()
    {
        Console.WriteLine("Yangın Olayı");
        base.BilgiGoster();
    }

    public override void MudahaleEt(IstasyonModulu modul)
    {
        base.MudahaleEt(modul);
        modul.OksijenSeviyesi += Siddet * 2;
        modul.EnerjiSeviyesi += Siddet;
        if (modul.EnerjiSeviyesi > 100 || modul.OksijenSeviyesi > 100)
        {
            modul.EnerjiSeviyesi = 100;
            modul.OksijenSeviyesi = 100;
        }
    }

}
