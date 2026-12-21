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

    /// <summary>
    /// Decrypts a stored config value that may be DPAPI ciphertext (current format) or
    /// legacy plaintext (saved before encryption was added to this field). If the value
    /// isn't valid Base64, or fails to decrypt, it's treated as legacy plaintext and
    /// returned unchanged - so existing configs keep working until they're next saved,
    /// at which point they get encrypted. Use this instead of Decrypt() anywhere a stored
    /// value might still be plaintext.
    /// </summary>
    public static string DecryptOrLegacy(string storedValue)
    {
        if (string.IsNullOrEmpty(storedValue)) return storedValue;

        try
        {
            byte[] encryptedBytes = Convert.FromBase64String(storedValue);
            byte[] plainBytes = ProtectedData.Unprotect(encryptedBytes, s_entropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(plainBytes);
        }
        catch
        {
            // Not valid ciphertext for this user/machine (wrong Base64, wrong account, or
            // simply never encrypted) - assume it's a legacy plaintext value and use as-is.
            return storedValue;
        }
    }
}