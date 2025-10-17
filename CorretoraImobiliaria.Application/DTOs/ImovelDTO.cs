using CorretoraImobiliaria.Application.DTOs;

namespace CorretoraImobiliaria.Application.DTOs
{
    public class ImovelDTO
    {
        public int Id { get; set; }
        public string Endereco { get; set; } = string.Empty;
        public int Numero { get; set; }
        public bool Alugado { get; set; }
        public ProprietarioDTO Proprietario { get; set; } = new ProprietarioDTO();
        public string Tipo { get; set; } = string.Empty;
    }
}
