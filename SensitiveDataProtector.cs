using System.Security.Cryptography;
using System.Text;

namespace HotelManager;

public static class SensitiveDataProtector
{
    private const string Prefix = "enc:v1:";
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("HotelManager.SensitiveData.v1");

    public static string Encrypt(string value)
    {
        if (string.IsNullOrEmpty(value) || IsEncrypted(value))
        {
            return value;
        }

        var plainBytes = Encoding.UTF8.GetBytes(value);
        var encryptedBytes = ProtectedData.Protect(plainBytes, Entropy, DataProtectionScope.CurrentUser);
        return Prefix + Convert.ToBase64String(encryptedBytes);
    }

    public static string Decrypt(string value)
    {
        if (string.IsNullOrEmpty(value) || !IsEncrypted(value))
        {
            return value;
        }

        try
        {
            var encryptedBytes = Convert.FromBase64String(value[Prefix.Length..]);
            var plainBytes = ProtectedData.Unprotect(encryptedBytes, Entropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plainBytes);
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException)
        {
            throw new InvalidOperationException("Khong the giai ma du lieu nhay cam. Hay dang nhap dung Windows user da ma hoa du lieu.", ex);
        }
    }

    public static bool IsEncrypted(string value)
    {
        return value.StartsWith(Prefix, StringComparison.Ordinal);
    }
}
