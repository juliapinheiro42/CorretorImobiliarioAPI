using Xunit;
using CorretoraImobiliaria.Application.Services;
using CorretoraImobiliaria.Domain.Entities;
using CorretoraImobiliaria.Tests.Helpers;
using CorretoraImobiliaria.Application.DTOs;
using CorretoraImobiliaria.Domain.Exceptions;

public class ImovelServiceTests
{
    [Fact]
    public void CadastrarImovel_AdicionaImovelCorretamente()
    {
        using var context = DbContextHelper.CreateInMemoryContext();
        var service = new ImovelService(context);

        var dto = new ImovelDTO
        {
            Endereco = "Rua Teste",
            Numero = 123,
            Tipo = "Casa",
            Proprietario = new ProprietarioDTO { Nome = "João", Telefone = "123456", CPF = "11122233344" }
        };

        var imovel = new Casa(
            dto.Endereco,
            dto.Numero,
            new Proprietario(dto.Proprietario.Nome, dto.Proprietario.Telefone, dto.Proprietario.CPF),
            dto.Tipo
        );

        service.CadastrarImovel(imovel);

        var list = service.ListarImoveis();

        Assert.Single(list);
        Assert.Equal("Rua Teste", list[0].Endereco);
        Assert.Equal("João", list[0].Proprietario.Nome);
    }


    [Fact]
    public void AlugarImovel_LancaExcecaoSeJaAlugado()
    {
        using var context = DbContextHelper.CreateInMemoryContext();
        var service = new ImovelService(context);

        var dto = new ImovelDTO
        {
            Endereco = "Rua Teste",
            Numero = 123,
            Tipo = "Casa",
            Proprietario = new ProprietarioDTO
            {
                Nome = "João",
                Telefone = "999999999",
                CPF = "12345678900"
            }
        };

        var imovel = new Casa(
            dto.Endereco,
            dto.Numero,
            new Proprietario(dto.Proprietario.Nome, dto.Proprietario.Telefone, dto.Proprietario.CPF),
            dto.Tipo
        );

        // Cadastra o imóvel, aluga pela primeira vez e tenta alugar o mesmo imovel 
        service.CadastrarImovel(imovel);
        service.AlugarImovel(imovel.Id);
        Assert.Throws<ImovelJaAlugadoException>(() => service.AlugarImovel(imovel.Id));
    }

}
