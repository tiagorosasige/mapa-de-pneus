export type Estado = 'bom' | 'atencao' | 'trocar';

export const NOME_ESTADO: Record<Estado, string> = {
  bom: 'BOM',
  atencao: 'ATENÇÃO',
  trocar: 'TROCAR',
};

/** Limite legal (TWI): com este sulco ou menos, o pneu está vencido. */
export const SULCO_TROCAR = 1.6;
/** Margem da loja: com este sulco ou menos, programar a troca. */
export const SULCO_ATENCAO = 3;

export type Posicao = 'de' | 'dd' | 'te' | 'td' | 'estepe';

export const NOME_POSICAO: Record<Posicao, string> = {
  de: 'Diant. esq.',
  dd: 'Diant. dir.',
  te: 'Tras. esq.',
  td: 'Tras. dir.',
  estepe: 'Estepe',
};

/** Sulco em mm nos três pontos: dentro, centro e fora. */
export type Medidas = [number, number, number];

export interface PontoMedido {
  data: string;
  km: number;
  sulco: number;
}

/** A conta é feita no servidor (App/Models/Previsao.cs); aqui só se mostra. */
export interface Previsao {
  situacao: 'prevista' | 'falta-medicao' | 'no-limite' | 'sem-previsao';
  mensagem: string;
  medidos: PontoMedido[];
  ponto: string | null;
  kmPorMm: number | null;
  kmLimite: number | null;
  dataLimite: string | null;
}

export interface Carro {
  placa: string;
  modelo: string;
  pessoaId: string;
  cliente: string;
  telefone: string | null;
  medida: string;
  km: number;
  dot: Partial<Record<Posicao, string>> | null;
  pneus: Record<Posicao, Medidas>;
  previsoes: Record<Posicao, Previsao>;
}

export const emKm = (km: number): string => km.toLocaleString('pt-BR');

/** De 2026-12-19 para 19/12/2026, sem passar por fuso horário. */
export const emData = (data: string): string => data.split('-').reverse().join('/');

export const emMm = (mm: number): string => mm.toFixed(1).replace('.', ',');

/** Vale o ponto mais gasto. */
export const sulco = (medidas: Medidas): number => Math.min(...medidas);

export type Suspeita = 'pressao-alta' | 'pressao-baixa' | 'alinhamento';

export const NOME_SUSPEITA: Record<Suspeita, string> = {
  'pressao-alta': 'pressão alta',
  'pressao-baixa': 'pressão baixa',
  alinhamento: 'falta de alinhamento',
};

/** Diferença, em mm, a partir da qual o desgaste é considerado torto. */
export const DIFERENCA_TORTO = 0.5;

/** O que o formato do desgaste sugere. É suspeita: quem confirma é o mecânico. */
export function suspeitas([dentro, meio, fora]: Medidas): Suspeita[] {
  // Em décimos inteiros, para 0,5 não virar 0,4999.
  const [d, m, f] = [dentro, meio, fora].map((mm) => Math.round(mm * 10));
  const minimo = DIFERENCA_TORTO * 10;

  // Meio mais gasto que as duas bordas.
  if (Math.min(d, f) - m >= minimo) return ['pressao-alta'];

  const achadas: Suspeita[] = [];
  // As duas bordas mais gastas que o meio.
  if (m - Math.max(d, f) >= minimo) achadas.push('pressao-baixa');
  // Um lado mais gasto que o outro.
  if (Math.abs(d - f) >= minimo) achadas.push('alinhamento');
  return achadas;
}

export function estado(mm: number): Estado {
  if (mm <= SULCO_TROCAR) return 'trocar';
  return mm <= SULCO_ATENCAO ? 'atencao' : 'bom';
}

/** O carro fica com o estado do seu pior pneu. */
export const estadoDoCarro = (carro: Carro): Estado =>
  estado(Math.min(...Object.values(carro.pneus).map(sulco)));
