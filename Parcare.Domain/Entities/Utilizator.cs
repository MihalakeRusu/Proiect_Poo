using System.Security.Cryptography;
using System.Text;
using Parcare.Domain.Enums;

namespace Parcare.Domain.Entities;

public class Utilizator
{
    private readonly string _username;
    private readonly string _parolaHash;
    private readonly string _salt;
    private readonly RolUtilizator _rol;

    public Guid Id { get; }
    public string Username => _username;
    public RolUtilizator Rol => _rol;

    public Utilizator(Guid id, string username, string parolaHash, string salt, RolUtilizator rol)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Numele de utilizator nu poate fi gol.", nameof(username));
        if (string.IsNullOrWhiteSpace(parolaHash) || string.IsNullOrWhiteSpace(salt))
            throw new ArgumentException("Hash-ul și salt-ul parolei sunt obligatorii.");

        Id = id;
        _username = username.Trim();
        _parolaHash = parolaHash;
        _salt = salt;
        _rol = rol;
    }

    public bool VerificaParola(string parolaIntrodusa)
    {
        if (string.IsNullOrEmpty(parolaIntrodusa))
            return false;

        string hashCalculat = CalculeazaHash(parolaIntrodusa, _salt);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(hashCalculat),
            Encoding.UTF8.GetBytes(_parolaHash));
    }

    public static (string Hash, string Salt) CreeazaHash(string parolaInClar)
    {
        if (string.IsNullOrWhiteSpace(parolaInClar) || parolaInClar.Length < 4)
            throw new ArgumentException("Parola trebuie să aibă cel puțin 4 caractere.");

        byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
        string salt = Convert.ToBase64String(saltBytes);
        return (CalculeazaHash(parolaInClar, salt), salt);
    }

    private static string CalculeazaHash(string parola, string salt)
    {
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            parola,
            Convert.FromBase64String(salt),
            iterations: 100_000,
            HashAlgorithmName.SHA256,
            outputLength: 32);

        return Convert.ToBase64String(hash);
    }
}