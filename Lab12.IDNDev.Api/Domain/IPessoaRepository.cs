using Lab12.IDNDev.Core.Data;

namespace Lab12.IDNDev.Api.Domain;

public interface IPessoaRepository : IRepository<Pessoa>
{
    Task<IEnumerable<Pessoa>> RecuperarLista();
    Task<Pessoa> RecuperarPorId(Guid id);
    Task Adicionar(Pessoa pessoa);
    Task Remover(Guid id);
}