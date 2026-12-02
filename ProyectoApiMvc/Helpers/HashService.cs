using System;
using System.Security.Cryptography;
using System.Text;

namespace ProyectoApiMvc.Helpers;

public static class HashService
{
    private const int Iteraciones = 600_000;
    public static string Sha256(string texto) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(texto)));

    public static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt,
            Iteraciones, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256${Iteraciones}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool VerifyPassword(string password, string almacenado)
    {
        if (string.IsNullOrEmpty(almacenado)) return false;
        string[] p = almacenado.Split('$');
        if (p.Length != 4 || p[0] != "pbkdf2-sha256" ||
            !int.TryParse(p[1], out int n) || n < 600_000 || n > 2_000_000)
            return false;
        try
        {
            byte[] salt = Convert.FromBase64String(p[2]);
            byte[] esperado = Convert.FromBase64String(p[3]);
            if (salt.Length != 16 || esperado.Length != 32) return false;
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, n,
                HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(actual, esperado);
        }
        catch (FormatException) { return false; }
    }
}