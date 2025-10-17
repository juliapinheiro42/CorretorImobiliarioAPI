using Microsoft.AspNetCore.Mvc;
using CorretoraImobiliaria.Application.DTOs;
using CorretoraImobiliaria.Domain.Entities;
using CorretoraImobiliaria.Infrastructure.Repositories;

namespace CorretoraImobiliaria.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProprietariosController : ControllerBase
    {
        private readonly ProprietarioRepository _repository;

        public ProprietariosController(ProprietarioRepository repository)
        {
            _repository = repository;
        }

        // GET: api/proprietarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProprietarioDTO>>> GetProprietarios()
        {
            var proprietarios = await _repository.GetAllAsync();
            var dtos = proprietarios.Select(p => new ProprietarioDTO
            {
                Nome = p.Nome,
                Telefone = p.Telefone,
                CPF = p.CPF
            }).ToList();

            return Ok(dtos);
        }

        // GET: api/proprietarios/{cpf}
        [HttpGet("{cpf}")]
        public async Task<ActionResult<ProprietarioDTO>> GetProprietario(string cpf)
        {
            var p = await _repository.GetByCpfAsync(cpf);
            if (p == null)
                return NotFound();

            return Ok(new ProprietarioDTO
            {
                Nome = p.Nome,
                Telefone = p.Telefone,
                CPF = p.CPF
            });
        }

        // POST: api/proprietarios
        [HttpPost]
        public async Task<ActionResult<ProprietarioDTO>> CadastrarProprietario([FromBody] ProprietarioDTO dto)
        {
            var p = new Proprietario(dto.Nome, dto.Telefone, dto.CPF);
            await _repository.AddAsync(p);

            return CreatedAtAction(nameof(GetProprietario), new { cpf = p.CPF }, dto);
        }

        // PUT: api/proprietarios/{cpf}
        [HttpPut("{cpf}")]
        public async Task<IActionResult> AtualizarProprietario(string cpf, [FromBody] ProprietarioDTO dto)
        {
            var p = await _repository.GetByCpfAsync(cpf);
            if (p == null)
                return NotFound();

            p.Nome = dto.Nome;
            p.Telefone = dto.Telefone;
            // CPF normalmente não se altera
            await _repository.UpdateAsync(p);

            return NoContent();
        }

        // DELETE: api/proprietarios/{cpf}
        [HttpDelete("{cpf}")]
        public async Task<IActionResult> ExcluirProprietario(string cpf)
        {
            var p = await _repository.GetByCpfAsync(cpf);
            if (p == null)
                return NotFound();

            await _repository.DeleteAsync(p);
            return NoContent();
        }
    }
}
