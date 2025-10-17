namespace CorretoraImobiliaria.Domain.Exceptions
{
    public class ImovelJaAlugadoException : Exception
    {
        public ImovelJaAlugadoException()
            : base("O imóvel já está alugado.")
        {
        }

        public ImovelJaAlugadoException(string message)
            : base(message)
        {
        }
    }
}
