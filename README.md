# 🇧🇷 ValidadoresBR

[![ci](https://github.com/AdryannSilvaa/validadores-br/actions/workflows/ci.yml/badge.svg)](https://github.com/AdryannSilvaa/validadores-br/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-8%20%7C%20Standard%202.0-512BD4?logo=dotnet)
![Licença](https://img.shields.io/badge/licen%C3%A7a-MIT-green)

Biblioteca C# para **validar, formatar e gerar** documentos brasileiros, sem dependências externas.

| Documento | Validar | Formatar | Gerar | Extra |
|---|:-:|:-:|:-:|---|
| CPF | ✅ | ✅ | ✅ | |
| CNPJ **(inclusive alfanumérico)** | ✅ | ✅ | ✅ | `EhAlfanumerico` |
| Chave de acesso NF-e / NFC-e / CT-e / MDF-e | ✅ | ✅ | | `Decompor`, `CalcularDigito` |
| PIS / PASEP / NIT | ✅ | ✅ | | |
| CEP | ✅ | ✅ | | |
| Placa (antiga e Mercosul) | ✅ | | | `ConverterParaMercosul` |

## ✨ Destaque: CNPJ alfanumérico

A partir de julho de 2026 a Receita Federal passou a emitir CNPJs com **letras** nas 12 primeiras posições (IN RFB nº 2.229/2024). O cálculo do dígito verificador continua sendo módulo 11, mas cada caractere vale **código ASCII − 48** (`'0'` = 0 … `'9'` = 9, `'A'` = 17 … `'Z'` = 42). Esta biblioteca já valida os dois formatos:

```csharp
Cnpj.Validar("11.222.333/0001-81"); // true (numérico)
Cnpj.Validar("12.ABC.345/01DE-35"); // true (alfanumérico, exemplo oficial da Receita)
Cnpj.EhAlfanumerico("12ABC34501DE35"); // true
```

## 🚀 Exemplos

```csharp
using ValidadoresBR;

Cpf.Validar("529.982.247-25");          // true
Cpf.Formatar("52998224725");            // "529.982.247-25"
Cpf.Gerar();                            // CPF válido aleatório, para testes

var info = ChaveAcesso.Decompor("35240111222333000181550010000001231000000010");
info.DescricaoModelo;                   // "NF-e"
info.CnpjEmitente;                      // "11222333000181"
info.Numero;                            // 123

Placa.ConverterParaMercosul("ABC1234"); // "ABC1C34"
Cep.Formatar("17012900");               // "17012-900"
```

## 🧪 Testes

```bash
dotnet test tests/ValidadoresBR.Tests
```

Os testes rodam automaticamente no **GitHub Actions** a cada push, e o pacote `.nupkg` é gerado como artefato do build.

## 📁 Estrutura

```
src/ValidadoresBR/          # biblioteca (net8.0 e netstandard2.0, compatível com .NET Framework 4.6.1+)
tests/ValidadoresBR.Tests/  # testes xUnit
```

## Licença

MIT
