import { Component, Injector, afterNextRender, computed, inject, signal } from '@angular/core';
import { CarroCartao } from './carro';
import { Mapa } from './mapa';
import { Medir } from './medir';
import { Carro, Estado, estadoDoCarro } from './pneus';
import { Retorno } from './retorno';

const ORDEM: Record<Estado, number> = { trocar: 0, atencao: 1, bom: 2 };

@Component({
  imports: [CarroCartao, Mapa, Medir, Retorno],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  /** O Razor abre cada endereço; aqui só se escolhe a tela. */
  protected readonly medindo = /^\/medir\/?$/i.test(location.pathname);

  protected readonly retornando = /^\/retorno\/?$/i.test(location.pathname);

  /** null enquanto o servidor não responde. */
  private readonly resposta = signal<{ carros: Carro[] } | null>(null);
  protected readonly falhou = signal(false);
  protected readonly carregando = computed(() => !this.resposta() && !this.falhou());

  /** Os que precisam trocar aparecem primeiro. */
  protected readonly carros = computed(() =>
    [...(this.resposta()?.carros ?? [])].sort((a, b) => ORDEM[estadoDoCarro(a)] - ORDEM[estadoDoCarro(b)]),
  );

  /** Carro com o mapa aberto; null mostra a lista. */
  protected readonly aberto = signal<Carro | null>(null);

  private readonly injector = inject(Injector);

  constructor() {
    if (!this.medindo && !this.retornando) void this.buscar();
  }

  private async buscar(): Promise<void> {
    try {
      const resposta = await fetch('/api/carros');
      if (!resposta.ok) throw new Error(`HTTP ${resposta.status}`);
      this.resposta.set(await resposta.json());

      // Depois de salvar uma medição, o endereço pede o mapa daquele carro.
      const placa = new URLSearchParams(location.search).get('placa');
      this.aberto.set(this.carros().find((c) => c.placa.replace('-', '') === placa) ?? null);
    } catch (erro) {
      console.error(erro);
      this.falhou.set(true);
    }
  }

  /** Volta para a lista, com o foco no carro que estava aberto. */
  protected fechar(): void {
    const placa = this.aberto()?.placa;
    this.aberto.set(null);
    afterNextRender(() => document.getElementById('abrir-' + placa)?.focus(), {
      injector: this.injector,
    });
  }
}
