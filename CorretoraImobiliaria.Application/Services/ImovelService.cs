using CorretoraImobiliaria.Domain.Entities;
using CorretoraImobiliaria.Domain.Exceptions;
using CorretoraImobiliaria.Application.DTOs;
using CorretoraImobiliaria.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CorretoraImobiliaria.Application.Services
{
    public class ImovelService
    {
        private readonly AppDbContext _context;

        public ImovelService(AppDbContext context)
        {
            _context = context;
        }

        public Imovel CadastrarImovel(Imovel imovel)
        {
            _context.Imoveis.Add(imovel);
            _context.SaveChanges();
            return imovel;
        }

        public void AlugarImovel(int id)
        {
            var imovel = _context.Imoveis.FirstOrDefault(i => i.Id == id);
            if (imovel == null)
                throw new KeyNotFoundException("Imóvel não encontrado.");
            imovel.Alugar();
            _context.SaveChanges();
        }

        public List<Imovel> ListarImoveis() => _context.Imoveis.ToList();
    }
}