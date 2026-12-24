# Mapa de pneus

App para loja de pneus: o balconista mede o sulco de cada pneu, e o app desenha o desgaste e diz quando o cliente precisa trocar.

- `App/`: ASP.NET (.NET 8) MVC, com o modelo de telas do Venda ERP.
- `front/`: projeto Angular novo.

## Limites

- Trabalhe só dentro desta pasta (`mapa-de-pneus`).
- Não altere nada em `App/VendaERP.Core/` (inclui `Security/`) nem o arquivo `App/GlobalData.cs`.
- Em `App/Program.cs`, não altere as linhas de `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware`.
- Não abra o `appsettings.Local.json`.
- Não instale pacotes nem baixe programas.

## Como mudar arquivos

- Use a edição normal de arquivos. Não crie nem altere arquivos por script ou comando no terminal.

## Execução

- O app já está rodando com `dotnet watch` na porta 5210. Não inicie outra instância.
- Não abra navegador. A página já fica aberta ao lado, no VS Code.

## Dados de exemplo

- Com `DADOS_DE_EXEMPLO=1`, em ambiente de desenvolvimento, os dados ficam só na memória.
- Somente nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não envia cookie. Abrir e salvar não podem depender de cookie (login, sessão ou token antifalsificação).
- Fora desse modo (sem a variável ou fora de desenvolvimento), nada disso se aplica: não afrouxe nenhuma proteção.
