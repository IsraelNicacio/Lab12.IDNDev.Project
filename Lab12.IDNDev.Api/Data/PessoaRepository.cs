using Lab12.IDNDev.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Lab12.IDNDev.Api.Data;

public class PessoaRepository : IPessoaRepository
{
    private readonly CadastroContext _cadastroContext;

    public PessoaRepository(CadastroContext cadastroContext) 
        => _cadastroContext = cadastroContext;

    public async Task<IEnumerable<Pessoa>> RecuperarLista() 
        => await _cadastroContext.Pessoas.ToListAsync();

    public async Task<Pessoa?> RecuperarPorId(Guid id) 
        => await _cadastroContext.Pessoas.Where(w => w.Id == id).FirstOrDefaultAsync();

    public async Task Adicionar(Pessoa pessoa)
    {
        await _cadastroContext.Pessoas.AddAsync(pessoa);
        await _cadastroContext.SaveChangesAsync();
    }

    public async Task Remover(Guid id)
    {
        var result = await _cadastroContext.Pessoas.Where(w => w.Id == id).FirstOrDefaultAsync();
        if (result != null)
        {
            _cadastroContext.Pessoas.Remove(result);
            await _cadastroContext.SaveChangesAsync();
        }
    }

    public void Dispose() => _cadastroContext.Dispose();
}
