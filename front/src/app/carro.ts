import { Component, computed, input, output } from '@angular/core';
import { Desenho } from './desenho';
import { Carro, NOME_ESTADO, estadoDoCarro } from './pneus';

@Component({
  imports: [Desenho],
  selector: 'app-carro',
  templateUrl: './carro.html',
  styleUrl: './carro.css',
})
export class CarroCartao {
  readonly carro = input.required<Carro>();
  readonly abrir = output<void>();

  protected readonly geral = computed(() => estadoDoCarro(this.carro()));
  protected readonly nomeEstado = NOME_ESTADO;
}
