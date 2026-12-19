import { Component, computed, input, output } from '@angular/core';
import { Carro, NOME_ESTADO, NOME_POSICAO, Posicao, emMm, estado, sulco } from './pneus';

/** Onde cada pneu e seu texto ficam no desenho (vista de cima, frente para cima). */
const LUGARES: { posicao: Posicao; x: number; y: number; textoX: number; textoY: number; ancora: string }[] = [
  { posicao: 'de', x: 98, y: 74, textoX: 90, textoY: 92, ancora: 'end' },
  { posicao: 'dd', x: 228, y: 74, textoX: 270, textoY: 92, ancora: 'start' },
  { posicao: 'te', x: 98, y: 236, textoX: 90, textoY: 254, ancora: 'end' },
  { posicao: 'td', x: 228, y: 236, textoX: 270, textoY: 254, ancora: 'start' },
  { posicao: 'estepe', x: 150, y: 290, textoX: 180, textoY: 400, ancora: 'middle' },
];

/** O carro visto de cima, com os quatro pneus e o estepe. */
@Component({
  selector: 'app-desenho',
  templateUrl: './desenho.html',
  styleUrl: './desenho.css',
})
export class Desenho {
  readonly carro = input.required<Carro>();
  readonly destacado = input<Posicao | null>(null);
  /** O mouse entrou em um pneu (posição) ou saiu dele (null). */
  readonly apontar = output<Posicao | null>();

  protected readonly nomeEstado = NOME_ESTADO;

  protected readonly pneus = computed(() =>
    LUGARES.map((lugar) => {
      const mm = sulco(this.carro().pneus[lugar.posicao]);
      return { ...lugar, nome: NOME_POSICAO[lugar.posicao], mm: emMm(mm), estado: estado(mm) };
    }),
  );
}
