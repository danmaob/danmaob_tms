namespace DanmaobTms.Application.Companies;

public sealed record CompanyCommandResult(CompanyCommandStatus Status, CompanyProfile? Company);
