using System;

namespace ValidadoresBR
{
    /// <summary>
    /// Cadastro Nacional da Pessoa Jurídica, incluindo o formato alfanumérico
    /// (IN RFB nº 2.229/2024), em que as 12 primeiras posições podem conter letras.
    /// </summary>
    public static class Cnpj
    {
        private static readonly int[] Pesos1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        private static readonly int[] Pesos2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        private const string Alfanumericos = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        /// <summary>Indica se o CNPJ (numérico ou alfanumérico) é válido. Aceita com ou sem máscara.</summary>
        public static bool Validar(string? cnpj)
        {
            string v = Documento.Limpar(cnpj);
            if (v.Length != 14) return false;

            string raiz = v.Substring(0, 12);
            string dv = v.Substring(12, 2);

            foreach (char c in raiz)
            {
                if (Alfanumericos.IndexOf(c) < 0) return false;
            }
            if (!Documento.SomenteDigitos(dv)) return false;
            if (Documento.TodosIguais(v)) return false;

            return dv == CalcularDigitos(raiz);
        }

        /// <summary>Indica se o CNPJ informado usa o novo formato alfanumérico.</summary>
        public static bool EhAlfanumerico(string? cnpj)
        {
            string v = Documento.Limpar(cnpj);
            return v.Length == 14 && !Documento.SomenteDigitos(v);
        }

        /// <summary>Formata no padrão 00.000.000/0000-00 (também para CNPJ alfanumérico).</summary>
        /// <exception cref="FormatException">Quando o valor não tem 14 caracteres.</exception>
        public static string Formatar(string cnpj)
        {
            string v = Documento.Limpar(cnpj);
            if (v.Length != 14) throw new FormatException("O CNPJ deve conter 14 caracteres.");

            return $"{v.Substring(0, 2)}.{v.Substring(2, 3)}.{v.Substring(5, 3)}/{v.Substring(8, 4)}-{v.Substring(12, 2)}";
        }

        /// <summary>Gera um CNPJ válido aleatório (matriz, filial 0001).</summary>
        /// <param name="random">Gerador opcional, útil para testes determinísticos.</param>
        /// <param name="alfanumerico">Quando verdadeiro, gera a raiz com letras e números.</param>
        public static string Gerar(Random? random = null, bool alfanumerico = false)
        {
            random ??= new Random();
            char[] raiz = new char[8];
            for (int i = 0; i < raiz.Length; i++)
            {
                raiz[i] = alfanumerico
                    ? Alfanumericos[random.Next(Alfanumericos.Length)]
                    : (char)('0' + random.Next(10));
            }
            string doze = new string(raiz) + "0001";
            return doze + CalcularDigitos(doze);
        }

        private static string CalcularDigitos(string doze)
        {
            int d1 = Documento.Modulo11(doze, Pesos1);
            int d2 = Documento.Modulo11(doze + d1, Pesos2);
            return $"{d1}{d2}";
        }
    }
}
