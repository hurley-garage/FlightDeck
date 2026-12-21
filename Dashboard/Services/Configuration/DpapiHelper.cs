using System.Security.Cryptography;
using System.Text;

namespace Dashboard.Services.Configuration;

public static class DpapiHelper
{
    // Optional entropy adds an extra layer of complexity, but can be omitted (null)
    private static readonly byte[] s_entropy = Encoding.UTF8.GetBytes("WpfLlmApp_Static_Entropy");

    public static string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText)) return plainText;

        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        byte[] encryptedBytes = ProtectedData.Protect(plainBytes, s_entropy, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(encryptedBytes);
    }

    public static string Decrypt(string encryptedBase64)
    {
        if (string.IsNullOrEmpty(encryptedBase64)) return encryptedBase64;

        try
        {
            byte[] encryptedBytes = Convert.FromBase64String(encryptedBase64);
            byte[] plainBytes = ProtectedData.Unprotect(encryptedBytes, s_entropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plainBytes);
        }
        catch (CryptographicException)
        {
            // Fails if the file is moved to another PC or accessed by a different user
            return string.Empty;
        }
    }
}