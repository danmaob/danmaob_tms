namespace DanmaobTms.Api.Routes;

public sealed record RouteError(int StatusCode, string Code, string MessageKey);
