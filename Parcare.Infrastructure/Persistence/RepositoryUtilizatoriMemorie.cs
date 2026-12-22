using Parcare.Application.Interfaces;
using Parcare.Domain.Entities;
using Parcare.Domain.Enums;

namespace Parcare.Infrastructure.Persistence;

public class RepositoryUtilizatoriMemorie : IRepositoryUtilizatori
{
    private readonly List<Utilizator> _utilizatori;

    public RepositoryUtilizatoriMemorie()
    {
        var (hashOp, saltOp) = Utilizator.CreeazaHash("Operator123!");
        var (hashAb, saltAb) = Utilizator.CreeazaHash("Abonat123!");

        _utilizatori =
        [
            new Utilizator(Guid.NewGuid(), "operator1", hashOp, saltOp, RolUtilizator.Operator),
            new Utilizator(Guid.NewGuid(), "abonat1", hashAb, saltAb, RolUtilizator.Abonat)
        ];
    }

    public Utilizator? GasesteDupaUsername(string username) =>
        _utilizatori.FirstOrDefault(
            u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyCollection<Utilizator> ObtineToti() => _utilizatori.AsReadOnly();

    public void Adauga(Utilizator utilizator)
    {
        ArgumentNullException.ThrowIfNull(utilizator);

        if (GasesteDupaUsername(utilizator.Username) is not null)
            throw new InvalidOperationException($"Utilizatorul '{utilizator.Username}' există deja.");

        _utilizatori.Add(utilizator);
    }
}