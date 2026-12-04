namespace DanmaobTms.Application.Identity;

public sealed record PasswordSignInResult(PasswordSignInStatus Status, SessionTokens? Tokens);
