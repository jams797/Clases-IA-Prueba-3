using System;
using System.Security.Cryptography;
using System.Text;

namespace ProyectoApiMvc.Helpers;

public sealed class AesEncryptionService
{
    private readonly byte[] _key;
    private const int NonceSize = 12, TagSize = 16;
    public AesEncryptionService(string keyBase64)
    {
        _key = Convert.FromBase64String(keyBase64);
        if (_key.Length != 32) throw new ArgumentException("Se requiere una clave AES de 32 bytes.");
    }
    public static string GenerateKey() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

    public string Encrypt(string texto)
    {
        byte[] plain = Encoding.UTF8.GetBytes(texto);
        byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
        byte[] cipher = new byte[plain.Length];
        byte[] tag = new byte[TagSize];
        using var aes = new AesGcm(_key, TagSize);
        aes.Encrypt(nonce, plain, cipher, tag);
        byte[] result = new byte[1 + NonceSize + TagSize + cipher.Length];
        result[0] = 1; // versión del formato
        nonce.CopyTo(result, 1);
        tag.CopyTo(result, 1 + NonceSize);
        cipher.CopyTo(result, 1 + NonceSize + TagSize);
        return Convert.ToBase64String(result);
    }

    public string Decrypt(string textoCifrado)
    {
        byte[] data = Convert.FromBase64String(textoCifrado);
        int offset = 1 + NonceSize + TagSize;
        if (data.Length < offset || data[0] != 1)
            throw new CryptographicException("Formato inválido.");
        byte[] plain = new byte[data.Length - offset];
        using var aes = new AesGcm(_key, TagSize);
        aes.Decrypt(data.AsSpan(1, NonceSize), data.AsSpan(offset),
            data.AsSpan(1 + NonceSize, TagSize), plain);
        return Encoding.UTF8.GetString(plain);
    }
}
