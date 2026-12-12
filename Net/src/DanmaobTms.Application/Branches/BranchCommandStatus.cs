namespace DanmaobTms.Application.Branches;

public enum BranchCommandStatus
{
    Succeeded = 1,
    NotFound = 2,
    InvalidName = 3,
    InvalidPostalCode = 4,
    InvalidAddress = 5,
    InvalidSeries = 6,
    NameTaken = 7,
    SeriesTaken = 8,
    MainBranch = 9
}
