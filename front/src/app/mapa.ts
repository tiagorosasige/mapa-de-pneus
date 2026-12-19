import { Component, ElementRef, afterNextRender, computed, input, output, signal, viewChild } from '@angular/core';
import { Desenho } from './desenho';
import { Frente } from './frente';
import { Grafico } from './grafico';
import {
  Carro,
  NOME_ESTADO,
  NOME_POSICAO,
  Posicao,
  emData,
  emKm,
  estado,
  estadoDoCarro,
  sulco,
} from './pneus';
import { Rodizio } from './rodizio';
import { Torto } from './torto';

const POSICOES: Posicao[] = ['de', 'dd', 'te', 'td', 'estepe'];

/** O mapa grande de um carro. */
@Component({
  imports: [Desenho, Frente, Grafico, Rodizio, Torto],
  selector: 'app-mapa',
  templateUrl: './mapa.html',
  styleUrl: './mapa.css',
})
export class Mapa {
  readonly carro = input.required<Carro>();
  readonly voltar = output<void>();

  protected readonly nomeEstado = NOME_ESTADO;
  protected readonly emData = emData;
  protected readonly emKm = emKm;
  protected readonly geral = computed(() => estadoDoCarro(this.carro()));

  /** Mouse e teclado são guardados à parte, para um não apagar o destaque do outro. */
  protected readonly mouse = signal<Posicao | null>(null);
  protected readonly foco = signal<Posicao | null>(null);
  protected readonly destacado = computed(() => this.mouse() ?? this.foco());

  protected readonly pneus = computed(() =>
    POSICOES.map((posicao) => {
      const medidas = this.carro().pneus[posicao];
      const previsao = this.carro().previsoes[posicao];
      const dot = this.carro().dot?.[posicao];
      return { posicao, medidas, previsao, dot, nome: NOME_POSICAO[posicao], estado: estado(sulco(medidas)) };
    }),
  );

  private readonly titulo = viewChild.required<ElementRef<HTMLElement>>('titulo');

  constructor() {
    afterNextRender(() => this.titulo().nativeElement.focus());
  }
}
