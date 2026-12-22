using Microsoft.Extensions.Logging;
using Parcare.Application.Interfaces;
using Parcare.Application.Services;
using Parcare.Domain.Entities;
using Parcare.Domain.Enums;

namespace Parcare.UI;

public class MeniuAplicatie
{
    private readonly IUserInterface _ui;
    private readonly ServiciuAutentificare _auth;
    private readonly ILogger<MeniuAplicatie> _logger;

    public MeniuAplicatie(
        IUserInterface ui,
        ServiciuAutentificare auth,
        ILogger<MeniuAplicatie> logger)
    {
        _ui = ui;
        _auth = auth;
        _logger = logger;
    }

    public void Ruleaza()
    {
        bool ruleaza = true;

        while (ruleaza)
        {
            _ui.AfiseazaMesaj("\n=== Gestionare Parcare ===");
            _ui.AfiseazaMesaj("1. Autentificare");
            _ui.AfiseazaMesaj("0. Ieșire");

            string optiune = _ui.CitesteText("Alege opțiunea: ").Trim();

            switch (optiune)
            {
                case "1":
                    GestioneazaAutentificare();
                    break;
                case "0":
                    ruleaza = false;
                    break;
                default:
                    _ui.AfiseazaEroare("Opțiune invalidă.");
                    break;
            }
        }
    }

    private void GestioneazaAutentificare()
    {
        string username = _ui.CitesteText("Utilizator: ");
        string parola = _ui.CitesteParola("Parolă: ");

        RezultatAutentificare rezultat = _auth.Autentifica(username, parola);

        if (!rezultat.Succes || rezultat.Utilizator is null)
        {
            _ui.AfiseazaEroare(rezultat.MesajEroare ?? "Autentificare eșuată.");
            return;
        }

        _ui.AfiseazaMesaj($"Bine ai venit, {rezultat.Utilizator.Username} ({rezultat.Utilizator.Rol})!");

        switch (rezultat.Utilizator.Rol)
        {
            case RolUtilizator.Operator:
                RuleazaMeniuOperator(rezultat.Utilizator);
                break;
            case RolUtilizator.Abonat:
                RuleazaMeniuAbonat(rezultat.Utilizator);
                break;
            default:
                throw new InvalidOperationException($"Rol necunoscut: {rezultat.Utilizator.Rol}.");
        }
    }

    private void RuleazaMeniuOperator(Utilizator operatorCurent)
    {
        bool conectat = true;

        while (conectat)
        {
            _ui.AfiseazaMesaj($"\n--- Meniu Operator ({operatorCurent.Username}) ---");
            _ui.AfiseazaMesaj("1. Gestionare locuri (F2)");
            _ui.AfiseazaMesaj("2. Blocare / deblocare loc mentenanță (F7)");
            _ui.AfiseazaMesaj("3. Rezolvare contestații (F6)");
            _ui.AfiseazaMesaj("4. Raport de ocupare (F9)");
            _ui.AfiseazaMesaj("0. Deconectare");

            string optiune = _ui.CitesteText("Alege opțiunea: ").Trim();

            switch (optiune)
            {
                case "1":
                case "2":
                case "3":
                case "4":
                    _ui.AfiseazaMesaj("Funcționalitate în curs de implementare.");
                    break;
                case "0":
                    _logger.LogInformation("Deconectare utilizator '{Username}'.", operatorCurent.Username);
                    conectat = false;
                    break;
                default:
                    _ui.AfiseazaEroare("Opțiune invalidă.");
                    break;
            }
        }
    }

    private void RuleazaMeniuAbonat(Utilizator abonatCurent)
    {
        bool conectat = true;

        while (conectat)
        {
            _ui.AfiseazaMesaj($"\n--- Meniu Abonat ({abonatCurent.Username}) ---");
            _ui.AfiseazaMesaj("1. Vezi locuri libere (F3)");
            _ui.AfiseazaMesaj("2. Începe sesiune parcare (F4)");
            _ui.AfiseazaMesaj("3. Încheie sesiune parcare (F5)");
            _ui.AfiseazaMesaj("4. Achită / contestă sesiune (F6)");
            _ui.AfiseazaMesaj("5. Cumpără abonament lunar (F8)");
            _ui.AfiseazaMesaj("0. Deconectare");

            string optiune = _ui.CitesteText("Alege opțiunea: ").Trim();

            switch (optiune)
            {
                case "1":
                case "2":
                case "3":
                case "4":
                case "5":
                    _ui.AfiseazaMesaj("Funcționalitate în curs de implementare.");
                    break;
                case "0":
                    _logger.LogInformation("Deconectare utilizator '{Username}'.", abonatCurent.Username);
                    conectat = false;
                    break;
                default:
                    _ui.AfiseazaEroare("Opțiune invalidă.");
                    break;
            }
        }
    }
}