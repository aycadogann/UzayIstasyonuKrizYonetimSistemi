using UzayİstasyonuKrizYönetimSistemi;

namespace UzayIstasyonuKrizYonetimSistemi;

internal class EnerjiArizasi:Olay
{
    
    public EnerjiArizasi(int olayid) : base(olayid,"Enerji Arızası")
    {
      
    }

    public override int RiskHesapla(IstasyonModulu modul)
    {
        int risk = Siddet * 15 + (100 - modul.EnerjiSeviyesi) / 2;
        if (risk>100)
        {
            return 100;
        }
        return risk;
    }
    public override int MaliyetHesapla()
    {
        return Siddet*25;
    }
    public override void EtkiUygula(IstasyonModulu modul)
    {
        modul.EnerjiSeviyesi -= Siddet * 11;
    }

    public override void BilgiGoster()
    {
        Console.WriteLine("Enerji Arızası");
        base.BilgiGoster();
    }

    public override void MudahaleEt(IstasyonModulu modul)
    {
        base.MudahaleEt(modul);
        modul.EnerjiSeviyesi += Siddet*10;
        if (modul.EnerjiSeviyesi > 100)
            modul.EnerjiSeviyesi = 100;
    }
}
