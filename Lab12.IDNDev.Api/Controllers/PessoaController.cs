using Lab12.IDNDev.Api.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Lab12.IDNDev.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PessoaController : ControllerBase
    {
        private readonly IPessoaRepository _pessoaRepository;

        public PessoaController(IPessoaRepository pessoaRepository) => _pessoaRepository = pessoaRepository;

        [HttpGet("listar")]
        public async Task<IActionResult> Get()
            => Ok(await _pessoaRepository.RecuperarLista());

        [HttpGet("recuperar/{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var pessoa = await _pessoaRepository.RecuperarPorId(id);
            if (pessoa is null)
                return NotFound();

            return Ok(pessoa);
        }

        [HttpPost("adicionar")]
        public async Task<IActionResult> Post(Pessoa pessoa)
        {
            if(!ModelState.IsValid) return BadRequest(pessoa);

            await _pessoaRepository.Adicionar(pessoa);

            return Ok();
        }

        [HttpDelete("remover")]
        public IActionResult Remover(Guid id)
            => Ok(_pessoaRepository.Remover(id));
    }
}
