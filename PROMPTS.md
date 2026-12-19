# Pedidos feitos ao Claude

Cada pedido digitado no VS Code para criar este projeto, na ordem, com a data e a hora do envio e o texto inteiro.

## Pedido 1, 19/12/2026 às 15:13:05

Leia a pasta mapa-de-pneus. Ela tem o modelo de telas do Venda ERP e, em front, um Angular novo. Vamos fazer um app para loja de pneus: o balconista mede o sulco de cada pneu, e o app desenha o desgaste e diz quando o cliente precisa trocar. Me explique em poucas linhas como você faria. Ainda não programe.

## Pedido 2, 19/12/2026 às 15:14:24

Crie um CLAUDE.md com as regras. Trabalhe só nesta pasta. Não altere a pasta VendaERP.Core, nem as linhas DBSettings e DBAccess do Program.cs. Não abra o appsettings.json. O app já roda com dotnet watch na porta 5210, então não inicie outro. Não abra navegador, a página já fica aberta aqui ao lado. Mude os arquivos pela edição normal, sem script no terminal. Não instale pacotes nem baixe programas. Com DADOS_DE_EXEMPLO=1, em desenvolvimento, os dados ficam só na memória. Só nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.

## Pedido 3, 19/12/2026 às 15:15:10

Agora ligue o Angular ao Razor. O Razor abre a página, e o Angular cuida da tela. O build do Angular vai para App/wwwroot/front, com nomes fixos. Comece só com o título, Mapa de Pneus, abrindo direto no início. Troque a barra cinza do modelo por um topo próprio, e tire os exemplos do menu.

## Pedido 4, 19/12/2026 às 15:17:57

Quero uma identidade própria, de box de corrida. Fundo branco, preto de borracha, uma faixa quadriculada fina no topo, e vermelho só para o que está vencido. Sem degradê. Números grandes. Use a fonte Inter, que já está em front/public/fontes. Na tela inicial, mostre os carros atendidos, vistos de cima em SVG, com os quatro pneus e o estepe pintados pelo desgaste: bom, atenção e trocar. Escreva também o estado, não dependa só da cor. Crie seis carros de exemplo, com placa fictícia, e aproveite a largura da tela.

## Pedido 5, 19/12/2026 às 15:19:51

Ao tocar em um carro, abre o mapa grande dele. O carro visto de cima, e ao lado cada pneu desenhado de frente, com as ranhuras na profundidade medida: lado de dentro, meio e lado de fora. Mostre a marca de 1,6 milímetro, que é o limite da lei. Passar o mouse ou o teclado em um pneu destaca a posição dele no carro.

## Pedido 6, 19/12/2026 às 15:21:53

Crie a medição, em /Medir, feita para o celular ao lado do carro. Uma posição por vez: a pessoa arrasta três marcadores, dentro, meio e fora, e o desenho do pneu muda junto. Entram também a quilometragem do carro e a semana e o ano de fabricação do pneu, os quatro números do DOT. Dá para voltar e corrigir uma posição.

## Pedido 7, 19/12/2026 às 15:24:04

Agora a previsão. A conta roda no servidor, em C#: com duas medições, calcule quantos quilômetros cada milímetro dura, e em que data o pneu chega ao limite. Com uma medição só, diga que falta a próxima, não invente data. Mostre em um gráfico SVG o sulco caindo até a linha do limite.

## Pedido 8, 19/12/2026 às 15:27:09

Explique o desgaste torto, com um desenho simples ao lado: gasto no meio é pressão alta, gasto nas duas bordas é pressão baixa, e gasto em um lado só pede alinhamento. Deixe claro que é uma suspeita, para o mecânico conferir. Desenhe também o rodízio sugerido, com setas em SVG animadas entre as posições, para tração dianteira, traseira e quatro por quatro.

## Pedido 9, 19/12/2026 às 15:29:50

Crie a lista de retorno, em /Retorno: os clientes que precisam trocar pneu neste mês, no próximo e depois, em uma linha do tempo. Cada um com a placa, quantos pneus e a medida do pneu. Um botão abre o WhatsApp com a mensagem pronta, para a pessoa revisar e mandar. Deixe marcar como avisado.

## Pedido 10, 19/12/2026 às 15:32:00

Agora simplifique. Deixe só três telas: os carros, a medição e a lista de retorno. Carro novo entra no começo da própria medição, com placa, medida do pneu e cliente, sem tela de cadastro separada. Tire botão, texto e opção que não ajudam o balconista, e deixe cada tela com uma ação principal bem visível.

## Pedido 11, 19/12/2026 às 15:35:42

Grave no banco do ERP, em uma coleção própria, usando o DBAccess. O cliente e o telefone vêm do cadastro do ERP, só para leitura. Medição salva nunca muda, e a quilometragem não pode ser menor que a anterior. Use o horário de Brasília.

## Pedido 12, 19/12/2026 às 15:41:18

Por último, crie um projeto Testes, pequeno e sem banco de dados: previsão com uma e com duas medições, quilometragem menor que a anterior e pneu abaixo do limite. A referência ao MongoDB.Bson tem que seguir a configuração do build, Debug ou Release. Compile tudo e me diga o resultado.

## Pedido 13, 19/12/2026 às 16:25:46

Olhei com calma, faltam três acertos. Tire a faixa cinza que aparece atrás da placa, na lista e no mapa. A palavra Estepe está em cima do contorno do carro: desça esse texto para fora do desenho. E no título Retorno, dê um respiro antes da linha do tempo. Não mude mais nada.
