import { Component, computed, input } from '@angular/core';
import { PontoMedido, Previsao, SULCO_TROCAR, emData, emKm, emMm } from './pneus';

const ESQUERDA = 30;
const DIREITA = 306;
const BASE = 140;
const TOPO = 16;
const SULCO_DO_TOPO = 9;

const altura = (mm: number) => BASE - (Math.min(mm, SULCO_DO_TOPO) / SULCO_DO_TOPO) * (BASE - TOPO);

/** O sulco caindo, por quilômetro, até a linha do limite. */
@Component({
  selector: 'app-grafico',
  templateUrl: './grafico.html',
  styleUrl: './grafico.css',
})
export class Grafico {
  readonly previsao = input.required<Previsao>();

  protected readonly base = BASE;
  protected readonly limite = altura(SULCO_TROCAR);
  protected readonly textoLimite = emMm(SULCO_TROCAR);
  protected readonly grade = [0, 4, 8].map((mm) => ({ mm, y: altura(mm) }));
  protected readonly emData = emData;
  protected readonly emKm = emKm;
  protected readonly emMm = emMm;

  protected readonly desenho = computed(() => {
    const { medidos, kmLimite, dataLimite } = this.previsao();
    const previsto: PontoMedido | null =
      kmLimite !== null && dataLimite !== null ? { km: kmLimite, data: dataLimite, sulco: SULCO_TROCAR } : null;

    const inicio = medidos[0].km;
    const fim = Math.max(previsto?.km ?? 0, medidos[medidos.length - 1].km);
    // Com um ponto só não há intervalo: ele fica na ponta esquerda.
    const x = (km: number) => ESQUERDA + ((km - inicio) / (fim - inicio || 1)) * (DIREITA - ESQUERDA);

    const pontos = [...medidos, ...(previsto ? [previsto] : [])].map((ponto) => ({
      ...ponto,
      previsto: ponto === previsto,
      x: x(ponto.km),
      y: altura(ponto.sulco),
    }));

    const medido = pontos.filter((ponto) => !ponto.previsto);
    const ultimo = medido[medido.length - 1];

    return {
      pontos,
      linha: medido.map((ponto) => `${ponto.x},${ponto.y}`).join(' '),
      projecao: previsto ? `M${ultimo.x} ${ultimo.y}L${x(previsto.km)} ${this.limite}` : '',
      // Rótulos de quilometragem só nas pontas, para não se atropelarem.
      rotulos: pontos.length > 1 ? [pontos[0], pontos[pontos.length - 1]] : pontos,
    };
  });
}
