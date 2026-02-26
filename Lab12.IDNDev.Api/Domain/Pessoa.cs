using Lab12.IDNDev.Core.DomainObjects;

namespace Lab12.IDNDev.Api.Domain;

public class Pessoa : EntityBase
{
    public string Nome { get; private set; }
    public string Documento { get; private set; }
    public string Email { get; private set; }
    public int Idade { get; private set; }

    public Pessoa(string nome, string documento, string email, int idade)
    {
        Nome = nome;
        Documento = documento;
        Email = email;
        Idade = idade;

        Validation();
    }

    private void Validation()
    {
        var assert = new ValidationEntity()
            .NotNullOrEmpty(Nome, "")
            .HasMinLen(Nome, 3, "")
            .HasMaxLen(Nome, 60, "")
            .NotNullOrEmpty(Documento, "")
            .HasMinLen(Documento, 11, "")
            .HasMaxLen(Documento, 14, "")
            .NotNullOrEmpty(Email, "")
            .HasMaxLen(Email, 120, "")
            .IsBetween(Idade, 0, 120, "");

        assert.ThrowIfInvalid();
    }
}