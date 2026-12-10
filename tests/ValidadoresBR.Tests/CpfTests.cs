using ValidadoresBR;
using Xunit;

namespace ValidadoresBR.Tests;

public class CpfTests
{
    [Theory]
    [InlineData("529.982.247-25")]
    [InlineData("52998224725")]
    [InlineData("111.444.777-35")]
    public void Cpf_valido(string cpf) => Assert.True(Cpf.Validar(cpf));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("529.982.247-26")]
    [InlineData("111.111.111-11")]
    [InlineData("1234567890")]
    [InlineData("5299822472A")]
    public void Cpf_invalido(string? cpf) => Assert.False(Cpf.Validar(cpf));

    [Fact]
    public void Formata_cpf() => Assert.Equal("529.982.247-25", Cpf.Formatar("52998224725"));

    [Fact]
    public void Cpf_gerado_e_sempre_valido()
    {
        var random = new Random(42);
        for (int i = 0; i < 1000; i++)
            Assert.True(Cpf.Validar(Cpf.Gerar(random)));
    }
}
