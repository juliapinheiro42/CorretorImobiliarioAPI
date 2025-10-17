namespace CorretoraImobiliaria.Domain.Entities
{
    public class Apartamento : Imovel
    {
        public Apartamento() { }

        public Apartamento(string endereco, int numero, Proprietario proprietario)
     : base(endereco, numero, proprietario)
        {
            Tipo = "Apartamento";
        }

        public override decimal CalcularAluguel(int dias)
        {
            decimal diaria = 150m;
            decimal taxaCondominio = 50m;
            return (diaria * dias) + taxaCondominio;
        }

        public override string ObterStatusAluguel()
        {
            return Alugado
                ? $"O apartamento nº {Numero} está alugado."
                : $"O apartamento nº {Numero} está disponível.";
        }
    }
}
