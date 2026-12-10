using ValidadoresBR;
using Xunit;

namespace ValidadoresBR.Tests;

public class CnpjTests
{
    [Theory]
    [InlineData("11.222.333/0001-81")]
    [InlineData("11222333000181")]
    [InlineData("12.ABC.345/01DE-35")] // exemplo oficial da Receita Federal (CNPJ alfanumérico)
    [InlineData("12abc34501de35")]     // minúsculas também são aceitas
    public void Cnpj_valido(string cnpj) => Assert.True(Cnpj.Validar(cnpj));

    [Theory]
    [InlineData(null)]
    [InlineData("11.222.333/0001-82")]
    [InlineData("00.000.000/0000-00")]
    [InlineData("12.ABC.345/01DE-3A")] // dígito verificador continua sendo numérico
    [InlineData("12.ABC.345/01D*-35")]
    [InlineData("1122233300018")]
    public void Cnpj_invalido(string? cnpj) => Assert.False(Cnpj.Validar(cnpj));

    [Fact]
    public void Identifica_cnpj_alfanumerico()
    {
        Assert.True(Cnpj.EhAlfanumerico("12.ABC.345/01DE-35"));
        Assert.False(Cnpj.EhAlfanumerico("11.222.333/0001-81"));
    }

    [Theory]
    [InlineData("11222333000181", "11.222.333/0001-81")]
    [InlineData("12ABC34501DE35", "12.ABC.345/01DE-35")]
    public void Formata_cnpj(string entrada, string esperado) => Assert.Equal(esperado, Cnpj.Formatar(entrada));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Cnpj_gerado_e_sempre_valido(bool alfanumerico)
    {
        var random = new Random(7);
        for (int i = 0; i < 1000; i++)
            Assert.True(Cnpj.Validar(Cnpj.Gerar(random, alfanumerico)));
    }
}
