using CorretoraImobiliaria.Domain.Exceptions;

namespace CorretoraImobiliaria.Domain.Entities
{
    public abstract class Imovel
    {
        public int Id { get; set; }
        public string Endereco { get; set; } = null!;
        public int Numero { get; set; }
        public string Tipo { get; set; } = null!;
        public bool Alugado { get; set; } = false;
        public Proprietario Proprietario { get; set; } = null!;

        protected Imovel() { }

        protected Imovel(string endereco, int numero, Proprietario proprietario)
        {
            Endereco = endereco;
            Numero = numero;
            Proprietario = proprietario;
        }

        public void Alugar()
        {
            if (Alugado)
                throw new ImovelJaAlugadoException();
            Alugado = true;
        }

        public void Disponibilizar() => Alugado = false;

        public virtual string ObterStatusAluguel() =>
            Alugado ? "Imóvel alugado." : "Imóvel disponível.";

        public abstract decimal CalcularAluguel(int dias);
    }
}