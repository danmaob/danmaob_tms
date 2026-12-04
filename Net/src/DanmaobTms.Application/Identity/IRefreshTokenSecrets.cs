namespace DanmaobTms.Application.Identity;

public interface IRefreshTokenSecrets
{
    public RefreshTokenSecret Create();
    public string ComputeHash(string value);
}
