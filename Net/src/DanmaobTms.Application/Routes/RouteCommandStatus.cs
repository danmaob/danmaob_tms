namespace DanmaobTms.Application.Routes;

public enum RouteCommandStatus
{
    Succeeded = 1,
    NotFound = 2,
    InvalidName = 3,
    InvalidPlace = 4,
    InvalidDistance = 5,
    InvalidTravelTime = 6,
    InvalidStop = 7,
    TooManyStops = 8,
    NameTaken = 9,
    InvalidPage = 10,
    InvalidMaxStops = 11
}
