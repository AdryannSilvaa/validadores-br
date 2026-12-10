using System.Text;

namespace ValidadoresBR
{
    /// <summary>Funções auxiliares compartilhadas pelos validadores.</summary>
    internal static class Documento
    {
        /// <summary>Remove a máscara (pontos, traços, barras e espaços) e converte para maiúsculas.</summary>
        public static string Limpar(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return string.Empty;

            var sb = new StringBuilder(valor!.Length);
            foreach (char c in valor)
            {
                if (char.IsLetterOrDigit(c)) sb.Append(char.ToUpperInvariant(c));
            }
            return sb.ToString();
        }

        public static bool SomenteDigitos(string valor)
        {
            foreach (char c in valor)
            {
                if (c < '0' || c > '9') return false;
            }
            return valor.Length > 0;
        }

        public static bool TodosIguais(string valor)
        {
            for (int i = 1; i < valor.Length; i++)
            {
                if (valor[i] != valor[0]) return false;
            }
            return true;
        }

        /// <summary>Cálculo padrão de dígito verificador por módulo 11 (resto &lt; 2 resulta em 0).</summary>
        public static int Modulo11(string valor, int[] pesos)
        {
            int soma = 0;
            for (int i = 0; i < pesos.Length; i++)
            {
                // No CNPJ alfanumérico o valor de cada caractere é (código ASCII - 48):
                // '0'..'9' => 0..9 e 'A'..'Z' => 17..42.
                soma += (valor[i] - '0') * pesos[i];
            }
            int resto = soma % 11;
            return resto < 2 ? 0 : 11 - resto;
        }
    }
}
