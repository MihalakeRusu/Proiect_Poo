using Microsoft.Extensions.Logging;
using Parcare.Application.Interfaces;
using Parcare.Domain.Entities;

namespace Parcare.Application.Services;

public record RezultatAutentificare(
    bool Succes,
    Utilizator? Utilizator,
    string? MesajEroare)
{
    public static RezultatAutentificare Reusit(Utilizator utilizator) =>
        new(true, utilizator, null);

    public static RezultatAutentificare Esuat(string mesaj) =>
        new(false, null, mesaj);
}

public class ServiciuAutentificare
{
    private readonly IRepositoryUtilizatori _repository;
    private readonly ILogger<ServiciuAutentificare> _logger;

    public ServiciuAutentificare(
        IRepositoryUtilizatori repository,
        ILogger<ServiciuAutentificare> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public RezultatAutentificare Autentifica(string username, string parola)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(parola))
        {
            _logger.LogWarning("Încercare de autentificare cu câmpuri goale.");
            return RezultatAutentificare.Esuat("Utilizatorul și parola sunt obligatorii.");
        }

        string usernameNormalizat = username.Trim();

        try
        {
            var utilizator = _repository.GasesteDupaUsername(usernameNormalizat);

            if (utilizator is null || !utilizator.VerificaParola(parola))
            {
                _logger.LogWarning(
                    "Autentificare eșuată pentru utilizatorul '{Username}'.",
                    usernameNormalizat);
                return RezultatAutentificare.Esuat("Utilizator sau parolă incorectă.");
            }

            _logger.LogInformation(
                "Autentificare reușită: '{Username}' (rol: {Rol}).",
                utilizator.Username,
                utilizator.Rol);

            return RezultatAutentificare.Reusit(utilizator);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Eroare neașteptată la autentificarea utilizatorului '{Username}'.",
                usernameNormalizat);
            return RezultatAutentificare.Esuat("A apărut o eroare la autentificare. Încearcă din nou.");
        }
    }
}