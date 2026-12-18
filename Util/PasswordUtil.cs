using System.Security.Cryptography;

namespace ec.edu.monster.Util;

public static class PasswordUtil
{
    private const int Iteraciones = 600000;
    private const int TamanoSal = 16;
    private const int TamanoHash = 32;

    public static string GenerarHash(string contrasena)
    {
        ArgumentException.ThrowIfNullOrEmpty(contrasena);

        byte[] sal = RandomNumberGenerator.GetBytes(TamanoSal);
        byte[] hash = Derivar(contrasena, sal, Iteraciones);

        return $"pbkdf2_sha256${Iteraciones}${Convert.ToBase64String(sal)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verificar(string? contrasena, string? almacenado)
    {
        if (contrasena is null || almacenado is null)
        {
            return false;
        }

        string[] partes = almacenado.Split('$');

        if (partes.Length != 4
            || partes[0] != "pbkdf2_sha256"
            || !int.TryParse(partes[1], out int iteraciones)
            || iteraciones < 100000 || iteraciones > 2000000)
        {
            return false;
        }

        try
        {
            byte[] sal = Convert.FromBase64String(partes[2]);
            byte[] hashAlmacenado = Convert.FromBase64String(partes[3]);

            if (sal.Length != TamanoSal || hashAlmacenado.Length != TamanoHash)
            {
                return false;
            }

            return CryptographicOperations.FixedTimeEquals(
                Derivar(contrasena, sal, iteraciones), hashAlmacenado);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static byte[] Derivar(string contrasena, byte[] sal, int iteraciones) =>
        Rfc2898DeriveBytes.Pbkdf2(
            contrasena, sal, iteraciones, HashAlgorithmName.SHA256, TamanoHash);
}
