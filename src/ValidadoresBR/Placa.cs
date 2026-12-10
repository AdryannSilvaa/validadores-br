using System;
using System.Text.RegularExpressions;

namespace ValidadoresBR
{
    public enum PadraoPlaca
    {
        Invalida,
        /// <summary>Padrão antigo: ABC1234.</summary>
        Antigo,
        /// <summary>Padrão Mercosul: ABC1D23.</summary>
        Mercosul,
    }

    /// <summary>Placas de veículos brasileiros.</summary>
    public static class Placa
    {
        private static readonly Regex Antiga = new Regex("^[A-Z]{3}[0-9]{4}$", RegexOptions.Compiled);
        private static readonly Regex Mercosul = new Regex("^[A-Z]{3}[0-9][A-Z][0-9]{2}$", RegexOptions.Compiled);

        // Na conversão para o padrão Mercosul, o 2º dígito numérico vira letra: 0=A, 1=B, ... 9=J.
        private const string Conversao = "ABCDEFGHIJ";

        public static PadraoPlaca IdentificarPadrao(string? placa)
        {
            string v = Documento.Limpar(placa);
            if (Antiga.IsMatch(v)) return PadraoPlaca.Antigo;
            if (Mercosul.IsMatch(v)) return PadraoPlaca.Mercosul;
            return PadraoPlaca.Invalida;
        }

        public static bool Validar(string? placa) => IdentificarPadrao(placa) != PadraoPlaca.Invalida;

        /// <summary>Converte uma placa do padrão antigo para o padrão Mercosul (ex.: ABC1234 → ABC1C34).</summary>
        public static string ConverterParaMercosul(string placa)
        {
            string v = Documento.Limpar(placa);
            switch (IdentificarPadrao(v))
            {
                case PadraoPlaca.Mercosul:
                    return v;
                case PadraoPlaca.Antigo:
                    return v.Substring(0, 4) + Conversao[v[4] - '0'] + v.Substring(5);
                default:
                    throw new FormatException("Placa inválida.");
            }
        }
    }
}
