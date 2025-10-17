using Microsoft.EntityFrameworkCore;
using CorretoraImobiliaria.Domain.Entities;

namespace CorretoraImobiliaria.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { }

        public DbSet<Imovel> Imoveis { get; set; }
        public DbSet<Proprietario> Proprietarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Imovel>()
                .HasDiscriminator<string>("Tipo")
                .HasValue<Casa>("Casa")
                .HasValue<Apartamento>("Apartamento");

            modelBuilder.Entity<Imovel>()
                .HasKey(i => i.Id);

            modelBuilder.Entity<Imovel>()
                .HasOne(i => i.Proprietario)
                .WithMany()
                .HasForeignKey("ProprietarioId")
                .IsRequired();

            modelBuilder.Entity<Proprietario>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Proprietario>()
                .HasIndex(p => p.CPF)
                .IsUnique();
        }

    }



}
