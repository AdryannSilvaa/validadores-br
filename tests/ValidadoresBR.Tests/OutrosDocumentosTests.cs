using ValidadoresBR;
using Xunit;

namespace ValidadoresBR.Tests;

public class ChaveAcessoTests
{
    private const string Chave = "35240111222333000181550010000001231000000010";

    [Fact]
    public void Chave_valida() => Assert.True(ChaveAcesso.Validar(Chave));

    [Fact]
    public void Chave_com_digito_errado_e_invalida() => Assert.False(ChaveAcesso.Validar(Chave[..43] + "5"));

    [Fact]
    public void Calcula_digito() => Assert.Equal(0, ChaveAcesso.CalcularDigito(Chave[..43]));

    [Fact]
    public void Decompoe_chave()
    {
        ChaveAcessoInfo info = ChaveAcesso.Decompor(Chave);

        Assert.Equal(35, info.CodigoUf);
        Assert.Equal(2024, info.Ano);
        Assert.Equal(1, info.Mes);
        Assert.Equal("11222333000181", info.CnpjEmitente);
        Assert.Equal(55, info.Modelo);
        Assert.Equal("NF-e", info.DescricaoModelo);
        Assert.Equal(1, info.Serie);
        Assert.Equal(123, info.Numero);
        Assert.Equal(1, info.TipoEmissao);
    }

    [Fact]
    public void Formata_chave_em_blocos_de_4()
    {
        string formatada = ChaveAcesso.Formatar(Chave);
        Assert.Equal(11, formatada.Split(' ').Length);
        Assert.StartsWith("3524 0111", formatada);
    }
}

public class PisPasepTests
{
    [Theory]
    [InlineData("120.12345.67-2")]
    [InlineData("12012345672")]
    public void Pis_valido(string pis) => Assert.True(PisPasep.Validar(pis));

    [Theory]
    [InlineData("12012345673")]
    [InlineData("00000000000")]
    public void Pis_invalido(string pis) => Assert.False(PisPasep.Validar(pis));

    [Fact]
    public void Formata_pis() => Assert.Equal("120.12345.67-2", PisPasep.Formatar("12012345672"));
}

public class CepTests
{
    [Theory]
    [InlineData("17012-900", true)]
    [InlineData("17012900", true)]
    [InlineData("00000-000", false)]
    [InlineData("1701290", false)]
    public void Valida_cep(string cep, bool esperado) => Assert.Equal(esperado, Cep.Validar(cep));

    [Fact]
    public void Formata_cep() => Assert.Equal("17012-900", Cep.Formatar("17012900"));
}

public class PlacaTests
{
    [Theory]
    [InlineData("ABC-1234", PadraoPlaca.Antigo)]
    [InlineData("abc1d23", PadraoPlaca.Mercosul)]
    [InlineData("AB12345", PadraoPlaca.Invalida)]
    public void Identifica_padrao(string placa, PadraoPlaca esperado) =>
        Assert.Equal(esperado, Placa.IdentificarPadrao(placa));

    [Theory]
    [InlineData("ABC1234", "ABC1C34")]
    [InlineData("XYZ9087", "XYZ9A87")]
    [InlineData("ABC1D23", "ABC1D23")]
    public void Converte_para_mercosul(string antiga, string esperada) =>
        Assert.Equal(esperada, Placa.ConverterParaMercosul(antiga));
}
