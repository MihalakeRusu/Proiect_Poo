namespace Parcare.Application.Interfaces;

public interface IUserInterface
{
    void AfiseazaMesaj(string mesaj);
    void AfiseazaEroare(string mesaj);
    string CitesteText(string prompt);
    string CitesteParola(string prompt);
}