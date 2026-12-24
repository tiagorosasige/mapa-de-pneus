# Mapa de pneus no Venda ERP

Aplicativo para loja de pneus que mede o desgaste, calcula a data da próxima troca, e roda dentro do Venda ERP. Feito em ASP.NET Razor, C#, Angular, SVG e MongoDB, a partir do modelo oficial de telas customizadas.

**Veja o projeto sendo feito, do código ao app no ar:** https://youtu.be/CX5nZ7XxZYM

![Mapa de um carro](docs/2-mapa.png)

## O que ele faz

- **Carros** (`/`): cada carro visto de cima, com os quatro pneus e o estepe pintados pelo desgaste. Toque em um carro para ver cada pneu de perto, a previsão da troca e a suspeita de desgaste torto.
- **Medir** (`/Medir`): placa, cliente e quilometragem, e depois um pneu por vez, arrastando três marcadores.
- **Retorno** (`/Retorno`): quem precisa trocar pneu neste mês, no próximo e depois, com a mensagem pronta para o WhatsApp.

![Carros](docs/1-carros.png)

![Medição no celular](docs/3-medir.png)

![Lista de retorno](docs/4-retorno.png)

A previsão só aparece com duas medições. Medição salva não muda mais, e a quilometragem não pode ser menor que a anterior. O cliente e o telefone vêm do ERP, só para leitura, e as datas seguem o horário de Brasília. A suspeita de desgaste torto precisa da conferência do mecânico.

## Os pedidos feitos ao Claude

Estão todos em [PROMPTS.md](PROMPTS.md), com data, hora e o texto inteiro.

## Não altere a conexão com o banco

Deixe como estão:

- `App/VendaERP.Core/_Helpers/NAO_ALTERAR_DBSettings.cs`
- a pasta `App/VendaERP.Core` (inclui `Security/`) e o arquivo `App/GlobalData.cs`
- as linhas do `App/Program.cs` que registram `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware`

Dentro do ERP, o aplicativo recebe a conexão da licença de quem abriu, e cada cliente usa a própria base. Se você mudar esses trechos, o aplicativo não grava.

## Ver com dados de exemplo

Não precisa de banco de dados. Instale o SDK do .NET 8 ou mais novo e rode:

```powershell
$env:DADOS_DE_EXEMPLO = '1'
dotnet watch --project App
```

Se você só tem uma versão mais nova do .NET, rode antes `$env:DOTNET_ROLL_FORWARD = 'Major'`.

O Razor abre a página, e o Angular desenha a tela. Para mudar a tela, edite a pasta `front` e gere de novo (precisa do Node.js):

```powershell
cd front
npm install
npm run build
```

O resultado vai para `App/wwwroot/front`.

## Ligar na sua conta de teste

1. Copie `App/appsettings.Local.exemplo.json` para `App/appsettings.Local.json` e preencha com os dados da sua **conta de teste**, que você cria no Painel do Parceiro.
2. Rode sem a variável `DADOS_DE_EXEMPLO`.

O git já ignora o `appsettings.Local.json`. Ele fica só no seu computador: não envie para o GitHub e não inclua no .zip do projeto.

## Testes

Não precisam de banco de dados:

```powershell
dotnet run --project Testes
```

## Onde está cada coisa

| Pasta ou arquivo | Conteúdo |
|---|---|
| `front/src/app` | Telas em Angular: carros, mapa, medição e retorno |
| `App/Views` | Páginas Razor que abrem o Angular |
| `App/Controllers` | Rotas dos carros, das medições e dos avisos |
| `App/Models` | Regras da medição, previsão da troca e gravação no banco |
| `App/VendaERP.Core` | Parte do modelo oficial, não altere |
| `Testes` | Testes das regras |

O primeiro commit é o modelo oficial e o segundo é o mapa de pneus. A diferença entre os dois mostra tudo o que foi programado.

## Colocar no ar

1. No Painel do Parceiro, abra **Marketplace, Projetos** e crie o projeto. O nome só aceita letras, sem acento.
2. Envie o código em um arquivo `.zip` que leve só a pasta `App`, dentro de uma pasta com o nome do projeto, sem `bin`, `obj` e `appsettings.Local.json`. As outras pastas do repositório ficam de fora: a análise reprova o envio com outro arquivo de projeto além do `App.csproj`.
3. Cadastre o aplicativo, com preço, descrição, imagens e lugar no menu.
4. Aguarde a homologação, que leva até 24 horas.
5. Inclua o aplicativo no plano e marque na licença do cliente.

Quer criar o seu? https://devs.vendaerp.com.br

Todos os dados das imagens são fictícios.
