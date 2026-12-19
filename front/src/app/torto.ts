import { Component, computed, input } from '@angular/core';
import { Carro, NOME_POSICAO, Posicao, Suspeita, suspeitas } from './pneus';

const POSICOES: Posicao[] = ['de', 'dd', 'te', 'td', 'estepe'];

/** Altura da borracha nas três faixas do desenho: quanto menor, mais gasto. */
const EXPLICACOES: { suspeita: Suspeita; titulo: string; texto: string; alturas: number[] }[] = [
  {
    suspeita: 'pressao-alta',
    titulo: 'Gasto no meio: pressão alta',
    texto: 'O pneu cheio demais estufa e apoia mais no centro.',
    alturas: [34, 12, 34],
  },
  {
    suspeita: 'pressao-baixa',
    titulo: 'Gasto nas duas bordas: pressão baixa',
    texto: 'O pneu murcho afunda no centro e apoia nas bordas.',
    alturas: [12, 34, 12],
  },
  {
    suspeita: 'alinhamento',
    titulo: 'Gasto em um lado só: pedir alinhamento',
    texto: 'A roda fora de esquadro arrasta um lado mais que o outro.',
    alturas: [12, 24, 36],
  },
];

/** Explica só os desgastes tortos que aparecem no carro, e em quais pneus. */
@Component({
  selector: 'app-torto',
  templateUrl: './torto.html',
  styleUrl: './torto.css',
})
export class Torto {
  readonly carro = input.required<Carro>();

  protected readonly casos = computed(() =>
    EXPLICACOES.map((caso) => {
      const [a, b, c] = caso.alturas.map((altura) => 48 - altura);
      return {
        ...caso,
        desenho: `M4 64V${a}H24V48H32V${a}H50V${b}H62V48H70V${b}H88V${c}H96V48H104V${c}H124V64Z`,
        pneus: POSICOES.filter((posicao) => suspeitas(this.carro().pneus[posicao]).includes(caso.suspeita))
          .map((posicao) => NOME_POSICAO[posicao])
          .join(', '),
      };
    }).filter((caso) => caso.pneus),
  );
}
