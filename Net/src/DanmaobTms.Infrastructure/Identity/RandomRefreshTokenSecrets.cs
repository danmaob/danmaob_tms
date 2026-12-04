using System;
using System.Security.Cryptography;
using System.Text;
using DanmaobTms.Application.Identity;

namespace DanmaobTms.Infrastructure.Identity;

public sealed class RandomRefreshTokenSecrets : IRefreshTokenSecrets
{
    public const int ValueByteCount = 32;
    public const string EmptyValueMessage = "A refresh token value cannot be empty.";
    public RefreshTokenSecret Create()
    {
        byte[] valueBytes = RandomNumberGenerator.GetBytes(ValueByteCount);
        string value = Convert.ToHexString(valueBytes);
        return new RefreshTokenSecret(value, ComputeHash(value));
    }
    public string ComputeHash(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(EmptyValueMessage, nameof(value));
        }
        byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(hashBytes);
    }
}
