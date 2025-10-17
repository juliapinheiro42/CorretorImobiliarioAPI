using CorretoraImobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CorretoraImobiliaria.Infrastructure.Repositories
{
    public class ImovelRepository
    {
        private readonly AppDbContext _context;

        public ImovelRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Imovel>> GetAllAsync()
            => await _context.Imoveis.Include(i => i.Proprietario).ToListAsync();

        public async Task<Imovel?> GetByIdAsync(int id)
            => await _context.Imoveis.Include(i => i.Proprietario)
                                     .FirstOrDefaultAsync(i => i.Id == id);

        public async Task AddAsync(Imovel imovel)
        {
            _context.Imoveis.Add(imovel);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Imovel imovel)
        {
            _context.Imoveis.Update(imovel);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Imovel imovel)
        {
            _context.Imoveis.Remove(imovel);
            await _context.SaveChangesAsync();
        }
    }
}
