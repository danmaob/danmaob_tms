namespace DanmaobTms.Api.Units;

public sealed record UnitError(int StatusCode, string Code, string MessageKey);
