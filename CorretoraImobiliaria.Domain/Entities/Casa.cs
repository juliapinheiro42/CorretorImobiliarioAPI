namespace CorretoraImobiliaria.Domain.Entities
{
    public class Casa : Imovel
    {
        protected Casa() { }

        public Casa(string endereco, int numero, Proprietario proprietario, string tipo)
            : base(endereco, numero, proprietario)
        {
            Tipo = tipo;
        }

        public override decimal CalcularAluguel(int dias)
        {
            return 100 * dias;
        }
    }


}
