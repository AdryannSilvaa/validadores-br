namespace ValidadoresBR
{
    /// <summary>PIS / PASEP / NIT / NIS.</summary>
    public static class PisPasep
    {
        private static readonly int[] Pesos = { 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

        public static bool Validar(string? pis)
        {
            string v = Documento.Limpar(pis);
            if (v.Length != 11 || !Documento.SomenteDigitos(v) || Documento.TodosIguais(v)) return false;

            int soma = 0;
            for (int i = 0; i < 10; i++) soma += (v[i] - '0') * Pesos[i];

            int dv = 11 - (soma % 11);
            if (dv >= 10) dv = 0;

            return v[10] - '0' == dv;
        }

        /// <summary>Formata no padrão 000.00000.00-0.</summary>
        public static string Formatar(string pis)
        {
            string v = Documento.Limpar(pis);
            if (v.Length != 11 || !Documento.SomenteDigitos(v))
                throw new System.FormatException("O PIS/PASEP deve conter 11 dígitos.");
            return $"{v.Substring(0, 3)}.{v.Substring(3, 5)}.{v.Substring(8, 2)}-{v.Substring(10, 1)}";
        }
    }
}
