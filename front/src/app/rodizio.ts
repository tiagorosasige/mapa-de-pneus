import { Component } from '@angular/core';
import { NOME_POSICAO, Posicao } from './pneus';

type Roda = Exclude<Posicao, 'estepe'>;

/** Centro de cada roda no desenho, com a frente para cima. */
const CENTRO: Record<Roda, [number, number]> = {
  de: [40, 46],
  dd: [160, 46],
  te: [40, 214],
  td: [160, 214],
};

/** Seta de uma roda à outra, encurtada para não cobrir os pneus. */
function seta(de: Roda, para: Roda) {
  const [x1, y1] = CENTRO[de];
  const [x2, y2] = CENTRO[para];
  const comprimento = Math.hypot(x2 - x1, y2 - y1);
  const [ux, uy] = [(x2 - x1) / comprimento, (y2 - y1) / comprimento];
  // Nas diagonais, um desvio para o lado separa a ida da volta.
  const desvio = x1 !== x2 && y1 !== y2 ? 6 : 0;
  const ponto = (avanco: number, lado = 0) =>
    `${x1 + ux * avanco - uy * (desvio + lado)} ${y1 + uy * avanco + ux * (desvio + lado)}`;

  return {
    linha: `M${ponto(34)}L${ponto(comprimento - 44)}`,
    ponta: `M${ponto(comprimento - 46, 8)}L${ponto(comprimento - 32)}L${ponto(comprimento - 46, -8)}Z`,
    texto: `${NOME_POSICAO[de]} vai para ${NOME_POSICAO[para]}`,
  };
}

/** Rodízio usual para pneus do mesmo tamanho e sem sentido de rotação. */
@Component({
  selector: 'app-rodizio',
  templateUrl: './rodizio.html',
  styleUrl: './rodizio.css',
})
export class Rodizio {
  protected readonly rodas = Object.values(CENTRO);

  protected readonly tracoes = [
    {
      nome: 'Tração dianteira',
      setas: [seta('de', 'te'), seta('dd', 'td'), seta('te', 'dd'), seta('td', 'de')],
    },
    {
      nome: 'Tração traseira',
      setas: [seta('te', 'de'), seta('td', 'dd'), seta('de', 'td'), seta('dd', 'te')],
    },
    {
      nome: 'Quatro por quatro',
      setas: [seta('de', 'td'), seta('td', 'de'), seta('dd', 'te'), seta('te', 'dd')],
    },
  ];
}
