using System.ComponentModel.DataAnnotations;

namespace CorretoraImobiliaria.Domain.Entities
{
    public class Proprietario
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = null!;

        [Required]
        public string Telefone { get; set; } = null!;

        [Required]
        [MaxLength(11)]
        public string CPF { get; set; } = null!;

        public Proprietario() { }

        public Proprietario(string nome, string telefone, string cpf)
        {
            Nome = nome;
            Telefone = telefone;
            CPF = cpf;
        }

        public string ContatoProprietario()
        {
            return $"{Nome} - Tel: {Telefone}";
        }
    }
}