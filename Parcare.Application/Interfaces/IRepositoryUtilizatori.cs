using Parcare.Domain.Entities;

namespace Parcare.Application.Interfaces;

public interface IRepositoryUtilizatori
{
    Utilizator? GasesteDupaUsername(string username);
    IReadOnlyCollection<Utilizator> ObtineToti();
    void Adauga(Utilizator utilizator);
}