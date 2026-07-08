using System.Security.Cryptography;
using System.Text;

namespace SportInMe.Logic.Auth;

public static class LegacyPasswordHasher
{
    public static bool Verify(string storedHash, string password, string email)
    {
        if (string.IsNullOrWhiteSpace(storedHash) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
            return false;

        var expected = Compute(password, email.Trim().ToLowerInvariant());
        return string.Equals(storedHash, expected, StringComparison.OrdinalIgnoreCase);
    }

    public static string Compute(string password, string emailSalt)
    {
        using var md5 = MD5.Create();
        var salt1 = md5.ComputeHash(Encoding.UTF8.GetBytes($"{emailSalt}SportInMeSalt"));
        var passwordHash = md5.ComputeHash(Encoding.UTF8.GetBytes(password));
        var combined = $"{ToHex(passwordHash)}{ToHex(salt1)}";
        return ToHex(md5.ComputeHash(Encoding.UTF8.GetBytes(combined)));
    }

    private static string ToHex(byte[] bytes) => Convert.ToHexString(bytes);
}
