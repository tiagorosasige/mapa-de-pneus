import { Component, computed, input, output } from '@angular/core';
import { Posicao, SULCO_TROCAR, emMm } from './pneus';

/** Desenho alto, para o dedo ter precisão: cada milímetro vale 24 pontos. */
const FUNDO = 250;
const ESCALA = 24;
const LARGURA = 300;
export const SULCO_MAXIMO = 10;
/** Onde o marcador começa antes de a pessoa medir. */
const INICIAL = 8;

const NOMES = ['dentro', 'meio', 'fora'];

/** O pneu de frente, com um marcador arrastável em cada uma das três faixas. */
@Component({
  selector: 'app-medidor',
  templateUrl: './medidor.html',
  styleUrl: './medidor.css',
})
export class Medidor {
  readonly posicao = input.required<Posicao>();
  /** Dentro, meio e fora; null é o que ainda não foi medido. */
  readonly medidas = input.required<(number | null)[]>();
  readonly medir = output<{ ponto: number; mm: number }>();

  protected readonly maximo = SULCO_MAXIMO;
  protected readonly fundo = FUNDO;
  protected readonly limite = FUNDO - SULCO_TROCAR * ESCALA;
  protected readonly textoLimite = emMm(SULCO_TROCAR);

  private arraste: { ponto: number; y: number; mm: number; porPixel: number } | null = null;

  protected readonly faixas = computed(() => {
    // Mesma ordem do mapa: nos pneus da esquerda, o lado de dentro fica à direita.
    const ordem = this.posicao() === 'de' || this.posicao() === 'te' ? [2, 1, 0] : [0, 1, 2];

    return ordem.map((ponto, coluna) => {
      const medida = this.medidas()[ponto];
      const mm = medida ?? INICIAL;
      const x = coluna * 100;
      const topo = FUNDO - mm * ESCALA;
      return {
        ponto,
        nome: NOMES[ponto],
        mm,
        medido: medida !== null,
        texto: medida === null ? '?' : emMm(medida),
        vencida: medida !== null && medida <= SULCO_TROCAR,
        x,
        centro: x + 50,
        topo,
        borracha: `M${x} 282V${topo}H${x + 38}V${FUNDO}H${x + 62}V${topo}H${x + 100}V282Z`,
      };
    });
  });

  protected pegar(evento: PointerEvent, ponto: number, mm: number): void {
    const alvo = evento.currentTarget as SVGGElement;
    alvo.setPointerCapture(evento.pointerId);
    const largura = alvo.ownerSVGElement!.getBoundingClientRect().width;
    this.arraste = { ponto, y: evento.clientY, mm, porPixel: LARGURA / largura };
    this.marcar(ponto, mm);
  }

  /** O arraste é relativo: o marcador não pula para debaixo do dedo. */
  protected arrastar(evento: PointerEvent): void {
    if (!this.arraste) return;
    const { ponto, y, mm, porPixel } = this.arraste;
    this.marcar(ponto, mm + ((y - evento.clientY) * porPixel) / ESCALA);
  }

  protected soltar(): void {
    this.arraste = null;
  }

  protected tecla(evento: KeyboardEvent, ponto: number, mm: number): void {
    const passo = { ArrowUp: 0.1, ArrowRight: 0.1, ArrowDown: -0.1, ArrowLeft: -0.1, PageUp: 1, PageDown: -1 }[
      evento.key
    ];
    if (passo === undefined && evento.key !== 'Enter') return;
    evento.preventDefault();
    this.marcar(ponto, mm + (passo ?? 0));
  }

  protected marcar(ponto: number, mm: number): void {
    const arredondado = Math.round(Math.min(SULCO_MAXIMO, Math.max(0, mm)) * 10) / 10;
    this.medir.emit({ ponto, mm: arredondado });
  }
}
