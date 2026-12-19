import { Component, computed, signal } from '@angular/core';
import { enviar } from './enviar';
import { Medidor } from './medidor';
import { Carro, NOME_ESTADO, NOME_POSICAO, Posicao, emKm, emMm, estado } from './pneus';

const POSICOES: Posicao[] = ['de', 'dd', 'te', 'td', 'estepe'];

interface Cliente {
  id: string;
  nome: string;
  telefone: string | null;
}

interface Medicao {
  medidas: (number | null)[];
  dot: string;
}

const vazia = (): Medicao => ({ medidas: [null, null, null], dot: '' });

/** Só letras e números, em maiúsculas. */
const limparPlaca = (placa: string): string => placa.toUpperCase().replace(/[^A-Z0-9]/g, '').slice(0, 7);

/** Semana e ano de fabricação, no formato SSAA do DOT. */
function lerDot(dot: string): { texto: string; erro: boolean } {
  if (!dot) return { texto: '', erro: false };
  if (dot.length < 4) return { texto: 'Digite os quatro números.', erro: true };

  const semana = Number(dot.slice(0, 2));
  const ano = 2000 + Number(dot.slice(2));
  if (semana < 1 || semana > 53) return { texto: 'A semana vai de 01 a 53.', erro: true };

  // Hoje no horário de Brasília, mesmo que o celular esteja em outro fuso.
  const hoje = new Date(new Date().toLocaleString('en-US', { timeZone: 'America/Sao_Paulo' }));
  const semanaDeHoje = Math.ceil((hoje.getTime() - new Date(hoje.getFullYear(), 0, 1).getTime()) / 6048e5);
  if (ano > hoje.getFullYear() || (ano === hoje.getFullYear() && semana > semanaDeHoje + 1)) {
    return { texto: 'Essa data ainda não chegou.', erro: true };
  }
  return { texto: `Semana ${semana} de ${ano}.`, erro: false };
}

/** Medição no celular: primeiro o carro, depois uma posição por vez, e salvar. */
@Component({
  imports: [Medidor],
  selector: 'app-medir',
  templateUrl: './medir.html',
  styleUrl: './medir.css',
  host: { '(window:beforeunload)': 'segurar($event)' },
})
export class Medir {
  protected readonly posicoes = POSICOES;
  protected readonly nomePosicao = NOME_POSICAO;
  protected readonly nomeEstado = NOME_ESTADO;
  protected readonly emKm = emKm;

  /** -1 é o carro; de 0 a 4 são os pneus; 5 é a conferência. */
  protected readonly passo = signal(-1);

  protected readonly placa = signal('');
  /** Escolhido no cadastro do ERP; aqui não se edita nome nem telefone. */
  protected readonly cliente = signal<Cliente | null>(null);
  protected readonly busca = signal('');
  protected readonly achados = signal<Cliente[] | null>(null);
  protected readonly medida = signal('');
  protected readonly km = signal('');

  private readonly carros = signal<Carro[]>([]);
  protected readonly conhecido = computed(() =>
    this.carros().find((carro) => limparPlaca(carro.placa) === this.placa()),
  );
  protected readonly kmBaixo = computed(() => {
    const anterior = this.conhecido();
    return !!anterior && !!this.km() && Number(this.km()) < anterior.km;
  });
  protected readonly carroPronto = computed(
    () =>
      this.placa().length === 7 &&
      !!this.cliente() &&
      !!this.medida().trim() &&
      Number(this.km()) > 0,
  );

  protected readonly salvando = signal(false);
  protected readonly erro = signal('');
  private alterado = false;

  private readonly medicoes = signal<Record<Posicao, Medicao>>({
    de: vazia(),
    dd: vazia(),
    te: vazia(),
    td: vazia(),
    estepe: vazia(),
  });

  protected readonly resumo = computed(() =>
    POSICOES.map((posicao) => {
      const { medidas, dot } = this.medicoes()[posicao];
      const completa = medidas.every((mm) => mm !== null);
      const fabricacao = lerDot(dot);
      return {
        posicao,
        medidas,
        dot,
        fabricacao,
        pronta: completa && !fabricacao.erro,
        estado: completa ? estado(Math.min(...(medidas as number[]))) : null,
        texto: medidas.map((mm) => (mm === null ? '?' : emMm(mm))).join(' · '),
      };
    }),
  );

