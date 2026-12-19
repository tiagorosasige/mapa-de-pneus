import { Component, computed, input } from '@angular/core';
import { Medidas, Posicao, SULCO_TROCAR, emMm } from './pneus';

/** Altura, no desenho, do fundo da ranhura e quantos pontos vale cada milímetro. */
const FUNDO = 100;
const ESCALA = 9;
const SULCO_NOVO = 8;

/**
 * O pneu visto de frente. O fundo da ranhura fica fixo e a borracha de cima
 * baixa conforme gasta, como no pneu de verdade.
 */
@Component({
  selector: 'app-frente',
  templateUrl: './frente.html',
  styleUrl: './frente.css',
})
export class Frente {
  readonly posicao = input.required<Posicao>();
  readonly medidas = input.required<Medidas>();

  protected readonly fundo = FUNDO;
  protected readonly novo = FUNDO - SULCO_NOVO * ESCALA;
  protected readonly limite = FUNDO - SULCO_TROCAR * ESCALA;
  protected readonly textoLimite = emMm(SULCO_TROCAR);

  /**
   * Três faixas da esquerda para a direita, com o carro visto por trás:
   * no lado esquerdo do carro, o lado de dentro do pneu fica à direita.
   */
  protected readonly faixas = computed(() => {
    const [dentro, meio, fora] = this.medidas();
    const faixas = [
      { nome: 'dentro', mm: dentro },
      { nome: 'meio', mm: meio },
      { nome: 'fora', mm: fora },
    ];
    if (this.posicao() === 'de' || this.posicao() === 'te') faixas.reverse();

    return faixas.map((faixa, i) => {
      const x = 20 + i * 80;
      const topo = FUNDO - Math.min(faixa.mm, 10) * ESCALA;
      return {
        nome: faixa.nome,
        texto: emMm(faixa.mm),
        vencida: faixa.mm <= SULCO_TROCAR,
        centro: x + 40,
        borracha: `M${x} 128V${topo}H${x + 30}V${FUNDO}H${x + 50}V${topo}H${x + 80}V128Z`,
      };
    });
  });

  protected readonly descricao = computed(() =>
    this.faixas()
      .map((faixa) => `${faixa.nome} ${faixa.texto} milímetros`)
      .join(', '),
  );
}
