using System.Security.Cryptography;
using System.Text;
using ECommerceApp.Application.Settings;
using Microsoft.Extensions.Options;

namespace ECommerceApp.Infrastructure.Services;

/// <summary>
/// AES encryption for the AmwalPay secure hash key. The key is derived from
/// AuthSettings:SecretKey with SHA-256; the secret value itself is never logged.
/// </summary>
internal sealed class PaymentSettingsEncryption
{
    private const string FormatPrefix = "v1:";
    private readonly IOptions<AuthSettings> _authOptions;

    public PaymentSettingsEncryption(IOptions<AuthSettings> authOptions)
    {
        _authOptions = authOptions;
    }

    public string Encrypt(string plaintext)
    {
        if (string.IsNullOrEmpty(plaintext))
            return string.Empty;

        using var aes = Aes.Create();
        aes.Key = DeriveKey();
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor();
        var bytes = Encoding.UTF8.GetBytes(plaintext);
        var ciphertext = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);

        return $"{FormatPrefix}{Convert.ToBase64String(aes.IV)}:{Convert.ToBase64String(ciphertext)}";
    }

    public string Decrypt(string encrypted)
    {
        if (string.IsNullOrEmpty(encrypted))
            return string.Empty;

        if (!encrypted.StartsWith(FormatPrefix, StringComparison.Ordinal))
            throw new InvalidOperationException(
                "Stored AmwalPay credential has an unsupported format. Re-enter the secure hash key.");

        var parts = encrypted[FormatPrefix.Length..].Split(':');
        if (parts.Length != 2)
            throw new InvalidOperationException(
                "Stored AmwalPay credential is incomplete. Re-enter the secure hash key.");

        try
        {
            var iv = Convert.FromBase64String(parts[0]);
            var ciphertext = Convert.FromBase64String(parts[1]);
            using var aes = Aes.Create();
            aes.Key = DeriveKey();
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor();
            var plaintext = decryptor.TransformFinalBlock(ciphertext, 0, ciphertext.Length);
            return Encoding.UTF8.GetString(plaintext);
        }
        catch (CryptographicException)
        {
            throw new InvalidOperationException(
                "Stored AmwalPay credential cannot be decrypted with the current application secret. Re-enter the secure hash key.");
        }
        catch (FormatException)
        {
            throw new InvalidOperationException(
                "Stored AmwalPay credential is invalid. Re-enter the secure hash key.");
        }
    }

    private byte[] DeriveKey()
    {
        var secret = _authOptions.Value.SecretKey;
        if (string.IsNullOrWhiteSpace(secret))
            throw new InvalidOperationException(
                "AuthSettings:SecretKey must be configured before payment credentials can be stored.");

        return SHA256.HashData(Encoding.UTF8.GetBytes(secret));
    }
}
