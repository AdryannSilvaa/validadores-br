namespace ValidadoresBR
{
    /// <summary>Código de Endereçamento Postal.</summary>
    public static class Cep
    {
        /// <summary>Valida o formato do CEP (8 dígitos, não todos zero). Não consulta se o CEP existe.</summary>
        public static bool Validar(string? cep)
        {
            string v = Documento.Limpar(cep);
            return v.Length == 8 && Documento.SomenteDigitos(v) && v != "00000000";
        }

        /// <summary>Formata no padrão 00000-000.</summary>
        public static string Formatar(string cep)
        {
            string v = Documento.Limpar(cep);
            if (v.Length != 8 || !Documento.SomenteDigitos(v))
                throw new System.FormatException("O CEP deve conter 8 dígitos.");
            return $"{v.Substring(0, 5)}-{v.Substring(5, 3)}";
        }
    }
}
