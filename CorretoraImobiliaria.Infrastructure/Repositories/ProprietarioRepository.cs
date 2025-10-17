using CorretoraImobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CorretoraImobiliaria.Infrastructure.Repositories
{
    public class ProprietarioRepository
    {
        private readonly AppDbContext _context;

        public ProprietarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Proprietario>> GetAllAsync()
            => await _context.Proprietarios.ToListAsync();

        public async Task<Proprietario?> GetByCpfAsync(string cpf)
            => await _context.Proprietarios.FirstOrDefaultAsync(p => p.CPF == cpf);

        public async Task AddAsync(Proprietario p)
        {
            _context.Proprietarios.Add(p);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Proprietario p)
        {
            _context.Proprietarios.Update(p);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Proprietario p)
        {
            _context.Proprietarios.Remove(p);
            await _context.SaveChangesAsync();
        }
    }
}
