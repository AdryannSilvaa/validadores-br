using System;

namespace ValidadoresBR
{
    /// <summary>Cadastro de Pessoas Físicas.</summary>
    public static class Cpf
    {
        private static readonly int[] Pesos1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        private static readonly int[] Pesos2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

        /// <summary>Indica se o CPF é válido. Aceita valores com ou sem máscara.</summary>
        public static bool Validar(string? cpf)
        {
            string valor = Documento.Limpar(cpf);
            if (valor.Length != 11 || !Documento.SomenteDigitos(valor) || Documento.TodosIguais(valor))
                return false;

            return valor.Substring(9) == CalcularDigitos(valor.Substring(0, 9));
        }

        /// <summary>Formata no padrão 000.000.000-00.</summary>
        /// <exception cref="FormatException">Quando o valor não tem 11 dígitos.</exception>
        public static string Formatar(string cpf)
        {
            string v = Documento.Limpar(cpf);
            if (v.Length != 11 || !Documento.SomenteDigitos(v))
                throw new FormatException("O CPF deve conter 11 dígitos.");

            return $"{v.Substring(0, 3)}.{v.Substring(3, 3)}.{v.Substring(6, 3)}-{v.Substring(9, 2)}";
        }

        /// <summary>Gera um CPF válido aleatório (útil para testes e dados fictícios).</summary>
        public static string Gerar(Random? random = null)
        {
            random ??= new Random();
            string baseCpf;
            do
            {
                char[] digitos = new char[9];
                for (int i = 0; i < 9; i++) digitos[i] = (char)('0' + random.Next(10));
                baseCpf = new string(digitos);
            } while (Documento.TodosIguais(baseCpf));

            return baseCpf + CalcularDigitos(baseCpf);
        }

        private static string CalcularDigitos(string nove)
        {
            int d1 = Documento.Modulo11(nove, Pesos1);
            int d2 = Documento.Modulo11(nove + d1, Pesos2);
            return $"{d1}{d2}";
        }
    }
}