  protected readonly atual = computed(() => this.resumo()[this.passo()]);
  protected readonly tudoPronto = computed(() => this.carroPronto() && this.resumo().every((pneu) => pneu.pronta));

  constructor() {
    void this.buscarCarros();
  }

  /** Para reconhecer quem já é cliente. Se falhar, a medição segue digitando tudo. */
  private async buscarCarros(): Promise<void> {
    try {
      const resposta = await fetch('/api/carros');
      if (!resposta.ok) throw new Error(`HTTP ${resposta.status}`);
      this.carros.set((await resposta.json()).carros);
      this.anotarPlaca(new URLSearchParams(location.search).get('placa') ?? this.placa());
    } catch (erro) {
      console.error(erro);
    }
  }

  protected anotarPlaca(valor: string): void {
    const antes = this.conhecido();
    this.placa.set(limparPlaca(valor));
    const depois = this.conhecido();
    if (antes === depois) return;

    // Ao sair de uma placa conhecida, os dados dela não podem ir para outro carro.
    this.cliente.set(depois ? { id: depois.pessoaId, nome: depois.cliente, telefone: depois.telefone } : null);
    this.busca.set('');
    this.achados.set(null);
    this.medida.set(depois?.medida ?? '');
  }

  protected async procurar(texto: string): Promise<void> {
    this.busca.set(texto);
    this.achados.set(null);
    if (texto.trim().length < 3) return;
    try {
      const resposta = await fetch('/api/clientes?busca=' + encodeURIComponent(texto.trim()));
      if (!resposta.ok) throw new Error(`HTTP ${resposta.status}`);
      const achados: Cliente[] = await resposta.json();
      // Uma resposta atrasada não pode trocar a lista do que já se digitou depois.
      if (this.busca() === texto) this.achados.set(achados);
    } catch (erro) {
      console.error(erro);
      this.erro.set('Não deu para consultar o cadastro.');
    }
  }

  protected ir(passo: number): void {
    this.passo.set(passo);
    window.scrollTo(0, 0);
  }

  protected medir(posicao: Posicao, { ponto, mm }: { ponto: number; mm: number }): void {
    this.alterar(posicao, (atual) => ({
      ...atual,
      medidas: atual.medidas.map((antiga, i) => (i === ponto ? mm : antiga)),
    }));
  }

  /** Aceita só algarismos, já na própria caixa de texto. */
  protected algarismos(evento: Event, maximo: number): string {
    const campo = evento.target as HTMLInputElement;
    campo.value = campo.value.replace(/\D/g, '').slice(0, maximo);
    return campo.value;
  }

  protected anotarDot(posicao: Posicao, dot: string): void {
    this.alterar(posicao, (atual) => ({ ...atual, dot }));
  }

  private alterar(posicao: Posicao, mudanca: (atual: Medicao) => Medicao): void {
    this.alterado = true;
    this.medicoes.update((todas) => ({ ...todas, [posicao]: mudanca(todas[posicao]) }));
  }

  /** Avisa antes de perder pneus já medidos. */
  protected segurar(evento: Event): void {
    if (this.alterado) evento.preventDefault();
  }

  protected async salvar(): Promise<void> {
    this.salvando.set(true);
    this.erro.set('');
    const medicoes = this.medicoes();
    try {
      const resposta = await enviar('/api/medicoes', {
        placa: this.placa(),
        pessoaId: this.cliente()?.id,
        medida: this.medida(),
        km: Number(this.km()),
        pneus: Object.fromEntries(POSICOES.map((p) => [p, medicoes[p].medidas])),
        dot: Object.fromEntries(POSICOES.map((p) => [p, medicoes[p].dot])),
      });
      if (!resposta.ok) {
        this.erro.set((await resposta.json().catch(() => null))?.erro ?? 'Não salvou. Tente de novo.');
        return;
      }
      this.alterado = false;
      // Abre o mapa do carro que acabou de ser medido.
      location.assign('/?placa=' + this.placa());
    } catch (erro) {
      console.error(erro);
      this.erro.set('Não salvou. Tente de novo.');
    } finally {
      this.salvando.set(false);
    }
  }
}
