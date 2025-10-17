using Microsoft.AspNetCore.Mvc;
using CorretoraImobiliaria.Application.DTOs;
using CorretoraImobiliaria.Domain.Entities;
using CorretoraImobiliaria.Domain.Exceptions;
using CorretoraImobiliaria.Infrastructure.Repositories;

namespace CorretoraImobiliaria.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImoveisController : ControllerBase
    {
        private readonly ImovelRepository _repository;

        public ImoveisController(ImovelRepository repository)
        {
            _repository = repository;
        }

        // GET: api/imoveis
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ImovelDTO>>> GetImoveis()
        {
            var imoveis = await _repository.GetAllAsync();
            var dtos = imoveis.Select(i => new ImovelDTO
            {
                Id = i.Id,
                Endereco = i.Endereco,
                Numero = i.Numero,
                Alugado = i.Alugado,
                Tipo = i is Casa ? "Casa" : "Apartamento",
                Proprietario = new ProprietarioDTO
                {
                    Nome = i.Proprietario?.Nome ?? "",
                    Telefone = i.Proprietario?.Telefone ?? "",
                    CPF = i.Proprietario?.CPF ?? ""
                }
            }).ToList();

            return Ok(dtos);
        }

        // GET: api/imoveis/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ImovelDTO>> GetImovel(int id)
        {
            var imovel = await _repository.GetByIdAsync(id);
            if (imovel == null)
                return NotFound();

            var dto = new ImovelDTO
            {
                Id = imovel.Id,
                Endereco = imovel.Endereco,
                Numero = imovel.Numero,
                Alugado = imovel.Alugado,
                Tipo = imovel is Casa ? "Casa" : "Apartamento",
                Proprietario = new ProprietarioDTO
                {
                    Nome = imovel.Proprietario?.Nome ?? "",
                    Telefone = imovel.Proprietario?.Telefone ?? "",
                    CPF = imovel.Proprietario?.CPF ?? ""
                }
            };

            return Ok(dto);
        }

        // POST: api/imoveis
        [HttpPost]
        public async Task<ActionResult<ImovelDTO>> CadastrarImovel([FromBody] ImovelDTO dto)
        {
            var proprietario = new Proprietario(dto.Proprietario.Nome, dto.Proprietario.Telefone, dto.Proprietario.CPF);

            Imovel imovel = dto.Tipo.ToLower() == "casa"
                ? new Casa(dto.Endereco, dto.Numero, proprietario, "Casa")
                : new Apartamento(dto.Endereco, dto.Numero, proprietario);

            await _repository.AddAsync(imovel);

            dto.Id = imovel.Id;

            return CreatedAtAction(nameof(GetImovel), new { id = imovel.Id }, dto);
        }

        // PUT: api/imoveis/{id}/alugar
        [HttpPut("{id}/alugar")]
        public async Task<IActionResult> AlugarImovel(int id)
        {
            var imovel = await _repository.GetByIdAsync(id);
            if (imovel == null)
                return NotFound();

            if (imovel.Alugado)
                return BadRequest("Imóvel já está alugado.");

            imovel.Alugar();
            await _repository.UpdateAsync(imovel);

            return NoContent();
        }

        // PUT: api/imoveis/{id}/disponibilizar
        [HttpPut("{id}/disponibilizar")]
        public async Task<IActionResult> DisponibilizarImovel(int id)
        {
            var imovel = await _repository.GetByIdAsync(id);
            if (imovel == null)
                return NotFound();

            imovel.Disponibilizar();
            await _repository.UpdateAsync(imovel);

            return NoContent();
        }

        // DELETE: api/imoveis/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> ExcluirImovel(int id)
        {
            var imovel = await _repository.GetByIdAsync(id);
            if (imovel == null)
                return NotFound();

            await _repository.DeleteAsync(imovel);
            return NoContent();
        }

        // GET: api/imoveis/{id}/aluguel?dias=5
        [HttpGet("{id}/aluguel")]
        public async Task<ActionResult<decimal>> CalcularAluguel(int id, [FromQuery] int dias)
        {
            var imovel = await _repository.GetByIdAsync(id);
            if (imovel == null)
                return NotFound();

            var valor = imovel.CalcularAluguel(dias);
            return Ok(valor);
        }
    }
}
