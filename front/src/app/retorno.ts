import { Component, computed, signal } from '@angular/core';
import { enviar } from './enviar';
import { emData } from './pneus';

interface Item {
  placa: string;
  cliente: string;
  telefone: string | null;
  medida: string;
  periodo: 0 | 1 | 2;
  pneus: number;
  vencidos: number;
  incluiEstepe: boolean;
  maisDepois: number;
  data: string | null;
}

interface Linha {
  item: Item;
  avisado: boolean;
}

const quantos = (n: number): string => (n === 1 ? '1 pneu' : `${n} pneus`);

/** Mensagem que abre pronta no WhatsApp; quem envia é a pessoa, depois de revisar. */
function mensagem(item: Item): string {
  const pneus = `${quantos(item.pneus)} ${item.medida}${item.incluiEstepe ? ' (contando o estepe)' : ''}`;
  const plural = item.pneus > 1;
  let situacao: string;
  if (item.vencidos === item.pneus) {
    situacao = `${pneus} já ${plural ? 'chegaram' : 'chegou'} ao limite de uso e ${plural ? 'precisam' : 'precisa'} de troca`;
  } else if (item.vencidos > 0) {
    situacao = `${pneus} precisam de atenção: ${item.vencidos} já no limite de uso e o restante perto dele`;
  } else {
    situacao = `pela nossa estimativa, ${pneus} ${plural ? 'chegam' : 'chega'} ao limite de uso por volta de ${emData(item.data!)}`;
  }
  return `Olá, ${item.cliente}! Aqui é da loja de pneus. Sobre o carro de placa ${item.placa}: ${situacao}. Quer agendar uma visita para conferirmos?`;
}

/** Quem precisa voltar para trocar pneu, em uma linha do tempo. */
@Component({
  selector: 'app-retorno',
  templateUrl: './retorno.html',
  styleUrl: './retorno.css',
})
export class Retorno {
  private readonly resposta = signal<{ hoje: string; itens: Linha[] } | null>(null);
  protected readonly falhou = signal(false);
  protected readonly falhaAoSalvar = signal('');
  protected readonly carregando = computed(() => !this.resposta() && !this.falhou());
  protected readonly emData = emData;
  protected readonly quantos = quantos;

  protected readonly periodos = computed(() => {
    const resposta = this.resposta();
    if (!resposta) return [];

    const [ano, mes] = resposta.hoje.split('-').map(Number);
    const nomeDoMes = (avanco: number) =>
      new Date(ano, mes - 1 + avanco, 1).toLocaleDateString('pt-BR', { month: 'long', year: 'numeric' });

    return [
      { titulo: 'Neste mês', quando: nomeDoMes(0) },
      { titulo: 'No próximo mês', quando: nomeDoMes(1) },
      { titulo: 'Depois', quando: `a partir de ${nomeDoMes(2)}` },
    ].map((periodo, numero) => ({
      ...periodo,
      linhas: resposta.itens
        .filter((linha) => linha.item.periodo === numero)
        .map((linha) => ({
          ...linha,
          // Sem telefone, o WhatsApp pede para escolher o contato.
          link: `https://wa.me/${linha.item.telefone ?? ''}?text=${encodeURIComponent(mensagem(linha.item))}`,
        })),
    }));
  });

  constructor() {
    void this.buscar();
  }

  private async buscar(): Promise<void> {
    try {
      const resposta = await fetch('/api/retorno');
      if (!resposta.ok) throw new Error(`HTTP ${resposta.status}`);
      this.resposta.set(await resposta.json());
    } catch (erro) {
      console.error(erro);
      this.falhou.set(true);
    }
  }

  protected async marcar(placa: string, evento: Event): Promise<void> {
    const caixa = evento.target as HTMLInputElement;
    const avisado = caixa.checked;
    this.falhaAoSalvar.set('');
    try {
      const resposta = await enviar(`/api/retorno/${encodeURIComponent(placa)}/aviso`, { avisado });
      if (!resposta.ok) throw new Error(`HTTP ${resposta.status}`);
      this.resposta.update(
        (atual) =>
          atual && {
            ...atual,
            itens: atual.itens.map((linha) => (linha.item.placa === placa ? { ...linha, avisado } : linha)),
          },
      );
    } catch (erro) {
      console.error(erro);
      // Desfaz a marca: a tela não pode dizer que salvou.
      caixa.checked = !avisado;
      this.falhaAoSalvar.set(placa);
    }
  }
}
