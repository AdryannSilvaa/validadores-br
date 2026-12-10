using System;

namespace ValidadoresBR
{
    /// <summary>Componentes de uma chave de acesso de 44 dígitos.</summary>
    public sealed class ChaveAcessoInfo
    {
        public int CodigoUf { get; internal set; }
        public int Ano { get; internal set; }
        public int Mes { get; internal set; }
        public string CnpjEmitente { get; internal set; } = string.Empty;
        public int Modelo { get; internal set; }
        public int Serie { get; internal set; }
        public long Numero { get; internal set; }
        public int TipoEmissao { get; internal set; }
        public string CodigoNumerico { get; internal set; } = string.Empty;
        public int DigitoVerificador { get; internal set; }

        /// <summary>Descrição do modelo do documento (55 = NF-e, 57 = CT-e, 58 = MDF-e, 65 = NFC-e...).</summary>
        public string DescricaoModelo => Modelo switch
        {
            55 => "NF-e",
            57 => "CT-e",
            58 => "MDF-e",
            59 => "CF-e SAT",
            65 => "NFC-e",
            67 => "CT-e OS",
            _ => "Desconhecido",
        };
    }

    /// <summary>Chave de acesso de documentos fiscais eletrônicos (NF-e, NFC-e, CT-e, MDF-e).</summary>
    public static class ChaveAcesso
    {
        public static bool Validar(string? chave)
        {
            string v = Documento.Limpar(chave);
            if (v.Length != 44 || !Documento.SomenteDigitos(v)) return false;
            return v[43] - '0' == CalcularDigito(v.Substring(0, 43));
        }

        /// <summary>Calcula o dígito verificador (módulo 11, pesos 2 a 9 da direita para a esquerda).</summary>
        public static int CalcularDigito(string chave43)
        {
            string v = Documento.Limpar(chave43);
            if (v.Length != 43 || !Documento.SomenteDigitos(v))
                throw new FormatException("Informe os 43 primeiros dígitos da chave.");

            int soma = 0, peso = 2;
            for (int i = v.Length - 1; i >= 0; i--)
            {
                soma += (v[i] - '0') * peso;
                peso = peso == 9 ? 2 : peso + 1;
            }
            int resto = soma % 11;
            return resto < 2 ? 0 : 11 - resto;
        }

        /// <summary>Separa a chave em seus componentes (UF, data, CNPJ, modelo, série, número...).</summary>
        /// <exception cref="FormatException">Quando a chave é inválida.</exception>
        public static ChaveAcessoInfo Decompor(string chave)
        {
            string v = Documento.Limpar(chave);
            if (!Validar(v)) throw new FormatException("Chave de acesso inválida.");

            return new ChaveAcessoInfo
            {
                CodigoUf = int.Parse(v.Substring(0, 2)),
                Ano = 2000 + int.Parse(v.Substring(2, 2)),
                Mes = int.Parse(v.Substring(4, 2)),
                CnpjEmitente = v.Substring(6, 14),
                Modelo = int.Parse(v.Substring(20, 2)),
                Serie = int.Parse(v.Substring(22, 3)),
                Numero = long.Parse(v.Substring(25, 9)),
                TipoEmissao = int.Parse(v.Substring(34, 1)),
                CodigoNumerico = v.Substring(35, 8),
                DigitoVerificador = v[43] - '0',
            };
        }

        /// <summary>Formata a chave em blocos de 4 dígitos, como impresso no DANFE.</summary>
        public static string Formatar(string chave)
        {
            string v = Documento.Limpar(chave);
            if (v.Length != 44) throw new FormatException("A chave deve conter 44 dígitos.");

            var partes = new string[11];
            for (int i = 0; i < 11; i++) partes[i] = v.Substring(i * 4, 4);
            return string.Join(" ", partes);
        }
    }
}
