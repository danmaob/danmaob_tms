namespace DanmaobTms.Application.Users;

public sealed record UserCommandResult(UserCommandStatus Status, UserSummary? User);
