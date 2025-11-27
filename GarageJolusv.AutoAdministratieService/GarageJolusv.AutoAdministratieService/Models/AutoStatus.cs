namespace GarageJolusv.AutoAdministratieService.Models;
using ApiAutoStatus = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.AutoStatus;

public enum AutoStatus
{
    Aangemeld,
    InOnderhoudGenomen,
    KlaarGemeld,
    InSteekProef,
    Afgemeld,
    BestuurderGebeld,
    Opgehaald,
    InSysteem
}

public static class AutoStatusExtensions
{
    public static ApiAutoStatus ToApiStatus(this AutoStatus s){
        return (ApiAutoStatus) (int) s;
    }
}