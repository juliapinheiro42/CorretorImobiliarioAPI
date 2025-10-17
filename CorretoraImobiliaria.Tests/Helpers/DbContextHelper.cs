using CorretoraImobiliaria.Infrastructure;
using CorretoraImobiliaria.Application.DTOs;
using CorretoraImobiliaria.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
namespace CorretoraImobiliaria.Tests.Helpers
{
    public static class DbContextHelper
    {
        public static AppDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }
    }
}
